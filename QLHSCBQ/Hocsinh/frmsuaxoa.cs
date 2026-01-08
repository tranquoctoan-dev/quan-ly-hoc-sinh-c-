using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLHSCBQ
{
    public partial class frmsuaxoa : Form
    {
        string connectionString = @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";
        DataTable hocSinhTable = new DataTable();
        public frmsuaxoa(string mahs)
        {
            InitializeComponent();

      
            LoadLopData();
            cbogioitinh.Items.Clear();
            cbogioitinh.Items.Add("Nam");
            cbogioitinh.Items.Add("Nữ");

          
            if (!string.IsNullOrEmpty(mahs))
            {
                txtmahs.Text = mahs;
                LoadHocSinhData(mahs);  
            }
        }

        public frmsuaxoa()
        {
            InitializeComponent();
        }
        private void dgvhs_SelectionChanged(object sender, EventArgs e)
        {

        }

        private void LoadLopData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT malop FROM lop";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    cbomalop.Items.Clear();
                    while (reader.Read())
                    {
                        cbomalop.Items.Add(reader["malop"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải danh sách lớp: " + ex.Message);
                }
            }
        }



        private void frmsuaxoa_Load(object sender, EventArgs e)
        {
            LoadLopData();  

            cbogioitinh.Items.Clear();
            cbogioitinh.Items.Add("Nam");
            cbogioitinh.Items.Add("Nữ");

            if (!string.IsNullOrEmpty(txtmahs.Text))
            {
                LoadHocSinhData(txtmahs.Text); 
            }
        }




        private void LoadHocSinhData(string mahs)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM hocsinh WHERE mahs = @mahs";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@mahs", mahs);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtmahs.Text = reader["mahs"].ToString();
                        txttenhs.Text = reader["tenhs"].ToString();
                        cbogioitinh.SelectedItem = reader["gioitinh"].ToString();
                        txtngaysinh.Text = reader["ngaysinh"].ToString();
                        txtquequan.Text = reader["quequan"].ToString();

                        string malop = reader["malop"].ToString();
                        cbomalop.SelectedItem = malop;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải dữ liệu học sinh: " + ex.Message);
                }
            }
        }



        private void btnsua_Click(object sender, EventArgs e)
        {

        }


        private void btnxoa_Click(object sender, EventArgs e)
        {
            string mahs = txtmahs.Text.Trim();

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa học sinh này?", "Xác nhận", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (confirm == DialogResult.OK)

            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "DELETE FROM hocsinh WHERE mahs = @mahs";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@mahs", mahs);

                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show("Xóa thành công!");
                           
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy học sinh để xóa.");
                        }
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 547)
                        {
                            MessageBox.Show("Không thể xóa học sinh vì đã có dữ liệu liên quan.", "Lỗi ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            MessageBox.Show("Lỗi SQL: " + ex.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi xóa: " + ex.Message);
                    }
                }
            }
        }


        private void txtmahs_TextChanged(object sender, EventArgs e)
        {

        }

        private void txttenhs_TextChanged(object sender, EventArgs e)
        {

        }


        private void dtpngaysinh_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtquequan_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbogioitinh_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbomalop_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvhs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }






        private void guna2Button1_Click(object sender, EventArgs e)
        {
            DialogResult h = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thông Báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (h == DialogResult.OK)
            {
                this.Close();
            }
        }

        private void txtmahs_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void cbogioitinh_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void txttenhs_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void txtquequan_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void dtpngaysinh_ValueChanged_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void cbomalop_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
        public frmsuaxoa(string mahs, string tenhs, string gioitinh, string ngaysinh, string quequan, string malop)
        {
            InitializeComponent();

            LoadLopData();  
            cbogioitinh.Items.Clear();
            cbogioitinh.Items.Add("Nam");
            cbogioitinh.Items.Add("Nữ");

      
            txtmahs.Text = mahs;
            txttenhs.Text = tenhs;

            cbogioitinh.SelectedItem = gioitinh;  

            txtngaysinh.Text = ngaysinh;
            txtquequan.Text = quequan;

            cbomalop.SelectedItem = malop;
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtngaysinh_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }



        private void btnsua_Click_2(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtmahs.Text) ||
                string.IsNullOrWhiteSpace(txttenhs.Text) ||
                cbogioitinh.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtngaysinh.Text) ||
                string.IsNullOrWhiteSpace(txtquequan.Text) ||
                cbomalop.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            string mahs = txtmahs.Text.Trim();
            string tenhs = txttenhs.Text.Trim();
            string gioitinh = cbogioitinh.SelectedItem.ToString().Trim();
            string ngaysinh = txtngaysinh.Text.Trim();
            string quequan = txtquequan.Text.Trim();
            string malop = cbomalop.SelectedItem.ToString().Trim();

            var confirm = MessageBox.Show("Bạn có chắc chắn muốn sửa thông tin học sinh này?", "Xác nhận", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (confirm == DialogResult.OK)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = @"UPDATE hocsinh 
                                 SET tenhs = @tenhs, gioitinh = @gioitinh, ngaysinh = @ngaysinh, 
                                     quequan = @quequan, malop = @malop 
                                 WHERE mahs = @mahs";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@mahs", mahs);
                        cmd.Parameters.AddWithValue("@tenhs", tenhs);
                        cmd.Parameters.AddWithValue("@gioitinh", gioitinh);
                        cmd.Parameters.AddWithValue("@ngaysinh", ngaysinh);
                        cmd.Parameters.AddWithValue("@quequan", quequan);
                        cmd.Parameters.AddWithValue("@malop", malop);

                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show("Cập nhật thành công!");
                         
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy học sinh để cập nhật.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi cập nhật: " + ex.Message);
                    }
                }
            }
        }

        private void txtmahs_Load(object sender, EventArgs e)
        {
            txtmahs.ReadOnly = true;

        }
    }
}   