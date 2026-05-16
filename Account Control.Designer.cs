namespace Rising_Suns_Of_Poland_Project2
{
    partial class Account_Control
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
            groupBox1 = new GroupBox();
            lblSavings = new Label();
            lblBalance = new Label();
            lblCustomerID = new Label();
            lblAccount = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            btnWithdraw = new Button();
            txtWithdrawAmount = new TextBox();
            label6 = new Label();
            groupBox3 = new GroupBox();
            btnMove = new Button();
            txtMovingAmount = new TextBox();
            label7 = new Label();
            groupBox4 = new GroupBox();
            btnDeposit = new Button();
            txtDepositAmount = new TextBox();
            label8 = new Label();
            label5 = new Label();
            btnExit = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblSavings);
            groupBox1.Controls.Add(lblBalance);
            groupBox1.Controls.Add(lblCustomerID);
            groupBox1.Controls.Add(lblAccount);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(81, 48);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(521, 190);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Account Info";
            // 
            // lblSavings
            // 
            lblSavings.AutoSize = true;
            lblSavings.Location = new Point(191, 137);
            lblSavings.Name = "lblSavings";
            lblSavings.Size = new Size(69, 25);
            lblSavings.TabIndex = 7;
            lblSavings.Text = "label12";
            // 
            // lblBalance
            // 
            lblBalance.AutoSize = true;
            lblBalance.Location = new Point(191, 102);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(69, 25);
            lblBalance.TabIndex = 6;
            lblBalance.Text = "label11";
            lblBalance.Click += lblBalance_Click;
            // 
            // lblCustomerID
            // 
            lblCustomerID.AutoSize = true;
            lblCustomerID.Location = new Point(191, 63);
            lblCustomerID.Name = "lblCustomerID";
            lblCustomerID.Size = new Size(69, 25);
            lblCustomerID.TabIndex = 5;
            lblCustomerID.Text = "label10";
            // 
            // lblAccount
            // 
            lblAccount.AutoSize = true;
            lblAccount.Location = new Point(191, 27);
            lblAccount.Name = "lblAccount";
            lblAccount.Size = new Size(59, 25);
            lblAccount.TabIndex = 4;
            lblAccount.Text = "label9";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 137);
            label4.Name = "label4";
            label4.Size = new Size(73, 25);
            label4.TabIndex = 3;
            label4.Text = "Savings";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 102);
            label3.Name = "label3";
            label3.Size = new Size(71, 25);
            label3.TabIndex = 2;
            label3.Text = "Balance";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 63);
            label2.Name = "label2";
            label2.Size = new Size(112, 25);
            label2.TabIndex = 1;
            label2.Text = "Customer ID";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 27);
            label1.Name = "label1";
            label1.Size = new Size(77, 25);
            label1.TabIndex = 0;
            label1.Text = "Account";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnWithdraw);
            groupBox2.Controls.Add(txtWithdrawAmount);
            groupBox2.Controls.Add(label6);
            groupBox2.Location = new Point(81, 258);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(521, 103);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Withdraw";
            // 
            // btnWithdraw
            // 
            btnWithdraw.BackColor = Color.HotPink;
            btnWithdraw.Location = new Point(379, 37);
            btnWithdraw.Name = "btnWithdraw";
            btnWithdraw.Size = new Size(126, 52);
            btnWithdraw.TabIndex = 2;
            btnWithdraw.Text = "Withdraw";
            btnWithdraw.UseVisualStyleBackColor = false;
            btnWithdraw.Click += btnWithdraw_Click;
            // 
            // txtWithdrawAmount
            // 
            txtWithdrawAmount.Location = new Point(191, 47);
            txtWithdrawAmount.Name = "txtWithdrawAmount";
            txtWithdrawAmount.Size = new Size(150, 31);
            txtWithdrawAmount.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(11, 47);
            label6.Name = "label6";
            label6.Size = new Size(158, 25);
            label6.TabIndex = 0;
            label6.Text = "Withdraw Amount";
            label6.Click += label6_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnMove);
            groupBox3.Controls.Add(txtMovingAmount);
            groupBox3.Controls.Add(label7);
            groupBox3.Location = new Point(81, 382);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(521, 123);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Move To Saving";
            // 
            // btnMove
            // 
            btnMove.BackColor = Color.SpringGreen;
            btnMove.Location = new Point(379, 52);
            btnMove.Name = "btnMove";
            btnMove.Size = new Size(126, 48);
            btnMove.TabIndex = 2;
            btnMove.Text = "Move";
            btnMove.UseVisualStyleBackColor = false;
            btnMove.Click += btnMove_Click;
            // 
            // txtMovingAmount
            // 
            txtMovingAmount.Location = new Point(191, 57);
            txtMovingAmount.Name = "txtMovingAmount";
            txtMovingAmount.Size = new Size(150, 31);
            txtMovingAmount.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(11, 57);
            label7.Name = "label7";
            label7.Size = new Size(143, 25);
            label7.TabIndex = 0;
            label7.Text = "Moving Amount";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnDeposit);
            groupBox4.Controls.Add(txtDepositAmount);
            groupBox4.Controls.Add(label8);
            groupBox4.Location = new Point(81, 533);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(521, 137);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Deposit";
            // 
            // btnDeposit
            // 
            btnDeposit.BackColor = Color.DeepSkyBlue;
            btnDeposit.Location = new Point(379, 48);
            btnDeposit.Name = "btnDeposit";
            btnDeposit.Size = new Size(126, 52);
            btnDeposit.TabIndex = 2;
            btnDeposit.Text = "Deposit";
            btnDeposit.UseVisualStyleBackColor = false;
            btnDeposit.Click += btnDeposit_Click;
            // 
            // txtDepositAmount
            // 
            txtDepositAmount.Location = new Point(191, 53);
            txtDepositAmount.Name = "txtDepositAmount";
            txtDepositAmount.Size = new Size(150, 31);
            txtDepositAmount.TabIndex = 1;
            txtDepositAmount.TextChanged += txtDepositAmount_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(11, 53);
            label8.Name = "label8";
            label8.Size = new Size(144, 25);
            label8.TabIndex = 0;
            label8.Text = "Deposit Amount";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(364, 22);
            label5.Name = "label5";
            label5.Size = new Size(141, 25);
            label5.TabIndex = 4;
            label5.Text = "Account Control";
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.LightCoral;
            btnExit.Location = new Point(311, 687);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(111, 33);
            btnExit.TabIndex = 5;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // Account_Control
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(924, 733);
            Controls.Add(btnExit);
            Controls.Add(label5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Account_Control";
            Text = "Account_Control";
            Load += Account_Control_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private Label label5;
        private TextBox txtWithdrawAmount;
        private Label label6;
        private TextBox txtMovingAmount;
        private Label label7;
        private TextBox txtDepositAmount;
        private Label label8;
        private Button btnWithdraw;
        private Button btnMove;
        private Button btnDeposit;
        private Button btnExit;
        private Label lblSavings;
        private Label lblBalance;
        private Label lblCustomerID;
        private Label lblAccount;
    }
}