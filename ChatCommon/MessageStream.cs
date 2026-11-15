using System.Net.Sockets;
using System.Text;

namespace ChatCommon;

/// <summary>
/// Bir TCP bağlantısı üzerinden ChatMessage okuyup yazar.
/// Sunucu (her istemci için bir tane) ve istemci aynı sınıfı kullanır.
/// </summary>
public class MessageStream
{
    private readonly StreamReader _reader;
    private readonly StreamWriter _writer;

    // Aynı anda iki mesaj aynı bağlantıya yazılmaya çalışılırsa birbirine karışmasın diye
    // yazma işlemleri sırayla yapılır (aynı anda yalnızca bir kişi girebilir).
    private readonly SemaphoreSlim _writeLock = new SemaphoreSlim(1, 1);

    public MessageStream(NetworkStream stream)
    {
        var utf8 = new UTF8Encoding(false);   // false: başa BOM eklenmesin
        _reader = new StreamReader(stream, utf8);
        _writer = new StreamWriter(stream, utf8);
    }

    /// <summary>
    /// Sıradaki mesajı bekler. Karşı taraf bağlantıyı kapattıysa null döner.
    /// Bozuk satırlar atlanır.
    /// </summary>
    public async Task<ChatMessage?> ReadAsync()
    {
        while (true)
        {
            string? line = await _reader.ReadLineAsync();
            if (line == null)
                return null;

            ChatMessage? message = MessageProtocol.FromLine(line);
            if (message != null)
                return message;
        }
    }

    public async Task SendAsync(ChatMessage message)
    {
        await _writeLock.WaitAsync();
        try
        {
            await _writer.WriteLineAsync(MessageProtocol.ToLine(message));
            await _writer.FlushAsync();
        }
        finally
        {
            _writeLock.Release();
        }
    }
}
