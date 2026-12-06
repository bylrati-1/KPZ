namespace HouseApp;

partial class PrototypeForm
{
    private ListBox housesList = null!;
    private NumericUpDown copyCount = null!;
    private Button copyButton = null!;
    private TextBox detailsBox = null!;
    private TextBox addressBox = null!;
    private Button saveAddressButton = null!;
    private Label resultLabel = null!;

    private void InitializeComponent()
    {
        housesList = new ListBox();
        copyCount = new NumericUpDown();
        copyButton = new Button();
        detailsBox = new TextBox();
        addressBox = new TextBox();
        saveAddressButton = new Button();
        resultLabel = new Label();
        var listLabel = new Label();
        var detailsLabel = new Label();
        var countLabel = new Label();
        var addressLabel = new Label();
        ((System.ComponentModel.ISupportInitialize)copyCount).BeginInit();
        SuspendLayout();

        listLabel.Text = "Готові будинки";
        listLabel.Location = new Point(12, 14);
        listLabel.AutoSize = true;
        housesList.Name = "housesList";
        housesList.Location = new Point(12, 36);
        housesList.Size = new Size(245, 244);
        housesList.IntegralHeight = false;
        housesList.SelectedIndexChanged += HousesList_SelectedIndexChanged;
        housesList.TabIndex = 0;

        detailsLabel.Text = "Складові вибраного будинку";
        detailsLabel.Location = new Point(272, 14);
        detailsLabel.AutoSize = true;
        detailsBox.Name = "detailsBox";
        detailsBox.Location = new Point(272, 36);
        detailsBox.Size = new Size(435, 185);
        detailsBox.Multiline = true;
        detailsBox.ReadOnly = true;
        detailsBox.ScrollBars = ScrollBars.Vertical;
        detailsBox.TabIndex = 1;

        addressLabel.Text = "Адреса:";
        addressLabel.Location = new Point(272, 239);
        addressLabel.AutoSize = true;
        addressBox.Name = "addressBox";
        addressBox.Location = new Point(327, 235);
        addressBox.Size = new Size(238, 23);
        addressBox.Enabled = false;
        addressBox.MaxLength = 180;
        addressBox.TabIndex = 2;
        saveAddressButton.Name = "saveAddressButton";
        saveAddressButton.Location = new Point(575, 232);
        saveAddressButton.Size = new Size(132, 29);
        saveAddressButton.Text = "Зберегти адресу";
        saveAddressButton.Enabled = false;
        saveAddressButton.TabIndex = 3;
        saveAddressButton.Click += SaveAddressButton_Click;

        countLabel.Text = "Кількість копій:";
        countLabel.Location = new Point(12, 299);
        countLabel.AutoSize = true;
        copyCount.Name = "copyCount";
        copyCount.Location = new Point(111, 295);
        copyCount.Size = new Size(76, 23);
        copyCount.Minimum = 1;
        copyCount.Maximum = 10000;
        copyCount.Value = 1;
        copyCount.TabIndex = 4;
        copyButton.Name = "copyButton";
        copyButton.Location = new Point(198, 292);
        copyButton.Size = new Size(136, 29);
        copyButton.Text = "Створити копії";
        copyButton.Enabled = false;
        copyButton.TabIndex = 5;
        copyButton.Click += CopyButton_Click;
        resultLabel.Name = "resultLabel";
        resultLabel.Location = new Point(12, 334);
        resultLabel.AutoSize = true;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(719, 365);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Controls.AddRange(new Control[] { listLabel, housesList, detailsLabel, detailsBox,
            addressLabel, addressBox, saveAddressButton, countLabel, copyCount, copyButton, resultLabel });
        Name = "PrototypeForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Прототип — копії будинків";
        ((System.ComponentModel.ISupportInitialize)copyCount).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
