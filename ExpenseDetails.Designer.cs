namespace ExpenseTracker
{
    partial class ExpenseDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExpenseDetails));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.dailyExpensesGroup = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.spentMostOnOutputLabel = new System.Windows.Forms.Label();
            this.spentLeastOnOutputLabel = new System.Windows.Forms.Label();
            this.spentMostOnLabel = new System.Windows.Forms.Label();
            this.spentLeastOnLabel = new System.Windows.Forms.Label();
            this.expenseAmount = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.mostExpensiveOutputLabel = new System.Windows.Forms.Label();
            this.mostExpensiveLabel = new System.Windows.Forms.Label();
            this.leastExpensiveOutputLabel = new System.Windows.Forms.Label();
            this.leastExpensiveLabel = new System.Windows.Forms.Label();
            this.closeButton = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.dailyExpensesGroup.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.expenseAmount.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.dailyExpensesGroup, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.expenseAmount, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.closeButton, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 85F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(686, 555);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // dailyExpensesGroup
            // 
            this.dailyExpensesGroup.Controls.Add(this.tableLayoutPanel3);
            this.dailyExpensesGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dailyExpensesGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dailyExpensesGroup.Location = new System.Drawing.Point(20, 302);
            this.dailyExpensesGroup.Margin = new System.Windows.Forms.Padding(20);
            this.dailyExpensesGroup.Name = "dailyExpensesGroup";
            this.dailyExpensesGroup.Size = new System.Drawing.Size(646, 148);
            this.dailyExpensesGroup.TabIndex = 1;
            this.dailyExpensesGroup.TabStop = false;
            this.dailyExpensesGroup.Text = "Combined Daily Expenses";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.spentMostOnOutputLabel, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.spentLeastOnOutputLabel, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.spentMostOnLabel, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.spentLeastOnLabel, 0, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 30);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(640, 115);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // spentMostOnOutputLabel
            // 
            this.spentMostOnOutputLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.spentMostOnOutputLabel.AutoSize = true;
            this.spentMostOnOutputLabel.BackColor = System.Drawing.SystemColors.ControlLight;
            this.spentMostOnOutputLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.spentMostOnOutputLabel.Location = new System.Drawing.Point(323, 70);
            this.spentMostOnOutputLabel.Name = "spentMostOnOutputLabel";
            this.spentMostOnOutputLabel.Size = new System.Drawing.Size(314, 31);
            this.spentMostOnOutputLabel.TabIndex = 6;
            // 
            // spentLeastOnOutputLabel
            // 
            this.spentLeastOnOutputLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.spentLeastOnOutputLabel.AutoSize = true;
            this.spentLeastOnOutputLabel.BackColor = System.Drawing.SystemColors.ControlLight;
            this.spentLeastOnOutputLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.spentLeastOnOutputLabel.Location = new System.Drawing.Point(3, 70);
            this.spentLeastOnOutputLabel.Name = "spentLeastOnOutputLabel";
            this.spentLeastOnOutputLabel.Size = new System.Drawing.Size(314, 31);
            this.spentLeastOnOutputLabel.TabIndex = 5;
            // 
            // spentMostOnLabel
            // 
            this.spentMostOnLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.spentMostOnLabel.AutoSize = true;
            this.spentMostOnLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.spentMostOnLabel.Location = new System.Drawing.Point(323, 28);
            this.spentMostOnLabel.Name = "spentMostOnLabel";
            this.spentMostOnLabel.Size = new System.Drawing.Size(230, 29);
            this.spentMostOnLabel.TabIndex = 4;
            this.spentMostOnLabel.Text = "Spent the most on:";
            // 
            // spentLeastOnLabel
            // 
            this.spentLeastOnLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.spentLeastOnLabel.AutoSize = true;
            this.spentLeastOnLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.spentLeastOnLabel.Location = new System.Drawing.Point(3, 28);
            this.spentLeastOnLabel.Name = "spentLeastOnLabel";
            this.spentLeastOnLabel.Size = new System.Drawing.Size(230, 29);
            this.spentLeastOnLabel.TabIndex = 3;
            this.spentLeastOnLabel.Text = "Spent the least on:";
            // 
            // expenseAmount
            // 
            this.expenseAmount.Controls.Add(this.tableLayoutPanel2);
            this.expenseAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.expenseAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.expenseAmount.Location = new System.Drawing.Point(20, 20);
            this.expenseAmount.Margin = new System.Windows.Forms.Padding(20);
            this.expenseAmount.Name = "expenseAmount";
            this.expenseAmount.Size = new System.Drawing.Size(646, 242);
            this.expenseAmount.TabIndex = 0;
            this.expenseAmount.TabStop = false;
            this.expenseAmount.Text = "Expense Amount";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Controls.Add(this.mostExpensiveOutputLabel, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.mostExpensiveLabel, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.leastExpensiveOutputLabel, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.leastExpensiveLabel, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 30);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(640, 209);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // mostExpensiveOutputLabel
            // 
            this.mostExpensiveOutputLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.mostExpensiveOutputLabel.AutoSize = true;
            this.mostExpensiveOutputLabel.BackColor = System.Drawing.SystemColors.ControlLight;
            this.mostExpensiveOutputLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mostExpensiveOutputLabel.Location = new System.Drawing.Point(3, 167);
            this.mostExpensiveOutputLabel.Name = "mostExpensiveOutputLabel";
            this.mostExpensiveOutputLabel.Size = new System.Drawing.Size(634, 31);
            this.mostExpensiveOutputLabel.TabIndex = 3;
            // 
            // mostExpensiveLabel
            // 
            this.mostExpensiveLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.mostExpensiveLabel.AutoSize = true;
            this.mostExpensiveLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mostExpensiveLabel.Location = new System.Drawing.Point(3, 127);
            this.mostExpensiveLabel.Name = "mostExpensiveLabel";
            this.mostExpensiveLabel.Size = new System.Drawing.Size(258, 29);
            this.mostExpensiveLabel.TabIndex = 2;
            this.mostExpensiveLabel.Text = "Most expensive item:";
            // 
            // leastExpensiveOutputLabel
            // 
            this.leastExpensiveOutputLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.leastExpensiveOutputLabel.AutoSize = true;
            this.leastExpensiveOutputLabel.BackColor = System.Drawing.SystemColors.ControlLight;
            this.leastExpensiveOutputLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.leastExpensiveOutputLabel.Location = new System.Drawing.Point(3, 62);
            this.leastExpensiveOutputLabel.Name = "leastExpensiveOutputLabel";
            this.leastExpensiveOutputLabel.Size = new System.Drawing.Size(634, 31);
            this.leastExpensiveOutputLabel.TabIndex = 1;
            // 
            // leastExpensiveLabel
            // 
            this.leastExpensiveLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.leastExpensiveLabel.AutoSize = true;
            this.leastExpensiveLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.leastExpensiveLabel.Location = new System.Drawing.Point(3, 23);
            this.leastExpensiveLabel.Name = "leastExpensiveLabel";
            this.leastExpensiveLabel.Size = new System.Drawing.Size(265, 29);
            this.leastExpensiveLabel.TabIndex = 0;
            this.leastExpensiveLabel.Text = "Least expensive item:";
            // 
            // closeButton
            // 
            this.closeButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.closeButton.BackColor = System.Drawing.SystemColors.ControlLight;
            this.closeButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.closeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.closeButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.closeButton.Location = new System.Drawing.Point(270, 490);
            this.closeButton.Margin = new System.Windows.Forms.Padding(20);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(146, 45);
            this.closeButton.TabIndex = 2;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = false;
            this.closeButton.Click += new System.EventHandler(this.CloseButtonClick);
            // 
            // ExpenseDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.closeButton;
            this.ClientSize = new System.Drawing.Size(686, 555);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(704, 602);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(704, 602);
            this.Name = "ExpenseDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Expense Details";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.dailyExpensesGroup.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.expenseAmount.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox dailyExpensesGroup;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.GroupBox expenseAmount;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label spentMostOnOutputLabel;
        private System.Windows.Forms.Label spentLeastOnOutputLabel;
        private System.Windows.Forms.Label spentMostOnLabel;
        private System.Windows.Forms.Label spentLeastOnLabel;
        private System.Windows.Forms.Label mostExpensiveOutputLabel;
        private System.Windows.Forms.Label mostExpensiveLabel;
        private System.Windows.Forms.Label leastExpensiveOutputLabel;
        private System.Windows.Forms.Label leastExpensiveLabel;
        private System.Windows.Forms.Button closeButton;
    }
}