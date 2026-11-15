using System.Text.Json;

namespace ChatCommon;

/// <summary>
/// Mesajları ağa yazılacak metne çevirir ve geri okur.
/// Her mesaj tek satırlık bir JSON metnidir; satır sonu mesajın bittiğini gösterir.
/// </summary>
public static class MessageProtocol
{
    public const int DefaultPort = 5000;

    public static string ToLine(ChatMessage message)
    {
        // JSON içinde satır sonu kaçışlı yazılır (\n), bu yüzden mesaj tek satırda kalır.
        return JsonSerializer.Serialize(message);
    }

    /// <summary>Boş veya bozuk satır gelirse null döndürür.</summary>
    public static ChatMessage? FromLine(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return null;

        try
        {
            return JsonSerializer.Deserialize<ChatMessage>(line);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
