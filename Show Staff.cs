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
    public partial class Show_Staff : Form
    {
        public Show_Staff()
        {
            InitializeComponent();
        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnStaffManaging_Click(object sender, EventArgs e)
        {
            staffManagingForm openForm =
                new staffManagingForm();

            openForm.ShowDialog();
        }
    }
}
