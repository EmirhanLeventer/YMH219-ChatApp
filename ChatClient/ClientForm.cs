using System.Net.Sockets;
using ChatCommon;

namespace ChatClient;

/// <summary>
/// İstemci penceresi. Yalnızca arayüz işleri yapar; ağ işleri ChatConnection sınıfındadır.
/// </summary>
public partial class ClientForm : Form
{
    private const string EveryoneText = "Herkes";

    private readonly ChatConnection _connection = new ChatConnection();

    /// <summary>Bağlanma denemesi sürerken true (butonlar kilitlenir).</summary>
    private bool _isConnecting;

    public ClientForm()
    {
        InitializeComponent();

        txtHost.Text = "127.0.0.1";
        txtPort.Text = MessageProtocol.DefaultPort.ToString();

        _connection.MessageReceived += Connection_MessageReceived;
        _connection.ConnectionLost += Connection_ConnectionLost;
        UpdateStatus();
    }

    private async void btnConnect_Click(object? sender, EventArgs e)
    {
        string host = txtHost.Text.Trim();
        string userName = txtUserName.Text.Trim();

        // Önce girilen bilgiler kontrol edilir.
        string? error = null;
        if (host == "")
            error = "Sunucu adresi boş olamaz.";
        else if (!int.TryParse(txtPort.Text, out int p) || p < 1 || p > 65535)
            error = "Port 1 ile 65535 arasında bir sayı olmalıdır.";
        else if (userName == "")
            error = "Lütfen bir kullanıcı adı girin.";

        if (error != null)
        {
            MessageBox.Show(error, "Eksik veya hatalı bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int port = int.Parse(txtPort.Text);

        // Bağlanma birkaç saniye sürebilir; bu sırada butona tekrar basılamasın.
        _isConnecting = true;
        UpdateStatus();

        try
        {
            await _connection.ConnectAsync(host, port, userName);
            AddLine($"[{DateTime.Now:HH:mm:ss}] * {host}:{port} sunucusuna bağlanıldı.");
        }
        catch (SocketException ex)
        {
            ShowError("Sunucuya bağlanılamadı. Sunucunun açık olduğundan ve adres/portun doğru olduğundan emin olun.\n\n"
                      + ex.Message);
        }
        catch (OperationCanceledException)
        {
            ShowError("Sunucu cevap vermedi (zaman aşımı). Adresi kontrol edin.");
        }
        catch (IOException ex)
        {
            // Bağlandıktan hemen sonra kullanıcı adı gönderilirken bağlantı koparsa
            await _connection.DisconnectAsync();
            ShowError("Bağlantı kuruldu ama sunucu bağlantıyı kapattı: " + ex.Message);
        }

        _isConnecting = false;
        UpdateStatus();
    }

    private async void btnDisconnect_Click(object? sender, EventArgs e)
    {
        await _connection.DisconnectAsync();
        AddLine($"[{DateTime.Now:HH:mm:ss}] * Bağlantı kesildi.");
        UpdateUserList("");
        UpdateStatus();
    }

    private async void btnSend_Click(object? sender, EventArgs e)
    {
        string text = txtMessage.Text.Trim();
        if (text == "")
            return;

        try
        {
            // Alıcı listesinde ilk seçenek "Herkes"; başka biri seçiliyse özel mesaj gönderilir.
            if (cmbTarget.SelectedIndex > 0)
                await _connection.SendPrivateAsync(cmbTarget.Text, text);
            else
                await _connection.SendTextAsync(text);

            txtMessage.Clear();
        }
        catch (IOException)
        {
            // Bağlantı koptuysa okuma döngüsü de bunu fark edip ConnectionLost'u tetikler.
            ShowError("Mesaj gönderilemedi, sunucu bağlantısı kopmuş olabilir.");
        }
        catch (ObjectDisposedException)
        {
            ShowError("Mesaj gönderilemedi, bağlantı kapalı.");
        }

        txtMessage.Focus();
    }

    private void btnSaveHistory_Click(object? sender, EventArgs e)
    {
        if (lstMessages.Items.Count == 0)
        {
            MessageBox.Show("Kaydedilecek mesaj yok.", "Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog();
        dialog.Filter = "Metin dosyası (*.txt)|*.txt";
        dialog.FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmm}.txt";

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            var lines = lstMessages.Items.Cast<string>();
            ChatHistoryWriter.Save(dialog.FileName, _connection.UserName, lines);
            MessageBox.Show("Sohbet geçmişi kaydedildi:\n" + dialog.FileName, "Kaydedildi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            ShowError("Dosya kaydedilemedi: " + ex.Message);
        }
    }

    private void Connection_MessageReceived(ChatMessage message)
    {
        if (message.Type == MessageType.UserList)
        {
            UpdateUserList(message.Text);
            return;
        }

        AddLine(message.ToString());

        // Sunucu hata gönderdiyse (ör. kullanıcı adı alınmış) ayrıca pencereyle bildirilir.
        if (message.Type == MessageType.Error)
            ShowError(message.Text);
    }

    private void Connection_ConnectionLost()
    {
        AddLine($"[{DateTime.Now:HH:mm:ss}] * Sunucu bağlantısı kapandı.");
        UpdateUserList("");
        UpdateStatus();
    }

    /// <summary>Sunucu kullanıcı adlarını alt alta (\n ile ayrılmış) gönderir.</summary>
    private void UpdateUserList(string names)
    {
        lstUsers.Items.Clear();
        foreach (string name in names.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            lstUsers.Items.Add(name);

        lblUsers.Text = $"Çevrimiçi ({lstUsers.Items.Count}):";

        // Alıcı listesi: "Herkes" + kendimiz hariç diğer kullanıcılar.
        // Seçili kişi hâlâ çevrimiçiyse seçim korunur.
        string selected = cmbTarget.Text;
        cmbTarget.Items.Clear();
        cmbTarget.Items.Add(EveryoneText);
        foreach (string name in lstUsers.Items)
        {
            if (name != _connection.UserName)
                cmbTarget.Items.Add(name);
        }

        int index = cmbTarget.Items.IndexOf(selected);
        cmbTarget.SelectedIndex = index >= 0 ? index : 0;
    }

    private async void ClientForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        await _connection.DisconnectAsync();
    }

    private void ShowError(string text)
    {
        MessageBox.Show(text, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void AddLine(string line)
    {
        lstMessages.Items.Add(line);
        lstMessages.TopIndex = lstMessages.Items.Count - 1;   // en alta kaydır
    }

    /// <summary>Butonları ve durum etiketini bağlantı durumuna göre ayarlar.</summary>
    private void UpdateStatus()
    {
        bool connected = _connection.IsConnected;
        bool canEdit = !connected && !_isConnecting;

        btnConnect.Enabled = canEdit;
        btnDisconnect.Enabled = connected;
        btnSend.Enabled = connected;
        txtMessage.Enabled = connected;
        txtHost.Enabled = canEdit;
        txtPort.Enabled = canEdit;
        txtUserName.Enabled = canEdit;

        if (_isConnecting)
        {
            lblStatus.Text = "● BAĞLANIYOR...";
            lblStatus.ForeColor = Color.DarkOrange;
        }
        else if (connected)
        {
            lblStatus.Text = $"● BAĞLI ({_connection.UserName})";
            lblStatus.ForeColor = Color.ForestGreen;
        }
        else
        {
            lblStatus.Text = "● BAĞLI DEĞİL";
            lblStatus.ForeColor = Color.Firebrick;
        }
    }
}
