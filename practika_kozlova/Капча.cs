using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace practika_kozlova
{
    public partial class Капча : Form
    {
        private static readonly Dictionary<string, string> CaptchaAnswers =
            new Dictionary<string, string>
        {
            { "captcha1", "A7KM" },
            { "captcha2", "B78Q" },
            { "captcha3", "B5NT" },
            { "captcha4", "P3XQ" },
            { "captcha5", "F4WZ" },
            { "captcha6", "B5Q9" }
        };
        private string currentCaptchaKey = null;
        private string currentCaptchaAnswer = null;
        private int blockSecondsLeft = 0;
        private readonly Random rnd = new Random();
        public bool IsCaptchaPassed { get; private set; } = false;

        public Капча()
        {
            InitializeComponent();
            ShowCaptcha();

            timer1.Tick -= timerBlock_Tick;
            timer1.Tick += timerBlock_Tick;
            timer1.Interval = 1000;

            button2.Click -= button2_Click;
            button2.Click += button2_Click;
        }

        private void ShowCaptcha()
        {
            var keys = new List<string>(CaptchaAnswers.Keys);
            string resourceName;

            // Выбираем новую картинку, чтобы она не совпадала с текущей
            do
            {
                resourceName = keys[rnd.Next(keys.Count)];
            } while (keys.Count > 1 && resourceName == currentCaptchaKey);

            currentCaptchaKey = resourceName;
            currentCaptchaAnswer = CaptchaAnswers[resourceName];

            if (pictureBox1.Image != null)
                pictureBox1.Image.Dispose();

            pictureBox1.Image =
                (Image)Properties.Resources.ResourceManager.GetObject(resourceName);

            textBox1.Clear();
        }
        private void BlockLogin(int seconds)
        {
            blockSecondsLeft = seconds;

            button1.Enabled = false;
            button2.Enabled = false;
            textBox1.Enabled = false;

            labelBlock.Text = $"Попробуйте снова через {blockSecondsLeft} сек.";
            labelBlock.Visible = true;

            timer1.Start();
        }

        private void timerBlock_Tick(object sender, EventArgs e)
        {
            blockSecondsLeft--;

            if (blockSecondsLeft <= 0)
            {
                timer1.Stop();
                labelBlock.Visible = false;

                button1.Enabled = true;
                button2.Enabled = true;
                textBox1.Enabled = true;

                textBox1.Clear();
                textBox1.Focus();

                ShowCaptcha();
            }
            else
            {
                labelBlock.Text = $"Попробуйте снова через {blockSecondsLeft} сек.";
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите код с картинки.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            if (!string.Equals(textBox1.Text.Trim(), currentCaptchaAnswer,
                               StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Капча введена неверно. Попробуйте снова!", "Ошибка!",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                BlockLogin(10);
                return;
            }

            IsCaptchaPassed = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowCaptcha();
            textBox1.Focus();
        }
    }
}