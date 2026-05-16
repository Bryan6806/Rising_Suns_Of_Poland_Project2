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
    public partial class ADD_CUSTOMER : Form
    {
        public ADD_CUSTOMER()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            string Ppath = "";

            openFileDialog1.ShowDialog();
            pictureBox1.Image =
             Image.FromFile(openFileDialog1.FileName);
            Ppath = openFileDialog1.FileName;

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
