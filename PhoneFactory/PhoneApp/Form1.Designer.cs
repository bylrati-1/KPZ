using System.Drawing;
using System.Windows.Forms;

namespace PhoneApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            heading = new Label();
            appleButton = new Button();
            xiaomiButton = new Button();
            samsungButton = new Button();
            brandLabel = new Label();
            phonePanel = new Panel();
            command1 = new Button();
            command2 = new Button();
            command3 = new Button();
            command4 = new Button();
            statusLabel = new Label();
            phonePanel.SuspendLayout();
            SuspendLayout();
            // 
            // heading
            // 
            heading.Location = new Point(12, 12);
            heading.Name = "heading";
            heading.Size = new Size(460, 23);
            heading.TabIndex = 0;
            heading.Text = "Оберіть виробника телефона:";
            heading.Click += heading_Click;
            // 
            // appleButton
            // 
            appleButton.Location = new Point(12, 40);
            appleButton.Name = "appleButton";
            appleButton.Size = new Size(144, 32);
            appleButton.TabIndex = 1;
            appleButton.Text = "Apple";
            appleButton.UseVisualStyleBackColor = true;
            appleButton.Click += appleButton_Click;
            // 
            // xiaomiButton
            // 
            xiaomiButton.Location = new Point(168, 40);
            xiaomiButton.Name = "xiaomiButton";
            xiaomiButton.Size = new Size(144, 32);
            xiaomiButton.TabIndex = 2;
            xiaomiButton.Text = "Xiaomi";
            xiaomiButton.UseVisualStyleBackColor = true;
            xiaomiButton.Click += xiaomiButton_Click;
            // 
            // samsungButton
            // 
            samsungButton.Location = new Point(324, 40);
            samsungButton.Name = "samsungButton";
            samsungButton.Size = new Size(144, 32);
            samsungButton.TabIndex = 3;
            samsungButton.Text = "Samsung";
            samsungButton.UseVisualStyleBackColor = true;
            samsungButton.Click += samsungButton_Click;
            // 
            // brandLabel
            // 
            brandLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            brandLabel.Location = new Point(12, 83);
            brandLabel.Name = "brandLabel";
            brandLabel.Size = new Size(456, 24);
            brandLabel.TabIndex = 4;
            brandLabel.Text = "Apple";
            // 
            // phonePanel
            // 
            phonePanel.BackColor = Color.FromArgb(220, 232, 252);
            phonePanel.BorderStyle = BorderStyle.FixedSingle;
            phonePanel.Controls.Add(command1);
            phonePanel.Controls.Add(command2);
            phonePanel.Controls.Add(command3);
            phonePanel.Controls.Add(command4);
            phonePanel.Location = new Point(12, 111);
            phonePanel.Name = "phonePanel";
            phonePanel.Size = new Size(456, 122);
            phonePanel.TabIndex = 5;
            // 
            // command1
            // 
            command1.Location = new Point(12, 12);
            command1.Name = "command1";
            command1.Size = new Size(209, 42);
            command1.TabIndex = 0;
            command1.Text = " Дзвінки";
            command1.UseVisualStyleBackColor = true;
            command1.Click += commandButton_Click;
            // 
            // command2
            // 
            command2.Location = new Point(233, 12);
            command2.Name = "command2";
            command2.Size = new Size(209, 42);
            command2.TabIndex = 1;
            command2.Text = " Повідомлення";
            command2.UseVisualStyleBackColor = true;
            command2.Click += commandButton_Click;
            // 
            // command3
            // 
            command3.Location = new Point(12, 66);
            command3.Name = "command3";
            command3.Size = new Size(209, 42);
            command3.TabIndex = 2;
            command3.Text = "Камера";
            command3.UseVisualStyleBackColor = true;
            command3.Click += commandButton_Click;
            // 
            // command4
            // 
            command4.Location = new Point(233, 66);
            command4.Name = "command4";
            command4.Size = new Size(209, 42);
            command4.TabIndex = 3;
            command4.Text = " Налаштування";
            command4.UseVisualStyleBackColor = true;
            command4.Click += commandButton_Click;
            // 
            // statusLabel
            // 
            statusLabel.BorderStyle = BorderStyle.FixedSingle;
            statusLabel.Location = new Point(12, 245);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(456, 44);
            statusLabel.TabIndex = 6;
            statusLabel.Text = "Оберіть команду.";
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 303);
            Controls.Add(heading);
            Controls.Add(appleButton);
            Controls.Add(xiaomiButton);
            Controls.Add(samsungButton);
            Controls.Add(brandLabel);
            Controls.Add(phonePanel);
            Controls.Add(statusLabel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Фабричний метод";
            Load += Form1_Load;
            phonePanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Label heading = null!;
        private Button appleButton = null!;
        private Button xiaomiButton = null!;
        private Button samsungButton = null!;
        private Label brandLabel = null!;
        private Panel phonePanel = null!;
        private Button command1 = null!;
        private Button command2 = null!;
        private Button command3 = null!;
        private Button command4 = null!;
        private Label statusLabel = null!;
    }
}
