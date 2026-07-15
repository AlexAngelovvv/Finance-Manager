namespace Course_work
{
    partial class Income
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
            this.exitBtn = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.deleteEntrybtn = new System.Windows.Forms.Button();
            this.addEntryBtn = new System.Windows.Forms.Button();
            this.editEntryBtn = new System.Windows.Forms.Button();
            this.clearBtn = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.incomesCategory = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.incomeDatePicker = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.incomeDescriptionTb = new System.Windows.Forms.TextBox();
            this.incomeAmountTb = new System.Windows.Forms.TextBox();
            this.incomeDvg = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.incomeDvg)).BeginInit();
            this.SuspendLayout();
            // 
            // exitBtn
            // 
            this.exitBtn.Location = new System.Drawing.Point(41, 639);
            this.exitBtn.Name = "exitBtn";
            this.exitBtn.Size = new System.Drawing.Size(155, 68);
            this.exitBtn.TabIndex = 28;
            this.exitBtn.Text = "Изход";
            this.exitBtn.UseVisualStyleBackColor = true;
            this.exitBtn.Click += new System.EventHandler(this.exitBtn_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.deleteEntrybtn);
            this.groupBox1.Controls.Add(this.addEntryBtn);
            this.groupBox1.Controls.Add(this.editEntryBtn);
            this.groupBox1.Controls.Add(this.clearBtn);
            this.groupBox1.Location = new System.Drawing.Point(13, 419);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(400, 192);
            this.groupBox1.TabIndex = 27;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Действия";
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
            this.label5.Location = new System.Drawing.Point(363, 98);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(32, 20);
            this.label5.TabIndex = 26;
            this.label5.Text = "лв.";
            // 
            // incomesCategory
            // 
            this.incomesCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.incomesCategory.FormattingEnabled = true;
            this.incomesCategory.Items.AddRange(new object[] {
            "Заплата",
            "Спестявания",
            "Други"});
            this.incomesCategory.Location = new System.Drawing.Point(47, 276);
            this.incomesCategory.Name = "incomesCategory";
            this.incomesCategory.Size = new System.Drawing.Size(121, 28);
            this.incomesCategory.TabIndex = 25;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(43, 330);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 20);
            this.label4.TabIndex = 24;
            this.label4.Text = "Дата";
            // 
            // incomeDatePicker
            // 
            this.incomeDatePicker.Location = new System.Drawing.Point(47, 367);
            this.incomeDatePicker.Name = "incomeDatePicker";
            this.incomeDatePicker.Size = new System.Drawing.Size(200, 26);
            this.incomeDatePicker.TabIndex = 23;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(43, 240);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 20);
            this.label3.TabIndex = 22;
            this.label3.Text = "Категория";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(43, 148);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(172, 20);
            this.label2.TabIndex = 21;
            this.label2.Text = "Описание на прихода";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(43, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(171, 20);
            this.label1.TabIndex = 20;
            this.label1.Text = "Стойност на прихода";
            // 
            // incomeDescriptionTb
            // 
            this.incomeDescriptionTb.Location = new System.Drawing.Point(47, 186);
            this.incomeDescriptionTb.Name = "incomeDescriptionTb";
            this.incomeDescriptionTb.Size = new System.Drawing.Size(310, 26);
            this.incomeDescriptionTb.TabIndex = 19;
            // 
            // incomeAmountTb
            // 
            this.incomeAmountTb.Location = new System.Drawing.Point(47, 92);
            this.incomeAmountTb.Name = "incomeAmountTb";
            this.incomeAmountTb.Size = new System.Drawing.Size(310, 26);
            this.incomeAmountTb.TabIndex = 18;
            this.incomeAmountTb.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.OnlyNumbers);
            // 
            // incomeDvg
            // 
            this.incomeDvg.AllowUserToAddRows = false;
            this.incomeDvg.AllowUserToDeleteRows = false;
            this.incomeDvg.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.incomeDvg.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllHeaders;
            this.incomeDvg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.incomeDvg.Dock = System.Windows.Forms.DockStyle.Right;
            this.incomeDvg.Location = new System.Drawing.Point(528, 0);
            this.incomeDvg.MultiSelect = false;
            this.incomeDvg.Name = "incomeDvg";
            this.incomeDvg.ReadOnly = true;
            this.incomeDvg.RowHeadersWidth = 62;
            this.incomeDvg.RowTemplate.Height = 28;
            this.incomeDvg.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.incomeDvg.Size = new System.Drawing.Size(650, 719);
            this.incomeDvg.TabIndex = 17;
            this.incomeDvg.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.expenseDvg_CellClick);
            // 
            // Income
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 719);
            this.Controls.Add(this.exitBtn);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.incomesCategory);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.incomeDatePicker);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.incomeDescriptionTb);
            this.Controls.Add(this.incomeAmountTb);
            this.Controls.Add(this.incomeDvg);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Income";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Приходи";
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.incomeDvg)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button exitBtn;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button deleteEntrybtn;
        private System.Windows.Forms.Button addEntryBtn;
        private System.Windows.Forms.Button editEntryBtn;
        private System.Windows.Forms.Button clearBtn;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox incomesCategory;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker incomeDatePicker;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox incomeDescriptionTb;
        private System.Windows.Forms.TextBox incomeAmountTb;
        private System.Windows.Forms.DataGridView incomeDvg;
    }
}