using MySql.Data.MySqlClient;
using PR32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace practika_kozlova
{
    public partial class СписаниеТоваров : Form
    {
        private DataTable productsTable;
        private DataTable writeOffItems;
        private decimal totalWriteOffSum = 0m;
        private DateTime lastWriteOffDate;
        public СписаниеТоваров()
        {
            InitializeComponent();


            EnsureWriteOffTableExists();
            InitReasons();
            InitWriteOffGrid();
            LoadProducts();
            button5.Click += (s, e) => this.Close();
        }
        // Автоматическое создание таблицы списаний в БД, если её ещё нет
        private void EnsureWriteOffTableExists()
        {
            string sql = @"
                CREATE TABLE IF NOT EXISTS write_offs (
                    write_off_id INT AUTO_INCREMENT PRIMARY KEY,
                    write_off_date DATETIME NOT NULL,
                    user_fio VARCHAR(150) NOT NULL,
                    products_id INT NOT NULL,
                    product_name VARCHAR(150) NOT NULL,
                    quantity INT NOT NULL,
                    price DECIMAL(10,2) NOT NULL,
                    total_sum DECIMAL(10,2) NOT NULL,
                    reason VARCHAR(200) NOT NULL
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8;";
            DataBaseHelper.ExecuteNonQuery(sql);
        }

        // Заполнение выпадающего списка причин списания
        private void InitReasons()
        {
            comboBoxReason.Items.Clear();
            comboBoxReason.Items.AddRange(new object[]
            {
                "Заводской брак",
                "Повреждение при транспортировке / хранении",
                "Истечение срока годности / износа",
                "Недостача при инвентаризации"
            });
            comboBoxReason.SelectedIndex = 0;
        }

        // Настройка таблицы позиций, подготовленных к списанию
        private void InitWriteOffGrid()
        {
            writeOffItems = new DataTable();
            writeOffItems.Columns.Add("ID", typeof(int));
            writeOffItems.Columns.Add("Наименование", typeof(string));
            writeOffItems.Columns.Add("Цена", typeof(decimal));
            writeOffItems.Columns.Add("Количество", typeof(int));
            writeOffItems.Columns.Add("Сумма", typeof(decimal));
            writeOffItems.Columns.Add("Причина списания", typeof(string));

            dataGridView1.DataSource = writeOffItems;
            if (dataGridView1.Columns["ID"] != null)
                dataGridView1.Columns["ID"].Visible = false;
        }

        private void LoadProducts()
        {
            string query = @"
                SELECT products_id, products_name, products_price, products_stock_quantity
                FROM products
                WHERE products_stock_quantity > 0
                ORDER BY products_name";
            productsTable = DataBaseHelper.GetTable(query);

            comboBoxProduct.DataSource = productsTable;
            comboBoxProduct.DisplayMember = "products_name";
            comboBoxProduct.ValueMember = "products_id";

            UpdateSelectedProductInfo();
        }

        private void comboBoxProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSelectedProductInfo();
        }
        private void UpdateSelectedProductInfo()
        {
            if (comboBoxProduct.SelectedItem is DataRowView row)
            {
                int stock = Convert.ToInt32(row["products_stock_quantity"]);
                decimal price = Convert.ToDecimal(row["products_price"]);
                labelStockInfo.Text = $"На складе: {stock} шт. | Цена: {price:N2} руб.";
                numericUpDownQty.Maximum = Math.Max(1, stock);
                numericUpDownQty.Value = 1;
            }
            else
            {
                labelStockInfo.Text = "Нет доступных товаров на складе";
            }
        }

        private void buttonAddItem_Click(object sender, EventArgs e)
        {
            if (!(comboBoxProduct.SelectedItem is DataRowView row))
            {
                MessageBox.Show("Выберите товар!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = Convert.ToInt32(row["products_id"]);
            string productName = row["products_name"].ToString();
            decimal price = Convert.ToDecimal(row["products_price"]);
            int availableStock = Convert.ToInt32(row["products_stock_quantity"]);
            int qtyToWriteOff = (int)numericUpDownQty.Value;
            string reason = comboBoxReason.SelectedItem?.ToString() ?? "Не указана";

            // Проверяем, не добавлен ли уже этот товар в список
            int alreadyAdded = 0;
            foreach (DataRow existing in writeOffItems.Rows)
            {
                if (Convert.ToInt32(existing["ID"]) == productId)
                    alreadyAdded += Convert.ToInt32(existing["Количество"]);
            }

            if (alreadyAdded + qtyToWriteOff > availableStock)
            {
                MessageBox.Show($"Нельзя списать больше, чем есть на складе ({availableStock} шт.)!",
                    "Ошибка количества", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal sum = price * qtyToWriteOff;
            writeOffItems.Rows.Add(productId, productName, price, qtyToWriteOff, sum, reason);
            RecalculateTotal();
        }
        private void RecalculateTotal()
        {
            totalWriteOffSum = 0m;
            foreach (DataRow r in writeOffItems.Rows)
                totalWriteOffSum += Convert.ToDecimal(r["Сумма"]);

            labelTotalSum.Text = $"Итого к списанию: {totalWriteOffSum:N2} руб.";
        }

        private void buttonConfirm_Click(object sender, EventArgs e)
        {
            if (writeOffItems.Rows.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один товар для списания!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lastWriteOffDate = DateTime.Now;
            string employeeFio = string.IsNullOrWhiteSpace(DataBaseHelper.CurrentUserFullName)
                ? "Товаровед"
                : DataBaseHelper.CurrentUserFullName;

            foreach (DataRow r in writeOffItems.Rows)
            {
                int prodId = Convert.ToInt32(r["ID"]);
                string prodName = r["Наименование"].ToString();
                decimal price = Convert.ToDecimal(r["Цена"]);
                int qty = Convert.ToInt32(r["Количество"]);
                decimal sum = Convert.ToDecimal(r["Сумма"]);
                string reason = r["Причина списания"].ToString();

                // 1. Записываем процедуру списания в БД
                string insertSql = @"
                    INSERT INTO write_offs
                    (write_off_date, user_fio, products_id, product_name, quantity, price, total_sum, reason)
                    VALUES (@dt, @fio, @pid, @pname, @qty, @price, @sum, @reason)";

                DataBaseHelper.ExecuteNonQuery(insertSql,
                    new MySqlParameter("@dt", lastWriteOffDate),
                    new MySqlParameter("@fio", employeeFio),
                    new MySqlParameter("@pid", prodId),
                    new MySqlParameter("@pname", prodName),
                    new MySqlParameter("@qty", qty),
                    new MySqlParameter("@price", price),
                    new MySqlParameter("@sum", sum),
                    new MySqlParameter("@reason", reason));

                // 2. Уменьшаем остаток товара на складе в таблице products
                string updateStockSql = @"
                    UPDATE products
                    SET products_stock_quantity = GREATEST(0, products_stock_quantity - @qty)
                    WHERE products_id = @pid";

                DataBaseHelper.ExecuteNonQuery(updateStockSql,
                    new MySqlParameter("@qty", qty),
                    new MySqlParameter("@pid", prodId));
            }

            MessageBox.Show("Списание успешно проведено, остатки на складе обновлены!", "Успех",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Открываем предпросмотр печати документа «Акт о списании товаров»
            PrintAct();

            writeOffItems.Rows.Clear();
            RecalculateTotal();
            LoadProducts();
        }
        // Формирование и предпросмотр печати «Акт о списании товаров»
        private void PrintAct()
        {
            PrintDocument printDoc = new PrintDocument();
            printDoc.DocumentName = "Акт о списании товаров";
            printDoc.PrintPage += PrintDoc_PrintPage;

            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = printDoc;
                preview.Width = 800;
                preview.Height = 600;
                preview.ShowDialog(this);
            }
        }
        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font titleFont = new Font("Georgia", 16, FontStyle.Bold);
            Font headerFont = new Font("Georgia", 11, FontStyle.Bold);
            Font bodyFont = new Font("Georgia", 10, FontStyle.Regular);

            float x = 50;
            float y = 50;
            string employeeFio = string.IsNullOrWhiteSpace(DataBaseHelper.CurrentUserFullName)
            ? "Товаровед"
            : DataBaseHelper.CurrentUserFullName;
            g.DrawString("АКТ О СПИСАНИИ ТОВАРОВ", titleFont, Brushes.Black, x + 150, y);
            y += 45;
            g.DrawString($"Дата составления: {lastWriteOffDate:dd.MM.yyyy HH:mm}", bodyFont, Brushes.Black, x, y);
            y += 25;
            g.DrawString($"Ответственный сотрудник: {employeeFio}", bodyFont, Brushes.Black, x, y);
            y += 35;
            // Шапка таблицы в документе
            g.DrawLine(Pens.Black, x, y, x + 700, y);
            y += 8;
            g.DrawString("№", headerFont, Brushes.Black, x, y);
            g.DrawString("Наименование товара", headerFont, Brushes.Black, x + 35, y);
            g.DrawString("Кол-во", headerFont, Brushes.Black, x + 290, y);
            g.DrawString("Сумма", headerFont, Brushes.Black, x + 365, y);
            g.DrawString("Причина списания", headerFont, Brushes.Black, x + 465, y);
            y += 25;
            g.DrawLine(Pens.Black, x, y, x + 700, y);
            y += 10;
            int index = 1;
            foreach (DataRow r in writeOffItems.Rows)
            {
                string name = r["Наименование"].ToString();
                if (name.Length > 28) name = name.Substring(0, 28) + "...";
                string qty = r["Количество"].ToString() + " шт.";
                string sum = Convert.ToDecimal(r["Сумма"]).ToString("N2") + " р.";
                string reason = r["Причина списания"].ToString();
                if (reason.Length > 25) reason = reason.Substring(0, 25) + "...";
                g.DrawString(index.ToString(), bodyFont, Brushes.Black, x, y);
                g.DrawString(name, bodyFont, Brushes.Black, x + 35, y);
                g.DrawString(qty, bodyFont, Brushes.Black, x + 290, y);
                g.DrawString(sum, bodyFont, Brushes.Black, x + 365, y);
                g.DrawString(reason, bodyFont, Brushes.Black, x + 465, y);
                y += 25;
                index++;
            }
            y += 10;
            g.DrawLine(Pens.Black, x, y, x + 700, y);
            y += 15;
            g.DrawString($"ИТОГО СПИСАНО НА СУММУ: {totalWriteOffSum:N2} руб.", headerFont, Brushes.Black, x, y);
            y += 45;
            g.DrawString("Подпись ответственного лица: ___________________", bodyFont, Brushes.Black, x, y);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
