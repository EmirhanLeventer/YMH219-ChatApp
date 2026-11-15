using System.Net;
using System.Net.Sockets;

namespace ChatServer;

/// <summary>
/// Sohbet sunucusu. TcpListener ile belirtilen portu dinler ve gelen istemcileri kabul eder.
/// Form bilmez; olan biteni Log olayıyla bildirir.
/// </summary>
public class TcpChatServer
{
    private TcpListener? _listener;
    private readonly List<TcpClient> _clients = new List<TcpClient>();

    public bool IsRunning { get; private set; }
    public int Port { get; private set; }
    public int ClientCount => _clients.Count;

    /// <summary>Sunucu kayıt (log) satırı ürettiğinde tetiklenir.</summary>
    public event Action<string>? Log;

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

        foreach (TcpClient client in _clients)
            client.Close();
        _clients.Clear();

        WriteLog("Sunucu durduruldu.");
    }

    /// <summary>
    /// Yeni istemcileri bekler. await sayesinde beklerken pencere donmaz.
    /// </summary>
    private async Task AcceptClientsAsync()
    {
        while (IsRunning)
        {
            TcpClient client;
            try
            {
                client = await _listener!.AcceptTcpClientAsync();
            }
            catch (Exception)
            {
                // Stop() çağrılınca dinleyici kapanır ve bekleyen AcceptTcpClientAsync hata fırlatır.
                break;
            }

            _clients.Add(client);
            WriteLog("Yeni bağlantı: " + client.Client.RemoteEndPoint);
        }
    }

    private void WriteLog(string text)
    {
        Log?.Invoke($"[{DateTime.Now:HH:mm:ss}] {text}");
    }
}
