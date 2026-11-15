namespace ChatCommon;

/// <summary>
/// Ağ üzerinden gönderilen tek bir sohbet mesajı.
/// Hem sunucu hem istemci bu sınıfı kullanır.
/// </summary>
public class ChatMessage
{
    public MessageType Type { get; set; }
    public string From { get; set; } = "";
    /// <summary>Özel mesajda alıcının adı, diğer mesajlarda boş.</summary>
    public string To { get; set; } = "";
    public string Text { get; set; } = "";
    public DateTime Time { get; set; } = DateTime.Now;

    /// <summary>JSON'dan geri okurken System.Text.Json parametresiz kurucuyu kullanır.</summary>
    public ChatMessage()
    {
    }

    public ChatMessage(MessageType type, string from, string text)
    {
        Type = type;
        From = from;
        Text = text;
        Time = DateTime.Now;
    }

    /// <summary>Ekranda gösterilecek hâli, ör: [14:05:12] Ali: merhaba</summary>
    public override string ToString()
    {
        string time = Time.ToString("HH:mm:ss");

        switch (Type)
        {
            case MessageType.Text:
                return $"[{time}] {From}: {Text}";
            case MessageType.Private:
                return $"[{time}] (özel) {From} -> {To}: {Text}";
            case MessageType.Error:
                return $"[{time}] HATA: {Text}";
            default:
                return $"[{time}] * {Text}";
        }
    }
}
