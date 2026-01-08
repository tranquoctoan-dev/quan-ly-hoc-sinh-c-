
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLHSCBQ
{
    public partial class frmtrangchu : Form
    {
        public frmtrangchu()
        {
            InitializeComponent();
        }

        private frmmain mainForm;

        public frmtrangchu(frmmain frm)
        {
            InitializeComponent();
            this.mainForm = frm; 
        }


        public void LoadHocSinhData()
        {
           
        }



        private void dgvtrangchu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txttim_TextChanged(object sender, EventArgs e)
        {
        }





        private void frmtrangchu_Load(object sender, EventArgs e)
        {

         
        }

        private void rdomahs_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdotenhs_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btntim_Click(object sender, EventArgs e)
        {

        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            this.Close(); 
            if (mainForm != null)
            {
                mainForm.Close(); 
            }

            frmdangnhap loginForm = new frmdangnhap();
            loginForm.Show();
        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }

}
