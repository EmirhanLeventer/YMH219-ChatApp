using System.Net.Sockets;
using ChatCommon;

namespace ChatClient;

/// <summary>
/// İstemci penceresi. Yalnızca arayüz işleri yapar; ağ işleri ChatConnection sınıfındadır.
/// </summary>
public partial class ClientForm : Form
{
    private readonly ChatConnection _connection = new ChatConnection();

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

        if (!int.TryParse(txtPort.Text, out int port))
        {
            MessageBox.Show("Port bir sayı olmalıdır.", "Geçersiz port",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            await _connection.ConnectAsync(host, port, userName);
            AddLine($"[{DateTime.Now:HH:mm:ss}] * {host}:{port} sunucusuna bağlanıldı.");
        }
        catch (SocketException ex)
        {
            MessageBox.Show("Sunucuya bağlanılamadı: " + ex.Message, "Bağlantı hatası",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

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

        await _connection.SendTextAsync(text);
        txtMessage.Clear();
        txtMessage.Focus();
    }

    private void Connection_MessageReceived(ChatMessage message)
    {
        if (message.Type == MessageType.UserList)
            UpdateUserList(message.Text);
        else
            AddLine(message.ToString());
    }

    private void Connection_ConnectionLost()
    {
        AddLine($"[{DateTime.Now:HH:mm:ss}] * Sunucu bağlantısı koptu.");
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
    }

    private async void ClientForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        await _connection.DisconnectAsync();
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

        btnConnect.Enabled = !connected;
        btnDisconnect.Enabled = connected;
        btnSend.Enabled = connected;
        txtMessage.Enabled = connected;
        txtHost.Enabled = !connected;
        txtPort.Enabled = !connected;
        txtUserName.Enabled = !connected;

        if (connected)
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
