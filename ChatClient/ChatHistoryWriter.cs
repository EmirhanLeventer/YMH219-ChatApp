using System.Text;

namespace ChatClient;

/// <summary>
/// Ekrandaki mesaj geçmişini .txt dosyasına yazar.
/// Dosya hatalarını yakalamaz; çağıran form yakalayıp kullanıcıya gösterir.
/// </summary>
public static class ChatHistoryWriter
{
    public static void Save(string path, string userName, IEnumerable<string> lines)
    {
        using var writer = new StreamWriter(path, false, Encoding.UTF8);

        writer.WriteLine("Sohbet geçmişi");
        writer.WriteLine("Kullanıcı: " + userName);
        writer.WriteLine("Kaydedilme zamanı: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
        writer.WriteLine(new string('-', 40));

        foreach (string line in lines)
            writer.WriteLine(line);
    }
}
