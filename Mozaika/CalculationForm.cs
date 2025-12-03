using System;
using System.Drawing;
using System.Windows.Forms;

namespace MaterialInventoryApp
{
    public partial class CalculationForm : Form
    {
        private DatabaseHelper dbHelper;
        private Material selectedMaterial;

        public CalculationForm(DatabaseHelper dbHelper, Material material)
        {
            InitializeComponent();
            this.dbHelper = dbHelper;
            this.selectedMaterial = material;

            InitializeForm();
            ApplyStyles();
        }

        private void InitializeForm()
        {
            if (selectedMaterial != null)
            {
                lblMaterial.Text = $"Материал: {selectedMaterial.Name} ({selectedMaterial.Unit})";
                cmbProductType.SelectedIndex = -1;
            }
        }

        private bool ValidateInput()
        {
            // Проверка количества сырья
            if (!int.TryParse(txtRawMaterial.Text, out int rawMaterial) || rawMaterial <= 0)
            {
                MessageBox.Show("Введите корректное количество сырья (целое положительное число)",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtRawMaterial.Focus();
                return false;
            }

            // Проверка параметра 1
            if (!double.TryParse(txtParam1.Text, out double param1) || param1 <= 0)
            {
                MessageBox.Show("Параметр 1 должен быть положительным вещественным числом",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtParam1.Focus();
                return false;
            }

            // Проверка параметра 2
            if (!double.TryParse(txtParam2.Text, out double param2) || param2 <= 0)
            {
                MessageBox.Show("Параметр 2 должен быть положительным вещественным числом",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtParam2.Focus();
                return false;
            }

            // Проверка типа продукции
            if (cmbProductType.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите тип продукции",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbProductType.Focus();
                return false;
            }

            return true;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                // Получаем введенные значения
                int productTypeId = cmbProductType.SelectedIndex + 1; // 1, 2, 3
                int materialTypeId = selectedMaterial?.Id ?? 1;
                int rawMaterial = int.Parse(txtRawMaterial.Text);
                double param1 = double.Parse(txtParam1.Text);
                double param2 = double.Parse(txtParam2.Text);

                // Вызываем метод расчета
                int result = ProductionCalculator.CalculateProductQuantity(
                    productTypeId,
                    materialTypeId,
                    rawMaterial,
                    param1,
                    param2,
                    GetProductTypeCoefficient(productTypeId),
                    GetMaterialLossPercentage(materialTypeId)
                );

                if (result == -1)
                {
                    MessageBox.Show("Ошибка в расчетах: проверьте введенные данные",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lblResult.Text = $"Результат: {result} единиц продукции";
                    lblResult.ForeColor = Color.Green;

                    // Показываем детали расчета
                    ShowCalculationDetails(productTypeId, materialTypeId, rawMaterial, param1, param2, result);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка расчета: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private double GetProductTypeCoefficient(int productTypeId)
        {
            // Коэффициенты для разных типов продукции
            switch (productTypeId)
            {
                case 1: return 1.2;  // Украшения
                case 2: return 1.5;  // Сувениры
                case 3: return 0.8;  // Строительные материалы
                default: return 1.0;
            }
        }

        private double GetMaterialLossPercentage(int materialTypeId)
        {
            // Процент потерь для разных типов материалов
            switch (materialTypeId)
            {
                case 1: return 5.0;   // Серебро - 5% потерь
                case 2: return 3.0;   // Талькохлорит - 3%
                case 3: return 2.0;   // Штырьки - 2%
                case 4: return 10.0;  // Глина - 10%
                case 5: return 1.0;   // Втирка - 1%
                default: return 5.0;
            }
        }

        private void ShowCalculationDetails(int productTypeId, int materialTypeId, int rawMaterial,
                                          double param1, double param2, int result)
        {
            double coefficient = GetProductTypeCoefficient(productTypeId);
            double lossPercentage = GetMaterialLossPercentage(materialTypeId);

            string details = "Детали расчета:" + Environment.NewLine + Environment.NewLine +
                           $"Тип продукции: {cmbProductType.SelectedItem}" + Environment.NewLine +
                           $"Материал: {selectedMaterial?.Name}" + Environment.NewLine +
                           $"Количество сырья: {rawMaterial} {selectedMaterial?.Unit}" + Environment.NewLine +
                           $"Параметр 1: {param1}" + Environment.NewLine +
                           $"Параметр 2: {param2}" + Environment.NewLine +
                           $"Коэффициент типа продукции: {coefficient}" + Environment.NewLine +
                           $"Потери материала: {lossPercentage}%" + Environment.NewLine + Environment.NewLine +
                           $"Результат: {result} единиц продукции";

            txtDetails.Text = details;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ApplyStyles()
        {
            this.BackColor = Color.FromArgb(241, 243, 224);
            this.Font = new Font("Comic Sans MS", 9);

            panelMain.BackColor = Color.FromArgb(210, 220, 182);
            panelButtons.BackColor = Color.FromArgb(210, 220, 182);

            btnCalculate.BackColor = Color.FromArgb(161, 188, 152);
            btnCalculate.ForeColor = Color.White;
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.FlatAppearance.BorderSize = 0;
            btnCalculate.Font = new Font("Comic Sans MS", 10, FontStyle.Bold);

            btnClose.BackColor = Color.FromArgb(210, 220, 182);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;

            lblTitle.Font = new Font("Comic Sans MS", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(119, 135, 115);

            lblResult.Font = new Font("Comic Sans MS", 12, FontStyle.Bold);
        }
    }
}