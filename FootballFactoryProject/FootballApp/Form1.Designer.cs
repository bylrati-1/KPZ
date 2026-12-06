using System;
using System.Drawing;
using System.Windows.Forms;
namespace FootballApp;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;
    private Button btnSoccer = null!;
    private Button btnAmerican = null!;
    private Button btnAustralian = null!;
    private TextBox txtResult = null!;
    private Label lblTitle = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        btnSoccer = new Button();
        btnAmerican = new Button();
        btnAustralian = new Button();
        txtResult = new TextBox();
        SuspendLayout();

        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(20, 18);
        lblTitle.Name = "lblTitle";
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.Text = "Оберіть вид футболу";

        btnSoccer.Location = new Point(20, 62);
        btnSoccer.Name = "btnSoccer";
        btnSoccer.Size = new Size(195, 44);
        btnSoccer.Text = "Класичний футбол";
        btnSoccer.UseVisualStyleBackColor = true;
        btnSoccer.Click += btnSoccer_Click;

        btnAmerican.Location = new Point(225, 62);
        btnAmerican.Name = "btnAmerican";
        btnAmerican.Size = new Size(195, 44);
        btnAmerican.Text = "Американський футбол";
        btnAmerican.UseVisualStyleBackColor = true;
        btnAmerican.Click += btnAmerican_Click;

        btnAustralian.Location = new Point(430, 62);
        btnAustralian.Name = "btnAustralian";
        btnAustralian.Size = new Size(195, 44);
        btnAustralian.Text = "Австралійський футбол";
        btnAustralian.UseVisualStyleBackColor = true;
        btnAustralian.Click += btnAustralian_Click;

        txtResult.Location = new Point(20, 125);
        txtResult.Name = "txtResult";
        txtResult.Size = new Size(605, 215);
        txtResult.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtResult.Multiline = true;
        txtResult.ReadOnly = true;
        txtResult.ScrollBars = ScrollBars.Vertical;
        txtResult.Text = "Оберіть вид футболу, щоб створити відповідні об’єкти.";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(645, 360);
        MinimumSize = new Size(660, 390);
        Controls.Add(lblTitle);
        Controls.Add(btnSoccer);
        Controls.Add(btnAmerican);
        Controls.Add(btnAustralian);
        Controls.Add(txtResult);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Абстрактна фабрика футболу";
        ResumeLayout(false);
        PerformLayout();
    }
}
