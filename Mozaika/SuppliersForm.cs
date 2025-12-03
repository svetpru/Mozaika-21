using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MaterialInventoryApp
{
    public partial class SuppliersForm : Form
    {
        private DatabaseHelper dbHelper;
        private Material selectedMaterial;
        private List<MaterialSupplier> materialSuppliers;

        public SuppliersForm(DatabaseHelper dbHelper, Material material = null)
        {
            InitializeComponent();
            this.dbHelper = dbHelper;
            this.selectedMaterial = material;

            InitializeForm();
            ApplyStyles();
            LoadMaterialSuppliers();
        }

        private void InitializeForm()
        {
            if (selectedMaterial != null)
            {
                this.Text = $"Поставщики материала: {selectedMaterial.Name}";
                lblTitle.Text = $"Поставщики материала: {selectedMaterial.Name}";
                lblMaterialInfo.Text = $"{selectedMaterial.Type ?? "Материал"}: {selectedMaterial.Name} ({selectedMaterial.Unit})";
            }
            else
            {
                this.Text = "Все поставщики материалов";
                lblTitle.Text = "Все поставщики материалов";
                lblMaterialInfo.Text = "Все материалы";
            }
        }

        private void LoadMaterialSuppliers()
        {
            try
            {
                if (selectedMaterial != null)
                {
                    // Получаем поставщиков для конкретного материала
                    materialSuppliers = dbHelper.GetSuppliersForMaterial(selectedMaterial.Id);
                }
                else
                {
                    // Получаем всех поставщиков всех материалов
                    materialSuppliers = dbHelper.GetAllMaterialSuppliers();
                }

                RefreshSupplierList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshSupplierList()
        {
            dataGridViewSuppliers.Rows.Clear();

            if (materialSuppliers == null || materialSuppliers.Count == 0)
            {
                lblStatus.Text = "Поставщики не найдены";
                return;
            }

            foreach (var supplier in materialSuppliers)
            {
                dataGridViewSuppliers.Rows.Add(
                    supplier.SupplierName,
                    supplier.StartDate?.ToString("dd.MM.yyyy") ?? "Не указана",
                    supplier.SupplyPrice.ToString("N2"),
                    supplier.MinOrder,
                    supplier.MaterialName
                );
            }

            lblStatus.Text = $"Найдено поставщиков: {materialSuppliers.Count}";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (selectedMaterial == null)
            {
                MessageBox.Show("Выберите материал для расчета",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var calcForm = new CalculationForm(dbHelper, selectedMaterial);
            calcForm.ShowDialog();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMaterialSuppliers();
        }

        private void ApplyStyles()
        {
            this.BackColor = Color.FromArgb(241, 243, 224); // #F1F3E0
            this.Font = new Font("Comic Sans MS", 9);

            panelHeader.BackColor = Color.FromArgb(210, 220, 182); // #D2DCB6
            panelButtons.BackColor = Color.FromArgb(210, 220, 182);

            dataGridViewSuppliers.BackgroundColor = Color.FromArgb(241, 243, 224);
            dataGridViewSuppliers.RowHeadersVisible = false;
            dataGridViewSuppliers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewSuppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewSuppliers.DefaultCellStyle.Font = new Font("Comic Sans MS", 9);
            dataGridViewSuppliers.ColumnHeadersDefaultCellStyle.Font = new Font("Comic Sans MS", 10, FontStyle.Bold);

            // Стилизация кнопок
            foreach (Control control in panelButtons.Controls)
            {
                if (control is Button button)
                {
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 0;
                    button.Font = new Font("Comic Sans MS", 10);

                    if (button == btnCalculate)
                    {
                        button.BackColor = Color.FromArgb(161, 188, 152); // #A1BC98
                        button.ForeColor = Color.White;
                        button.Font = new Font("Comic Sans MS", 10, FontStyle.Bold);
                    }
                    else
                    {
                        button.BackColor = Color.FromArgb(210, 220, 182);
                    }
                }
            }

            lblTitle.Font = new Font("Comic Sans MS", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(119, 135, 115); // #778873

            lblMaterialInfo.Font = new Font("Comic Sans MS", 11, FontStyle.Regular);
            lblMaterialInfo.ForeColor = Color.FromArgb(80, 100, 80);
        }
    }
}