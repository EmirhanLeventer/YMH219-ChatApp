namespace ChatClient;

partial class ClientForm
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
        lblHost = new Label();
        txtHost = new TextBox();
        lblPort = new Label();
        txtPort = new TextBox();
        lblUserName = new Label();
        txtUserName = new TextBox();
        btnConnect = new Button();
        btnDisconnect = new Button();
        lblStatus = new Label();
        btnSaveHistory = new Button();
        lstMessages = new ListBox();
        lblUsers = new Label();
        lstUsers = new ListBox();
        lblTarget = new Label();
        cmbTarget = new ComboBox();
        txtMessage = new TextBox();
        btnSend = new Button();
        SuspendLayout();
        //
        // lblHost
        //
        lblHost.AutoSize = true;
        lblHost.Location = new Point(12, 17);
        lblHost.Name = "lblHost";
        lblHost.Text = "Sunucu:";
        //
        // txtHost
        //
        txtHost.Location = new Point(66, 14);
        txtHost.Name = "txtHost";
        txtHost.Size = new Size(110, 23);
        txtHost.TabIndex = 0;
        //
        // lblPort
        //
        lblPort.AutoSize = true;
        lblPort.Location = new Point(186, 17);
        lblPort.Name = "lblPort";
        lblPort.Text = "Port:";
        //
        // txtPort
        //
        txtPort.Location = new Point(222, 14);
        txtPort.Name = "txtPort";
        txtPort.Size = new Size(55, 23);
        txtPort.TabIndex = 1;
        //
        // lblUserName
        //
        lblUserName.AutoSize = true;
        lblUserName.Location = new Point(288, 17);
        lblUserName.Name = "lblUserName";
        lblUserName.Text = "Kullanıcı adı:";
        //
        // txtUserName
        //
        txtUserName.Location = new Point(368, 14);
        txtUserName.MaxLength = 20;
        txtUserName.Name = "txtUserName";
        txtUserName.Size = new Size(120, 23);
        txtUserName.TabIndex = 2;
        //
        // btnConnect
        //
        btnConnect.Location = new Point(500, 12);
        btnConnect.Name = "btnConnect";
        btnConnect.Size = new Size(90, 27);
        btnConnect.TabIndex = 3;
        btnConnect.Text = "Bağlan";
        btnConnect.UseVisualStyleBackColor = true;
        btnConnect.Click += btnConnect_Click;
        //
        // btnDisconnect
        //
        btnDisconnect.Location = new Point(596, 12);
        btnDisconnect.Name = "btnDisconnect";
        btnDisconnect.Size = new Size(112, 27);
        btnDisconnect.TabIndex = 4;
        btnDisconnect.Text = "Bağlantıyı Kes";
        btnDisconnect.UseVisualStyleBackColor = true;
        btnDisconnect.Click += btnDisconnect_Click;
        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        lblStatus.Location = new Point(12, 50);
        lblStatus.Name = "lblStatus";
        lblStatus.Text = "● BAĞLI DEĞİL";
        //
        // btnSaveHistory
        //
        btnSaveHistory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSaveHistory.Location = new Point(410, 45);
        btnSaveHistory.Name = "btnSaveHistory";
        btnSaveHistory.Size = new Size(122, 27);
        btnSaveHistory.TabIndex = 10;
        btnSaveHistory.Text = "Geçmişi Kaydet";
        btnSaveHistory.UseVisualStyleBackColor = true;
        btnSaveHistory.Click += btnSaveHistory_Click;
        //
        // lstMessages
        //
        lstMessages.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstMessages.HorizontalScrollbar = true;
        lstMessages.IntegralHeight = false;
        lstMessages.Location = new Point(12, 76);
        lstMessages.Name = "lstMessages";
        lstMessages.Size = new Size(520, 330);
        lstMessages.TabIndex = 5;
        //
        // lblUsers
        //
        lblUsers.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblUsers.AutoSize = true;
        lblUsers.Location = new Point(544, 56);
        lblUsers.Name = "lblUsers";
        lblUsers.Text = "Çevrimiçi (0):";
        //
        // lstUsers
        //
        lstUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        lstUsers.IntegralHeight = false;
        lstUsers.Location = new Point(544, 76);
        lstUsers.Name = "lstUsers";
        lstUsers.Size = new Size(164, 330);
        lstUsers.TabIndex = 8;
        //
        // lblTarget
        //
        lblTarget.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblTarget.AutoSize = true;
        lblTarget.Location = new Point(12, 421);
        lblTarget.Name = "lblTarget";
        lblTarget.Text = "Alıcı:";
        //
        // cmbTarget
        //
        cmbTarget.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        cmbTarget.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTarget.Location = new Point(52, 418);
        cmbTarget.Name = "cmbTarget";
        cmbTarget.Size = new Size(120, 23);
        cmbTarget.TabIndex = 9;
        //
        // txtMessage
        //
        txtMessage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtMessage.Location = new Point(180, 418);
        txtMessage.MaxLength = 500;
        txtMessage.Name = "txtMessage";
        txtMessage.Size = new Size(432, 23);
        txtMessage.TabIndex = 6;
        //
        // btnSend
        //
        btnSend.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnSend.Location = new Point(618, 416);
        btnSend.Name = "btnSend";
        btnSend.Size = new Size(90, 27);
        btnSend.TabIndex = 7;
        btnSend.Text = "Gönder";
        btnSend.UseVisualStyleBackColor = true;
        btnSend.Click += btnSend_Click;
        //
        // ClientForm
        //
        AcceptButton = btnSend;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(720, 456);
        Controls.Add(lblHost);
        Controls.Add(txtHost);
        Controls.Add(lblPort);
        Controls.Add(txtPort);
        Controls.Add(lblUserName);
        Controls.Add(txtUserName);
        Controls.Add(btnConnect);
        Controls.Add(btnDisconnect);
        Controls.Add(lblStatus);
        Controls.Add(btnSaveHistory);
        Controls.Add(lstMessages);
        Controls.Add(lblUsers);
        Controls.Add(lstUsers);
        Controls.Add(lblTarget);
        Controls.Add(cmbTarget);
        Controls.Add(txtMessage);
        Controls.Add(btnSend);
        MinimumSize = new Size(736, 360);
        Name = "ClientForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sohbet İstemcisi";
        FormClosing += ClientForm_FormClosing;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblHost;
    private TextBox txtHost;
    private Label lblPort;
    private TextBox txtPort;
    private Label lblUserName;
    private TextBox txtUserName;
    private Button btnConnect;
    private Button btnDisconnect;
    private Label lblStatus;
    private Button btnSaveHistory;
    private ListBox lstMessages;
    private Label lblUsers;
    private ListBox lstUsers;
    private Label lblTarget;
    private ComboBox cmbTarget;
    private TextBox txtMessage;
    private Button btnSend;
}
