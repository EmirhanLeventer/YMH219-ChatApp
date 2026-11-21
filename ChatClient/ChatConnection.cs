using System.Net.Sockets;
using ChatCommon;

namespace ChatClient;

/// <summary>
/// İstemcinin sunucuyla olan bağlantısı: bağlanma, mesaj gönderme, mesaj dinleme ve bağlantıyı kesme.
/// Form bilmez; gelen mesajları MessageReceived olayıyla bildirir.
/// </summary>
public class ChatConnection
{
    private TcpClient? _tcp;
    private MessageStream? _stream;

    public bool IsConnected { get; private set; }
    public string UserName { get; private set; } = "";

    /// <summary>Sunucudan bir mesaj geldiğinde tetiklenir.</summary>
    public event Action<ChatMessage>? MessageReceived;

    /// <summary>Bağlantı kullanıcı istemeden koptuğunda tetiklenir.</summary>
    public event Action? ConnectionLost;

    /// <summary>Sunucu bu süre içinde cevap vermezse bağlanma denemesi iptal edilir.</summary>
    private const int ConnectTimeoutSeconds = 5;

    /// <summary>
    /// Sunucuya bağlanır ve kullanıcı adını bildirir.
    /// Sunucu kapalıysa SocketException, cevap vermezse OperationCanceledException fırlatır (form yakalar).
    /// </summary>
    public async Task ConnectAsync(string host, int port, string userName)
    {
        _tcp = new TcpClient();
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(ConnectTimeoutSeconds));
            await _tcp.ConnectAsync(host, port, timeout.Token);
        }
        catch (Exception)
        {
            _tcp.Close();   // yarım kalan bağlantıyı bırak, hatayı forma ilet
            throw;
        }

        _stream = new MessageStream(_tcp.GetStream());
        UserName = userName;
        IsConnected = true;

        await _stream.SendAsync(new ChatMessage(MessageType.Join, userName, ""));

        // Gelen mesajları dinleyen döngü arka planda çalışır.
        // Hangi bağlantıyı dinlediğini bilsin diye bağlantı nesneleri parametre olarak verilir.
        _ = ReceiveLoopAsync(_tcp, _stream);
    }

    public async Task SendTextAsync(string text)
    {
        if (!IsConnected || _stream == null)
            return;

        await _stream.SendAsync(new ChatMessage(MessageType.Text, UserName, text));
    }

    /// <summary>Yalnızca "to" adlı kullanıcıya gidecek özel mesaj gönderir.</summary>
    public async Task SendPrivateAsync(string to, string text)
    {
        if (!IsConnected || _stream == null)
            return;

        var message = new ChatMessage(MessageType.Private, UserName, text);
        message.To = to;
        await _stream.SendAsync(message);
    }

    /// <summary>Sunucuya ayrıldığını bildirir ve bağlantıyı kapatır.</summary>
    public async Task DisconnectAsync()
    {
        if (!IsConnected || _stream == null)
            return;

        IsConnected = false;   // önce false: okuma döngüsü bunu "kopma" sanmasın
        try
        {
            await _stream.SendAsync(new ChatMessage(MessageType.Leave, UserName, ""));
        }
        catch (Exception)
        {
            // Bağlantı zaten kopmuşsa ayrılma mesajı gönderilemez, önemli değil.
        }
        _tcp?.Close();
    }

    private async Task ReceiveLoopAsync(TcpClient tcp, MessageStream stream)
    {
        try
        {
            while (true)
            {
                ChatMessage? message = await stream.ReadAsync();
                if (message == null)
                    break;   // sunucu bağlantıyı kapattı

                MessageReceived?.Invoke(message);
            }
        }
        catch (IOException)
        {
            // Bağlantı koptu.
        }
        catch (ObjectDisposedException)
        {
            // Kullanıcı "Bağlantıyı Kes" dedi, bağlantı kapatıldı.
        }

        // Kullanıcı bağlantıyı kesip hemen yeniden bağlandıysa bu döngü ESKİ bağlantıya aittir;
        // yeni bağlantıya dokunmamalı. Bu yüzden _tcp hâlâ bu döngünün bağlantısı mı diye bakılır.
        if (IsConnected && _tcp == tcp)
        {
            IsConnected = false;
            tcp.Close();
            ConnectionLost?.Invoke();
        }
    }
}
