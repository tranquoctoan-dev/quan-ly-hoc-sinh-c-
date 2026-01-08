using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLHSCBQ.TRANGCHU
{
    using System.Data.SqlClient;

    public partial class frmqltk : Form
    {
        string connectionString = @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";
        bool isAdding = false;


        public frmqltk()
        {
            InitializeComponent();
        }

        private void LoadTaiKhoan()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT taikhoan, matkhau, quyensd FROM dangnhap";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvtaikhoan.DataSource = dt;
                dgvtaikhoan.RowHeadersVisible = false;

                dgvtaikhoan.Columns["taikhoan"].HeaderText = "Tài Khoản";
                dgvtaikhoan.Columns["matkhau"].HeaderText = "Mật Khẩu";
                dgvtaikhoan.Columns["quyensd"].HeaderText = "Quyền SD";
            }
        }
        private void btnthem_Click(object sender, EventArgs e)
        {
            isAdding = true; 
            DataTable dt = (DataTable)dgvtaikhoan.DataSource;
            DataRow newRow = dt.NewRow();
            dt.Rows.Add(newRow);
            dgvtaikhoan.DataSource = dt;
            int newRowIndex = dgvtaikhoan.Rows.Count - 1;
            if (newRowIndex >= 0)
            {
                dgvtaikhoan.CurrentCell = dgvtaikhoan.Rows[newRowIndex].Cells["taikhoan"];
                dgvtaikhoan.BeginEdit(true);
            }
            btnok.Text = "Lưu";  
        }
        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (dgvtaikhoan.CurrentRow != null)
            {
                string taikhoan = dgvtaikhoan.CurrentRow.Cells["taikhoan"].Value?.ToString();

                // Kiểm tra nếu tài khoản là admin thì không cho phép xoá
                if (taikhoan == "admin")
                {
                    MessageBox.Show("Không thể xoá tài khoản 'admin'.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!string.IsNullOrEmpty(taikhoan))
                {
                    DialogResult result = MessageBox.Show("Bạn có chắc muốn xoá tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            string query = "DELETE FROM dangnhap WHERE taikhoan = @tk";
                            SqlCommand cmd = new SqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@tk", taikhoan);

                            conn.Open();
                            cmd.ExecuteNonQuery();
                            conn.Close();
                        }

                        MessageBox.Show("Xoá tài khoản thành công!");
                        LoadTaiKhoan();  // Load lại dữ liệu sau khi xoá
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy tài khoản để xoá!");
                }
            }
        }

        private void btnok_Click(object sender, EventArgs e)
        {
            string taikhoan = dgvtaikhoan.CurrentRow.Cells["taikhoan"].Value?.ToString();
            string matkhau = dgvtaikhoan.CurrentRow.Cells["matkhau"].Value?.ToString();
            string quyensd = dgvtaikhoan.CurrentRow.Cells["quyensd"].Value?.ToString();

          
            if (taikhoan == "admin")
            {
                MessageBox.Show("Tài khoản 'admin' không thể sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            if (!string.IsNullOrWhiteSpace(taikhoan) && !string.IsNullOrWhiteSpace(matkhau))
            {
              
                if (quyensd != "admin" && quyensd != "noadmin")
                {
                    MessageBox.Show("Quyền sử dụng chỉ có thể là 'admin' hoặc 'noadmin'.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        if (isAdding) 
                        {
                            string query = "INSERT INTO dangnhap (taikhoan, matkhau, quyensd) VALUES (@tk, @mk, @quyen)";
                            SqlCommand cmd = new SqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@tk", taikhoan);
                            cmd.Parameters.AddWithValue("@mk", matkhau);
                            cmd.Parameters.AddWithValue("@quyen", quyensd);

                            conn.Open();
                            cmd.ExecuteNonQuery();
                            conn.Close();
                        }
                        else 
                        {
                            string query = "UPDATE dangnhap SET matkhau = @mk, quyensd = @quyen WHERE taikhoan = @tk";
                            SqlCommand cmd = new SqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@tk", taikhoan);
                            cmd.Parameters.AddWithValue("@mk", matkhau);
                            cmd.Parameters.AddWithValue("@quyen", quyensd);

                            conn.Open();
                            cmd.ExecuteNonQuery();
                            conn.Close();
                        }

                        MessageBox.Show(isAdding ? "Thêm tài khoản thành công!" : "Cập nhật tài khoản thành công!");
                        LoadTaiKhoan();  
                        isAdding = false;
                        btnok.Text = "Cập nhật";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
            }
        }

        private void frmqltk_Load(object sender, EventArgs e)
        {
            LoadTaiKhoan();

        }
        private void dgvtaikhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            isAdding = false; 
            btnok.Text = "Cập nhật"; 
        }
    }
}
