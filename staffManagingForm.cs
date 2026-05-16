using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rising_Suns_Of_Poland_Project2
{
    public partial class staffManagingForm : Form

    {
        Staff current_staff = new Staff();

        public staffManagingForm()
        {
            InitializeComponent();

            current_staff.SalaryPerHour = 100;

            label8.Text = "0";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void staffManagingForm_Load(object sender, EventArgs e)
        {

        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            MessageBox.Show
            (
                "Salary Paid: " +
                current_staff.TotalSalary.ToString()
            );

            current_staff.Pay_Salary();

            label6.Text = "0";

            label7.Text = "0";

            label8.Text = "0";
        }

        private void btnAddHours_Click(object sender, EventArgs e)
        {
            try
            {
                double Normal =
                    Convert.ToDouble(txtNormalHours.Text);

                double Extra =
                    Convert.ToDouble(txtExtraHours.Text);

                current_staff.Add_Work_Hours
                (
                    Normal,
                    Extra
                );

                label6.Text =
                    current_staff.NormalHours.ToString();

                label7.Text =
                    current_staff.OvertimeHours.ToString();

                label8.Text =
                    current_staff.TotalSalary.ToString();

                MessageBox.Show("Hours Added");
            }
            catch
            {
                MessageBox.Show("Enter Valid Number");
            }
        }
    }
}
