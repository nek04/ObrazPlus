using Captcha;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ОбразПлюс
{
    public partial class Login : Form
    {
        public int role;
        public int clientId;
        public bool verify;
        private DatabaseManager dbManager;
        private int failedAttempts = 0;

        public Login()
        {
            InitializeComponent();
            dbManager = new DatabaseManager();
        }

        public int getRole(string roleName)
        {
            switch (roleName)
            {
                case "Администратор": return 1; break;
                case "Менеджер": return 2; break;
                case "Клиент": return 3; break;
                default: return 0; break;
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if(textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("Заполните все данные для входа", "Ошибка входа в систему", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string query = $"SELECT * FROM users WHERE Login = '{textBox1.Text.Trim()}' AND Password = '{textBox2.Text.Trim()}'";
            DataTable result = dbManager.GetData(query);

            bool success = result.Rows.Count == 1;

            // 🔹 Логируем попытку
            string logQuery = $"INSERT INTO LogHistory (Login, IsSuccessful) VALUES ('{textBox1.Text.Trim()}', {(success ? 1 : 0)})";
            dbManager.ExecuteNonQueryNotSql(logQuery);



            if (success)
            {
                role = getRole(result.Rows[0]["Role"].ToString());
                clientId = (int)result.Rows[0]["UserID"];
                this.DialogResult = DialogResult.OK;
                this.Hide();
            }
            else
            {
                failedAttempts++;
                MessageBox.Show("Неверный пароль или логин", "Ошибка входа в систему", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (failedAttempts >= 2) { 
                    FormLogin captcha = new FormLogin();
                    captcha.ShowDialog();
                    if (captcha.CaptchaPassed)
                    {  
                        if (failedAttempts == 2)
                        {
                            MessageBox.Show("Система заблокирована на 3 минуты после двух неверных попыток ввода капчи.", "Блокировка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            button1.Enabled = false;
                            await Task.Delay(180000);
                            MessageBox.Show("Блокировка снята. Попробуйте войти снова.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            button1.Enabled = true;
                        }
                        if (failedAttempts == 3)
                        {
                            MessageBox.Show("Превышено количество попыток. Приложение заблокировано до перезапуска.", "Критическая блокировка", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            button1.Enabled = false;
                        }
                        return;
                    }
                }
            }
        }

        private void setupProgram(DataTable res = null)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
            if (res != null)
            {
                role = getRole(res.Rows[0]["Role"].ToString());
                clientId = (int)res.Rows[0]["UserID"];
            }
            else
            {
                role = 0;
                clientId = 0;
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            setupProgram();
        }
    }
}
