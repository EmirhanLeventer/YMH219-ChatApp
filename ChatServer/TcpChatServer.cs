using System.Net;
using System.Net.Sockets;
using ChatCommon;

namespace ChatServer;

/// <summary>
/// Sohbet sunucusu. TcpListener ile belirtilen portu dinler, gelen istemcileri kabul eder
/// ve bir istemciden gelen mesajı diğer istemcilere dağıtır.
/// Form bilmez; olan biteni Log ve ClientsChanged olaylarıyla bildirir.
/// </summary>
/// <remarks>
/// Start() formdan (arayüz iş parçacığından) çağrılır. await'ten sonra kod yine arayüz
/// iş parçacığında devam ettiği için _clients listesine aynı anda iki yerden erişilmez
/// ve olaylar formda Invoke gerekmeden kullanılabilir.
/// </remarks>
public class TcpChatServer
{
    private TcpListener? _listener;
    private readonly List<ConnectedClient> _clients = new List<ConnectedClient>();

    public bool IsRunning { get; private set; }
    public int Port { get; private set; }

    /// <summary>Kullanıcı adı belli olan (Join göndermiş) istemciler.</summary>
    public List<ConnectedClient> Clients => _clients.Where(c => c.UserName != "").ToList();

    /// <summary>Sunucu kayıt (log) satırı ürettiğinde tetiklenir.</summary>
    public event Action<string>? Log;

    /// <summary>Bir istemci katıldığında veya ayrıldığında tetiklenir.</summary>
    public event Action? ClientsChanged;

    /// <summary>
    /// Sunucuyu başlatır. Port kullanımdaysa SocketException fırlatır (form yakalar).
    /// </summary>
    public void Start(int port)
    {
        if (IsRunning)
            return;

        _listener = new TcpListener(IPAddress.Any, port);
        _listener.Start();

        Port = port;
        IsRunning = true;
        WriteLog($"Sunucu {port} portunda başlatıldı.");

        // Bağlantı kabul döngüsü arka planda çalışır, Start hemen geri döner.
        _ = AcceptClientsAsync();
    }

    public void Stop()
    {
        if (!IsRunning)
            return;

        IsRunning = false;
        _listener?.Stop();

        foreach (ConnectedClient client in _clients)
            client.Close();
        _clients.Clear();

        WriteLog("Sunucu durduruldu.");
        ClientsChanged?.Invoke();
    }

    /// <summary>
    /// Yeni istemcileri bekler. await sayesinde beklerken pencere donmaz.
    /// </summary>
    private async Task AcceptClientsAsync()
    {
        while (IsRunning)
        {
            TcpClient tcp;
            try
            {
                tcp = await _listener!.AcceptTcpClientAsync();
            }
            catch (Exception)
            {
                // Stop() çağrılınca dinleyici kapanır ve bekleyen AcceptTcpClientAsync hata fırlatır.
                break;
            }

            var client = new ConnectedClient(tcp);
            _clients.Add(client);
            WriteLog("Yeni bağlantı: " + client.Address);

            // Her istemci kendi okuma döngüsünde dinlenir; burada beklemeden sıradakini kabul ederiz.
            _ = HandleClientAsync(client);
        }
    }

    /// <summary>Bir istemciden gelen mesajları bağlantı kapanana kadar okur.</summary>
    private async Task HandleClientAsync(ConnectedClient client)
    {
        try
        {
            while (true)
            {
                ChatMessage? message = await client.Stream.ReadAsync();
                if (message == null || message.Type == MessageType.Leave)
                    break;

                await ProcessMessageAsync(client, message);
            }
        }
        catch (IOException)
        {
            // İstemci programı aniden kapandı veya bağlantı koptu.
        }
        catch (ObjectDisposedException)
        {
            // Sunucu durdurulurken bağlantı kapatıldı.
        }

        await RemoveClientAsync(client);
    }

    private async Task ProcessMessageAsync(ConnectedClient client, ChatMessage message)
    {
        switch (message.Type)
        {
            case MessageType.Join:
                if (client.UserName != "")
                    break;   // zaten katılmış

                string name = message.From.Trim();
                string? error = CheckUserName(name);
                if (error != null)
                {
                    WriteLog($"Katılma reddedildi ({client.Address}): {error}");
                    await client.SendAsync(new ChatMessage(MessageType.Error, "", error));
                    client.Close();   // okuma döngüsü biter, istemci listeden çıkar
                    break;
                }

                client.UserName = name;
                WriteLog($"{client.UserName} katıldı ({client.Address}).");
                await BroadcastAsync(new ChatMessage(MessageType.System, "", $"{client.UserName} sohbete katıldı."));
                await SendUserListAsync();
                ClientsChanged?.Invoke();
                break;

            case MessageType.Text:
                if (client.UserName == "" || message.Text.Trim() == "")
                    break;   // katılmadan veya boş mesaj gönderilemez

                // Gönderen adı ve zamanı sunucu belirler, istemcinin yazdığına güvenilmez.
                message.From = client.UserName;
                message.Time = DateTime.Now;
                WriteLog($"{message.From}: {message.Text}");
                await BroadcastAsync(message);
                break;

            case MessageType.Private:
                if (client.UserName == "" || message.Text.Trim() == "")
                    break;

                message.From = client.UserName;
                message.Time = DateTime.Now;

                ConnectedClient? target = Clients.FirstOrDefault(c => c.UserName == message.To);
                if (target == null)
                {
                    await client.SendAsync(new ChatMessage(MessageType.Error, "", $"{message.To} çevrimiçi değil, mesaj iletilemedi."));
                    break;
                }

                WriteLog($"(özel) {message.From} -> {message.To}: {message.Text}");
                await TrySendAsync(target, message);
                if (target != client)
                    await TrySendAsync(client, message);   // gönderen de kendi mesajını görsün
                break;
        }
    }

    /// <summary>Kullanıcı adı uygunsa null, değilse hata metnini döndürür.</summary>
    private string? CheckUserName(string name)
    {
        if (name == "")
            return "Kullanıcı adı boş olamaz.";

        if (name.Length > 20)
            return "Kullanıcı adı en fazla 20 karakter olabilir.";

        // Büyük/küçük harf farkı önemsiz: "ali" ile "Ali" aynı kabul edilir.
        if (Clients.Any(c => c.UserName.Equals(name, StringComparison.OrdinalIgnoreCase)))
            return $"\"{name}\" kullanıcı adı zaten kullanılıyor.";

        return null;
    }

    private async Task RemoveClientAsync(ConnectedClient client)
    {
        if (!_clients.Remove(client))
            return;   // zaten çıkarılmış (ör. sunucu durduruldu)

        client.Close();

        if (client.UserName != "")
        {
            WriteLog($"{client.UserName} ayrıldı.");
            await BroadcastAsync(new ChatMessage(MessageType.System, "", $"{client.UserName} sohbetten ayrıldı."));
            await SendUserListAsync();
        }
        else
        {
            WriteLog("Bağlantı kapandı: " + client.Address);
        }

        ClientsChanged?.Invoke();
    }

    /// <summary>Mesajı adı belli olan tüm istemcilere gönderir.</summary>
    private async Task BroadcastAsync(ChatMessage message)
    {
        foreach (ConnectedClient client in Clients)
            await TrySendAsync(client, message);
    }

    /// <summary>
    /// Mesajı tek bir istemciye gönderir. Gönderilemezse hata fırlatmaz; o istemcinin
    /// bağlantısı kopmuştur ve kendi okuma döngüsü onu listeden çıkaracaktır.
    /// </summary>
    private async Task TrySendAsync(ConnectedClient client, ChatMessage message)
    {
        try
        {
            await client.SendAsync(message);
        }
        catch (Exception)
        {
        }
    }

    /// <summary>Çevrimiçi kullanıcı adlarını alt alta yazıp herkese gönderir.</summary>
    private Task SendUserListAsync()
    {
        string names = string.Join("\n", Clients.Select(c => c.UserName));
        return BroadcastAsync(new ChatMessage(MessageType.UserList, "", names));
    }

    private void WriteLog(string text)
    {
        Log?.Invoke($"[{DateTime.Now:HH:mm:ss}] {text}");
    }
}
