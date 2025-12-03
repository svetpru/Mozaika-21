namespace MaterialInventoryApp
{
    partial class CalculationForm : Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            panelMain = new Panel();
            txtDetails = new TextBox();
            lblDetails = new Label();
            txtParam2 = new TextBox();
            lblParam2 = new Label();
            txtParam1 = new TextBox();
            lblParam1 = new Label();
            txtRawMaterial = new TextBox();
            lblRawMaterial = new Label();
            cmbProductType = new ComboBox();
            lblProductType = new Label();
            lblMaterial = new Label();
            panelButtons = new Panel();
            btnClose = new Button();
            btnCalculate = new Button();
            lblResult = new Label();
            panelMain.SuspendLayout();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Comic Sans MS", 16F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(119, 135, 115);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(210, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Расчет продукции";
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(210, 220, 182);
            panelMain.BorderStyle = BorderStyle.FixedSingle;
            panelMain.Controls.Add(txtDetails);
            panelMain.Controls.Add(lblDetails);
            panelMain.Controls.Add(txtParam2);
            panelMain.Controls.Add(lblParam2);
            panelMain.Controls.Add(txtParam1);
            panelMain.Controls.Add(lblParam1);
            panelMain.Controls.Add(txtRawMaterial);
            panelMain.Controls.Add(lblRawMaterial);
            panelMain.Controls.Add(cmbProductType);
            panelMain.Controls.Add(lblProductType);
            panelMain.Controls.Add(lblMaterial);
            panelMain.Location = new Point(20, 80);
            panelMain.Margin = new Padding(4);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(800, 400);
            panelMain.TabIndex = 1;
            // 
            // txtDetails
            // 
            txtDetails.AcceptsReturn = true;
            txtDetails.BackColor = Color.White;
            txtDetails.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtDetails.Location = new Point(20, 230);
            txtDetails.Margin = new Padding(4);
            txtDetails.Multiline = true;
            txtDetails.Name = "txtDetails";
            txtDetails.ReadOnly = true;
            txtDetails.ScrollBars = ScrollBars.Vertical;
            txtDetails.Size = new Size(750, 150);
            txtDetails.TabIndex = 10;
            // 
            // lblDetails
            // 
            lblDetails.AutoSize = true;
            lblDetails.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblDetails.Location = new Point(20, 200);
            lblDetails.Margin = new Padding(4, 0, 4, 0);
            lblDetails.Name = "lblDetails";
            lblDetails.Size = new Size(118, 19);
            lblDetails.TabIndex = 9;
            lblDetails.Text = "Детали расчета:";
            // 
            // txtParam2
            // 
            txtParam2.BackColor = Color.White;
            txtParam2.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtParam2.Location = new Point(600, 150);
            txtParam2.Margin = new Padding(4);
            txtParam2.Name = "txtParam2";
            txtParam2.Size = new Size(170, 26);
            txtParam2.TabIndex = 8;
            txtParam2.Text = "1,0";
            // 
            // lblParam2
            // 
            lblParam2.AutoSize = true;
            lblParam2.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblParam2.Location = new Point(450, 153);
            lblParam2.Margin = new Padding(4, 0, 4, 0);
            lblParam2.Name = "lblParam2";
            lblParam2.Size = new Size(98, 19);
            lblParam2.TabIndex = 7;
            lblParam2.Text = "Параметр 2:*";
            // 
            // txtParam1
            // 
            txtParam1.BackColor = Color.White;
            txtParam1.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtParam1.Location = new Point(250, 150);
            txtParam1.Margin = new Padding(4);
            txtParam1.Name = "txtParam1";
            txtParam1.Size = new Size(170, 26);
            txtParam1.TabIndex = 6;
            txtParam1.Text = "1,0";
            // 
            // lblParam1
            // 
            lblParam1.AutoSize = true;
            lblParam1.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblParam1.Location = new Point(100, 153);
            lblParam1.Margin = new Padding(4, 0, 4, 0);
            lblParam1.Name = "lblParam1";
            lblParam1.Size = new Size(95, 19);
            lblParam1.TabIndex = 5;
            lblParam1.Text = "Параметр 1:*";
            // 
            // txtRawMaterial
            // 
            txtRawMaterial.BackColor = Color.White;
            txtRawMaterial.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtRawMaterial.Location = new Point(250, 100);
            txtRawMaterial.Margin = new Padding(4);
            txtRawMaterial.Name = "txtRawMaterial";
            txtRawMaterial.Size = new Size(170, 26);
            txtRawMaterial.TabIndex = 4;
            txtRawMaterial.Text = "100";
            // 
            // lblRawMaterial
            // 
            lblRawMaterial.AutoSize = true;
            lblRawMaterial.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblRawMaterial.Location = new Point(20, 103);
            lblRawMaterial.Margin = new Padding(4, 0, 4, 0);
            lblRawMaterial.Name = "lblRawMaterial";
            lblRawMaterial.Size = new Size(174, 19);
            lblRawMaterial.TabIndex = 3;
            lblRawMaterial.Text = "Количество сырья (ед.):*";
            // 
            // cmbProductType
            // 
            cmbProductType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProductType.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            cmbProductType.FormattingEnabled = true;
            cmbProductType.Items.AddRange(new object[] { "Украшения", "Сувениры", "Строительные материалы" });
            cmbProductType.Location = new Point(200, 50);
            cmbProductType.Margin = new Padding(4);
            cmbProductType.Name = "cmbProductType";
            cmbProductType.Size = new Size(300, 26);
            cmbProductType.TabIndex = 2;
            // 
            // lblProductType
            // 
            lblProductType.AutoSize = true;
            lblProductType.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblProductType.Location = new Point(20, 53);
            lblProductType.Margin = new Padding(4, 0, 4, 0);
            lblProductType.Name = "lblProductType";
            lblProductType.Size = new Size(124, 19);
            lblProductType.TabIndex = 1;
            lblProductType.Text = "Тип продукции:*";
            // 
            // lblMaterial
            // 
            lblMaterial.AutoSize = true;
            lblMaterial.Font = new Font("Comic Sans MS", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblMaterial.ForeColor = Color.FromArgb(80, 100, 80);
            lblMaterial.Location = new Point(20, 20);
            lblMaterial.Margin = new Padding(4, 0, 4, 0);
            lblMaterial.Name = "lblMaterial";
            lblMaterial.Size = new Size(83, 19);
            lblMaterial.TabIndex = 0;
            lblMaterial.Text = "Материал:";
            // 
            // panelButtons
            // 
            panelButtons.BackColor = Color.FromArgb(210, 220, 182);
            panelButtons.BorderStyle = BorderStyle.FixedSingle;
            panelButtons.Controls.Add(btnClose);
            panelButtons.Controls.Add(btnCalculate);
            panelButtons.Location = new Point(20, 550);
            panelButtons.Margin = new Padding(4);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(800, 80);
            panelButtons.TabIndex = 2;
            // 
            // btnClose
            // 
            btnClose.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnClose.Location = new Point(650, 15);
            btnClose.Margin = new Padding(4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(120, 45);
            btnClose.TabIndex = 1;
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.Font = new Font("Comic Sans MS", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCalculate.Location = new Point(30, 15);
            btnCalculate.Margin = new Padding(4);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(200, 45);
            btnCalculate.TabIndex = 0;
            btnCalculate.Text = "Рассчитать";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Comic Sans MS", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblResult.Location = new Point(20, 500);
            lblResult.Margin = new Padding(4, 0, 4, 0);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(94, 23);
            lblResult.TabIndex = 3;
            lblResult.Text = "Результат:";
            // 
            // CalculationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 243, 224);
            ClientSize = new Size(850, 660);
            Controls.Add(lblResult);
            Controls.Add(panelButtons);
            Controls.Add(panelMain);
            Controls.Add(lblTitle);
            Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CalculationForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Расчет продукции";
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblMaterial;
        private System.Windows.Forms.Label lblProductType;
        private System.Windows.Forms.ComboBox cmbProductType;
        private System.Windows.Forms.Label lblRawMaterial;
        private System.Windows.Forms.TextBox txtRawMaterial;
        private System.Windows.Forms.Label lblParam1;
        private System.Windows.Forms.TextBox txtParam1;
        private System.Windows.Forms.Label lblParam2;
        private System.Windows.Forms.TextBox txtParam2;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.TextBox txtDetails;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblResult;
    }
}