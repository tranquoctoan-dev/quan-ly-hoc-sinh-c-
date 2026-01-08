using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLHSCBQ.Diem
{
    public partial class frmthemdiem : Form
    {
        public frmthemdiem()
        {

            InitializeComponent();
        }


        string connectionString = @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";
        private void frmthemdiem_Load(object sender, EventArgs e)
        {          
            LoadNamHoc();
        }

        private void LoadNamHoc()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT DISTINCT namhoc FROM diem";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    cbonamhoc.Items.Clear();

                    while (reader.Read())
                    {
                        cbonamhoc.Items.Add(reader["namhoc"].ToString());
                    }

                    
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu năm học: " + ex.Message);
            }
        }

        private string GetTenHS(string mahs)
        {
            string tenhs = "";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT tenhs FROM hocsinh WHERE mahs = @mahs";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@mahs", mahs);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        tenhs = reader["tenhs"].ToString();
                    }
                    reader.Close();
                }
            }
            return tenhs;
        }


        private void btnluu_Click(object sender, EventArgs e)
        {
           
        }


  
        private bool CheckMamonExists(string mamon)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM monhoc WHERE mamon = @mamon";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@mamon", mamon);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }




   
       

        private void btnthoat_Click(object sender, EventArgs e)
        {
            
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            string mahs = txtmahs.Text.Trim();
            string mamon = txtmamon.Text.Trim();
            string namhoc = cbonamhoc.Text.Trim();

            if (string.IsNullOrEmpty(mahs) || string.IsNullOrEmpty(mamon) || string.IsNullOrEmpty(namhoc))
            {
                MessageBox.Show("Mã học sinh, mã môn và năm học không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string tenhs = GetTenHS(mahs);
            if (string.IsNullOrEmpty(tenhs))
            {
                MessageBox.Show("Mã học sinh không tồn tại! Vui lòng kiểm tra lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!CheckMamonExists(mamon))
            {
                MessageBox.Show("Mã môn học không tồn tại! Vui lòng kiểm tra lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txthocky.Text.Trim(), out int hocky) || (hocky != 1 && hocky != 2))
            {
                MessageBox.Show("Học kỳ chỉ có thể là 1 hoặc 2!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!float.TryParse(txtdiem15p.Text.Trim(), out float diem15p) || diem15p < 0 || diem15p > 10 ||
                !float.TryParse(txtdiem1t.Text.Trim(), out float diem1t) || diem1t < 0 || diem1t > 10 ||
                !float.TryParse(txtdiemthi.Text.Trim(), out float diemthi) || diemthi < 0 || diemthi > 10)
            {
                MessageBox.Show("Tất cả điểm phải nằm trong khoảng từ 0 đến 10!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ✅ Làm tròn điểm TB tới 1 chữ số thập phân
            float diemtb = (float)Math.Round((diem15p + diem1t + diemthi) / 3, 1);

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn lưu dữ liệu không?", "Xác nhận lưu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
                return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string checkQuery = "SELECT COUNT(*) FROM diem WHERE mahs = @mahs AND mamon = @mamon AND namhoc = @namhoc AND hocky = @hocky";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@mahs", mahs);
                    checkCmd.Parameters.AddWithValue("@mamon", mamon);
                    checkCmd.Parameters.AddWithValue("@namhoc", namhoc);
                    checkCmd.Parameters.AddWithValue("@hocky", hocky);

                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        DialogResult updateResult = MessageBox.Show("Điểm đã tồn tại. Bạn có muốn cập nhật không?", "Cập nhật điểm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (updateResult == DialogResult.Yes)
                        {
                            string updateQuery = @"UPDATE diem 
                        SET diem15p = @diem15p, diem1t = @diem1t, diemthi = @diemthi, diemtb = @diemtb
                        WHERE mahs = @mahs AND mamon = @mamon AND namhoc = @namhoc AND hocky = @hocky";

                            using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                            {
                                updateCmd.Parameters.AddWithValue("@diem15p", diem15p);
                                updateCmd.Parameters.AddWithValue("@diem1t", diem1t);
                                updateCmd.Parameters.AddWithValue("@diemthi", diemthi);
                                updateCmd.Parameters.AddWithValue("@diemtb", diemtb);
                                updateCmd.Parameters.AddWithValue("@mahs", mahs);
                                updateCmd.Parameters.AddWithValue("@mamon", mamon);
                                updateCmd.Parameters.AddWithValue("@namhoc", namhoc);
                                updateCmd.Parameters.AddWithValue("@hocky", hocky);

                                updateCmd.ExecuteNonQuery();
                                MessageBox.Show("Cập nhật điểm thành công!", "Thông báo");
                            }
                        }
                    }
                    else
                    {
                        string insertQuery = @"INSERT INTO diem (mahs, tenhs, mamon, namhoc, hocky, diem15p, diem1t, diemthi, diemtb)
                    VALUES (@mahs, @tenhs, @mamon, @namhoc, @hocky, @diem15p, @diem1t, @diemthi, @diemtb)";

                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@mahs", mahs);
                            insertCmd.Parameters.AddWithValue("@tenhs", tenhs);
                            insertCmd.Parameters.AddWithValue("@mamon", mamon);
                            insertCmd.Parameters.AddWithValue("@namhoc", namhoc);
                            insertCmd.Parameters.AddWithValue("@hocky", hocky);
                            insertCmd.Parameters.AddWithValue("@diem15p", diem15p);
                            insertCmd.Parameters.AddWithValue("@diem1t", diem1t);
                            insertCmd.Parameters.AddWithValue("@diemthi", diemthi);
                            insertCmd.Parameters.AddWithValue("@diemtb", diemtb);

                            insertCmd.ExecuteNonQuery();
                            MessageBox.Show("Thêm điểm thành công!", "Thông báo");
                        }
                    }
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

        private void cbonamhoc_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
