namespace Course_work
{
    partial class Expenses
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
            this.expenseDvg = new System.Windows.Forms.DataGridView();
            this.expenseAmountTb = new System.Windows.Forms.TextBox();
            this.expenseDescriptionTb = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.addEntryBtn = new System.Windows.Forms.Button();
            this.editEntryBtn = new System.Windows.Forms.Button();
            this.expenseDatePicker = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.expensesCategory = new System.Windows.Forms.ComboBox();
            this.clearBtn = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.deleteEntrybtn = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.exitBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.expenseDvg)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // expenseDvg
            // 
            this.expenseDvg.AllowUserToAddRows = false;
            this.expenseDvg.AllowUserToDeleteRows = false;
            this.expenseDvg.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.expenseDvg.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllHeaders;
            this.expenseDvg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.expenseDvg.Dock = System.Windows.Forms.DockStyle.Right;
            this.expenseDvg.Location = new System.Drawing.Point(528, 0);
            this.expenseDvg.MultiSelect = false;
            this.expenseDvg.Name = "expenseDvg";
            this.expenseDvg.ReadOnly = true;
            this.expenseDvg.RowHeadersWidth = 62;
            this.expenseDvg.RowTemplate.Height = 28;
            this.expenseDvg.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.expenseDvg.Size = new System.Drawing.Size(650, 719);
            this.expenseDvg.TabIndex = 0;
            this.expenseDvg.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.expenseDvg_CellClick);
            // 
            // expenseAmountTb
            // 
            this.expenseAmountTb.Location = new System.Drawing.Point(60, 92);
            this.expenseAmountTb.Name = "expenseAmountTb";
            this.expenseAmountTb.Size = new System.Drawing.Size(310, 26);
            this.expenseAmountTb.TabIndex = 1;
            this.expenseAmountTb.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.OnlyNumbers);
            // 
            // expenseDescriptionTb
            // 
            this.expenseDescriptionTb.Location = new System.Drawing.Point(60, 186);
            this.expenseDescriptionTb.Name = "expenseDescriptionTb";
            this.expenseDescriptionTb.Size = new System.Drawing.Size(310, 26);
            this.expenseDescriptionTb.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(56, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(170, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Стойност на разхода";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(56, 148);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(171, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "Описание на разхода";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(56, 240);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 20);
            this.label3.TabIndex = 6;
            this.label3.Text = "Категория";
            // 
            // addEntryBtn
            // 
            this.addEntryBtn.Location = new System.Drawing.Point(28, 25);
            this.addEntryBtn.Name = "addEntryBtn";
            this.addEntryBtn.Size = new System.Drawing.Size(155, 68);
            this.addEntryBtn.TabIndex = 7;
            this.addEntryBtn.Text = "Добави";
            this.addEntryBtn.UseVisualStyleBackColor = true;
            this.addEntryBtn.Click += new System.EventHandler(this.addEntryBtn_Click);
            // 
            // editEntryBtn
            // 
            this.editEntryBtn.Location = new System.Drawing.Point(28, 99);
            this.editEntryBtn.Name = "editEntryBtn";
            this.editEntryBtn.Size = new System.Drawing.Size(155, 68);
            this.editEntryBtn.TabIndex = 8;
            this.editEntryBtn.Text = "Промени";
            this.editEntryBtn.UseVisualStyleBackColor = true;
            this.editEntryBtn.Click += new System.EventHandler(this.editEntryBtn_Click);
            // 
            // expenseDatePicker
            // 
            this.expenseDatePicker.Location = new System.Drawing.Point(60, 367);
            this.expenseDatePicker.Name = "expenseDatePicker";
            this.expenseDatePicker.Size = new System.Drawing.Size(200, 26);
            this.expenseDatePicker.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(56, 330);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 20);
            this.label4.TabIndex = 10;
            this.label4.Text = "Дата";
            // 
            // expensesCategory
            // 
            this.expensesCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.expensesCategory.FormattingEnabled = true;
            this.expensesCategory.Items.AddRange(new object[] {
            "Нужди",
            "Желания"});
            this.expensesCategory.Location = new System.Drawing.Point(60, 276);
            this.expensesCategory.Name = "expensesCategory";
            this.expensesCategory.Size = new System.Drawing.Size(121, 28);
            this.expensesCategory.TabIndex = 11;
            // 
            // clearBtn
            // 
            this.clearBtn.Location = new System.Drawing.Point(221, 99);
            this.clearBtn.Name = "clearBtn";
            this.clearBtn.Size = new System.Drawing.Size(155, 68);
            this.clearBtn.TabIndex = 12;
            this.clearBtn.Text = "Изчисти полетата";
            this.clearBtn.UseVisualStyleBackColor = true;
            this.clearBtn.Click += new System.EventHandler(this.clearBtn_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(376, 98);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(32, 20);
            this.label5.TabIndex = 13;
            this.label5.Text = "лв.";
            // 
            // deleteEntrybtn
            // 
            this.deleteEntrybtn.Location = new System.Drawing.Point(221, 25);
            this.deleteEntrybtn.Name = "deleteEntrybtn";
            this.deleteEntrybtn.Size = new System.Drawing.Size(155, 68);
            this.deleteEntrybtn.TabIndex = 14;
            this.deleteEntrybtn.Text = "Изтрий запис";
            this.deleteEntrybtn.UseVisualStyleBackColor = true;
            this.deleteEntrybtn.Click += new System.EventHandler(this.deleteEntrybtn_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.deleteEntrybtn);
            this.groupBox1.Controls.Add(this.addEntryBtn);
            this.groupBox1.Controls.Add(this.editEntryBtn);
            this.groupBox1.Controls.Add(this.clearBtn);
            this.groupBox1.Location = new System.Drawing.Point(26, 419);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(400, 192);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Действия";
            // 
            // exitBtn
            // 
            this.exitBtn.Location = new System.Drawing.Point(54, 639);
            this.exitBtn.Name = "exitBtn";
            this.exitBtn.Size = new System.Drawing.Size(155, 68);
            this.exitBtn.TabIndex = 16;
            this.exitBtn.Text = "Изход";
            this.exitBtn.UseVisualStyleBackColor = true;
            this.exitBtn.Click += new System.EventHandler(this.exitBtn_Click);
            // 
            // Expenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 719);
            this.Controls.Add(this.exitBtn);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.expensesCategory);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.expenseDatePicker);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.expenseDescriptionTb);
            this.Controls.Add(this.expenseAmountTb);
            this.Controls.Add(this.expenseDvg);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Expenses";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Разходи";
            ((System.ComponentModel.ISupportInitialize)(this.expenseDvg)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView expenseDvg;
        private System.Windows.Forms.TextBox expenseAmountTb;
        private System.Windows.Forms.TextBox expenseDescriptionTb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button addEntryBtn;
        private System.Windows.Forms.Button editEntryBtn;
        private System.Windows.Forms.DateTimePicker expenseDatePicker;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox expensesCategory;
        private System.Windows.Forms.Button clearBtn;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button deleteEntrybtn;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button exitBtn;
    }
}