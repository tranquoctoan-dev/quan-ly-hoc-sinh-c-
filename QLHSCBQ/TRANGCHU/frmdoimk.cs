using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QLHSCBQ
{
    public partial class frmdoimk : Form
    {
        public string CurrentUser { get; set; }     
        public string CurrentRole { get; set; }      

        private string connectionString =
            @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";

        public frmdoimk()
        {
            InitializeComponent();
        }

        private void frmdoimk_Load(object sender, EventArgs e)
        {
           
            if (!string.IsNullOrEmpty(CurrentUser))
            {
                txtdn.Text = CurrentUser;
                txtdn.ReadOnly = true;
            }
        }
        
        private void btnthoat_Click(object sender, EventArgs e)
        {
            Form parentForm = Application.OpenForms["frmmain"];
            if (parentForm != null && parentForm is frmmain mainForm)
            {   
                mainForm.Invoke(new Action(() =>
                {
                    mainForm.Controls["pn1"].Controls.Clear();
                    Form trangChu = new frmtrangchu();
                    trangChu.TopLevel = false;
                    trangChu.FormBorderStyle = FormBorderStyle.None;
                    trangChu.Dock = DockStyle.Fill;
                    mainForm.Controls["pn1"].Controls.Add(trangChu);
                    trangChu.Show();
                }));
            }
        }    
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string username = txtdn.Text.Trim();
            string oldPassword = txtmk.Text;
            string newPassword = txtmkm.Text;
            string confirmPassword = txtmkm2.Text;

            if (string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(oldPassword) ||
                string.IsNullOrEmpty(newPassword) ||
                string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (username.Length < 2 || username.Length > 50)
            {
                MessageBox.Show("Tên đăng nhập phải từ 2 đến 50 ký tự!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(username, @"^[A-Za-z0-9_@]+$"))
            {
                MessageBox.Show(
                    "Tên đăng nhập chỉ được phép chứa: chữ cái A–Z, a–z; chữ số 0–9; dấu gạch dưới (_); ký tự @.\n" +
                    "Không được chứa khoảng trắng hoặc ký tự đặc biệt khác.",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if ((CurrentUser != null && CurrentUser.Equals("admin", StringComparison.OrdinalIgnoreCase)) ||
                username.Equals("admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Tài khoản ADMIN không được phép đổi mật khẩu!",
                    "Cảnh báo bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (newPassword.Length < 4 || newPassword.Length > 50)
            {
                MessageBox.Show("Mật khẩu mới phải từ 4 đến 50 ký tự!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPassword == oldPassword)
            {
                MessageBox.Show("Mật khẩu mới phải khác mật khẩu cũ.", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp.", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn đổi mật khẩu cho tài khoản này?",
                "Xác nhận đổi mật khẩu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();                   
                    string checkPasswordQuery =
                        "SELECT COUNT(*) FROM dangnhap WHERE taikhoan = @taikhoan AND matkhau = @matkhau";

                    using (SqlCommand cmdCheck = new SqlCommand(checkPasswordQuery, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@taikhoan", username);
                        cmdCheck.Parameters.AddWithValue("@matkhau", oldPassword);

                        int exist = (int)cmdCheck.ExecuteScalar();
                        if (exist == 0)
                        {
                            MessageBox.Show("Tên đăng nhập hoặc mật khẩu cũ không đúng!", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    string updatePasswordQuery =
                        "UPDATE dangnhap SET matkhau = @newPassword " +
                        "WHERE taikhoan = @taikhoan AND LOWER(taikhoan) <> 'admin'";

                    using (SqlCommand cmdUpdate = new SqlCommand(updatePasswordQuery, conn))
                    {
                        cmdUpdate.Parameters.AddWithValue("@taikhoan", username);
                        cmdUpdate.Parameters.AddWithValue("@newPassword", newPassword);

                        int rows = cmdUpdate.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Đổi mật khẩu thành công!", "Thành công",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show("Không thể đổi mật khẩu (tài khoản có thể là ADMIN).", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi hệ thống",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearFields()
        {
            txtmk.Clear();
            txtmkm.Clear();
            txtmkm2.Clear();
        }

        private void guna2Button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
