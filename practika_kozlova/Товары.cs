using MySql.Data.MySqlClient;
using PR32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace practika_kozlova
{
    public partial class Товары : Form
    {
        private int selectedId = 0;
        private const int PageSize = 15;
        private int currentPage = 1;
        private int totalPages = 1;
        private DataTable allProducts;
        private string currentImagePath = null;
        // Переменные для фильтрации и сортировки
        private string currentSearch = "";
        private string currentSort = "Без сортировки";
        private string currentFilterModel = "Все модели";
        private bool isLoading = false; // Флаг для предотвращения автозаполнения полей при загрузке таблицы

        public Товары()
        {
            InitializeComponent();   
            // ===== ПОДКЛЮЧЕНИЕ ОГРАНИЧЕНИЙ ВВОДА =====
            // Наименование: буквы (рус/англ) + цифры, 10-50 символов
            textBox1.KeyPress += OnlyLettersAndDigits_KeyPress;
            textBox1.TextChanged += textBox1_TextChanged;

            // Цена: только цифры, максимум 6 цифр
            textBox4.KeyPress += OnlyDigits_KeyPress;
            textBox4.TextChanged += textBox4_TextChanged;

            // Макс. скорость: только цифры, максимум 2 цифры
            textBox7.KeyPress += OnlyDigits_KeyPress;
            textBox7.TextChanged += textBoxDigits2_TextChanged;

            // Кол-во на складе: только цифры, максимум 2 цифры
            textBox12.KeyPress += OnlyDigits_KeyPress;

            // Производитель, поставщик, категория — только выбор из списка
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox6.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox4.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox5.DropDownStyle = ComboBoxStyle.DropDownList;
            textBox2.TextChanged += textBox2_LiveSearch_TextChanged;
            textBox1.MaxLength = 100;
            textBox2.MaxLength = 25;
            textBox4.MaxLength = 7;
            textBox7.MaxLength = 2;
            textBox12.MaxLength = 5;

            textBox2.KeyPress += OnlyLettersAndDigits_KeyPress;
            ClearFormFields();
        }
        private void ClearFormFields()// Метод для очистки полей
        {
            textBox1.Clear();
            textBox4.Clear();
            textBox7.Clear();
            textBox12.Clear();

            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;

            pictureBox1.Image = null;
            selectedId = 0;
        }
        private void Товары_Load_1(object sender, EventArgs e)
        {// ===== ОГРАНИЧЕНИЯ ПО РОЛЯМ =====
            // ===== ОГРАНИЧЕНИЯ ПО РОЛЯМ =====
            if (DataBaseHelper.CurrentUserRole == 1 || DataBaseHelper.CurrentUserRole == 3) // Продавец И АДМИН
            {
                button4.Enabled = false; // Кнопка "Списание" доступна только товароведу
                button1.Enabled = false; // Кнопка "Добавить"
                button2.Enabled = false; // Кнопка "Редактировать"
                button3.Enabled = false; // Кнопка "Удалить"
                button6.Enabled = false; // Кнопка "Выбрать изображение"
                // Блокируем поля ввода/выбора характеристик товара
                textBox1.Enabled = false;  // Наименование
                textBox4.Enabled = false;  // Цена
                textBox7.Enabled = false;  // Макс. скорость
                textBox12.Enabled = false; // Кол-во на складе
                comboBox1.Enabled = false; // Производитель
                comboBox2.Enabled = false; // Поставщик
                comboBox3.Enabled = false; // Категория
                comboBox6.Enabled = false; // Модель
            }

            LoadProducts();
            LoadComboBoxes();
            InitSort();
            InitFilter();
        }
        private Image GetImageOrDefault(object dbValue)
        {
            if (dbValue != DBNull.Value && dbValue != null)
            {
                string relPath = dbValue.ToString();
                if (!string.IsNullOrWhiteSpace(relPath))
                {
                    string fullPath = Path.IsPathRooted(relPath)
                        ? relPath
                        : Path.Combine(Application.StartupPath, relPath);

                    if (File.Exists(fullPath))
                    {
                        byte[] bytes = File.ReadAllBytes(fullPath);
                        using (var ms = new MemoryStream(bytes))
                        {
                            return Image.FromStream(ms);
                        }
                    }
                }
            }
            return Properties.Resources.no_image;
        }
        private void InitSort()
        {
            comboBox4.Items.Clear();
            comboBox4.Items.AddRange(new object[]
            {
                "Без сортировки",
                "По цене (возрастание)",
                "По цене (убывание)"
            });
            comboBox4.SelectedIndex = 0;

            // Событие при смене сортировки
            comboBox4.SelectedIndexChanged += (s, ev) =>
            {
                currentPage = 1;
                UpdateSortAndLoad();
            };
        }

        // --- Инициализация ComboBox для фильтрации ---
        private void InitFilter()
        {
            comboBox5.Items.Clear();

            // Достаем все уникальные модели из базы
            var dtModels = DataBaseHelper.GetTable("SELECT models_name FROM models ORDER BY models_name");

            comboBox5.Items.Add("Все модели");
            foreach (DataRow row in dtModels.Rows)
            {
                comboBox5.Items.Add(row["models_name"].ToString());
            }

            comboBox5.SelectedIndex = 0;

            // Событие при смене фильтра
            comboBox5.SelectedIndexChanged += (s, ev) =>
            {
                currentPage = 1;
                UpdateFilterAndLoad();
            };
        }

        private void UpdateSortAndLoad()
        {
            currentSort = comboBox4.SelectedItem?.ToString() ?? "Без сортировки";
            LoadProducts();
        }

        private void UpdateFilterAndLoad()
        {
            currentFilterModel = comboBox5.SelectedItem?.ToString() ?? "Все модели";
            LoadProducts();
        }
        private void LoadProducts()
        {
            isLoading = true;

            string query = @"
                SELECT 
                    p.products_id AS `ID`,
                    p.products_name AS `Наименование`,
                    m.models_name AS `Модель`,
                    p.products_price AS `Цена`,
                    p.products_stock_quantity AS `Кол-во`,
                    p.products_max_speed AS `Макс. скорость`,
                    man.manifacturer_name AS `Производитель`,
                    c.categories_name AS `Категория`,
                    s.supplier_name AS `Поставщик`,
                    p.product_discount AS `Скидка`,
                    p.products_image AS `Фото`
                FROM products p
                LEFT JOIN models m ON p.products_models_id = m.models_id
                LEFT JOIN manifacturer man ON p.products_manifacturer_id = man.manifacturer_id
                LEFT JOIN categories c ON p.products_categories_id = c.categories_id
                LEFT JOIN supplier s ON p.products_supplier_id = s.supplier_id
                WHERE 1=1 ";

            var parameters = new List<MySqlParameter>();

            if (!string.IsNullOrWhiteSpace(currentSearch))
            {
                query += " AND p.products_name LIKE @search ";
                parameters.Add(new MySqlParameter("@search", "%" + currentSearch + "%"));
            }

            if (currentFilterModel != "Все модели" && !string.IsNullOrEmpty(currentFilterModel))
            {
                query += " AND m.models_name = @model ";
                parameters.Add(new MySqlParameter("@model", currentFilterModel));
            }

            if (currentSort == "По цене (возрастание)")
                query += " ORDER BY p.products_price ASC ";
            else if (currentSort == "По цене (убывание)")
                query += " ORDER BY p.products_price DESC ";
            else
                query += " ORDER BY p.products_id ASC ";

            allProducts = DataBaseHelper.GetTable(query, parameters.ToArray());

            totalPages = Math.Max(1, (int)Math.Ceiling(allProducts.Rows.Count / (double)PageSize));
            if (currentPage > totalPages) currentPage = totalPages;
            if (currentPage < 1) currentPage = 1;

            // Получаем общее количество записей из таблицы products в БД
            var dtTotal = DataBaseHelper.GetTable("SELECT COUNT(*) AS cnt FROM products");
            int totalInDb = (dtTotal.Rows.Count > 0) ? Convert.ToInt32(dtTotal.Rows[0]["cnt"]) : 0;

            labelTotalCount.Text = $"Всего записей в БД: {totalInDb}";

            RenderPage();
            isLoading = false;
            ClearFormFields();
        }
        private void RenderPage()
        {
            dataGridView1.Rows.Clear();

            if (dataGridView1.Columns.Count == 0)
            {
                // Колонка 1: Фото товара
                DataGridViewImageColumn imgCol = new DataGridViewImageColumn
                {
                    Name = "Фото",
                    HeaderText = "Фото",
                    ImageLayout = DataGridViewImageCellLayout.Zoom,
                    FillWeight = 25
                };
                dataGridView1.Columns.Add(imgCol);

                // Колонка 2: Информация о товаре (Наименование, описание, производитель, цена)
                var infoCol = new DataGridViewTextBoxColumn
                {
                    Name = "Информация",
                    HeaderText = "Информация о товаре",
                    FillWeight = 55
                };
                infoCol.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dataGridView1.Columns.Add(infoCol);

                // Колонка 3: Размер скидки
                var discountCol = new DataGridViewTextBoxColumn
                {
                    Name = "Скидка",
                    HeaderText = "Размер скидки",
                    FillWeight = 20
                };
                discountCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                discountCol.DefaultCellStyle.Font = new Font("Georgia", 14F, FontStyle.Bold);
                dataGridView1.Columns.Add(discountCol);
            }

            int start = (currentPage - 1) * PageSize;
            int end = Math.Min(start + PageSize, allProducts.Rows.Count);

            for (int i = start; i < end; i++)
            {
                var row = allProducts.Rows[i];

                Image img = GetImageOrDefault(row["Фото"]);

                string name = row["Наименование"]?.ToString() ?? "";
                string model = row["Модель"]?.ToString() ?? "-";
                string category = row["Категория"]?.ToString() ?? "-";
                string speed = row["Макс. скорость"]?.ToString() ?? "-";
                int stock = row["Кол-во"] != DBNull.Value ? Convert.ToInt32(row["Кол-во"]) : 0;
                string manufacturer = row["Производитель"]?.ToString() ?? "-";
                string price = row["Цена"]?.ToString() ?? "0";

                // Формируем текст второй колонки строго по макету
                string infoText =
                    $"{name}\n" +
                    $"Описание: Модель {model}, категория: {category}, макс. скорость: {speed} км/ч (остаток: {stock} шт.)\n" +
                    $"Производитель: {manufacturer}\n" +
                    $"Цена: {price} руб.";

                // Программный расчет скидки от количества на складе
                int discount = CalculateDiscount(stock);
                string discountText = discount > 0 ? $"Скидка\n{discount}%" : "Без скидки\n(0%)";

                int rowIndex = dataGridView1.Rows.Add(img, infoText, discountText);
                // Сохраняем строку данных в Tag строки таблицы для удобного редактирования
                dataGridView1.Rows[rowIndex].Tag = row;

                // Выделение строки при критически малом остатке (< 5 шт.)
                if (stock < 5)
                {
                    dataGridView1.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightCoral;
                    dataGridView1.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.White;
                }
            }

            labelPageInfo.Text = $"Стр. {currentPage} из {totalPages}";
            btnPrevPage.Enabled = (currentPage > 1);
            btnNextPage.Enabled = (currentPage < totalPages);
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;

        }

        // ===== ЗАПОЛНЕНИЕ COMBOBOX =====
        private void LoadComboBoxes()
        {
            comboBox1.DataSource = DataBaseHelper.GetTable("SELECT manifacturer_id, manifacturer_name FROM manifacturer");
            comboBox1.DisplayMember = "manifacturer_name";
            comboBox1.ValueMember = "manifacturer_id";

            comboBox2.DataSource = DataBaseHelper.GetTable("SELECT supplier_id, supplier_name FROM supplier");
            comboBox2.DisplayMember = "supplier_name";
            comboBox2.ValueMember = "supplier_id";

            comboBox3.DataSource = DataBaseHelper.GetTable("SELECT categories_id, categories_name FROM categories");
            comboBox3.DisplayMember = "categories_name";
            comboBox3.ValueMember = "categories_id";

            comboBox6.DataSource = DataBaseHelper.GetTable("SELECT models_id, models_name FROM models ORDER BY models_name");
            comboBox6.DisplayMember = "models_name";
            comboBox6.ValueMember = "models_id";

            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            comboBox6.SelectedIndex = -1;
        }
        // ================= ОГРАНИЧЕНИЯ ВВОДА =================

        // Только буквы (рус/англ) и цифры — для наименования и модели
        private void OnlyLettersAndDigits_KeyPress(object sender, KeyPressEventArgs e)
        {
            char c = e.KeyChar;
            if (char.IsControl(c)) return; // Backspace, Delete и т.п.

            bool isLetter = (c >= 'А' && c <= 'я') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == 'Ё' || c == 'ё' || (c == ' ' || c == '-');
            bool isDigit = char.IsDigit(c);

            if (!isLetter && !isDigit)
                e.Handled = true;
        }

        // Только цифры — для цены, скорости, кол-ва
        private void OnlyDigits_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        // Наименование: 10–50 символов
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            var tb = (TextBox)sender;
            if (tb.Text.Length > 50)
            {
                tb.Text = tb.Text.Substring(0, 50);
                tb.SelectionStart = tb.Text.Length;
            }
        }

        // Модель: 3–20 символов
        private void textBox8_TextChanged(object sender, EventArgs e)
        {
            var tb = (TextBox)sender;
            if (tb.Text.Length > 20)
            {
                tb.Text = tb.Text.Substring(0, 20);
                tb.SelectionStart = tb.Text.Length;
            }
        }

        // Цена: не более 6 цифр
        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            var tb = (TextBox)sender;
            if (tb.Text.Length > 6)
            {
                tb.Text = tb.Text.Substring(0, 6);
                tb.SelectionStart = tb.Text.Length;
            }
        }

        // Скорость и кол-во: не более 2 цифр
        private void textBoxDigits2_TextChanged(object sender, EventArgs e)
        {
            var tb = (TextBox)sender;
            if (tb.Text.Length > 2)
            {
                tb.Text = tb.Text.Substring(0, 2);
                tb.SelectionStart = tb.Text.Length;
            }
        }
        
        private void textBox2_TextChanged(object sender, EventArgs e) //Сброс поиска при очистке поля поиска
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                currentSearch = "";
                currentPage = 1;
                LoadProducts();
            }
        }
        private void button1_Click_2(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox7.Text) ||
                string.IsNullOrWhiteSpace(textBox12.Text) ||
                comboBox6.SelectedValue == null ||
                comboBox1.SelectedValue == null ||
                comboBox2.SelectedValue == null ||
                comboBox3.SelectedValue == null)
                        {
                MessageBox.Show("Заполните все поля и выберите значения из списков!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (textBox1.Text.Trim().Length < 10 || textBox1.Text.Trim().Length > 100)
            {
                MessageBox.Show("Наименование товара должно содержать от 10 до 100 символов!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (textBox4.Text.Length < 4 || textBox4.Text.Length > 7)
            {
                MessageBox.Show("Цена товара должна содержать от 4 до 7 символов!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (textBox7.Text.Length < 1 || textBox7.Text.Length > 2)
            {
                MessageBox.Show("Максимальная скорость должна содержать от 1 до 2 символов!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (textBox12.Text.Length < 1 || textBox12.Text.Length > 5)
            {
                MessageBox.Show("Количество на складе должно содержать от 1 до 5 символов!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBox6.SelectedValue == null)
            {
                MessageBox.Show("Выберите модель.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (textBox4.Text.Length == 0 || textBox7.Text.Length == 0 || textBox12.Text.Length == 0)
            {
                MessageBox.Show("Заполните цену, скорость и количество.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (comboBox1.SelectedValue == null || comboBox2.SelectedValue == null || comboBox3.SelectedValue == null)
            {
                MessageBox.Show("Выберите производителя, поставщика и категорию.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            decimal price = decimal.Parse(textBox4.Text);
            int stock = int.Parse(textBox12.Text);
            int maxSpeed = int.Parse(textBox7.Text);
            int discount = CalculateDiscount(stock); // Автоматический расчёт скидки

            string checkName = textBox1.Text.Trim();
            int checkModelId = Convert.ToInt32(comboBox6.SelectedValue);
            var duplicateCheck = DataBaseHelper.GetTable(
            "SELECT COUNT(*) AS cnt FROM products WHERE products_name = @n AND products_models_id = @m",
            new MySqlParameter("@n", checkName),
            new MySqlParameter("@m", checkModelId));
            if (duplicateCheck.Rows.Count > 0 && Convert.ToInt32(duplicateCheck.Rows[0]["cnt"]) > 0)
            {
                MessageBox.Show("Товар с таким наименованием и моделью уже существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string q = @"INSERT INTO products
            (products_name, products_models_id, products_price, products_stock_quantity,
            products_max_speed, products_manifacturer_id, products_categories_id,
            products_supplier_id, product_discount, products_image)
            VALUES(@n, @m, @p, @qty, @spd, @man, @cat, @sup, @disc, @img)";
            DataBaseHelper.ExecuteNonQuery(q,
            new MySqlParameter("@n", checkName),
            new MySqlParameter("@m", checkModelId),
            new MySqlParameter("@p", price),
            new MySqlParameter("@qty", stock),
            new MySqlParameter("@spd", maxSpeed),
            new MySqlParameter("@man", comboBox1.SelectedValue),
            new MySqlParameter("@cat", comboBox3.SelectedValue),
            new MySqlParameter("@sup", comboBox2.SelectedValue),
            new MySqlParameter("@disc", discount),
            new MySqlParameter("@img", (object)currentImagePath ?? DBNull.Value));
            LoadProducts();
            LoadComboBoxes();
        }
        private void button2_Click_1(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Сначала выберите товар из таблицы!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox7.Text) ||
                string.IsNullOrWhiteSpace(textBox12.Text) ||
                comboBox6.SelectedValue == null ||
                comboBox1.SelectedValue == null ||
                comboBox2.SelectedValue == null ||
                comboBox3.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля и выберите значения из списков!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (textBox1.Text.Trim().Length < 10 || textBox1.Text.Trim().Length > 100)
            {
                MessageBox.Show("Наименование товара должно содержать от 10 до 100 символов!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (textBox4.Text.Length < 4 || textBox4.Text.Length > 7)
            {
                MessageBox.Show("Цена товара должна содержать от 4 до 7 символов!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (textBox7.Text.Length < 1 || textBox7.Text.Length > 2)
            {
                MessageBox.Show("Максимальная скорость должна содержать от 1 до 2 символов!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (textBox12.Text.Length < 1 || textBox12.Text.Length > 5)
            {
                MessageBox.Show("Количество на складе должно содержать от 1 до 5 символов!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal price = decimal.Parse(textBox4.Text);
            int stock = int.Parse(textBox12.Text);
            int maxSpeed = int.Parse(textBox7.Text);
            int discount = CalculateDiscount(stock); // Пересчитываем скидку от нового количества
            int checkModelId = Convert.ToInt32(comboBox6.SelectedValue);

            // --- ПРОВЕРКА, БЫЛИ ЛИ ВНЕСЕНЫ ИЗМЕНЕНИЯ ---
            var dataRow = dataGridView1.CurrentRow?.Tag as DataRow;
            if (dataRow != null && currentImagePath == null)
            {
                string oldName = dataRow["Наименование"]?.ToString().Trim() ?? "";
                string oldModel = dataRow["Модель"]?.ToString().Trim() ?? "";
                decimal oldPrice = dataRow["Цена"] != DBNull.Value ? Convert.ToDecimal(dataRow["Цена"]) : 0;
                int oldSpeed = dataRow["Макс. скорость"] != DBNull.Value ? Convert.ToInt32(dataRow["Макс. скорость"]) : 0;
                int oldStock = dataRow["Кол-во"] != DBNull.Value ? Convert.ToInt32(dataRow["Кол-во"]) : 0;
                string oldMan = dataRow["Производитель"]?.ToString().Trim() ?? "";
                string oldSup = dataRow["Поставщик"]?.ToString().Trim() ?? "";
                string oldCat = dataRow["Категория"]?.ToString().Trim() ?? "";

                if (oldName == textBox1.Text.Trim() &&
                    oldModel == comboBox6.Text.Trim() &&
                    oldPrice == price &&
                    oldSpeed == maxSpeed &&
                    oldStock == stock &&
                    oldMan == comboBox1.Text.Trim() &&
                    oldSup == comboBox2.Text.Trim() &&
                    oldCat == comboBox3.Text.Trim())
                {
                    MessageBox.Show("Вы не внесли никаких изменений!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            // -------------------------------------------

            var duplicateCheck = DataBaseHelper.GetTable(
            "SELECT COUNT(*) AS cnt FROM products WHERE products_name = @n AND products_id != @id",
            new MySqlParameter("@n", textBox1.Text.Trim()),
            new MySqlParameter("@id", selectedId));

            if (duplicateCheck.Rows.Count > 0 && Convert.ToInt32(duplicateCheck.Rows[0]["cnt"]) > 0)
            {
                MessageBox.Show("Товар с таким наименованием уже существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string imagePathToSave = currentImagePath;
                if (imagePathToSave == null)
                {
                    var dtImg = DataBaseHelper.GetTable("SELECT products_image FROM products WHERE products_id = @id", new MySqlParameter("@id", selectedId));
                    if (dtImg.Rows.Count > 0 && dtImg.Rows[0]["products_image"] != DBNull.Value)
                        imagePathToSave = dtImg.Rows[0]["products_image"].ToString();
                }

                string q = @"UPDATE products SET
            products_name=@n, products_models_id=@m, products_price=@p,
            products_stock_quantity=@qty, products_max_speed=@spd,
            products_manifacturer_id=@man, products_categories_id=@cat,
            products_supplier_id=@sup, product_discount=@disc, products_image=@img
            WHERE products_id=@id";

                DataBaseHelper.ExecuteNonQuery(q,
                    new MySqlParameter("@n", textBox1.Text.Trim()),
                    new MySqlParameter("@m", checkModelId),
                    new MySqlParameter("@p", price),
                    new MySqlParameter("@qty", stock),
                    new MySqlParameter("@spd", maxSpeed),
                    new MySqlParameter("@man", comboBox1.SelectedValue),
                    new MySqlParameter("@cat", comboBox3.SelectedValue),
                    new MySqlParameter("@sup", comboBox2.SelectedValue),
                    new MySqlParameter("@disc", discount),
                    new MySqlParameter("@img", (object)imagePathToSave ?? DBNull.Value),
                    new MySqlParameter("@id", selectedId));

                MessageBox.Show("Товар успешно обновлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обновлении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void button3_Click_1(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Сначала выберите товар из таблицы!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверяем, используется ли товар в заказах
            var checkOrders = DataBaseHelper.GetTable(
                "SELECT COUNT(*) AS cnt FROM order_items WHERE products_id = @id",
                new MySqlParameter("@id", selectedId));

            if (checkOrders.Rows.Count > 0 && Convert.ToInt32(checkOrders.Rows[0]["cnt"]) > 0)
            {
                MessageBox.Show("Невозможно удалить товар, так как он используется в заказах!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить этот товар?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            DataBaseHelper.ExecuteNonQuery("DELETE FROM products WHERE products_id = @id", new MySqlParameter("@id", selectedId));
            MessageBox.Show("Товар успешно удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadProducts();
        }
        private void button6_Click_1(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string imagesFolder = Path.Combine(Application.StartupPath, "Images");
                        Directory.CreateDirectory(imagesFolder);
                        string baseName = Path.GetFileNameWithoutExtension(ofd.FileName);
                        string fileName = baseName + ".jpg";
                        string destFullPath = Path.Combine(imagesFolder, fileName);
                        // Если файл с таким именем уже есть — автоматически меняем имя (_1, 2, ...)
                        int counter = 1;
                        while (File.Exists(destFullPath))
                        {
                            fileName = $"{baseName}{counter}.jpg";
                            destFullPath = Path.Combine(imagesFolder, fileName);
                            counter++;
                        }
                        // Сжимаем изображение, если оно слишком большое (> 500x500 px)
                        using (Image original = Image.FromFile(ofd.FileName))
                        {
                            int maxDimension = 500;
                            int newWidth = original.Width;
                            int newHeight = original.Height;
                            if (original.Width > maxDimension || original.Height > maxDimension)
                            {
                                double ratio = Math.Min((double)maxDimension / original.Width, (double)maxDimension / original.Height);
                                newWidth = (int)(original.Width * ratio);
                                newHeight = (int)(original.Height * ratio);
                            }
                            using (Bitmap resized = new Bitmap(newWidth, newHeight))
                            {
                                using (Graphics g = Graphics.FromImage(resized))
                                {
                                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                                    g.SmoothingMode = SmoothingMode.HighQuality;
                                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                                    g.DrawImage(original, 0, 0, newWidth, newHeight);
                                }
                                ImageCodecInfo jpgEncoder = ImageCodecInfo.GetImageDecoders().FirstOrDefault(c => c.FormatID == ImageFormat.Jpeg.Guid);
                                using (var encoderParams = new EncoderParameters(1))
                                {
                                    encoderParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 75L);

                                    if (jpgEncoder != null)
                                        resized.Save(destFullPath, jpgEncoder, encoderParams);
                                    else
                                        resized.Save(destFullPath, ImageFormat.Jpeg);
                                }
                            }
                        }
                        // Сохраняем относительный путь для записи в БД
                        currentImagePath = Path.Combine("Images", fileName);
                        // Отображаем сжатое фото в PictureBox
                        byte[] bytes = File.ReadAllBytes(destFullPath);
                        using (var ms = new MemoryStream(bytes))
                        {
                            pictureBox1.Image = Image.FromStream(ms);
                        }
                        MessageBox.Show($"Изображение сжато и сохранено как:\n{currentImagePath}", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при обработке изображения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            DataBaseHelper.ReturnToRoleForm(this);
        }

        private void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (currentPage > 1) { currentPage--; RenderPage(); }
        }

        private void btnNextPage_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages) { currentPage++; RenderPage(); }
        }
        // Программный расчет скидки исходя из количества товара на складе
        private int CalculateDiscount(int stockQuantity)
        {
            if (stockQuantity > 1000) return 20;
            if (stockQuantity > 500) return 15;
            if (stockQuantity > 200) return 10;
            return 0;
        }
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (isLoading || dataGridView1.SelectedRows.Count == 0 || dataGridView1.CurrentRow == null) return;
            if (!(dataGridView1.CurrentRow.Tag is DataRow row)) return;

            selectedId = Convert.ToInt32(row["ID"]);
            textBox1.Text = row["Наименование"]?.ToString();
            comboBox6.Text = row["Модель"]?.ToString();
            textBox4.Text = row["Цена"]?.ToString();
            textBox7.Text = row["Макс. скорость"]?.ToString();
            textBox12.Text = row["Кол-во"]?.ToString();
            if (row["Производитель"] != DBNull.Value)
                comboBox1.Text = row["Производитель"].ToString();
            if (row["Поставщик"] != DBNull.Value)
                comboBox2.Text = row["Поставщик"].ToString();
            if (row["Категория"] != DBNull.Value)
                comboBox3.Text = row["Категория"].ToString();

            currentImagePath = null;
            pictureBox1.Image = GetImageOrDefault(row["Фото"]);
        }

        private void textBox2_LiveSearch_TextChanged(object sender, EventArgs e)
        {
            currentSearch = textBox2.Text.Trim();
            currentPage = 1;
            LoadProducts();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            using (var writeOffForm = new СписаниеТоваров())
            {
                writeOffForm.ShowDialog(this);
            }
            // Обновляем список товаров после закрытия формы списания, чтобы увидеть актуальные остатки
            LoadProducts();
        }
    }
}
