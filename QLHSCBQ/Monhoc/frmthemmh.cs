using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLHSCBQ.monhoc
{
    public partial class frmthemmh : Form
    {
        string connectionString = @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";

        public frmthemmh()
        {
            InitializeComponent();
        }

        private void frmthemmh_Load(object sender, EventArgs e)
        {
        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ======================================================
        // Nút thêm môn học
        // ======================================================
        private void guna2Button3_Click(object sender, EventArgs e)
        {
            string mamon = txtmamh.Text.Trim().ToUpper();
            string tenmon = txttenmh.Text.Trim();
            string heso = txtsotiet.Text.Trim();

            // 🔸 1. Kiểm tra dữ liệu trống
            if (string.IsNullOrEmpty(mamon) || string.IsNullOrEmpty(tenmon) || string.IsNullOrEmpty(heso))
            {
                MessageBox.Show("Thiếu dữ liệu! Vui lòng nhập đầy đủ thông tin môn học.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🔸 2. Kiểm tra định dạng mã môn học
            if (!mamon.StartsWith("MH"))
            {
                MessageBox.Show("Mã môn học phải bắt đầu bằng chữ 'MH'! Ví dụ: MH01, MH002, MHTOAN...", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtmamh.Focus();
                return;
            }

            // 🔸 3. Kiểm tra hệ số hợp lệ (phải là số)
            if (!int.TryParse(heso, out int hesoValue))
            {
                MessageBox.Show("Hệ số phải là một số nguyên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtsotiet.Focus();
                return;
            }

            // 🔸 4. Xác nhận thêm
            var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn thêm môn học này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmResult == DialogResult.No)
            {
                MessageBox.Show("Đã hủy thêm môn học.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 🔸 5. Thêm vào CSDL
            string query = "INSERT INTO monhoc (mamon, tenmon, heso) VALUES (@mamon, @tenmon, @heso)";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Kiểm tra trùng mã môn học
                    string checkQuery = "SELECT COUNT(*) FROM monhoc WHERE mamon = @mamon";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@mamon", mamon);
                        int existCount = (int)checkCmd.ExecuteScalar();

                        if (existCount > 0)
                        {
                            MessageBox.Show("Mã môn học đã tồn tại! Vui lòng nhập mã khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@mamon", mamon);
                        cmd.Parameters.AddWithValue("@tenmon", tenmon);
                        cmd.Parameters.AddWithValue("@heso", hesoValue);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Thêm môn học thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Dọn dữ liệu sau khi thêm
                            txtmamh.Clear();
                            txttenmh.Clear();
                            txtsotiet.Clear();
                            txtmamh.Focus();
                        }
                        else
                        {
                            MessageBox.Show("Không thể thêm môn học. Vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            DialogResult h = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thông Báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (h == DialogResult.OK)
            {
                this.Close();
            }
        }
    }
}
