namespace ChangeCalculator
{
    partial class ChangeCalculator
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtChangeDue = new TextBox();
            btnCalculate = new Button();
            btnExit = new Button();
            txtQuarters = new TextBox();
            txtDimes = new TextBox();
            txtNickels = new TextBox();
            txtPennies = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 20);
            label1.Name = "label1";
            label1.Size = new Size(167, 15);
            label1.TabIndex = 0;
            label1.Text = "Amount of change due (0-99):";
            // 
            // txtChangeDue
            // 
            txtChangeDue.Location = new Point(197, 17);
            txtChangeDue.Name = "txtChangeDue";
            txtChangeDue.Size = new Size(63, 23);
            txtChangeDue.TabIndex = 1;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(75, 175);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(75, 23);
            btnCalculate.TabIndex = 2;
            btnCalculate.Text = "&Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += this.btnCalculate_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(185, 175);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 3;
            btnExit.Text = "E&xit";
            btnExit.Click += this.btnExit_Click;
            // 
            // txtQuarters
            // 
            txtQuarters.Location = new Point(197, 46);
            txtQuarters.Name = "txtQuarters";
            txtQuarters.ReadOnly = true;
            txtQuarters.Size = new Size(63, 23);
            txtQuarters.TabIndex = 4;
            txtQuarters.TabStop = false;
            // 
            // txtDimes
            // 
            txtDimes.Location = new Point(197, 75);
            txtDimes.Name = "txtDimes";
            txtDimes.ReadOnly = true;
            txtDimes.Size = new Size(63, 23);
            txtDimes.TabIndex = 5;
            txtDimes.TabStop = false;
            // 
            // txtNickels
            // 
            txtNickels.Location = new Point(197, 104);
            txtNickels.Name = "txtNickels";
            txtNickels.ReadOnly = true;
            txtNickels.Size = new Size(63, 23);
            txtNickels.TabIndex = 6;
            txtNickels.TabStop = false;
            // 
            // txtPennies
            // 
            txtPennies.Location = new Point(197, 133);
            txtPennies.Name = "txtPennies";
            txtPennies.ReadOnly = true;
            txtPennies.Size = new Size(63, 23);
            txtPennies.TabIndex = 7;
            txtPennies.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(136, 49);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 8;
            label2.Text = "Quarters:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(148, 78);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 9;
            label3.Text = "Dimes:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(143, 107);
            label4.Name = "label4";
            label4.Size = new Size(48, 15);
            label4.TabIndex = 10;
            label4.Text = "Nickels:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(140, 136);
            label5.Name = "label5";
            label5.Size = new Size(51, 15);
            label5.TabIndex = 11;
            label5.Text = "Pennies:";
            // 
            // ChangeCalculator
            // 
            AcceptButton = btnCalculate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnExit;
            ClientSize = new Size(312, 221);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtPennies);
            Controls.Add(txtNickels);
            Controls.Add(txtDimes);
            Controls.Add(txtQuarters);
            Controls.Add(btnExit);
            Controls.Add(btnCalculate);
            Controls.Add(txtChangeDue);
            Controls.Add(label1);
            Name = "ChangeCalculator";
            Text = "Change Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtChangeDue;
        private Button btnCalculate;
        private Button btnExit;
        private TextBox txtQuarters;
        private TextBox txtDimes;
        private TextBox txtNickels;
        private TextBox txtPennies;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}
