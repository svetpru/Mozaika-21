namespace MaterialInventoryApp
{
    partial class MaterialEditForm : Form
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
            lblName = new Label();
            txtName = new TextBox();
            lblType = new Label();
            txtType = new TextBox();
            lblStockQuantity = new Label();
            numStockQuantity = new NumericUpDown();
            lblUnit = new Label();
            txtUnit = new TextBox();
            lblPackageQuantity = new Label();
            numPackageQuantity = new NumericUpDown();
            lblMinQuantity = new Label();
            numMinQuantity = new NumericUpDown();
            lblPrice = new Label();
            numPrice = new NumericUpDown();
            lblDescription = new Label();
            txtDescription = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            panel1 = new Panel();
            lblTitle = new Label();
            panel2 = new Panel();
            panel3 = new Panel();
            ((System.ComponentModel.ISupportInitialize)numStockQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPackageQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMinQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblName.Location = new Point(13, 20);
            lblName.Margin = new Padding(4, 0, 4, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(119, 19);
            lblName.TabIndex = 0;
            lblName.Text = "Наименование:*";
            // 
            // txtName
            // 
            txtName.BackColor = Color.White;
            txtName.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtName.Location = new Point(173, 17);
            txtName.Margin = new Padding(4);
            txtName.Name = "txtName";
            txtName.Size = new Size(533, 26);
            txtName.TabIndex = 1;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblType.Location = new Point(13, 65);
            lblType.Margin = new Padding(4, 0, 4, 0);
            lblType.Name = "lblType";
            lblType.Size = new Size(41, 19);
            lblType.TabIndex = 2;
            lblType.Text = "Тип:";
            // 
            // txtType
            // 
            txtType.BackColor = Color.White;
            txtType.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtType.Location = new Point(173, 62);
            txtType.Margin = new Padding(4);
            txtType.Name = "txtType";
            txtType.Size = new Size(533, 26);
            txtType.TabIndex = 3;
            // 
            // lblStockQuantity
            // 
            lblStockQuantity.AutoSize = true;
            lblStockQuantity.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblStockQuantity.Location = new Point(13, 110);
            lblStockQuantity.Margin = new Padding(4, 0, 4, 0);
            lblStockQuantity.Name = "lblStockQuantity";
            lblStockQuantity.Size = new Size(167, 19);
            lblStockQuantity.TabIndex = 4;
            lblStockQuantity.Text = "Количество на складе:*";
            // 
            // numStockQuantity
            // 
            numStockQuantity.BackColor = Color.White;
            numStockQuantity.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            numStockQuantity.Location = new Point(222, 108);
            numStockQuantity.Margin = new Padding(4);
            numStockQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numStockQuantity.Name = "numStockQuantity";
            numStockQuantity.Size = new Size(180, 26);
            numStockQuantity.TabIndex = 5;
            // 
            // lblUnit
            // 
            lblUnit.AutoSize = true;
            lblUnit.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblUnit.Location = new Point(410, 110);
            lblUnit.Margin = new Padding(4, 0, 4, 0);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(154, 19);
            lblUnit.TabIndex = 6;
            lblUnit.Text = "Единица измерения:*";
            // 
            // txtUnit
            // 
            txtUnit.BackColor = Color.White;
            txtUnit.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtUnit.Location = new Point(590, 107);
            txtUnit.Margin = new Padding(4);
            txtUnit.Name = "txtUnit";
            txtUnit.Size = new Size(116, 26);
            txtUnit.TabIndex = 7;
            // 
            // lblPackageQuantity
            // 
            lblPackageQuantity.AutoSize = true;
            lblPackageQuantity.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblPackageQuantity.Location = new Point(13, 155);
            lblPackageQuantity.Margin = new Padding(4, 0, 4, 0);
            lblPackageQuantity.Name = "lblPackageQuantity";
            lblPackageQuantity.Size = new Size(167, 19);
            lblPackageQuantity.TabIndex = 8;
            lblPackageQuantity.Text = "Количество в упаковке:";
            // 
            // numPackageQuantity
            // 
            numPackageQuantity.BackColor = Color.White;
            numPackageQuantity.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            numPackageQuantity.Location = new Point(233, 153);
            numPackageQuantity.Margin = new Padding(4);
            numPackageQuantity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numPackageQuantity.Name = "numPackageQuantity";
            numPackageQuantity.Size = new Size(169, 26);
            numPackageQuantity.TabIndex = 9;
            // 
            // lblMinQuantity
            // 
            lblMinQuantity.AutoSize = true;
            lblMinQuantity.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblMinQuantity.Location = new Point(13, 200);
            lblMinQuantity.Margin = new Padding(4, 0, 4, 0);
            lblMinQuantity.Name = "lblMinQuantity";
            lblMinQuantity.Size = new Size(195, 19);
            lblMinQuantity.TabIndex = 10;
            lblMinQuantity.Text = "Минимальное количество:*";
            // 
            // numMinQuantity
            // 
            numMinQuantity.BackColor = Color.White;
            numMinQuantity.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            numMinQuantity.Location = new Point(233, 198);
            numMinQuantity.Margin = new Padding(4);
            numMinQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numMinQuantity.Name = "numMinQuantity";
            numMinQuantity.Size = new Size(169, 26);
            numMinQuantity.TabIndex = 11;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblPrice.Location = new Point(13, 245);
            lblPrice.Margin = new Padding(4, 0, 4, 0);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(91, 19);
            lblPrice.TabIndex = 12;
            lblPrice.Text = "Цена (руб.):*";
            // 
            // numPrice
            // 
            numPrice.BackColor = Color.White;
            numPrice.DecimalPlaces = 2;
            numPrice.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            numPrice.Location = new Point(145, 243);
            numPrice.Margin = new Padding(4);
            numPrice.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(257, 26);
            numPrice.TabIndex = 13;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblDescription.Location = new Point(13, 290);
            lblDescription.Margin = new Padding(4, 0, 4, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(81, 19);
            lblDescription.TabIndex = 14;
            lblDescription.Text = "Описание:";
            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.White;
            txtDescription.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtDescription.Location = new Point(124, 288);
            txtDescription.Margin = new Padding(4);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(582, 125);
            txtDescription.TabIndex = 15;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(161, 188, 152);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Comic Sans MS", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(448, 19);
            btnSave.Margin = new Padding(4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(133, 49);
            btnSave.TabIndex = 16;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(210, 220, 182);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnCancel.Location = new Point(590, 19);
            btnCancel.Margin = new Padding(4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(133, 49);
            btnCancel.TabIndex = 17;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(210, 220, 182);
            panel1.Controls.Add(lblTitle);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(781, 80);
            panel1.TabIndex = 18;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Comic Sans MS", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(119, 135, 115);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(235, 27);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Добавление материала";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Transparent;
            panel2.Controls.Add(lblName);
            panel2.Controls.Add(txtName);
            panel2.Controls.Add(lblType);
            panel2.Controls.Add(txtType);
            panel2.Controls.Add(lblStockQuantity);
            panel2.Controls.Add(numStockQuantity);
            panel2.Controls.Add(lblUnit);
            panel2.Controls.Add(txtUnit);
            panel2.Controls.Add(lblPackageQuantity);
            panel2.Controls.Add(numPackageQuantity);
            panel2.Controls.Add(lblMinQuantity);
            panel2.Controls.Add(numMinQuantity);
            panel2.Controls.Add(lblPrice);
            panel2.Controls.Add(numPrice);
            panel2.Controls.Add(lblDescription);
            panel2.Controls.Add(txtDescription);
            panel2.Location = new Point(20, 90);
            panel2.Margin = new Padding(4);
            panel2.Name = "panel2";
            panel2.Size = new Size(739, 430);
            panel2.TabIndex = 19;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Transparent;
            panel3.Controls.Add(btnSave);
            panel3.Controls.Add(btnCancel);
            panel3.Location = new Point(20, 530);
            panel3.Margin = new Padding(4);
            panel3.Name = "panel3";
            panel3.Size = new Size(739, 89);
            panel3.TabIndex = 20;
            // 
            // MaterialEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 243, 224);
            ClientSize = new Size(781, 639);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MaterialEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Материал";
            Load += MaterialEditForm_Load;
            ((System.ComponentModel.ISupportInitialize)numStockQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPackageQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMinQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.TextBox txtType;
        private System.Windows.Forms.Label lblStockQuantity;
        private System.Windows.Forms.NumericUpDown numStockQuantity;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.TextBox txtUnit;
        private System.Windows.Forms.Label lblPackageQuantity;
        private System.Windows.Forms.NumericUpDown numPackageQuantity;
        private System.Windows.Forms.Label lblMinQuantity;
        private System.Windows.Forms.NumericUpDown numMinQuantity;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
    }
}