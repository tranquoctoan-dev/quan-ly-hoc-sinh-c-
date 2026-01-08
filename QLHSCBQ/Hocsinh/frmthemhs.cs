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

namespace QLHSCBQ
{
    public partial class frmthemhs : Form
    {
        public frmthemhs()
        {
            InitializeComponent();
        }
        public void LoadHocSinhData(string mahs)
        {
            string connectionString = @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT mahs, tenhs, gioitinh, ngaysinh, quequan FROM hocsinh WHERE mahs = @mahs";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@mahs", mahs);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        MessageBox.Show("Mã học sinh đã tồn tại, vui lòng nhập mã khác!", "Lỗi trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Lỗi khi thêm học sinh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi không xác định: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private frmhs parentForm;

        public frmthemhs(frmhs parent)
        {
            InitializeComponent();
            this.parentForm = parent;
        }


        private void ClearFields()
        {
            txtmahs.Clear();
            txttenhs.Clear();
            txtquequan.Clear();
            cbogt.SelectedIndex = -1;
            cbomalop.SelectedIndex = -1;
        }


        private void btnthoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtmahs_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtngaysinh_TextChanged(object sender, EventArgs e)
        {

        }

        private void txttenhs_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtquequan_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbogt_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void btnluu_Click(object sender, EventArgs e)
        {
           
        }



        private void dgvhs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmthemhs_Load(object sender, EventArgs e)
        {
            cbogt.Items.Add("Nam");
            cbogt.Items.Add("Nữ");
            cbogt.SelectedIndex = 0;

            string connectionString = @"Data Source=HOANGMAN201;Initial Catalog=QLHSTHPT;Integrated Security=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT malop FROM lop";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        cbomalop.Items.Add(reader["malop"].ToString());
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải danh sách lớp: " + ex.Message);
                }
            }
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dtpngaysinh_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnthoat_Click_1(object sender, EventArgs e)
        {
            DialogResult h = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thông Báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (h == DialogResult.OK)
            {
                this.Close();
            }
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            string mahs = txtmahs.Text.Trim();
            string tenhs = txttenhs.Text.Trim();
            string gioitinh = cbogt.SelectedItem?.ToString();
            string ngaysinh = txtngaysinh.Text.Trim();
            string quequan = txtquequan.Text.Trim();
            string malop = cbomalop.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(mahs) || string.IsNullOrEmpty(tenhs) || string.IsNullOrEmpty(gioitinh)
                || string.IsNullOrEmpty(ngaysinh) || string.IsNullOrEmpty(quequan) || string.IsNullOrEmpty(malop))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Bạn có muốn thêm học sinh này không?", "Xác nhận", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (confirm != DialogResult.OK)
                return;

            string connectionString = @"Server=HOANGMAN201;Database=QLHSTHPT;Integrated Security=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "INSERT INTO hocsinh (mahs, tenhs, gioitinh, ngaysinh, quequan, malop) " +
                                   "VALUES (@mahs, @tenhs, @gioitinh, @ngaysinh, @quequan, @malop)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@mahs", mahs);
                    cmd.Parameters.AddWithValue("@tenhs", tenhs);
                    cmd.Parameters.AddWithValue("@gioitinh", gioitinh);
                  
                    cmd.Parameters.AddWithValue("@ngaysinh", ngaysinh);

                    cmd.Parameters.AddWithValue("@quequan", quequan);
                    cmd.Parameters.AddWithValue("@malop", malop);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Thêm học sinh thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFields();
                        txtmahs.Focus();

                        parentForm.LoadHocSinhData(mahs);
                    }

                    else
                    {
                        MessageBox.Show("Thêm học sinh thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        MessageBox.Show("Mã học sinh đã tồn tại, vui lòng nhập mã khác!", "Lỗi trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Lỗi khi thêm học sinh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi không xác định: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cbogt_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void dtpngaysinh_ValueChanged_1(object sender, EventArgs e)
        {
            var gunaDateTimePicker = new Guna.UI2.WinForms.Guna2DateTimePicker();

            gunaDateTimePicker.BorderRadius = 10;             
            gunaDateTimePicker.FillColor = Color.White;        
            gunaDateTimePicker.ForeColor = Color.Black;         
            gunaDateTimePicker.Font = new Font("Segoe UI", 10); 
            gunaDateTimePicker.Format = DateTimePickerFormat.Long;
            gunaDateTimePicker.Size = new Size(250, 36);    

            this.Controls.Add(gunaDateTimePicker);

        }

        private void txtngaysinh_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}