namespace MaterialInventoryApp
{
    partial class MainForm : Form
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
            btnAddMaterial = new Button();
            materialPanel = new FlowLayoutPanel();
            panel1 = new Panel();
            btnRefresh = new Button();
            statusStrip = new StatusStrip();
            toolStripStatusLabel = new ToolStripStatusLabel();
            panel1.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Comic Sans MS", 16F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(119, 135, 115);
            lblTitle.Location = new Point(20, 32);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(198, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Учет материалов";
            // 
            // btnAddMaterial
            // 
            btnAddMaterial.BackColor = Color.FromArgb(161, 188, 152);
            btnAddMaterial.FlatAppearance.BorderSize = 0;
            btnAddMaterial.FlatStyle = FlatStyle.Flat;
            btnAddMaterial.Font = new Font("Comic Sans MS", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAddMaterial.ForeColor = Color.White;
            btnAddMaterial.Location = new Point(27, 85);
            btnAddMaterial.Margin = new Padding(4);
            btnAddMaterial.Name = "btnAddMaterial";
            btnAddMaterial.Size = new Size(267, 49);
            btnAddMaterial.TabIndex = 1;
            btnAddMaterial.Text = "Добавить материал";
            btnAddMaterial.UseVisualStyleBackColor = false;
            btnAddMaterial.Click += btnAddMaterial_Click;
            // 
            // materialPanel
            // 
            materialPanel.AutoScroll = true;
            materialPanel.BackColor = Color.Transparent;
            materialPanel.Dock = DockStyle.Fill;
            materialPanel.FlowDirection = FlowDirection.TopDown;
            materialPanel.Location = new Point(0, 0);
            materialPanel.Margin = new Padding(4);
            materialPanel.Name = "materialPanel";
            materialPanel.Padding = new Padding(20, 0, 20, 0);
            materialPanel.Size = new Size(1007, 582);
            materialPanel.TabIndex = 2;
            materialPanel.WrapContents = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(materialPanel);
            panel1.Location = new Point(20, 142);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1007, 582);
            panel1.TabIndex = 3;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(210, 220, 182);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnRefresh.Location = new Point(302, 85);
            btnRefresh.Margin = new Padding(4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(200, 49);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel });
            statusStrip.Location = new Point(0, 727);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(1, 0, 19, 0);
            statusStrip.Size = new Size(1049, 22);
            statusStrip.TabIndex = 5;
            statusStrip.Text = "statusStrip1";
            // 
            // toolStripStatusLabel
            // 
            toolStripStatusLabel.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            toolStripStatusLabel.Name = "toolStripStatusLabel";
            toolStripStatusLabel.Size = new Size(128, 17);
            toolStripStatusLabel.Text = "Всего материалов: 0";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 243, 224);
            ClientSize = new Size(1049, 749);
            Controls.Add(statusStrip);
            Controls.Add(btnRefresh);
            Controls.Add(panel1);
            Controls.Add(btnAddMaterial);
            Controls.Add(lblTitle);
            Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4);
            MinimumSize = new Size(1065, 726);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Учет материалов - Главная";
            Load += MainForm_Load;
            panel1.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnAddMaterial;
        private System.Windows.Forms.FlowLayoutPanel materialPanel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
    }
}