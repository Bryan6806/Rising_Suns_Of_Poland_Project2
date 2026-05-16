namespace Rising_Suns_Of_Poland_Project2
{
    partial class Form1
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
            panel1 = new Panel();
            btnShowCustomers = new Button();
            btnAddCustomers = new Button();
            label1 = new Label();
            label2 = new Label();
            panel2 = new Panel();
            btnShowStaff = new Button();
            btnAddStaff = new Button();
            label3 = new Label();
            label4 = new Label();
            btnExit = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGreen;
            panel1.Controls.Add(btnShowCustomers);
            panel1.Controls.Add(btnAddCustomers);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(38, 52);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(294, 115);
            panel1.TabIndex = 0;
            // 
            // btnShowCustomers
            // 
            btnShowCustomers.Location = new Point(91, 60);
            btnShowCustomers.Margin = new Padding(2);
            btnShowCustomers.Name = "btnShowCustomers";
            btnShowCustomers.Size = new Size(97, 41);
            btnShowCustomers.TabIndex = 2;
            btnShowCustomers.Text = "Show Customers";
            btnShowCustomers.UseVisualStyleBackColor = true;
            btnShowCustomers.Click += btnShowCustomers_Click;
            // 
            // btnAddCustomers
            // 
            btnAddCustomers.Location = new Point(92, 17);
            btnAddCustomers.Margin = new Padding(2);
            btnAddCustomers.Name = "btnAddCustomers";
            btnAddCustomers.Size = new Size(97, 40);
            btnAddCustomers.TabIndex = 1;
            btnAddCustomers.Text = "Add Customers";
            btnAddCustomers.UseVisualStyleBackColor = true;
            btnAddCustomers.Click += btnAddCustomers_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 0);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(102, 15);
            label1.TabIndex = 0;
            label1.Text = "Customer Control";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 8);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 1;
            label2.Text = "Staff Control";
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightBlue;
            panel2.Controls.Add(btnShowStaff);
            panel2.Controls.Add(btnAddStaff);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(38, 185);
            panel2.Margin = new Padding(2);
            panel2.Name = "panel2";
            panel2.Size = new Size(294, 97);
            panel2.TabIndex = 2;
            // 
            // btnShowStaff
            // 
            btnShowStaff.Location = new Point(85, 64);
            btnShowStaff.Margin = new Padding(2);
            btnShowStaff.Name = "btnShowStaff";
            btnShowStaff.Size = new Size(116, 31);
            btnShowStaff.TabIndex = 3;
            btnShowStaff.Text = "Show Staff";
            btnShowStaff.UseVisualStyleBackColor = true;
            btnShowStaff.Click += btnShowStaff_Click;
            // 
            // btnAddStaff
            // 
            btnAddStaff.Location = new Point(85, 29);
            btnAddStaff.Margin = new Padding(2);
            btnAddStaff.Name = "btnAddStaff";
            btnAddStaff.Size = new Size(116, 32);
            btnAddStaff.TabIndex = 2;
            btnAddStaff.Text = "Add Staff";
            btnAddStaff.UseVisualStyleBackColor = true;
            btnAddStaff.Click += btnAddStaff_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(111, 21);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(127, 15);
            label3.TabIndex = 3;
            label3.Text = "My Bank Management";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(50, 312);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(235, 15);
            label4.TabIndex = 4;
            label4.Text = "Programmed By The Rising Suns Of Poland";
            label4.Click += label4_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.LightPink;
            btnExit.Location = new Point(-1, 341);
            btnExit.Margin = new Padding(2);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(385, 28);
            btnExit.TabIndex = 5;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            ClientSize = new Size(382, 369);
            Controls.Add(btnExit);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(2);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Panel panel2;
        private Button btnShowCustomers;
        private Button btnAddCustomers;
        private Button btnShowStaff;
        private Button btnAddStaff;
        private Label label3;
        private Label label4;
        private Button btnExit;
    }
}
