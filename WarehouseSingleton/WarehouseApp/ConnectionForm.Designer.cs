namespace WarehouseApp;

partial class ConnectionForm
{
    private Label hostLabel = null!;
    private Label portLabel = null!;
    private Label userLabel = null!;
    private Label passwordLabel = null!;
    private TextBox hostInput = null!;
    private NumericUpDown portInput = null!;
    private TextBox userInput = null!;
    private TextBox passwordInput = null!;
    private Button connectButton = null!;
    private Button cancelButton = null!;

    private void InitializeComponent()
    {
        hostLabel = new Label();
        portLabel = new Label();
        userLabel = new Label();
        passwordLabel = new Label();
        hostInput = new TextBox();
        portInput = new NumericUpDown();
        userInput = new TextBox();
        passwordInput = new TextBox();
        connectButton = new Button();
        cancelButton = new Button();
        ((System.ComponentModel.ISupportInitialize)portInput).BeginInit();
        SuspendLayout();
        // 
        // hostLabel
        // 
        hostLabel.AutoSize = true;
        hostLabel.Location = new Point(12, 16);
        hostLabel.Name = "hostLabel";
        hostLabel.Size = new Size(50, 15);
        hostLabel.TabIndex = 0;
        hostLabel.Text = "Сервер:";
        // 
        // portLabel
        // 
        portLabel.AutoSize = true;
        portLabel.Location = new Point(12, 48);
        portLabel.Name = "portLabel";
        portLabel.Size = new Size(38, 15);
        portLabel.TabIndex = 1;
        portLabel.Text = "Порт:";
        // 
        // userLabel
        // 
        userLabel.AutoSize = true;
        userLabel.Location = new Point(12, 80);
        userLabel.Name = "userLabel";
        userLabel.Size = new Size(74, 15);
        userLabel.TabIndex = 2;
        userLabel.Text = "Користувач:";
        // 
        // passwordLabel
        // 
        passwordLabel.AutoSize = true;
        passwordLabel.Location = new Point(12, 112);
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Size = new Size(52, 15);
        passwordLabel.TabIndex = 3;
        passwordLabel.Text = "Пароль:";
        // 
        // hostInput
        // 
        hostInput.Location = new Point(114, 12);
        hostInput.Name = "hostInput";
        hostInput.Size = new Size(218, 23);
        hostInput.TabIndex = 0;
        hostInput.Text = "127.0.0.1";
        // 
        // portInput
        // 
        portInput.Location = new Point(114, 44);
        portInput.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        portInput.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        portInput.Name = "portInput";
        portInput.Size = new Size(85, 23);
        portInput.TabIndex = 1;
        portInput.Value = new decimal(new int[] { 3306, 0, 0, 0 });
        // 
        // userInput
        // 
        userInput.Location = new Point(114, 76);
        userInput.Name = "userInput";
        userInput.Size = new Size(218, 23);
        userInput.TabIndex = 2;
        userInput.Text = "root";
        // 
        // passwordInput
        // 
        passwordInput.Location = new Point(114, 108);
        passwordInput.Name = "passwordInput";
        passwordInput.Size = new Size(218, 23);
        passwordInput.TabIndex = 3;
        passwordInput.UseSystemPasswordChar = true;
        // 
        // connectButton
        // 
        connectButton.Location = new Point(114, 146);
        connectButton.Name = "connectButton";
        connectButton.Size = new Size(122, 29);
        connectButton.TabIndex = 4;
        connectButton.Text = "Підключитися";
        connectButton.Click += ConnectButton_Click;
        // 
        // cancelButton
        // 
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(244, 146);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(88, 29);
        cancelButton.TabIndex = 5;
        cancelButton.Text = "Скасувати";
        // 
        // ConnectionForm
        // 
        AcceptButton = connectButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(344, 187);
        Controls.Add(hostLabel);
        Controls.Add(hostInput);
        Controls.Add(portLabel);
        Controls.Add(portInput);
        Controls.Add(userLabel);
        Controls.Add(userInput);
        Controls.Add(passwordLabel);
        Controls.Add(passwordInput);
        Controls.Add(connectButton);
        Controls.Add(cancelButton);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ConnectionForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Підключення до MySQL";
        FormClosed += ConnectionForm_FormClosed;
        Load += ConnectionForm_Load;
        Shown += ConnectionForm_Shown;
        ((System.ComponentModel.ISupportInitialize)portInput).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
