using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QLHSCBQ
{
    public partial class frmthemlop : Form
    {
        private frmlop parentForm;

        public frmthemlop()
        {
            InitializeComponent();
        }

        public frmthemlop(frmlop parent)
        {
            InitializeComponent();
            parentForm = parent;
        }

        string connectionString = @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";

        private void frmthemlop_Load(object sender, EventArgs e)
        {
            cbonamhoc.Items.AddRange(new string[] { "2024-2025", "2025-2026" });
            cbonamhoc.SelectedIndex = 0;
        }

        // ======================================================
        // 1️⃣ Khi nhập MÃ LỚP
        // ======================================================
        private void txtmalop_TextChanged(object sender, EventArgs e)
        {
            string malop = txtmalop.Text.Trim().ToUpper();

            if (string.IsNullOrEmpty(malop))
                return;

            // Mã lớp bắt buộc phải bắt đầu bằng chữ 'L'
            if (!malop.StartsWith("L"))
            {
                MessageBox.Show("Mã lớp phải bắt đầu bằng chữ 'L'! Ví dụ: L001, L10A1, L12C3", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtmalop.Clear();
                return;
            }
        }

        // ======================================================
        // 2️⃣ Khi nhập TÊN LỚP → tự động ràng buộc KHỐI
        // ======================================================
        private void txttenlop_TextChanged(object sender, EventArgs e)
        {
            string tenlop = txttenlop.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenlop))
            {
                txtkhoi.Clear();
                return;
            }

            // Bắt buộc phải bắt đầu bằng chữ "Lớp"
            if (!tenlop.StartsWith("Lớp", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Tên lớp phải bắt đầu bằng chữ 'Lớp'! Ví dụ: Lớp 10A1", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txttenlop.Clear();
                txtkhoi.Clear();
                return;
            }

            // Kiểm tra định dạng hợp lệ
            Regex regex = new Regex(@"^Lớp\s(10|11|12)[A-Z]\d+$", RegexOptions.IgnoreCase);
            if (regex.IsMatch(tenlop))
            {
                // Lấy ra đúng số khối (10, 11, 12)
                Match match = Regex.Match(tenlop, @"(10|11|12)");
                if (match.Success)
                {
                    txtkhoi.Text = match.Value;
                }
            }
            else
            {
                txtkhoi.Clear();
            }
        }

        // ======================================================
        // 3️⃣ Làm sạch dữ liệu
        // ======================================================
        private void ClearFields()
        {
            txtmalop.Clear();
            txttenlop.Clear();
            txtgvcn.Clear();
            txtkhoi.Clear();
            cbonamhoc.SelectedIndex = 0;
        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ======================================================
        // 4️⃣ Nút "THÊM" – kiểm tra GVCN tồn tại & thêm lớp
        // ======================================================
        private void btnthem_Click(object sender, EventArgs e)
        {
            string malop = txtmalop.Text.Trim().ToUpper();
            string tenlop = txttenlop.Text.Trim();
            string gvcn = txtgvcn.Text.Trim();
            string khoi = txtkhoi.Text.Trim();
            string namhoc = cbonamhoc.SelectedItem?.ToString();

            // Kiểm tra nhập đủ
            if (string.IsNullOrWhiteSpace(malop) ||
                string.IsNullOrWhiteSpace(tenlop) ||
                string.IsNullOrWhiteSpace(gvcn) ||
                string.IsNullOrWhiteSpace(khoi) ||
                string.IsNullOrWhiteSpace(namhoc))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin lớp học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra mã lớp (chỉ cần bắt đầu bằng 'L')
            if (!malop.StartsWith("L"))
            {
                MessageBox.Show("Mã lớp phải bắt đầu bằng chữ 'L'!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kiểm tra định dạng tên lớp
            Regex regexTenlop = new Regex(@"^Lớp\s(10|11|12)[A-Z]\d+$", RegexOptions.IgnoreCase);
            if (!regexTenlop.IsMatch(tenlop))
            {
                MessageBox.Show("Tên lớp không hợp lệ! Ví dụ đúng: Lớp 10A1, Lớp 11B2, Lớp 12C1", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Ràng buộc khối với tên lớp
            Match match = Regex.Match(tenlop, @"(10|11|12)");
            if (match.Success)
            {
                string khoiTuTen = match.Value;
                if (khoi != khoiTuTen)
                {
                    MessageBox.Show($"Khối phải trùng với tên lớp! (Khối đúng là {khoiTuTen})", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // ✅ KIỂM TRA GIÁO VIÊN TỒN TẠI
                    string checkGV = "SELECT COUNT(*) FROM giaovien WHERE magv = @magv OR tengv = @magv";
                    SqlCommand gvCmd = new SqlCommand(checkGV, conn);
                    gvCmd.Parameters.AddWithValue("@magv", gvcn);
                    int gvCount = (int)gvCmd.ExecuteScalar();

                    if (gvCount == 0)
                    {
                        MessageBox.Show("Giáo viên không tồn tại! Vui lòng kiểm tra lại mã hoặc tên giáo viên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Kiểm tra trùng mã lớp
                    string checkQuery = "SELECT COUNT(*) FROM lop WHERE malop = @malop";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@malop", malop);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Mã lớp đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Thêm lớp
                    string insertQuery = "INSERT INTO lop (malop, tenlop, khoi, namhoc, GVCN) VALUES (@malop, @tenlop, @khoi, @namhoc, @gvcn)";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@malop", malop);
                    insertCmd.Parameters.AddWithValue("@tenlop", tenlop);
                    insertCmd.Parameters.AddWithValue("@khoi", khoi);
                    insertCmd.Parameters.AddWithValue("@namhoc", namhoc);
                    insertCmd.Parameters.AddWithValue("@gvcn", gvcn);

                    int rowsAffected = insertCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Thêm lớp thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Không thể thêm lớp.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thêm lớp: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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
