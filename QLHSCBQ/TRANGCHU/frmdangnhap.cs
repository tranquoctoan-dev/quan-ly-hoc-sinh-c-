using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QLHSCBQ
{
    public partial class frmdangnhap : Form
    {
        private readonly string connectionString =
            @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";

        public frmdangnhap()
        {
            InitializeComponent();
        }
        
        private string AuthenticateUser(string taikhoan, string matkhau)
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    const string query =
                        "SELECT quyensd FROM dangnhap WHERE taikhoan = @taikhoan AND matkhau = @matkhau";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@taikhoan", taikhoan);
                        cmd.Parameters.AddWithValue("@matkhau", matkhau);
                        object result = cmd.ExecuteScalar();
                        return result?.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }  
        private void btndn_Click(object sender, EventArgs e)
        {
            string taikhoan = (txttk.Text ?? string.Empty).Trim();
            string matkhau = txtmk.Text ?? string.Empty;           
            if (string.IsNullOrWhiteSpace(taikhoan) || string.IsNullOrEmpty(matkhau))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (taikhoan.Length < 2 || taikhoan.Length > 50)
            {
                MessageBox.Show("Tên đăng nhập phải từ 2 đến 50 ký tự!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }          
            if (!Regex.IsMatch(taikhoan, @"^[A-Za-z0-9_@]+$"))
            {
                MessageBox.Show(
                    "Tên đăng nhập chỉ được phép chứa: chữ cái (A–Z, a–z), chữ số (0–9), dấu gạch dưới (_), ký tự @; " +
                    "không có khoảng trắng hay dấu tiếng Việt.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            if (matkhau.Length < 1 || matkhau.Length > 50)
            {
                MessageBox.Show("Mật khẩu phải từ 1 đến 50 ký tự (cho phép ký tự đặc biệt)!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

          
            string quyenRaw = AuthenticateUser(taikhoan, matkhau);
            if (quyenRaw == null)
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string quyen = quyenRaw.Trim().ToLowerInvariant();
            if (quyen != "admin" && quyen != "noadmin" && quyen != "user")
            {
                MessageBox.Show("Lỗi phân quyền: Quyền người dùng không hợp lệ.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (quyen == "user") quyen = "noadmin";

            
            var mainForm = new frmmain
            {
                quyensd = quyen,  
                taikhoan = taikhoan
            };
            mainForm.Show();
            this.Hide();
        }

        private void btnthoat_Click_1(object sender, EventArgs e)
        {
            var h = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thông Báo",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (h == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        private void frmdangnhap_Load(object sender, EventArgs e)
        {       
            txttk.MaxLength = 50;
            txtmk.MaxLength = 50;            
            this.AcceptButton = btndn;
            txtmk.PasswordChar = '*';
        }  
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtmk.PasswordChar = chkHienMatKhau.Checked ? '\0' : '*';
        }
    }
}
