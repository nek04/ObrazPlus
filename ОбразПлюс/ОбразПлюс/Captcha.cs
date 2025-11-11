using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System;
using System.Drawing;
using System.Windows.Forms;
using ОбразПлюс;

namespace Captcha
{
    public partial class FormLogin : Form
    {
        public int role;
        public int clientId;
        private string generatedCaptcha = "";
        private Random rnd = new Random();
        private DatabaseManager dbManager;
        private int failedAttempts = 0;
        public bool CaptchaPassed { get; private set; } = false;

        public FormLogin()
        {
            InitializeComponent();
            GenerateCaptchaImage();
            dbManager = new DatabaseManager();
        }

        // Генерация случайной строки CAPTCHA
        private string GenerateCaptchaString(int length = 4)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            char[] stringChars = new char[length];
            for (int i = 0; i < length; i++)
                stringChars[i] = chars[rnd.Next(chars.Length)];
            return new string(stringChars);
        }

        // Создание изображения CAPTCHA
        private void GenerateCaptchaImage()
        {
            generatedCaptcha = GenerateCaptchaString();
            Bitmap bmp = new Bitmap(200, 60);
            Graphics g = Graphics.FromImage(bmp);

            g.Clear(Color.White);

            // Добавляем случайный шум
            for (int i = 0; i < 40; i++)
            {
                int x = rnd.Next(bmp.Width);
                int y = rnd.Next(bmp.Height);
                bmp.SetPixel(x, y, Color.Gray);
            }

            // Рисуем текст с разным углом
            using (Font font = new Font("Arial", 28, FontStyle.Bold))
            {
                for (int i = 0; i < generatedCaptcha.Length; i++)
                {
                    Brush brush = new SolidBrush(Color.FromArgb(rnd.Next(50, 150), rnd.Next(50, 150), rnd.Next(50, 150)));
                    int x = 20 + i * 35;
                    int y = rnd.Next(5, 20);
                    g.DrawString(generatedCaptcha[i].ToString(), font, brush, x, y);
                }
            }

            // Добавляем перекрещенные линии
            for (int i = 0; i < 5; i++)
            {
                Pen pen = new Pen(Color.FromArgb(rnd.Next(50, 150), rnd.Next(50, 150), rnd.Next(50, 150)), 2);
                g.DrawLine(pen, rnd.Next(bmp.Width), rnd.Next(bmp.Height), rnd.Next(bmp.Width), rnd.Next(bmp.Height));
            }

            pictureBox1.Image = bmp;
        }

        // Проверка правильности ввода
        private void button1_Click(object sender, EventArgs e)
        {
            if(textBox1.Text == null)
            {
                return;
            }
            if (textBox1.Text == generatedCaptcha)
            {
                CaptchaPassed = true;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                CaptchaPassed = false;
                MessageBox.Show("Капча введена неверно.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                GenerateCaptchaImage();
                textBox1.Clear();
                this.DialogResult = DialogResult.None;
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            GenerateCaptchaImage();
        }
    }
}
