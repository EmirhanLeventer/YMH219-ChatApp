namespace ChatCommon;

/// <summary>
/// Sunucu ile istemci arasında gidip gelen mesajın türü.
/// </summary>
public enum MessageType
{
    Join,       // istemci bağlandı, kullanıcı adını bildiriyor
    Text,       // herkese gönderilen normal mesaj
    Private,    // yalnızca bir kişiye gönderilen özel mesaj
    UserList,   // sunucu çevrimiçi kullanıcıların listesini gönderiyor
    System,     // sunucudan bilgi mesajı (ör. "Ali sohbete katıldı")
    Error,      // sunucudan hata mesajı (ör. "Bu kullanıcı adı alınmış")
    Leave       // istemci ayrılıyor
}
