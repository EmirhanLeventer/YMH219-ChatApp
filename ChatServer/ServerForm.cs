using System.Net.Sockets;
using ChatCommon;

namespace ChatServer;

/// <summary>
/// Sunucu penceresi. Yalnızca arayüz işleri yapar; asıl iş TcpChatServer sınıfındadır.
/// </summary>
public partial class ServerForm : Form
{
    private readonly TcpChatServer _server = new TcpChatServer();

    public ServerForm()
    {
        InitializeComponent();

        txtPort.Text = MessageProtocol.DefaultPort.ToString();
        _server.Log += AddLog;
        _server.ClientsChanged += UpdateClientList;
        UpdateStatus();
        UpdateClientList();
    }

    private void btnStart_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
        {
            MessageBox.Show("Port 1 ile 65535 arasında bir sayı olmalıdır.", "Geçersiz port",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _server.Start(port);
        }
        catch (SocketException ex)
        {
            MessageBox.Show("Sunucu başlatılamadı: " + ex.Message, "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        UpdateStatus();
    }

    private void btnStop_Click(object? sender, EventArgs e)
    {
        _server.Stop();
        UpdateStatus();
    }

    private void ServerForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _server.Stop();
    }

    private void AddLog(string line)
    {
        lstLog.Items.Add(line);
        lstLog.TopIndex = lstLog.Items.Count - 1;   // en alta kaydır
    }

    private void UpdateClientList()
    {
        lstClients.Items.Clear();
        foreach (ConnectedClient client in _server.Clients)
            lstClients.Items.Add(client);

        // Her satır: kullanıcı adı - IP:port - bağlanma saati
        lblClients.Text = $"Bağlı istemciler ({lstClients.Items.Count}):";
    }

    /// <summary>Butonları ve durum etiketini sunucunun durumuna göre ayarlar.</summary>
    private void UpdateStatus()
    {
        btnStart.Enabled = !_server.IsRunning;
        btnStop.Enabled = _server.IsRunning;
        txtPort.Enabled = !_server.IsRunning;

        if (_server.IsRunning)
        {
            lblStatus.Text = $"● ÇALIŞIYOR (port {_server.Port})";
            lblStatus.ForeColor = Color.ForestGreen;
        }
        else
        {
            lblStatus.Text = "● KAPALI";
            lblStatus.ForeColor = Color.Firebrick;
        }
    }
}
