namespace WarehouseApp;

partial class ProductsForm
{
    private DataGridView productsGrid = null!;
    private NumericUpDown quantityInput = null!;
    private Label quantityLabel = null!;
    private Button receiveButton = null!;
    private Button issueButton = null!;
    private Button reloadButton = null!;
    private Button documentsButton = null!;
    private DataGridViewTextBoxColumn idColumn = null!;
    private DataGridViewTextBoxColumn nameColumn = null!;
    private DataGridViewTextBoxColumn quantityColumn = null!;

    private void InitializeComponent()
    {
        productsGrid = new DataGridView();
        quantityInput = new NumericUpDown();
        quantityLabel = new Label();
        receiveButton = new Button();
        issueButton = new Button();
        reloadButton = new Button();
        documentsButton = new Button();
        ((System.ComponentModel.ISupportInitialize)productsGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)quantityInput).BeginInit();
        SuspendLayout();
        // 
        // productsGrid
        // 
        productsGrid.AllowUserToAddRows = false;
        productsGrid.AllowUserToDeleteRows = false;
        productsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        productsGrid.Location = new Point(12, 12);
        productsGrid.MultiSelect = false;
        productsGrid.Name = "productsGrid";
        productsGrid.ReadOnly = true;
        productsGrid.RowHeadersVisible = false;
        productsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        productsGrid.Size = new Size(600, 292);
        productsGrid.TabIndex = 0;
        productsGrid.SelectionChanged += ProductsGrid_SelectionChanged;
        // 
        // quantityInput
        // 
        quantityInput.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        quantityInput.Location = new Point(80, 319);
        quantityInput.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        quantityInput.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        quantityInput.Name = "quantityInput";
        quantityInput.Size = new Size(70, 23);
        quantityInput.TabIndex = 1;
        quantityInput.Value = new decimal(new int[] { 1, 0, 0, 0 });
        quantityInput.ValueChanged += QuantityInput_ValueChanged;
        // 
        // quantityLabel
        // 
        quantityLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        quantityLabel.AutoSize = true;
        quantityLabel.Location = new Point(12, 323);
        quantityLabel.Name = "quantityLabel";
        quantityLabel.Size = new Size(59, 15);
        quantityLabel.TabIndex = 1;
        quantityLabel.Text = "Кількість:";
        // 
        // receiveButton
        // 
        receiveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        receiveButton.Location = new Point(162, 316);
        receiveButton.Name = "receiveButton";
        receiveButton.Size = new Size(106, 29);
        receiveButton.TabIndex = 2;
        receiveButton.Text = "Надходження";
        receiveButton.Click += ReceiveButton_Click;
        // 
        // issueButton
        // 
        issueButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        issueButton.Location = new Point(276, 316);
        issueButton.Name = "issueButton";
        issueButton.Size = new Size(77, 29);
        issueButton.TabIndex = 3;
        issueButton.Text = "Видача";
        issueButton.Click += IssueButton_Click;
        // 
        // reloadButton
        // 
        reloadButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        reloadButton.Location = new Point(361, 316);
        reloadButton.Name = "reloadButton";
        reloadButton.Size = new Size(79, 29);
        reloadButton.TabIndex = 4;
        reloadButton.Text = "Оновити";
        reloadButton.Click += ReloadButton_Click;
        // 
        // documentsButton
        // 
        documentsButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        documentsButton.Location = new Point(448, 316);
        documentsButton.Name = "documentsButton";
        documentsButton.Size = new Size(164, 29);
        documentsButton.TabIndex = 5;
        documentsButton.Text = "Документи і журнал";
        documentsButton.Click += DocumentsButton_Click;
        // 
        // ProductsForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(624, 357);
        Controls.Add(productsGrid);
        Controls.Add(quantityLabel);
        Controls.Add(quantityInput);
        Controls.Add(receiveButton);
        Controls.Add(issueButton);
        Controls.Add(reloadButton);
        Controls.Add(documentsButton);
        MinimumSize = new Size(640, 396);
        Name = "ProductsForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Склад підприємства  товари на складі";
        FormClosed += ProductsForm_FormClosed;
        Shown += ProductsForm_Shown;
        ((System.ComponentModel.ISupportInitialize)productsGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)quantityInput).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
