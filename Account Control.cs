using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rising_Suns_Of_Poland_Project2
{
    public partial class Account_Control : Form
    {
        Customer currentCustomer = new Customer();

        public Account_Control()
        {
            InitializeComponent();
            currentCustomer.Balance = 5000;

            lblBalance.Text =
                currentCustomer.Balance.ToString();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Account_Control_Load(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            try
            {
                double Amount =
                    Convert.ToDouble(txtWithdrawAmount.Text);

                if (currentCustomer.Withdraw(Amount))
                {
                    lblBalance.Text =
                        currentCustomer.Balance.ToString();

                    MessageBox.Show("Withdraw Success");
                }
                else
                {
                    MessageBox.Show("Not Enough Balance");
                }
            }
            catch
            {
                MessageBox.Show("Enter Valid Number");
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void lblBalance_Click(object sender, EventArgs e)
        {

        }

        private void txtDepositAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            try
            {
                double Amount =
                    Convert.ToDouble(txtDepositAmount.Text);

                if (currentCustomer.Deposit(Amount))
                {
                    lblBalance.Text =
                        currentCustomer.Balance.ToString();

                    MessageBox.Show("Deposit Success");
                }
                else
                {
                    MessageBox.Show("Invalid Amount");
                }
            }
            catch
            {
                MessageBox.Show("Enter Valid Number");
            }
        }

        private void btnMove_Click(object sender, EventArgs e)
        {
            try
            {
                double Amount =
                    Convert.ToDouble(txtMovingAmount.Text);

                if (currentCustomer.Move_To_Savings(Amount))
                {
                    lblBalance.Text =
                        currentCustomer.Balance.ToString();

                    lblSavings.Text =
                        currentCustomer.Savings.ToString();

                    MessageBox.Show("Moved To Savings");
                }
                else
                {
                    MessageBox.Show("Invalid Amount");
                }
            }
            catch
            {
                MessageBox.Show("Enter Valid Number");
            }
        }
    }
}
