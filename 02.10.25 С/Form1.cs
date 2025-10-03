using System;
using System.Drawing;
using System.Windows.Forms;

namespace _02._10._25_С
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Настройки формы
            this.FormBorderStyle = FormBorderStyle.None;       // убираем рамку
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Lime;                      // цвет-заглушка
            this.TransparencyKey = Color.Lime;                // делаем Lime прозрачным

            // Картинка из ресурсов (han.jpg → han)
            this.BackgroundImage = _02._10._25_С.Properties.Resources.han;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // Чтобы форма двигалась мышкой
            this.MouseDown += Form1_MouseDown;
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Capture = false;
                Message m = Message.Create(this.Handle, 0xA1, new IntPtr(2), IntPtr.Zero);
                this.WndProc(ref m);
            }
        }
    }
}
