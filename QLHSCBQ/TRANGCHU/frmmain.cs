using QLHSCBQ.Diem;
using QLHSCBQ.monhoc;
using QLHSCBQ.TRANGCHU;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QLHSCBQ
{
    public partial class frmmain : Form
    {
        public string quyensd { get; set; }
        public string taikhoan { get; set; }
        private bool daChao = false;    
        public frmmain()
        {
            InitializeComponent();
            this.Load += new EventHandler(frmmain_Load);
            this.Size = new Size(1000, 650);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void frmmain_Load(object sender, EventArgs e)
        {
            // Không chào nữa, chỉ cấu hình quyền & giao diện

            if (quyensd == "admin")
            {
                EnableAdminButtons();
            }
            else if (quyensd == "noadmin")
            {
                DisableButtons();
            }
            else
            {
                MessageBox.Show("Lỗi phân quyền", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Thông tin user ở label
            lblUserInfo.Text = $"Tài khoản: {taikhoan} - Quyền: {(quyensd == "admin" ? "Admin" : "User")}";
        }



        private void EnableAdminButtons()
        {
            btnhs.Enabled = true;
            btnlop.Enabled = true;
            btnmonhoc.Enabled = true;
            btngiaovien.Enabled = true;
            btnthoat.Enabled = true;
            btnqltk.Enabled = true;
        }

        private void DisableButtons()
        {
            btnhs.Enabled = false;
            btnlop.Enabled = false;
            btnmonhoc.Enabled = false;
            btngiaovien.Enabled = false;
            btnqltk.Enabled = false;


            btnhs.BackColor = Color.DarkGray;
            btnlop.BackColor = Color.DarkGray;
            btnmonhoc.BackColor = Color.DarkGray;
            btngiaovien.BackColor = Color.DarkGray;
            btnqltk.BackColor = Color.DarkGray;

        }

        private void LoadFormIntoPanel(Form form)
        {
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            pn1.Controls.Clear();
            pn1.Controls.Add(form);
            form.Show();
        }


  
        private void btnthoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnhs_Click_1(object sender, EventArgs e)
        {
            if (quyensd == "admin")
            {
                lbl1.Text = btnhs.Text;
                LoadFormIntoPanel(new frmhs());
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập vào chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        
    }

        private void btnlop_Click_1(object sender, EventArgs e)
        {
            if (quyensd == "admin")
            {
                lbl1.Text = btnlop.Text;
                LoadFormIntoPanel(new frmlop());
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập vào chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btndiem_Click_1(object sender, EventArgs e)
        {

            lbl1.Text = btndiem.Text;
            LoadFormIntoPanel(new frmdiem());
        }

        private void btnmonhoc_Click_1(object sender, EventArgs e)
        {

            if (quyensd == "admin")
            {
                lbl1.Text = btnmonhoc.Text;
                LoadFormIntoPanel(new frmmonhoc());
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập vào chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btngiaovien_Click_1(object sender, EventArgs e)
        {
            if (quyensd == "admin")
            {
                lbl1.Text = btngiaovien.Text;
                LoadFormIntoPanel(new frmgiaovien());
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập vào chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btntk_Click(object sender, EventArgs e)
        {

            lbl1.Text = btntk.Text;
            LoadFormIntoPanel(new frmdoimk());
        }

        private void btnthoat_Click_1(object sender, EventArgs e)
        {
            DialogResult h = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất không?", "Thông Báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (h == DialogResult.OK)
            {
                this.Hide();

                frmdangnhap f = new frmdangnhap();
                f.Show(); 
            }
        }

        private void pc1_Click(object sender, EventArgs e)
        {

            lbl1.Text = "Trường THPT Cao Bá Quát";
            LoadFormIntoPanel(new frmtrangchu());
        }

        private void btnqltk_Click(object sender, EventArgs e)
        {
            if (quyensd == "admin")
            {
                lbl1.Text = btnqltk.Text;
                LoadFormIntoPanel(new frmqltk());
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập vào chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pn1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lbl1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void timerDateTime_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("HH:mm:ss") + Environment.NewLine + DateTime.Now.ToString("dd/MM/yyyy");
        }

        private void lblDateTime_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

       
    }

}
