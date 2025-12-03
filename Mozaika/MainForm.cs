using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MaterialInventoryApp
{
    public partial class MainForm : Form
    {
        private DatabaseHelper dbHelper;
        private List<Material> materials;
        private User currentUser;
        private ToolStripMenuItem adminMenu;

        public MainForm(User user)
        {
            InitializeComponent();
            currentUser = user;
            InitializeDatabase();
            ApplyStyles();
            SetupMenuBasedOnRole();
        }

        private void SetupMenuBasedOnRole()
        {
            // Устанавливаем заголовок с именем пользователя
            this.Text = $"Учет материалов - {currentUser.FullName} ({currentUser.Role})";

            // Создаем меню
            MenuStrip mainMenu = new MenuStrip();

            // Пункт "Файл"
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("Файл");

            ToolStripMenuItem exitMenuItem = new ToolStripMenuItem("Выход");
            exitMenuItem.Click += (s, e) => Application.Exit();
            fileMenu.DropDownItems.Add(exitMenuItem);

            // Пункт "Материалы"
            ToolStripMenuItem materialsMenu = new ToolStripMenuItem("Материалы");

            ToolStripMenuItem refreshMaterialsMenuItem = new ToolStripMenuItem("Обновить список");
            refreshMaterialsMenuItem.Click += (s, e) => LoadMaterials();
            materialsMenu.DropDownItems.Add(refreshMaterialsMenuItem);

            ToolStripMenuItem addMaterialMenuItem = new ToolStripMenuItem("Добавить материал");
            addMaterialMenuItem.Click += btnAddMaterial_Click;
            materialsMenu.DropDownItems.Add(addMaterialMenuItem);

            ToolStripMenuItem suppliersMenuItem = new ToolStripMenuItem("Поставщики материалов");
            suppliersMenuItem.Click += (s, e) => ShowSuppliersForm();
            materialsMenu.DropDownItems.Add(suppliersMenuItem);

            // Пункт "Администрирование" - только для админов
            if (currentUser.Role == "admin")
            {
                adminMenu = new ToolStripMenuItem("Администрирование");

                ToolStripMenuItem usersMenuItem = new ToolStripMenuItem("Пользователи");
                usersMenuItem.Click += (s, e) => ShowUsersForm();
                adminMenu.DropDownItems.Add(usersMenuItem);

                mainMenu.Items.Add(adminMenu);

                ToolStripMenuItem editCurrentUser = new ToolStripMenuItem("Редактировать текущего");
                editCurrentUser.Click += (s, e) => ShowEditUsersForm();
                adminMenu.DropDownItems.Add(editCurrentUser);

                mainMenu.Items.Add(adminMenu);
            }

            // Пункт "Справка"
            ToolStripMenuItem helpMenu = new ToolStripMenuItem("Справка");

            ToolStripMenuItem aboutMenuItem = new ToolStripMenuItem("О программе");
            aboutMenuItem.Click += (s, e) => MessageBox.Show(
                "Система учета материалов v1.0\n\n" +
                $"Вы вошли как: {currentUser.FullName}\n" +
                $"Роль: {currentUser.Role}",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
            helpMenu.DropDownItems.Add(aboutMenuItem);

            // Добавляем пункты в меню
            mainMenu.Items.Add(fileMenu);
            mainMenu.Items.Add(materialsMenu);
            mainMenu.Items.Add(helpMenu);

            // Добавляем меню на форму
            this.Controls.Add(mainMenu);
            this.MainMenuStrip = mainMenu;

            // Панель с информацией о пользователе
            ToolStripStatusLabel userInfoLabel = new ToolStripStatusLabel();
            userInfoLabel.Text = $"Пользователь: {currentUser.FullName} ({currentUser.Role})";
            userInfoLabel.Font = new Font("Comic Sans MS", 9, FontStyle.Bold);
            statusStrip.Items.Add(userInfoLabel);

            ToolStripStatusLabel roleLabel = new ToolStripStatusLabel();
            roleLabel.Text = currentUser.Role == "admin" ? "Администратор" : "Менеджер";
            roleLabel.ForeColor = currentUser.Role == "admin" ? Color.Red : Color.Blue;
            statusStrip.Items.Add(roleLabel);
        }
        private void ShowSuppliersForm()
        {
            var suppliersForm = new SuppliersForm(dbHelper);
            suppliersForm.ShowDialog();
        }
        private void ShowUsersForm()
        {
            var usersForm = new UsersForm(null, dbHelper);
            usersForm.ShowDialog();
        }
        private void ShowEditUsersForm()
        {
            var usersForm = new UsersForm(currentUser, dbHelper);
            usersForm.ShowDialog();
        }

        private void InitializeDatabase()
        {
            string dbPath = "MozaikaDB.db";
            dbHelper = new DatabaseHelper(dbPath);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadMaterials();
        }

        private void LoadMaterials()
        {
            try
            {
                materials = dbHelper.GetAllMaterials();
                RefreshMaterialList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки материалов: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshMaterialList()
        {
            materialPanel.Controls.Clear();

            if (materials == null || materials.Count == 0)
            {
                var noDataLabel = new Label
                {
                    Text = "Материалы не найдены. Добавьте новый материал.",
                    Font = new Font("Comic Sans MS", 12, FontStyle.Regular),
                    ForeColor = Color.Gray,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill,
                    AutoSize = false,
                    Height = 100
                };
                materialPanel.Controls.Add(noDataLabel);
                toolStripStatusLabel.Text = "Материалы не найдены";
                return;
            }

            foreach (var material in materials)
            {
                var materialCard = CreateMaterialCard(material);
                materialPanel.Controls.Add(materialCard);
            }

            toolStripStatusLabel.Text = $"Всего материалов: {materials.Count}";
        }

        private Panel CreateMaterialCard(Material material)
        {
            var panel = new Panel
            {
                BackColor = Color.FromArgb(210, 220, 182),
                Size = new Size(950, 150),
                Margin = new Padding(10, 10, 10, 15),
                Cursor = Cursors.Hand,
                Tag = material.Id
            };
            // Добавляем кнопку "Поставщики"
            var btnSuppliers = new Button
            {
                Text = "Поставщики",
                Font = new Font("Comic Sans MS", 9, FontStyle.Regular),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(119, 135, 115), // #778873
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(100, 30),
                Location = new Point(750, 100),
                Tag = material.Id,
                Cursor = Cursors.Hand
            };

            btnSuppliers.Click += (sender, e) => ShowMaterialSuppliers(material);
            panel.Controls.Add(btnSuppliers);
            panel.MouseEnter += (sender, e) =>
            {
                panel.BackColor = Color.FromArgb(190, 200, 162);
                panel.BorderStyle = BorderStyle.FixedSingle;
            };

            panel.MouseLeave += (sender, e) =>
            {
                panel.BackColor = Color.FromArgb(210, 220, 182);
                panel.BorderStyle = BorderStyle.None;
            };

            // Заголовок
            var titleLabel = new Label
            {
                Text = $"{material.Type ?? "Без типа"} | {material.Name}",
                Font = new Font("Comic Sans MS", 12, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true,
                ForeColor = Color.FromArgb(119, 135, 115)
            };

            // Минимальное количество
            var minLabel = new Label
            {
                Text = $"Минимальное количество: {material.MinQuantity} {material.Unit}",
                Font = new Font("Comic Sans MS", 10),
                Location = new Point(20, 55),
                AutoSize = true
            };

            // Количество на складе
            var stockLabel = new Label
            {
                Text = $"Количество на складе: {material.StockQuantity} {material.Unit}",
                Font = new Font("Comic Sans MS", 10),
                Location = new Point(20, 80),
                AutoSize = true
            };

            // Цена
            var priceLabel = new Label
            {
                Text = $"Цена: {material.Price:F2} р. / Единица измерения: {material.Unit}",
                Font = new Font("Comic Sans MS", 10),
                Location = new Point(20, 105),
                AutoSize = true
            };

            // Расчет стоимости партии
            decimal orderCost = material.CalculateOrderCost();
            int orderQuantity = material.GetOrderQuantity();

            var costLabel = new Label
            {
                Text = orderCost > 0
                    ? $"Требуется докупить: {orderQuantity} {material.Unit}\nСтоимость партии: {orderCost:F2} р."
                    : "Стоимость партии: 0,00 р.",
                Font = new Font("Comic Sans MS", 10, orderCost > 0 ? FontStyle.Bold : FontStyle.Regular),
                Location = new Point(500, 55),
                Size = new Size(400, 70),
                TextAlign = ContentAlignment.TopLeft,
                ForeColor = orderCost > 0 ? Color.Red : Color.Green
            };

            // Индикатор статуса
            var statusPanel = new Panel
            {
                BackColor = orderCost > 0 ? Color.FromArgb(255, 200, 200) : Color.FromArgb(200, 255, 200),
                Size = new Size(15, 15),
                Location = new Point(900, 20)
            };

            // Кнопка удаления (только для админа)
            if (currentUser.Role == "admin")
            {
                var btnDelete = new Button
                {
                    Text = "✕",
                    Font = new Font("Comic Sans MS", 8, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(220, 80, 80),
                    FlatStyle = FlatStyle.Flat,
                    FlatAppearance = { BorderSize = 0 },
                    Size = new Size(25, 25),
                    Location = new Point(910, 100),
                    Tag = material.Id,
                    Cursor = Cursors.Hand
                };

                btnDelete.Click += (sender, e) => DeleteMaterial(material.Id);
                panel.Controls.Add(btnDelete);
            }

            // Добавляем элементы на панель
            panel.Controls.Add(titleLabel);
            panel.Controls.Add(minLabel);
            panel.Controls.Add(stockLabel);
            panel.Controls.Add(priceLabel);
            panel.Controls.Add(costLabel);
            panel.Controls.Add(statusPanel);

            // Обработчик клика для редактирования
            panel.Click += (sender, e) => EditMaterial(material.Id);

            foreach (Control control in panel.Controls)
            {
                if (control is Button) continue;
                control.Click += (sender, e) => EditMaterial(material.Id);
                control.Cursor = Cursors.Hand;
            }

            return panel;
        }
        private void ShowMaterialSuppliers(Material material)
        {
            var suppliersForm = new SuppliersForm(dbHelper, material);
            suppliersForm.ShowDialog();
        }
        private void EditMaterial(int materialId)
        {
            var material = materials.Find(m => m.Id == materialId);
            if (material != null)
            {
                var editForm = new MaterialEditForm(material, dbHelper);
                editForm.MaterialSaved += (sender, e) => LoadMaterials();
                editForm.ShowDialog();
            }
        }

        private void DeleteMaterial(int materialId)
        {
            if (currentUser.Role != "admin")
            {
                MessageBox.Show("У вас нет прав для удаления материалов",
                    "Доступ запрещен", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите удалить этот материал?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (dbHelper.DeleteMaterial(materialId))
                    {
                        MessageBox.Show("Материал успешно удален",
                            "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMaterials();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAddMaterial_Click(object sender, EventArgs e)
        {
            var editForm = new MaterialEditForm(null, dbHelper);
            editForm.MaterialSaved += (sender, e) => LoadMaterials();
            editForm.ShowDialog();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMaterials();
        }

        private void ApplyStyles()
        {
            this.BackColor = Color.FromArgb(241, 243, 224);
            this.Font = new Font("Comic Sans MS", 9);

            btnAddMaterial.BackColor = Color.FromArgb(161, 188, 152);
            btnAddMaterial.ForeColor = Color.White;
            btnAddMaterial.FlatStyle = FlatStyle.Flat;
            btnAddMaterial.FlatAppearance.BorderSize = 0;
            btnAddMaterial.Font = new Font("Comic Sans MS", 10, FontStyle.Bold);

            lblTitle.Font = new Font("Comic Sans MS", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(119, 135, 115);
        }
    }
}