using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ОбразПлюс
{
    public partial class Form1 : Form
    {
        public int role;
        public int clientId;
        public static bool ReLoginRequested = false;
        private string query = $"SELECT M.MaterialName, MT.MaterialTypeName, ISNULL(SUM(MP.RequiredQuantity), 0) AS RequiredQuantity, M.MinCount, M.InStock, M.Price, M.Measurement, M.InPackage FROM Materials AS M\r\nINNER JOIN Material_products AS MP ON M.MaterialID = MP.MaterialID\r\nINNER JOIN Material_type AS MT ON M.MaterialTypeID = MT.MaterialTypeID\r\nGROUP BY M.MaterialID, M.MaterialName, MT.MaterialTypeName, M.MinCount, M.InStock, M.Price, M.Measurement, M.InPackage";
        private DatabaseManager dbManager;
        public Form1(int r, int user)
        {
            this.role = r;
            this.clientId = user;
            InitializeComponent();
            dbManager = new DatabaseManager();
            loadMaterials();
            prepareUser();
            flowLayoutPanel1.AutoScroll = true;
            comboBox1.Items.AddRange(new string[] { "По убыванию (в складе)", "По возрастанию (в складе)", "Нет сортировки" });
            comboBox1.SelectedIndex = 2;
            comboBox5.Items.AddRange(new string[] { "По убыванию (дата)", "По возрастанию (дата)"});
            comboBox5.SelectedIndex = 0;
            comboBox6.Items.AddRange(new string[] { "Все материалы", "Металлы", "Дерево", "Прочее" });
            comboBox6.SelectedIndex = 0;
            setupProductManage();
            setupMP();
            loadHistory();
        }

        private void loadMaterials()
        {
            DataTable materialsTable = dbManager.GetData(query);
            showMaterials(materialsTable);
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

        private void prepareUser()
        {
            try
            {
                DataTable table = dbManager.GetData($"SELECT * FROM users WHERE UserID = {clientId}");
                Label userName = new Label();
                userName.Text = $"{table.Rows[0]["Fullname"]}";
                userName.Font = new Font("Constantia", 10, FontStyle.Bold);
                userName.Dock = DockStyle.Top;
                userName.TextAlign = ContentAlignment.MiddleLeft;
                userName.Height = 25;

                Label userRole = new Label();
                userRole.Text = $"{table.Rows[0]["Role"]}";
                userRole.Font = new Font("Constantia", 9, FontStyle.Regular);
                userRole.Dock = DockStyle.Top;
                userRole.TextAlign = ContentAlignment.MiddleLeft;
                userRole.Height = 20;

                panelUser.Controls.Add(userRole);
                panelUser.Controls.Add(userName);
            }
            catch(Exception ex)
            {
                Label userName = new Label();
                userName.Text = "Вход от имени гостя";
                userName.Font = new Font("Constantia", 10, FontStyle.Bold);
                userName.AutoSize = false;
                userName.TextAlign = ContentAlignment.MiddleLeft;
                userName.Dock = DockStyle.Top;
                panelUser.Controls.Add(userName);
            }
        }

        private void loadHistory(string filterLogin = "", bool sortAsc = false)
        {
            string query = "SELECT AttemptTime AS [Время входа], Login AS [Логин], " +
                           "CASE WHEN IsSuccessful = 1 THEN 'Успешно' ELSE 'Ошибка' END AS [Результат] " +
                           "FROM LogHistory";

            if (!string.IsNullOrEmpty(filterLogin))
                query += $" WHERE Login LIKE '%{filterLogin}%'";

            query += $" ORDER BY AttemptTime {(sortAsc ? "ASC" : "DESC")}";

            DataTable dt = dbManager.GetData(query);
            dataGridView2.DataSource = dt;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void setupProductManage()
        {
            try
            {
                DataTable productType = dbManager.GetData("SELECT * FROM Product_type");
                DataTable products = dbManager.GetData("SELECT * FROM Products");
                foreach (DataRow d in productType.Rows) comboBox2.Items.Add($"{d["ProductTypeID"].ToString()} - {d["ProductTypeName"].ToString()}");
                comboBox2.SelectedIndex = 0;
                dataGridView1.DataSource = products;


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void setupMP()
        {
            try
            {
                DataTable materials = dbManager.GetData("SELECT * FROM Material_type");
                foreach (DataRow d in materials.Rows) comboBox3.Items.Add($"{d["MaterialTypeID"].ToString()} - {d["MaterialTypeName"].ToString()}");
                comboBox3.SelectedIndex = 0;
                DataTable products = dbManager.GetData("SELECT * FROM Product_type");
                foreach (DataRow d in products.Rows) comboBox4.Items.Add($"{d["ProductTypeID"].ToString()} - {d["ProductTypeName"].ToString()}");
                comboBox4.SelectedIndex = 0;
                


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            label13.Text = "";
        }

        private void ApplyFilterAndSort()
        {
            DataTable cachedTable = dbManager.GetData(query);
            DataView view = new DataView(cachedTable);

            string searchName = textBox1.Text.Trim().Replace("'", "''");
            string category = comboBox6.SelectedItem?.ToString();

            List<string> filters = new List<string>();

            if (!string.IsNullOrEmpty(searchName))
                filters.Add($"MaterialName LIKE '%{searchName}%' OR MaterialTypeName LIKE '%{searchName}%'");

            if (!string.IsNullOrEmpty(category) && category != "Все категории")
            {
                switch (category)
                {
                    case "Металлы":
                        filters.Add("MaterialTypeName LIKE '%мет%'"); 
                        break;
                    case "Дерево":
                        filters.Add("MaterialTypeName LIKE '%дерев%' OR MaterialTypeName LIKE '%древ%'");
                        break;
                    case "Прочие":
                        filters.Add("(MaterialTypeName NOT LIKE '%мет%' AND MaterialTypeName NOT LIKE '%дерев%')");
                        break;
                }
            }

            view.RowFilter = string.Join(" AND ", filters);

            if (comboBox1.SelectedIndex == 1)
                view.Sort = "InStock ASC";
            else
                view.Sort = "InStock DESC";

            showMaterials(view.ToTable());
        }

        private void showMaterials(DataTable table)
        {
            flowLayoutPanel1.Controls.Clear();
            foreach (DataRow row in table.Rows)
            {
                Panel panel = new Panel();
                panel.Width = flowLayoutPanel1.ClientSize.Width - 25;
                panel.Height = 90;
                panel.BorderStyle = BorderStyle.FixedSingle;
                panel.BackColor = Color.White;
                panel.Margin = new Padding(5);

                Label lblLeft = new Label();
                lblLeft.Text = $"{row["MaterialTypeName"]} | {row["MaterialName"]}";
                lblLeft.Font = new Font("Constantia", 8, FontStyle.Bold);
                lblLeft.AutoSize = false;
                lblLeft.TextAlign = ContentAlignment.MiddleLeft;
                lblLeft.Dock = DockStyle.Fill;

                Label lblRight = new Label();
                lblRight.Text = $"{row["RequiredQuantity"]}";
                lblRight.Font = new Font("Constantia", 10, FontStyle.Bold);
                lblRight.ForeColor = Color.FromArgb(64, 92, 115);
                lblRight.AutoSize = false;
                lblRight.TextAlign = ContentAlignment.MiddleRight;
                lblRight.Dock = DockStyle.Right;
                lblRight.Width = 250;

                Panel header = new Panel();
                header.Dock = DockStyle.Top;
                header.Height = 25;
                header.Controls.Add(lblLeft);
                header.Controls.Add(lblRight);

                Label lblInfo = new Label();
                lblInfo.Font = new Font("Constantia", 10, FontStyle.Regular);
                lblInfo.Text =
                    $"Минимальное количество: {row["MinCount"]}\n" +
                    $"Количество на складе: {row["InStock"]}\n" +
                    $"Цена: {row["Price"]} р/{row["Measurement"]} | Количество в упаковке: {row["InPackage"]}";
                lblInfo.Dock = DockStyle.Fill;

                panel.Controls.Add(lblInfo);
                panel.Controls.Add(header);

                flowLayoutPanel1.Controls.Add(panel);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ApplyFilterAndSort();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilterAndSort();
        }

        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPageIndex == 1 && role != 1)
            {
                MessageBox.Show("У вас нет доступа к этой вкладке.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
            else
            {
                setupProductManage();
            }
            if (e.TabPageIndex == 2 && (role > 2 || role == 0))
            {
                MessageBox.Show("У вас нет доступа к этой вкладке.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
            if (e.TabPageIndex == 3 && role != 1)
            {
                MessageBox.Show("У вас нет доступа к этой вкладке.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }


        private int CalculateProductionQuantity(int productTypeId, int materialTypeId, int materialAmount)
        {
            try
            {
                double param1 = 0;
                double param2 = 0;

                string queryProd = $"SELECT Coefficient FROM product_type WHERE ProductTypeID = {productTypeId}";
                DataTable prodData = dbManager.GetData(queryProd);
                if (prodData.Rows.Count == 0)
                    return -1;
                else
                    param1 = (double)prodData.Rows[0]["Coefficient"];

                string queryMat = $"SELECT Percentage FROM material_type WHERE MaterialTypeID = {materialTypeId}";
                DataTable matData = dbManager.GetData(queryMat);
                if (matData.Rows.Count == 0)
                    return -1;
                else
                    param2 = (double)matData.Rows[0]["Percentage"];

                double effectiveMaterial = materialAmount * (1 - (param2 / 100.0));

                int productCount = (int)Math.Floor(effectiveMaterial / param1);

                return productCount;
            }
            catch
            {
                return -1;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Пропишите название товара для добавления", "Ошибка добавления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (numericUpDown1.Value <= 0)
            {
                MessageBox.Show("Некорректное значение минимальной стоимости", "Ошибка добавления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                Random r = new Random();
                int productId = Convert.ToInt16(comboBox2.SelectedItem.ToString().Split(new string[] { " - " }, StringSplitOptions.None)[0]);
                string query = $"INSERT INTO Products (ProductTypeID, ProductName, Article, MinCost) VALUES (@type, @name, @article, @cost)";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@type", productId),
                    new SqlParameter("@name", textBox3.Text),
                    new SqlParameter("@article", r.Next(1000000,9999999)),
                    new SqlParameter("@cost", (float)numericUpDown1.Value)
                };
                dbManager.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Товар добавлен");
                setupProductManage();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар для редактирования.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ProductID"].Value);
            var confirm = MessageBox.Show(
                $"Вы уверены, что хотите изменить этот товар?",
                "Подтверждение изменения",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                int productTypeId = Convert.ToInt16(comboBox2.SelectedItem.ToString().Split(new string[] { " - " }, StringSplitOptions.None)[0]);
                string queryEdit = $"UPDATE Products SET ProductName=@name, ProductTypeID=@type, MinCost=@cost WHERE ProductID = @id";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@id", productId),
                    new SqlParameter("@type", productTypeId),
                    new SqlParameter("@name", textBox3.Text),
                    new SqlParameter("@cost", (float)numericUpDown1.Value)
                };
                dbManager.ExecuteNonQuery(queryEdit, parameters);
                setupProductManage();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при изменении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ProductID"].Value);
            string productName = dataGridView1.SelectedRows[0].Cells["ProductName"].Value.ToString();

            var confirm = MessageBox.Show(
                $"Вы уверены, что хотите удалить товар «{productName}»?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                string queryDelete = $"DELETE FROM products WHERE ProductID = {productId}";
                dbManager.ExecuteNonQueryNotSql(queryDelete);
                MessageBox.Show("Товар успешно удалён.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                setupProductManage();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                int materialtypeId = Convert.ToInt16(comboBox3.SelectedItem.ToString().Split(new string[] { " - " }, StringSplitOptions.None)[0]);
                int producttypeId = Convert.ToInt16(comboBox4.SelectedItem.ToString().Split(new string[] { " - " }, StringSplitOptions.None)[0]);
                DataTable dataa = dbManager.GetData($"SELECT P.ProductName, PT.ProductTypeName, MP.RequiredQuantity FROM material_products AS MP INNER JOIN products AS P ON MP.ProductID = P.ProductID INNER JOIN product_type AS PT ON P.ProductTypeID = PT.ProductTypeID WHERE MP.MaterialID = {materialtypeId};");
                double val = CalculateProductionQuantity(producttypeId, materialtypeId, (int)numericUpDown2.Value);
                label13.Text = $"Из {(int)numericUpDown2.Value} единиц сырья можно получить {Math.Round(val,3)} изделий.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка в расчёте. Проверьте параметры или типы.");
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            bool sortAsc = comboBox5.SelectedIndex == 0;
            loadHistory(textBox4.Text.Trim(), sortAsc);
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool sortAsc = comboBox5.SelectedIndex == 0;
            loadHistory(textBox4.Text.Trim(), sortAsc);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
        "Вы действительно хотите выйти из системы?",
        "Выход из программы",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                ReLoginRequested = true;

                this.Close();
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!ReLoginRequested)
            {
                Application.Exit();
            }
        }

        private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilterAndSort();
        }
    }
}
