using System.Net.Sockets;
using ChatCommon;

namespace ChatServer;

/// <summary>
/// Sunucuya bağlı tek bir istemci: TCP bağlantısı, kullanıcı adı ve mesaj akışı.
/// </summary>
public class ConnectedClient
{
    private readonly TcpClient _tcp;

    public MessageStream Stream { get; }

    /// <summary>Join mesajı gelene kadar boştur.</summary>
    public string UserName { get; set; } = "";

    /// <summary>İstemcinin IP adresi ve portu, ör: 127.0.0.1:52344</summary>
    public string Address { get; }

    public ConnectedClient(TcpClient tcp)
    {
        _tcp = tcp;
        Stream = new MessageStream(tcp.GetStream());
        Address = tcp.Client.RemoteEndPoint?.ToString() ?? "?";
    }

    public Task SendAsync(ChatMessage message)
    {
        return Stream.SendAsync(message);
    }

    public void Close()
    {
        _tcp.Close();
    }

    /// <summary>Sunucu penceresindeki listede görünecek hâli.</summary>
    public override string ToString()
    {
        return $"{UserName} ({Address})";
    }
}
