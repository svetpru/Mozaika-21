using System;
using System.Drawing;
using System.Windows.Forms;

namespace MaterialInventoryApp
{
    public partial class MaterialEditForm : Form
    {
        private Material material;
        private DatabaseHelper dbHelper;
        private bool isEditMode;

        public event EventHandler MaterialSaved;

        public MaterialEditForm(Material material, DatabaseHelper dbHelper)
        {
            InitializeComponent();
            this.material = material;
            this.dbHelper = dbHelper;
            this.isEditMode = material != null;

            InitializeForm();
            ApplyStyles();
        }

        private void InitializeForm()
        {
            if (isEditMode)
            {
                this.Text = "Редактирование материала";
                LoadMaterialData();
            }
            else
            {
                this.Text = "Добавление материала";
                material = new Material();
            }
        }

        private void MaterialEditForm_Load(object sender, EventArgs e)
        {
            // Устанавливаем заголовок формы в зависимости от режима
            if (isEditMode)
            {
                lblTitle.Text = "Редактирование материала";
                this.Text = "Редактирование материала";
            }
            else
            {
                lblTitle.Text = "Добавление материала";
                this.Text = "Добавление материала";
            }
        }

        private void LoadMaterialData()
        {
            txtName.Text = material.Name;
            txtType.Text = material.Type ?? "";
            numStockQuantity.Value = material.StockQuantity;
            txtUnit.Text = material.Unit;
            numPackageQuantity.Value = material.QuantityPerPackage ?? 0;
            numMinQuantity.Value = material.MinQuantity;
            numPrice.Value = material.Price;
            txtDescription.Text = material.Description ?? "";
        }

        private bool ValidateInput()
        {
            // Проверка наименования
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Пожалуйста, введите наименование материала.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtName.Focus();
                return false;
            }

            // Проверка единицы измерения
            if (string.IsNullOrWhiteSpace(txtUnit.Text))
            {
                MessageBox.Show("Пожалуйста, введите единицу измерения.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUnit.Focus();
                return false;
            }

            // Проверка цены
            if (numPrice.Value < 0)
            {
                MessageBox.Show("Цена не может быть отрицательной.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                numPrice.Focus();
                return false;
            }

            // Проверка минимального количества
            if (numMinQuantity.Value < 0)
            {
                MessageBox.Show("Минимальное количество не может быть отрицательным.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                numMinQuantity.Focus();
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                // Обновляем данные материала
                material.Name = txtName.Text.Trim();
                material.Type = string.IsNullOrWhiteSpace(txtType.Text) ? null : txtType.Text.Trim();
                material.StockQuantity = (int)numStockQuantity.Value;
                material.Unit = txtUnit.Text.Trim();
                material.QuantityPerPackage = numPackageQuantity.Value > 0 ? (int?)numPackageQuantity.Value : null;
                material.MinQuantity = (int)numMinQuantity.Value;
                material.Price = numPrice.Value;
                material.Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim();

                bool success;

                if (isEditMode)
                {
                    success = dbHelper.UpdateMaterial(material);
                    MessageBox.Show("Материал успешно обновлен!",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    success = dbHelper.AddMaterial(material);
                    MessageBox.Show("Материал успешно добавлен!",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                if (success)
                {
                    MaterialSaved?.Invoke(this, EventArgs.Empty);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ApplyStyles()
        {
            this.BackColor = Color.FromArgb(241, 243, 224); // #F1F3E0
            this.Font = new Font("Comic Sans MS", 9);

            // Стилизация кнопок
            btnSave.BackColor = Color.FromArgb(161, 188, 152); // #A1BC98
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;

            btnCancel.BackColor = Color.FromArgb(210, 220, 182); // #D2DCB6
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;

            // Стилизация полей ввода
            foreach (Control control in this.Controls)
            {
                if (control is TextBox)
                {
                    control.BackColor = Color.White;
                }
                else if (control is NumericUpDown)
                {
                    control.BackColor = Color.White;
                }
            }
        }

    }
}