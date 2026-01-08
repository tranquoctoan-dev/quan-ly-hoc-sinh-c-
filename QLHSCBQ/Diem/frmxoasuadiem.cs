using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLHSCBQ.Diem
{
    public partial class frmxoasuadiem : Form
    {
        public frmxoasuadiem()
        {
            InitializeComponent();
        }
        string connectionString = @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";
        public void LoadDataFromDiem(string mahs, string mamon, string namhoc, string hocky,
                              string diem15p, string diem1t, string diemthi, string diemtb)
        {
            txtmahs.Text = mahs;
            txtmamon.Text = mamon;
            cbonamhoc.Text = namhoc;
            txthocky.Text = hocky;
            txtdiem15p.Text = diem15p;
            txtdiem1t.Text = diem1t;
            txtdiemthi.Text = diemthi;
        
        }
        private void LoadComboBoxNamHoc()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT DISTINCT namhoc FROM diem", conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    cbonamhoc.Items.Clear();
                    while (reader.Read())
                    {
                        cbonamhoc.Items.Add(reader["namhoc"].ToString());
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi load năm học: " + ex.Message);
                }
            }
        }

        private void txtmahs_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbonamhoc_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtdiem15p_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtmamon_TextChanged(object sender, EventArgs e)
        {

        }

        private void txthocky_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtdiem1t_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtdiemthi_TextChanged(object sender, EventArgs e)
        {

        }


        private void btnsua_Click(object sender, EventArgs e)
        {
            string mahs = txtmahs.Text.Trim();
            string mamon = txtmamon.Text.Trim();
            string namhoc = cbonamhoc.Text.Trim();
            string hocky = txthocky.Text.Trim();
            string diem15p = txtdiem15p.Text.Trim();
            string diem1t = txtdiem1t.Text.Trim();
            string diemthi = txtdiemthi.Text.Trim();

            if (string.IsNullOrEmpty(mahs) || string.IsNullOrEmpty(mamon) || string.IsNullOrEmpty(namhoc)
                || string.IsNullOrEmpty(hocky))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }
            if (!float.TryParse(diem15p, out float d15p) || d15p < 0 || d15p > 10 ||
                !float.TryParse(diem1t, out float d1t) || d1t < 0 || d1t > 10 ||
                !float.TryParse(diemthi, out float dthi) || dthi < 0 || dthi > 10)
            {
                MessageBox.Show("Vui lòng nhập điểm hợp lệ (0-10).");
                return;
            }
            float diemtb = (d15p + d1t * 2 + dthi * 3) / 6;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE diem 
                                     SET diem15p = @diem15p, 
                                         diem1t = @diem1t, 
                                         diemthi = @diemthi,
                                         diemtb = @diemtb
                                     WHERE mahs = @mahs AND mamon = @mamon AND namhoc = @namhoc AND hocky = @hocky";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@mahs", mahs);
                    cmd.Parameters.AddWithValue("@mamon", mamon);
                    cmd.Parameters.AddWithValue("@namhoc", namhoc);
                    cmd.Parameters.AddWithValue("@hocky", hocky);
                    cmd.Parameters.AddWithValue("@diem15p", d15p);
                    cmd.Parameters.AddWithValue("@diem1t", d1t);
                    cmd.Parameters.AddWithValue("@diemthi", dthi);
                    cmd.Parameters.AddWithValue("@diemtb", diemtb);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Cập nhật thành công!");
                        this.Close(); 
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy bản ghi để cập nhật.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message);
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

        private void frmxoasuadiem_Load(object sender, EventArgs e)
        {
            LoadComboBoxNamHoc();
        }
    }
}
