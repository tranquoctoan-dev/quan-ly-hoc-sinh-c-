using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QLHSCBQ.Giaovien
{
    public partial class frmsuaxoagv : Form
    {
        string connectionString = @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";

        public frmsuaxoagv(string magv, string tengv, string gioitinh, string sdt, string monhoc)
        {
            InitializeComponent();
            LoadGioiTinh();

            // Gán dữ liệu
            txtmagv.Text = magv;
            txttengv.Text = tengv;
            cbogt.SelectedItem = gioitinh;
            txtsdt.Text = sdt;
            txtmonhoc.Text = monhoc;

            // ❌ Không cho sửa mã giáo viên
            txtmagv.ReadOnly = true;
        }

        public frmsuaxoagv()
        {
            InitializeComponent();
        }

        private void LoadGioiTinh()
        {
            cbogt.Items.Clear();
            cbogt.Items.Add("Nam");
            cbogt.Items.Add("Nữ");
        }

        private void frmsuaxoagv_Load(object sender, EventArgs e)
        {
            if (cbogt.Items.Count == 0)
                LoadGioiTinh();
        }

        // ======================================================
        // 🔹 NÚT LƯU (CẬP NHẬT GIÁO VIÊN)
        // ======================================================
        private void btnluu_Click(object sender, EventArgs e)
        {
            string magv = txtmagv.Text.Trim().ToUpper();
            string tengv = txttengv.Text.Trim();
            string gioitinh = cbogt.SelectedItem?.ToString();
            string sdt = txtsdt.Text.Trim();
            string mon = txtmonhoc.Text.Trim();

            // 1️⃣ Kiểm tra dữ liệu trống
            if (string.IsNullOrEmpty(magv) || string.IsNullOrEmpty(tengv) ||
                string.IsNullOrEmpty(gioitinh) || string.IsNullOrEmpty(sdt) ||
                string.IsNullOrEmpty(mon))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin giáo viên!", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2️⃣ Kiểm tra mã giáo viên (phải bắt đầu bằng GV)
            if (!magv.StartsWith("GV"))
            {
                MessageBox.Show("Mã giáo viên không hợp lệ! Phải bắt đầu bằng 'GV'.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3️⃣ Kiểm tra số điện thoại hợp lệ
            if (!Regex.IsMatch(sdt, @"^\d{9,11}$"))
            {
                MessageBox.Show("Số điện thoại không hợp lệ! Phải là dãy số có 9–11 chữ số.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 4️⃣ Xác nhận người dùng
            DialogResult confirm = MessageBox.Show("Bạn có chắc chắn muốn cập nhật thông tin giáo viên này?",
                "Xác nhận cập nhật", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            // 5️⃣ Thực hiện cập nhật
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Kiểm tra xem GV có tồn tại không
                    string checkQuery = "SELECT COUNT(*) FROM giaovien WHERE magv = @magv";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@magv", magv);
                    int exists = (int)checkCmd.ExecuteScalar();

                    if (exists == 0)
                    {
                        MessageBox.Show("Giáo viên không tồn tại trong cơ sở dữ liệu!", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string updateQuery = @"UPDATE giaovien
                                           SET tengv = @tengv,
                                               gioitinh = @gioitinh,
                                               sdt = @sdt,
                                               mon = @mon
                                           WHERE magv = @magv";

                    SqlCommand cmd = new SqlCommand(updateQuery, conn);
                    cmd.Parameters.AddWithValue("@magv", magv);
                    cmd.Parameters.AddWithValue("@tengv", tengv);
                    cmd.Parameters.AddWithValue("@gioitinh", gioitinh);
                    cmd.Parameters.AddWithValue("@sdt", sdt);
                    cmd.Parameters.AddWithValue("@mon", mon);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật thông tin giáo viên thành công!", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Không thể cập nhật thông tin giáo viên!", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ======================================================
        // 🔹 NÚT THOÁT
        // ======================================================
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            DialogResult h = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thông Báo",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (h == DialogResult.OK)
            {
                this.Close();
            }
        }
    }
}
