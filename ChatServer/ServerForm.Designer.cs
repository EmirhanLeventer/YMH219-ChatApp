namespace ChatServer;

partial class ServerForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblPort = new Label();
        txtPort = new TextBox();
        btnStart = new Button();
        btnStop = new Button();
        lblStatus = new Label();
        lblLog = new Label();
        lstLog = new ListBox();
        lblClients = new Label();
        lstClients = new ListBox();
        SuspendLayout();
        //
        // lblPort
        //
        lblPort.AutoSize = true;
        lblPort.Location = new Point(12, 17);
        lblPort.Name = "lblPort";
        lblPort.Text = "Port:";
        //
        // txtPort
        //
        txtPort.Location = new Point(52, 14);
        txtPort.Name = "txtPort";
        txtPort.Size = new Size(70, 23);
        txtPort.TabIndex = 0;
        //
        // btnStart
        //
        btnStart.Location = new Point(134, 12);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(90, 27);
        btnStart.TabIndex = 1;
        btnStart.Text = "Başlat";
        btnStart.UseVisualStyleBackColor = true;
        btnStart.Click += btnStart_Click;
        //
        // btnStop
        //
        btnStop.Location = new Point(230, 12);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(90, 27);
        btnStop.TabIndex = 2;
        btnStop.Text = "Durdur";
        btnStop.UseVisualStyleBackColor = true;
        btnStop.Click += btnStop_Click;
        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        lblStatus.Location = new Point(336, 17);
        lblStatus.Name = "lblStatus";
        lblStatus.Text = "● KAPALI";
        //
        // lblLog
        //
        lblLog.AutoSize = true;
        lblLog.Location = new Point(12, 52);
        lblLog.Name = "lblLog";
        lblLog.Text = "Sunucu kayıtları:";
        //
        // lstLog
        //
        lstLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstLog.HorizontalScrollbar = true;
        lstLog.IntegralHeight = false;
        lstLog.Location = new Point(12, 72);
        lstLog.Name = "lstLog";
        lstLog.Size = new Size(420, 366);
        lstLog.TabIndex = 3;
        //
        // lblClients
        //
        lblClients.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblClients.AutoSize = true;
        lblClients.Location = new Point(444, 52);
        lblClients.Name = "lblClients";
        lblClients.Text = "Bağlı istemciler:";
        //
        // lstClients
        //
        lstClients.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        lstClients.IntegralHeight = false;
        lstClients.Location = new Point(444, 72);
        lstClients.Name = "lstClients";
        lstClients.Size = new Size(228, 366);
        lstClients.TabIndex = 4;
        //
        // ServerForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(684, 450);
        Controls.Add(lblPort);
        Controls.Add(txtPort);
        Controls.Add(btnStart);
        Controls.Add(btnStop);
        Controls.Add(lblStatus);
        Controls.Add(lblLog);
        Controls.Add(lstLog);
        Controls.Add(lblClients);
        Controls.Add(lstClients);
        MinimumSize = new Size(560, 320);
        Name = "ServerForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sohbet Sunucusu";
        FormClosing += ServerForm_FormClosing;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblPort;
    private TextBox txtPort;
    private Button btnStart;
    private Button btnStop;
    private Label lblStatus;
    private Label lblLog;
    private ListBox lstLog;
    private Label lblClients;
    private ListBox lstClients;
}
