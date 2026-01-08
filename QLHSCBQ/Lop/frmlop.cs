using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Excel = Microsoft.Office.Interop.Excel;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace QLHSCBQ
{
    public partial class frmlop : Form
    {
        public frmlop()
        {
            InitializeComponent();
        }
        string connectionString = @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";
        private void LoadLopData()
        {
            if (string.IsNullOrWhiteSpace(txttim.Text))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dgvlop.DataSource = null;
                return;
            }

            string condition = "";
            if (rdomalop.Checked)
            {
                condition = "malop LIKE @keyword";
            }
            else if (rdogvcn.Checked)
            {
                condition = "GVCN LIKE @keyword";
            }
            else
            {
                MessageBox.Show("Vui lòng chọn cách tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dgvlop.DataSource = null;
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = $"SELECT malop, tenlop, khoi, namhoc, GVCN FROM lop WHERE {condition}";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@keyword", "%" + txttim.Text.Trim() + "%");

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        dgvlop.DataSource = dt;
                    }
                    else
                    {
                        dgvlop.DataSource = null;

                       
                        if (rdomalop.Checked)
                        {
                            MessageBox.Show("Không tìm thấy mã lớp phù hợp.", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (rdogvcn.Checked)
                        {
                            MessageBox.Show("Không tìm thấy giáo viên chủ nhiệm phù hợp.", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi truy vấn dữ liệu: " + ex.Message);
                    dgvlop.DataSource = null;
                }
            }
        }



        private void dgvlop_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txttim_TextChanged(object sender, EventArgs e)
        {

        }

        private void btntim_Click(object sender, EventArgs e)
        {
            LoadLopData();
        }


        private void rdomalop_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdogvcn_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            frmthemlop frmthemlop = new frmthemlop(this); 
            frmthemlop.ShowDialog();
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            frmxoasualop frmxoasualop = new frmxoasualop(); 
            frmxoasualop.ShowDialog();
        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void lop_Load(object sender, EventArgs e)
        {
            dgvlop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvlop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnchuyen_Click(object sender, EventArgs e)
        {
          

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            LoadLopData();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            frmthemlop frmthemlop = new frmthemlop(this);
            frmthemlop.ShowDialog();
        }

        private void LoadAllLop()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT malop, tenlop, khoi, namhoc, GVCN FROM lop";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvlop.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (dgvlop.CurrentRow != null)
            {
                DataGridViewRow row = dgvlop.CurrentRow;

                string malop = row.Cells["malop"].Value?.ToString();
                string tenlop = row.Cells["tenlop"].Value?.ToString();
                string khoi = row.Cells["khoi"].Value?.ToString();
                string namhoc = row.Cells["namhoc"].Value?.ToString();
                string gvcn = row.Cells["GVCN"].Value?.ToString();

                frmxoasualop formSua = new frmxoasualop(malop, tenlop, khoi, namhoc, gvcn);
                formSua.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn lớp cần sửa!");
            }
        }

        private void txttim_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnload_Click(object sender, EventArgs e)
        {
            LoadAllLop ();
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (dgvlop.CurrentRow != null)
            {
                string malop = dgvlop.CurrentRow.Cells["malop"].Value?.ToString();

                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xoá lớp có mã: " + malop + " ?",
                                                      "Xác nhận xoá",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        try
                        {
                            conn.Open();
                            string query = "DELETE FROM lop WHERE malop = @malop";
                            SqlCommand cmd = new SqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@malop", malop);
                            int rowsAffected = cmd.ExecuteNonQuery();
                            conn.Close();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Xoá thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadAllLop(); // Cập nhật lại bảng
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy lớp để xoá!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi khi xoá: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn lớp cần xoá!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnin_Click(object sender, EventArgs e)
        {
            if (dgvlop.Rows.Count > 0)
            {
                try
                {
                    Excel.Application excelApp = new Excel.Application();
                    excelApp.Application.Workbooks.Add(Type.Missing);
                    Excel._Worksheet worksheet = (Excel._Worksheet)excelApp.ActiveSheet;
                    worksheet.Name = "Danh sách lớp";

                    // Xuất tiêu đề cột
                    for (int i = 0; i < dgvlop.Columns.Count; i++)
                    {
                        worksheet.Cells[1, i + 1] = dgvlop.Columns[i].HeaderText;
                    }

                    // Xuất từng dòng
                    for (int i = 0; i < dgvlop.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgvlop.Columns.Count; j++)
                        {
                            worksheet.Cells[i + 2, j + 1] = dgvlop.Rows[i].Cells[j].Value?.ToString();
                        }
                    }

                    // Auto fit
                    worksheet.Columns.AutoFit();

                    // Hiển thị Excel
                    excelApp.Visible = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

    }
}
