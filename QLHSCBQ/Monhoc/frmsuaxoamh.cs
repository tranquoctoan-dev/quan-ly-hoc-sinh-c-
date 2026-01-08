using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLHSCBQ.monhoc
{
    public partial class frmsuaxoamh : Form
    {
        string connectionString = @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";
        private string mamon;

        public frmsuaxoamh(string mamon, string tenmon, string heso)
        {
            InitializeComponent();
            this.mamon = mamon;
            txtmamh.Text = mamon;
            txttenmh.Text = tenmon;
            txtsotiet.Text = heso;
            txtmamh.ReadOnly = true;
        }

        private void frmsuaxoamh_Load(object sender, EventArgs e)
        {
        }

        // ==========================================================
        // 🔹 NÚT CẬP NHẬT (SỬA)
        // ==========================================================
        private void btnthem_Click(object sender, EventArgs e)
        {
            string mamon = txtmamh.Text.Trim().ToUpper();
            string tenmon = txttenmh.Text.Trim();
            string heso = txtsotiet.Text.Trim();

            // 1️⃣ Kiểm tra trống
            if (string.IsNullOrEmpty(tenmon) || string.IsNullOrEmpty(heso))
            {
                MessageBox.Show("Thiếu dữ liệu! Vui lòng nhập đầy đủ thông tin môn học.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2️⃣ Kiểm tra mã môn hợp lệ
            if (!mamon.StartsWith("MH"))
            {
                MessageBox.Show("Mã môn học phải bắt đầu bằng 'MH'! Ví dụ: MH01, MHVL, MHTOAN.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3️⃣ Kiểm tra hệ số hợp lệ (phải là số nguyên)
            if (!int.TryParse(heso, out int hesoValue))
            {
                MessageBox.Show("Hệ số phải là số nguyên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 4️⃣ Xác nhận cập nhật
            DialogResult confirm = MessageBox.Show("Bạn có chắc chắn muốn cập nhật môn học này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 5️⃣ Kiểm tra xem môn học có tồn tại không
                    string checkQuery = "SELECT COUNT(*) FROM monhoc WHERE mamon = @mamon";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@mamon", mamon);

                    int existCount = (int)checkCmd.ExecuteScalar();

                    if (existCount == 0)
                    {
                        MessageBox.Show("Môn học không tồn tại trong cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 6️⃣ Cập nhật môn học
                    string updateQuery = "UPDATE monhoc SET tenmon = @tenmon, heso = @heso WHERE mamon = @mamon";
                    SqlCommand cmd = new SqlCommand(updateQuery, conn);
                    cmd.Parameters.AddWithValue("@mamon", mamon);
                    cmd.Parameters.AddWithValue("@tenmon", tenmon);
                    cmd.Parameters.AddWithValue("@heso", hesoValue);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật môn học thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Không thể cập nhật môn học!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

     
        private void btnxoa_Click(object sender, EventArgs e)
        {
            string mamon = txtmamh.Text.Trim();

            DialogResult confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa môn học này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "DELETE FROM monhoc WHERE mamon = @mamon";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@mamon", mamon);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Xóa môn học thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy môn học để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnthoat_Click(object sender, EventArgs e)
        {
            DialogResult h = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thông Báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (h == DialogResult.OK)
            {
                this.Close();
            }
        }
    }
}
