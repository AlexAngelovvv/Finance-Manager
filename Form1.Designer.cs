namespace Course_work
{
    partial class mainForm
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
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.expensesBtn = new System.Windows.Forms.Button();
            this.incomeBtn = new System.Windows.Forms.Button();
            this.pnlTitle = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.dashboardDvg = new System.Windows.Forms.DataGridView();
            this.tableCombo = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.incomeMonthly = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.expenseMonthly = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.exitBtn = new System.Windows.Forms.Button();
            this.pnlButtons.SuspendLayout();
            this.pnlTitle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dashboardDvg)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlButtons
            // 
            this.pnlButtons.BackColor = System.Drawing.SystemColors.ControlLight;
            this.pnlButtons.Controls.Add(this.exitBtn);
            this.pnlButtons.Controls.Add(this.expensesBtn);
            this.pnlButtons.Controls.Add(this.incomeBtn);
            this.pnlButtons.Controls.Add(this.pnlTitle);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlButtons.Location = new System.Drawing.Point(0, 0);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(878, 190);
            this.pnlButtons.TabIndex = 0;
            // 
            // expensesBtn
            // 
            this.expensesBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.expensesBtn.Location = new System.Drawing.Point(331, 109);
            this.expensesBtn.MaximumSize = new System.Drawing.Size(216, 46);
            this.expensesBtn.MinimumSize = new System.Drawing.Size(216, 46);
            this.expensesBtn.Name = "expensesBtn";
            this.expensesBtn.Size = new System.Drawing.Size(216, 46);
            this.expensesBtn.TabIndex = 3;
            this.expensesBtn.Text = "Разходи";
            this.expensesBtn.UseVisualStyleBackColor = true;
            this.expensesBtn.Click += new System.EventHandler(this.button3_Click);
            // 
            // incomeBtn
            // 
            this.incomeBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.incomeBtn.Location = new System.Drawing.Point(92, 109);
            this.incomeBtn.MaximumSize = new System.Drawing.Size(216, 46);
            this.incomeBtn.MinimumSize = new System.Drawing.Size(216, 46);
            this.incomeBtn.Name = "incomeBtn";
            this.incomeBtn.Size = new System.Drawing.Size(216, 46);
            this.incomeBtn.TabIndex = 2;
            this.incomeBtn.Text = "Приходи";
            this.incomeBtn.UseVisualStyleBackColor = true;
            this.incomeBtn.Click += new System.EventHandler(this.button2_Click);
            // 
            // pnlTitle
            // 
            this.pnlTitle.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.pnlTitle.Controls.Add(this.label1);
            this.pnlTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitle.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlTitle.Location = new System.Drawing.Point(0, 0);
            this.pnlTitle.Name = "pnlTitle";
            this.pnlTitle.Size = new System.Drawing.Size(878, 83);
            this.pnlTitle.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(231, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(416, 46);
            this.label1.TabIndex = 0;
            this.label1.Text = "Финансов Мениджър";
            // 
            // dashboardDvg
            // 
            this.dashboardDvg.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dashboardDvg.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllHeaders;
            this.dashboardDvg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dashboardDvg.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dashboardDvg.Location = new System.Drawing.Point(0, 527);
            this.dashboardDvg.Name = "dashboardDvg";
            this.dashboardDvg.ReadOnly = true;
            this.dashboardDvg.RowHeadersWidth = 62;
            this.dashboardDvg.RowTemplate.Height = 28;
            this.dashboardDvg.Size = new System.Drawing.Size(878, 347);
            this.dashboardDvg.TabIndex = 1;
            // 
            // tableCombo
            // 
            this.tableCombo.FormattingEnabled = true;
            this.tableCombo.Items.AddRange(new object[] {
            "Приходи",
            "Разходи"});
            this.tableCombo.Location = new System.Drawing.Point(17, 457);
            this.tableCombo.Name = "tableCombo";
            this.tableCombo.Size = new System.Drawing.Size(121, 28);
            this.tableCombo.TabIndex = 2;
            this.tableCombo.Text = "Приходи";
            this.tableCombo.SelectedIndexChanged += new System.EventHandler(this.tableCombo_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(12, 429);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(193, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "Изберете таблица:";
            // 
            // incomeMonthly
            // 
            this.incomeMonthly.AutoSize = true;
            this.incomeMonthly.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.incomeMonthly.Location = new System.Drawing.Point(163, 71);
            this.incomeMonthly.Name = "incomeMonthly";
            this.incomeMonthly.Size = new System.Drawing.Size(0, 30);
            this.incomeMonthly.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(13, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(301, 30);
            this.label3.TabIndex = 5;
            this.label3.Text = "Приходи за този месец:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(15, 130);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(297, 30);
            this.label4.TabIndex = 6;
            this.label4.Text = "Разходи за този месец:";
            // 
            // expenseMonthly
            // 
            this.expenseMonthly.AutoSize = true;
            this.expenseMonthly.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.expenseMonthly.Location = new System.Drawing.Point(163, 183);
            this.expenseMonthly.Name = "expenseMonthly";
            this.expenseMonthly.Size = new System.Drawing.Size(0, 30);
            this.expenseMonthly.TabIndex = 7;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.expenseMonthly);
            this.groupBox1.Controls.Add(this.incomeMonthly);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Location = new System.Drawing.Point(493, 241);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(339, 235);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Статистика";
            // 
            // exitBtn
            // 
            this.exitBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.exitBtn.Location = new System.Drawing.Point(570, 109);
            this.exitBtn.MaximumSize = new System.Drawing.Size(216, 46);
            this.exitBtn.MinimumSize = new System.Drawing.Size(216, 46);
            this.exitBtn.Name = "exitBtn";
            this.exitBtn.Size = new System.Drawing.Size(216, 46);
            this.exitBtn.TabIndex = 4;
            this.exitBtn.Text = "Изход";
            this.exitBtn.UseVisualStyleBackColor = true;
            this.exitBtn.Click += new System.EventHandler(this.exitBtn_Click);
            // 
            // mainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(878, 874);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tableCombo);
            this.Controls.Add(this.dashboardDvg);
            this.Controls.Add(this.pnlButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "mainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Финансов Мениджър";
            this.Load += new System.EventHandler(this.mainForm_Load);
            this.pnlButtons.ResumeLayout(false);
            this.pnlTitle.ResumeLayout(false);
            this.pnlTitle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dashboardDvg)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Panel pnlTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button expensesBtn;
        private System.Windows.Forms.Button incomeBtn;
        private System.Windows.Forms.DataGridView dashboardDvg;
        private System.Windows.Forms.ComboBox tableCombo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label incomeMonthly;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label expenseMonthly;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button exitBtn;
    }
}

