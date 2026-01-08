using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Excel = Microsoft.Office.Interop.Excel;


namespace QLHSCBQ.Diem
{
    public partial class frmdiem : Form
    {
            public frmdiem()
            {
                InitializeComponent();
            }
            string connectionString = @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";
            private void LoadData()
            {
                string query = "SELECT mahs, tenhs, mamon, namhoc, hocky, diem15p, diem1t, diemthi, ROUND(diemtb, 1) AS diemtb FROM diem";

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvdiem.DataSource = dt;

  
                        if (dgvdiem.Columns.Contains("diemtb"))
                        {
                            dgvdiem.Columns["diemtb"].DefaultCellStyle.Format = "N1";
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
                }
            }



        private void TimKiemDiem()
        {
            string keyword = txttim.Text.Trim();
            string hocky = cbohocky.Text.Trim();
            string namhoc = cbonamhoc.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!");
                dgvdiem.DataSource = null;
                return;
            }

            if (!rdomahs.Checked && !rdotenhs.Checked)
            {
                MessageBox.Show("Vui lòng chọn tìm theo Mã HS hoặc Tên HS!");
                dgvdiem.DataSource = null;
                return;
            }
            StringBuilder query = new StringBuilder("SELECT mahs, tenhs, mamon, namhoc, hocky, diem15p, diem1t, diemthi, ROUND(diemtb, 1) AS diemtb FROM diem WHERE 1=1");
            List<SqlParameter> parameters = new List<SqlParameter>();

            if (!string.IsNullOrEmpty(hocky))
            {
                query.Append(" AND hocky = @hocky");
                parameters.Add(new SqlParameter("@hocky", hocky));
            }

            if (!string.IsNullOrEmpty(namhoc))
            {
                query.Append(" AND namhoc = @namhoc");
                parameters.Add(new SqlParameter("@namhoc", namhoc));
            }

            if (rdomahs.Checked)
            {
                query.Append(" AND mahs LIKE @keyword");
                parameters.Add(new SqlParameter("@keyword", "%" + keyword + "%"));
            }
            else if (rdotenhs.Checked)
            {
                query.Append(" AND tenhs LIKE @keyword");
                parameters.Add(new SqlParameter("@keyword", "%" + keyword + "%"));
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query.ToString(), conn))
                    {
                        cmd.Parameters.AddRange(parameters.ToArray());

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Không tìm thấy kết quả phù hợp!");
                            dgvdiem.DataSource = null;
                        }
                        else
                        {
                            dgvdiem.DataSource = dt;

                            if (dgvdiem.Columns.Contains("diemtb"))
                            {
                                dgvdiem.Columns["diemtb"].DefaultCellStyle.Format = "N1";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message);
                dgvdiem.DataSource = null;
            }
        }
        private void LoadComboBoxData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Load Học kỳ (không trùng lặp)
                    SqlCommand cmdHK = new SqlCommand("SELECT DISTINCT hocky FROM diem", conn);
                    SqlDataReader readerHK = cmdHK.ExecuteReader();
                    cbohocky.Items.Clear();
                    while (readerHK.Read())
                    {
                        cbohocky.Items.Add(readerHK["hocky"].ToString());
                    }
                    readerHK.Close();

                    // Load Năm học (không trùng lặp)
                    SqlCommand cmdNH = new SqlCommand("SELECT DISTINCT namhoc FROM diem", conn);
                    SqlDataReader readerNH = cmdNH.ExecuteReader();
                    cbonamhoc.Items.Clear();
                    while (readerNH.Read())
                    {
                        cbonamhoc.Items.Add(readerNH["namhoc"].ToString());
                    }
                    readerNH.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi load ComboBox: " + ex.Message);
                }
            }
        }


        private void txttim_TextChanged(object sender, EventArgs e)
        {

        }

        private void btntim_Click(object sender, EventArgs e)
        {
            TimKiemDiem();
        }
        private void frmdiem_Load(object sender, EventArgs e)
        {
            LoadComboBoxData();
        }

        private void btntim_Click_1(object sender, EventArgs e)
        {
            TimKiemDiem();
        }

        private void btnthem_Click_1(object sender, EventArgs e)
        {
            frmthemdiem frmthem = new frmthemdiem();
            frmthem.ShowDialog();
        }

      

        private void btnloaddl_Click_1(object sender, EventArgs e)
        {
            LoadData();
        } 
        private void dgvdiem_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        string selectedMaHS = null;
        string selectedMaMon = null;
        string selectedNamHoc = null;
        string selectedHocKy = null;

        private void dgvdiem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvdiem.Rows[e.RowIndex];

                selectedMaHS = row.Cells["mahs"].Value.ToString();
                selectedMaMon = row.Cells["mamon"].Value.ToString();
                selectedNamHoc = row.Cells["namhoc"].Value.ToString();
                selectedHocKy = row.Cells["hocky"].Value.ToString();
            }
        }

        private void btnsua_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void btnsua_Click_1(object sender, EventArgs e)
        {
            if (selectedMaHS == null || selectedMaMon == null || selectedNamHoc == null || selectedHocKy == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa.");
                return;
            }

            DataGridViewRow selectedRow = dgvdiem.CurrentRow;

            string mahs = selectedRow.Cells["mahs"].Value.ToString();
            string mamon = selectedRow.Cells["mamon"].Value.ToString();
            string namhoc = selectedRow.Cells["namhoc"].Value.ToString();
            string hocky = selectedRow.Cells["hocky"].Value.ToString();
            string diem15p = selectedRow.Cells["diem15p"].Value.ToString();
            string diem1t = selectedRow.Cells["diem1t"].Value.ToString();
            string diemthi = selectedRow.Cells["diemthi"].Value.ToString();
            string diemtb = selectedRow.Cells["diemtb"].Value.ToString();

            frmxoasuadiem frmSua = new frmxoasuadiem();
            frmSua.LoadDataFromDiem(mahs, mamon, namhoc, hocky, diem15p, diem1t, diemthi, diemtb);
            frmSua.ShowDialog();
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (selectedMaHS == null || selectedMaMon == null || selectedNamHoc == null || selectedHocKy == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa.");
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa dòng đã chọn?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string deleteQuery = "DELETE FROM diem WHERE mahs = @mahs AND mamon = @mamon AND namhoc = @namhoc AND hocky = @hocky";
                        using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@mahs", selectedMaHS);
                            cmd.Parameters.AddWithValue("@mamon", selectedMaMon);
                            cmd.Parameters.AddWithValue("@namhoc", selectedNamHoc);
                            cmd.Parameters.AddWithValue("@hocky", selectedHocKy);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Xóa thành công!");
                                LoadData(); 
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy dòng cần xóa.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
            }
        }

        private void btnindl_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvdiem.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để in!");
                    return;
                }

                Excel.Application excelApp = new Excel.Application();
                excelApp.Visible = true; 

                Excel.Workbook workbook = excelApp.Workbooks.Add(Type.Missing);
                Excel._Worksheet worksheet = workbook.ActiveSheet;
                worksheet.Name = "DanhSachDiem";

                for (int i = 0; i < dgvdiem.Columns.Count; i++)
                {
                    worksheet.Cells[1, i + 1] = dgvdiem.Columns[i].HeaderText;
                    worksheet.Cells[1, i + 1].Font.Bold = true;
                    worksheet.Cells[1, i + 1].Interior.Color = ColorTranslator.ToOle(Color.LightGray);
                }

                for (int i = 0; i < dgvdiem.Rows.Count; i++)
                {
                    for (int j = 0; j < dgvdiem.Columns.Count; j++)
                    {
                        worksheet.Cells[i + 2, j + 1] = dgvdiem.Rows[i].Cells[j].Value?.ToString();
                    }
                }

             
                worksheet.Columns.AutoFit();

              
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất dữ liệu: " + ex.Message);
            }
        }


    }
}
