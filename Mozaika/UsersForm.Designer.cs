namespace MaterialInventoryApp
{
    partial class UsersForm : Form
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
            txtPosition = new TextBox();
            lblPosition = new Label();
            txtHealthStatus = new TextBox();
            lblHealthStatus = new Label();
            txtMaritalStatus = new TextBox();
            lblMaritalStatus = new Label();
            txtBankDetails = new TextBox();
            lblBankDetails = new Label();
            txtPassport = new TextBox();
            lblPassport = new Label();
            txtBirthDate = new TextBox();
            lblBirthDate = new Label();
            txtFullName = new TextBox();
            lblFullName = new Label();
            cmbRole = new ComboBox();
            lblRole = new Label();
            txtConfirmPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            panelMain.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Comic Sans MS", 16F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(119, 135, 115);
            lblTitle.Location = new Point(20, 16);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(298, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Добавление пользователя";
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(210, 220, 182);
            panelMain.BorderStyle = BorderStyle.FixedSingle;
            panelMain.Controls.Add(txtPosition);
            panelMain.Controls.Add(lblPosition);
            panelMain.Controls.Add(txtHealthStatus);
            panelMain.Controls.Add(lblHealthStatus);
            panelMain.Controls.Add(txtMaritalStatus);
            panelMain.Controls.Add(lblMaritalStatus);
            panelMain.Controls.Add(txtBankDetails);
            panelMain.Controls.Add(lblBankDetails);
            panelMain.Controls.Add(txtPassport);
            panelMain.Controls.Add(lblPassport);
            panelMain.Controls.Add(txtBirthDate);
            panelMain.Controls.Add(lblBirthDate);
            panelMain.Controls.Add(txtFullName);
            panelMain.Controls.Add(lblFullName);
            panelMain.Controls.Add(cmbRole);
            panelMain.Controls.Add(lblRole);
            panelMain.Controls.Add(txtConfirmPassword);
            panelMain.Controls.Add(lblConfirmPassword);
            panelMain.Controls.Add(txtPassword);
            panelMain.Controls.Add(lblPassword);
            panelMain.Controls.Add(txtUsername);
            panelMain.Controls.Add(lblUsername);
            panelMain.Location = new Point(20, 60);
            panelMain.Margin = new Padding(4);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(800, 470);
            panelMain.TabIndex = 1;
            // 
            // txtPosition
            // 
            txtPosition.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtPosition.Location = new Point(160, 418);
            txtPosition.Margin = new Padding(4);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new Size(600, 24);
            txtPosition.TabIndex = 21;
            // 
            // lblPosition
            // 
            lblPosition.AutoSize = true;
            lblPosition.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblPosition.Location = new Point(20, 421);
            lblPosition.Margin = new Padding(4, 0, 4, 0);
            lblPosition.Name = "lblPosition";
            lblPosition.Size = new Size(88, 19);
            lblPosition.TabIndex = 20;
            lblPosition.Text = "Должность:";
            // 
            // txtHealthStatus
            // 
            txtHealthStatus.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtHealthStatus.Location = new Point(200, 378);
            txtHealthStatus.Margin = new Padding(4);
            txtHealthStatus.Name = "txtHealthStatus";
            txtHealthStatus.Size = new Size(560, 24);
            txtHealthStatus.TabIndex = 19;
            // 
            // lblHealthStatus
            // 
            lblHealthStatus.AutoSize = true;
            lblHealthStatus.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblHealthStatus.Location = new Point(20, 381);
            lblHealthStatus.Margin = new Padding(4, 0, 4, 0);
            lblHealthStatus.Name = "lblHealthStatus";
            lblHealthStatus.Size = new Size(145, 19);
            lblHealthStatus.TabIndex = 18;
            lblHealthStatus.Text = "Состояние здоровья:";
            // 
            // txtMaritalStatus
            // 
            txtMaritalStatus.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtMaritalStatus.Location = new Point(200, 338);
            txtMaritalStatus.Margin = new Padding(4);
            txtMaritalStatus.Name = "txtMaritalStatus";
            txtMaritalStatus.Size = new Size(560, 24);
            txtMaritalStatus.TabIndex = 17;
            // 
            // lblMaritalStatus
            // 
            lblMaritalStatus.AutoSize = true;
            lblMaritalStatus.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblMaritalStatus.Location = new Point(20, 341);
            lblMaritalStatus.Margin = new Padding(4, 0, 4, 0);
            lblMaritalStatus.Name = "lblMaritalStatus";
            lblMaritalStatus.Size = new Size(161, 19);
            lblMaritalStatus.TabIndex = 16;
            lblMaritalStatus.Text = "Семейное положение:";
            // 
            // txtBankDetails
            // 
            txtBankDetails.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtBankDetails.Location = new Point(240, 298);
            txtBankDetails.Margin = new Padding(4);
            txtBankDetails.Name = "txtBankDetails";
            txtBankDetails.Size = new Size(520, 24);
            txtBankDetails.TabIndex = 15;
            // 
            // lblBankDetails
            // 
            lblBankDetails.AutoSize = true;
            lblBankDetails.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblBankDetails.Location = new Point(20, 301);
            lblBankDetails.Margin = new Padding(4, 0, 4, 0);
            lblBankDetails.Name = "lblBankDetails";
            lblBankDetails.Size = new Size(164, 19);
            lblBankDetails.TabIndex = 14;
            lblBankDetails.Text = "Банковские реквизиты:";
            // 
            // txtPassport
            // 
            txtPassport.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtPassport.Location = new Point(120, 258);
            txtPassport.Margin = new Padding(4);
            txtPassport.MaxLength = 10;
            txtPassport.Name = "txtPassport";
            txtPassport.Size = new Size(200, 24);
            txtPassport.TabIndex = 13;
            // 
            // lblPassport
            // 
            lblPassport.AutoSize = true;
            lblPassport.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblPassport.Location = new Point(20, 261);
            lblPassport.Margin = new Padding(4, 0, 4, 0);
            lblPassport.Name = "lblPassport";
            lblPassport.Size = new Size(71, 19);
            lblPassport.TabIndex = 12;
            lblPassport.Text = "Паспорт:";
            // 
            // txtBirthDate
            // 
            txtBirthDate.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtBirthDate.Location = new Point(200, 218);
            txtBirthDate.Margin = new Padding(4);
            txtBirthDate.Name = "txtBirthDate";
            txtBirthDate.PlaceholderText = "ГГГГ-ММ-ДД";
            txtBirthDate.Size = new Size(200, 24);
            txtBirthDate.TabIndex = 11;
            // 
            // lblBirthDate
            // 
            lblBirthDate.AutoSize = true;
            lblBirthDate.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblBirthDate.Location = new Point(20, 221);
            lblBirthDate.Margin = new Padding(4, 0, 4, 0);
            lblBirthDate.Name = "lblBirthDate";
            lblBirthDate.Size = new Size(114, 19);
            lblBirthDate.TabIndex = 10;
            lblBirthDate.Text = "Дата рождения:";
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtFullName.Location = new Point(80, 178);
            txtFullName.Margin = new Padding(4);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(680, 24);
            txtFullName.TabIndex = 9;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblFullName.Location = new Point(20, 181);
            lblFullName.Margin = new Padding(4, 0, 4, 0);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(43, 19);
            lblFullName.TabIndex = 8;
            lblFullName.Text = "ФИО:";
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(80, 138);
            cmbRole.Margin = new Padding(4);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(320, 25);
            cmbRole.TabIndex = 7;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblRole.Location = new Point(20, 141);
            lblRole.Margin = new Padding(4, 0, 4, 0);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(44, 19);
            lblRole.TabIndex = 6;
            lblRole.Text = "Роль:";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtConfirmPassword.Location = new Point(200, 98);
            txtConfirmPassword.Margin = new Padding(4);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '*';
            txtConfirmPassword.Size = new Size(560, 24);
            txtConfirmPassword.TabIndex = 5;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblConfirmPassword.Location = new Point(20, 101);
            lblConfirmPassword.Margin = new Padding(4, 0, 4, 0);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(122, 19);
            lblConfirmPassword.TabIndex = 4;
            lblConfirmPassword.Text = "Подтверждение:";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtPassword.Location = new Point(120, 58);
            txtPassword.Margin = new Padding(4);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(640, 24);
            txtPassword.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblPassword.Location = new Point(20, 61);
            lblPassword.Margin = new Padding(4, 0, 4, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(64, 19);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Пароль:";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtUsername.Location = new Point(120, 20);
            txtUsername.Margin = new Padding(4);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(640, 24);
            txtUsername.TabIndex = 1;
            txtUsername.Visible = false;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblUsername.Location = new Point(20, 22);
            lblUsername.Margin = new Padding(4, 0, 4, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(55, 19);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Логин:";
            lblUsername.Visible = false;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Comic Sans MS", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnSave.Location = new Point(520, 550);
            btnSave.Margin = new Padding(4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(140, 50);
            btnSave.TabIndex = 2;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnCancel.Location = new Point(680, 550);
            btnCancel.Margin = new Padding(4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(140, 50);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // UsersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 243, 224);
            ClientSize = new Size(850, 620);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(panelMain);
            Controls.Add(lblTitle);
            Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UsersForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Пользователь";
            Load += UserForm_Load;
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblBirthDate;
        private System.Windows.Forms.TextBox txtBirthDate;
        private System.Windows.Forms.Label lblPassport;
        private System.Windows.Forms.TextBox txtPassport;
        private System.Windows.Forms.Label lblBankDetails;
        private System.Windows.Forms.TextBox txtBankDetails;
        private System.Windows.Forms.Label lblMaritalStatus;
        private System.Windows.Forms.TextBox txtMaritalStatus;
        private System.Windows.Forms.Label lblHealthStatus;
        private System.Windows.Forms.TextBox txtHealthStatus;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}