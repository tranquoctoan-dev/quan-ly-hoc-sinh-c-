using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QLHSCBQ.Giaovien
{
    public partial class frmthemgv : Form
    {
        string connectionString = @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";
        public frmthemgv()
        {
            InitializeComponent();
        }

        private void frmthemgv_Load(object sender, EventArgs e)
        {
            cbogt.Items.Add("Nam");
            cbogt.Items.Add("Nữ");
            cbogt.SelectedIndex = 0;
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            string magv = txtmagv.Text.Trim().ToUpper();
            string tengv = txttengv.Text.Trim();
            string gioitinh = cbogt.SelectedItem?.ToString();
            string sdt = txtsdt.Text.Trim();
            string mon = txtmonhoc.Text.Trim();

            // 1️⃣ Kiểm tra từng lỗi cụ thể ----------------------
            if (string.IsNullOrEmpty(magv))
            {
                MessageBox.Show("Vui lòng nhập mã giáo viên!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtmagv.Focus();
                return;
            }

            if (!magv.StartsWith("GV"))
            {
                MessageBox.Show("Mã giáo viên phải bắt đầu bằng chữ 'GV'! Ví dụ: GV01, GVTOAN, GVANH...", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtmagv.Focus();
                return;
            }

            if (string.IsNullOrEmpty(tengv))
            {
                MessageBox.Show("Vui lòng nhập tên giáo viên!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txttengv.Focus();
                return;
            }

            if (string.IsNullOrEmpty(sdt))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtsdt.Focus();
                return;
            }

            if (!Regex.IsMatch(sdt, @"^\d{9,11}$"))
            {
                MessageBox.Show("Số điện thoại không hợp lệ! Phải là dãy số có 9–11 chữ số.", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtsdt.Focus();
                return;
            }

            if (string.IsNullOrEmpty(mon))
            {
                MessageBox.Show("Vui lòng nhập môn giảng dạy!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtmonhoc.Focus();
                return;
            }

            if (gioitinh == null)
            {
                MessageBox.Show("Vui lòng chọn giới tính!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbogt.Focus();
                return;
            }

            // 2️⃣ Kiểm tra trùng mã giáo viên -------------------
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string checkQuery = "SELECT COUNT(*) FROM giaovien WHERE magv = @magv";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@magv", magv);

                    int exist = (int)checkCmd.ExecuteScalar();
                    if (exist > 0)
                    {
                        MessageBox.Show("Mã giáo viên đã tồn tại! Vui lòng nhập mã khác.", "Lỗi trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtmagv.Focus();
                        return;
                    }

                    // 3️⃣ Thực hiện thêm giáo viên ------------------
                    string sql = "INSERT INTO giaovien (magv, tengv, gioitinh, sdt, mon) VALUES (@magv, @tengv, @gioitinh, @sdt, @mon)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@magv", magv);
                    cmd.Parameters.AddWithValue("@tengv", tengv);
                    cmd.Parameters.AddWithValue("@gioitinh", gioitinh);
                    cmd.Parameters.AddWithValue("@sdt", sdt);
                    cmd.Parameters.AddWithValue("@mon", mon);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Thêm giáo viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Không thể thêm giáo viên, vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void ClearFields()
        {
            txtmagv.Clear();
            txttengv.Clear();
            cbogt.SelectedIndex = 0;
            txtsdt.Clear();
            txtmonhoc.Clear();
            txtmagv.Focus();
        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            DialogResult h = MessageBox.Show("Bạn có chắc chắn muốn thoát không?",
                "Thông Báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (h == DialogResult.OK)
            {
                this.Close();
            }
        }
    }
}
