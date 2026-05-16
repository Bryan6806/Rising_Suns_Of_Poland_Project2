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
    public partial class Edit_Customer : Form
    {
        public Edit_Customer()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btnChangeImage_Click(object sender, EventArgs e)
        {
            string Ppath = "";

            openFileDialog1.ShowDialog();
            pictureBox1.Image =
             Image.FromFile(openFileDialog1.FileName);
            Ppath = openFileDialog1.FileName;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
