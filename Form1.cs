using static System.Windows.Forms.DataFormats;

namespace Rising_Suns_Of_Poland_Project2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnAddCustomers_Click(object sender, EventArgs e)
        {
            ADD_CUSTOMER frm = new ADD_CUSTOMER();
            frm.ShowDialog();
        }

        private void btnShowCustomers_Click(object sender, EventArgs e)
        {
            Show_Customer frm = new Show_Customer();
            frm.ShowDialog();
        }

        private void btnAddStaff_Click(object sender, EventArgs e)
        {
            Add_Staff frm = new Add_Staff();
            frm.ShowDialog();
        }

        private void btnShowStaff_Click(object sender, EventArgs e)
        {
            Show_Staff frm = new Show_Staff();
            frm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
