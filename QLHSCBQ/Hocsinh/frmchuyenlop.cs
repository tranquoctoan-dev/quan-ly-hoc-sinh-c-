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
    public partial class frmchuyenlop : Form
    {
        public frmchuyenlop()
        {
            InitializeComponent();
        }
        string connectionString = @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";

        private void LoadLop()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                
                string sqlLopCoHocSinh = @"
            SELECT DISTINCT l.malop, l.tenlop
            FROM lop l
            INNER JOIN hocsinh h ON l.malop = h.malop";
                SqlDataAdapter daLopCoHocSinh = new SqlDataAdapter(sqlLopCoHocSinh, conn);
                DataTable dtLopCoHocSinh = new DataTable();
                daLopCoHocSinh.Fill(dtLopCoHocSinh);

             
                string sqlTấtCảLop = "SELECT malop, tenlop FROM lop";
                SqlDataAdapter daTatCaLop = new SqlDataAdapter(sqlTấtCảLop, conn);
                DataTable dtTatCaLop = new DataTable();
                daTatCaLop.Fill(dtTatCaLop);

                
                cbolop.DataSource = dtLopCoHocSinh.Copy();
                cbolop.DisplayMember = "tenlop";
                cbolop.ValueMember = "malop";

       
                cbolop2.DataSource = dtTatCaLop.Copy();
                cbolop2.DisplayMember = "tenlop";
                cbolop2.ValueMember = "malop";
            }
        }

        private void LoadHocSinhTheoLop(string malop, DataGridView dgv)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT mahs, tenhs, gioitinh, ngaysinh, quequan FROM hocsinh WHERE malop = @malop";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@malop", malop);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }



        private frmlop frmParent;

        public frmchuyenlop(frmlop parent)
        {
            InitializeComponent();
            this.frmParent = parent;
        }


        private void dgvlop1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgvlop2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnchuyen_Click(object sender, EventArgs e)
        {
           
        }



        private void cbolop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbolop.SelectedValue != null)
                LoadHocSinhTheoLop(cbolop.SelectedValue.ToString(), dgvlop1);
        }

        private void cbolop2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbolop2.SelectedValue != null)
                LoadHocSinhTheoLop(cbolop2.SelectedValue.ToString(), dgvlop2);
        }



        private void frmchuyenlop_Load(object sender, EventArgs e)
        {
            LoadLop();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (dgvlop1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một học sinh cần chuyển.");
                return;
            }

            if (cbolop2.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn lớp đích.");
                return;
            }

            string malopMoi = cbolop2.SelectedValue.ToString();

            DataGridViewRow selectedRow = dgvlop1.SelectedRows[0];
            string mahs = selectedRow.Cells["mahs"].Value.ToString();
            string tenhs = selectedRow.Cells["tenhs"].Value.ToString();

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn chuyển học sinh '{tenhs}' sang lớp {cbolop2.Text} không?",
                "Xác nhận chuyển 1 học sinh",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.OK)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string sql = "UPDATE hocsinh SET malop = @malopMoi WHERE mahs = @mahs";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@malopMoi", malopMoi);
                        cmd.Parameters.AddWithValue("@mahs", mahs);

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                            MessageBox.Show($"✅ Đã chuyển học sinh '{tenhs}' sang lớp {cbolop2.Text}.");
                        else
                            MessageBox.Show("❌ Chuyển không thành công.");

                        LoadHocSinhTheoLop(cbolop.SelectedValue.ToString(), dgvlop1);
                        LoadHocSinhTheoLop(cbolop2.SelectedValue.ToString(), dgvlop2);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi chuyển học sinh: " + ex.Message);
                    }
                }
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (cbolop.SelectedValue == null || cbolop2.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ lớp nguồn và lớp đích.");
                return;
            }

            string malopCu = cbolop.SelectedValue.ToString();
            string malopMoi = cbolop2.SelectedValue.ToString();

            if (malopCu == malopMoi)
            {
                MessageBox.Show("Lớp chuyển đến không được trùng với lớp hiện tại.");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn chuyển **toàn bộ học sinh** từ lớp {cbolop.Text} sang lớp {cbolop2.Text} không?",
                "Xác nhận chuyển lớp",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.OK)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string sql = "UPDATE hocsinh SET malop = @malopMoi WHERE malop = @malopCu";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@malopMoi", malopMoi);
                        cmd.Parameters.AddWithValue("@malopCu", malopCu);

                        int rows = cmd.ExecuteNonQuery();

                        MessageBox.Show($"✅ Đã chuyển thành công {rows} học sinh sang lớp {cbolop2.Text}.");

                        LoadHocSinhTheoLop(malopCu, dgvlop1);
                        LoadHocSinhTheoLop(malopMoi, dgvlop2);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi chuyển lớp: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("⛔ Đã hủy chuyển lớp.");
            }
        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            DialogResult h = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thông Báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (h == DialogResult.OK)
            {
                this.Close();
            }
            else
            {
            }
        }

       
        private void pnchuyenlop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cbolop_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cbolop.SelectedValue != null)
                LoadHocSinhTheoLop(cbolop.SelectedValue.ToString(), dgvlop1);

            if (cbolop2.SelectedValue != null)
                LoadHocSinhTheoLop(cbolop2.SelectedValue.ToString(), dgvlop2);
        }

        private void cbolop2_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cbolop2.SelectedValue != null)
                LoadHocSinhTheoLop(cbolop2.SelectedValue.ToString(), dgvlop2);

            if (cbolop.SelectedValue != null)
                LoadHocSinhTheoLop(cbolop.SelectedValue.ToString(), dgvlop1);
        }

        private void dgvlop1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            {
                dgvlop1.ClearSelection(); 
                dgvlop1.Rows[e.RowIndex].Selected = true; 
            }
        }
    }
}
