using System;
using System.Drawing;
using System.Windows.Forms;
using PhoneLibrary;

namespace PhoneApp
{
    public partial class Form1 : Form
    {
        private PhoneDisplay? display;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            if (!DesignMode)
                SelectPhone(new AppleFactory());
        }

        private void appleButton_Click(object? sender, EventArgs e)
        {
            SelectPhone(new AppleFactory());
        }

        private void xiaomiButton_Click(object? sender, EventArgs e)
        {
            SelectPhone(new XiaomiFactory());
        }

        private void samsungButton_Click(object? sender, EventArgs e)
        {
            SelectPhone(new SamsungFactory());
        }

        private void SelectPhone(PhoneFactory factory)
        {
            var screen = factory.BuildHomeScreen();
            display = screen.Display;
            brandLabel.Text = display.Brand;
            phonePanel.BackColor = ColorTranslator.FromHtml(display.BackgroundColor);

            Button[] buttons = { command1, command2, command3, command4 };
            int columns = display.Columns;
            int width = (phonePanel.ClientSize.Width - 12 * (columns + 1)) / columns;

            for (int i = 0; i < buttons.Length; i++)
            {
                string command = screen.Icons[i];
                buttons[i].Text = command;
                buttons[i].Tag = command;
                buttons[i].BackColor = ColorTranslator.FromHtml(display.IconColor);
                buttons[i].ForeColor = Color.White;
                buttons[i].UseVisualStyleBackColor = false;
                buttons[i].Size = new Size(width, 42);
                buttons[i].Location = new Point(12 + (i % columns) * (width + 12),
                    12 + (i / columns) * 54);
            }

            statusLabel.Text = "Створено дисплей: " + display.Brand;
        }


        private void commandButton_Click(object? sender, EventArgs e)
        {
            if (sender is Button button && button.Tag is string command)
                ExecuteCommand(command);
        }

        private void ExecuteCommand(string command)
        {
            if (display is null) return;
            statusLabel.Text = command switch
            {
                "Дзвінки" => display.Call(),
                "Повідомлення" => display.SendMessage(),
                "Камера" => display.OpenCamera(),
                "Налаштування" => display.OpenSettings(),
                _ => "Невідома команда."
            };
        }

        private void heading_Click(object sender, EventArgs e)
        {

        }
    }
}
