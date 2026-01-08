using QLHSCBQ.Giaovien;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ExcelApp = Microsoft.Office.Interop.Excel.Application;  
using ExcelDataTable = Microsoft.Office.Interop.Excel.DataTable; 
using SystemDataTable = System.Data.DataTable;


namespace QLHSCBQ
{
    public partial class frmgiaovien : Form
    {
        public frmgiaovien()
        {
            InitializeComponent();
        }

        string connectionString = @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";
        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT * FROM giaovien";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    SystemDataTable dt = new SystemDataTable(); 
                    adapter.Fill(dt);

                    dgvgv.DataSource = dt;
                    dgvgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi load dữ liệu: " + ex.Message);
                }
            }
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            frmsuaxoagv form = new frmsuaxoagv();
            form.ShowDialog();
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
            string keyword = txttim.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dgvgv.DataSource = null;
                return;
            }

            string sql = "";
            string notFoundMessage = "";

            if (rdomagv.Checked)
            {
                sql = "SELECT * FROM giaovien WHERE magv LIKE @keyword"; 
                notFoundMessage = "Không tìm thấy mã giáo viên phù hợp.";
            }
            else if (rdotengv.Checked)
            {
                sql = "SELECT * FROM giaovien WHERE tengv LIKE @keyword"; 
                notFoundMessage = "Không tìm thấy tên giáo viên phù hợp.";
            }

            else
            {
                MessageBox.Show("Vui lòng chọn phương thức tìm kiếm (Tên giáo viên hoặc SĐT).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dgvgv.DataSource = null;
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        dgvgv.DataSource = dt;
                        dgvgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                    else
                    {
                        MessageBox.Show(notFoundMessage, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dgvgv.DataSource = null;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message);
                    dgvgv.DataSource = null;
                }
            }
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            frmthemgv form1 = new frmthemgv();
            form1.ShowDialog();
        }

       

        private void btnloaddl_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnsua_Click_1(object sender, EventArgs e)
        {
            if (dgvgv.CurrentRow != null)
            {
                string magv = dgvgv.CurrentRow.Cells["magv"].Value.ToString();
                string tengv = dgvgv.CurrentRow.Cells["tengv"].Value.ToString();
                string gioitinh = dgvgv.CurrentRow.Cells["gioitinh"].Value.ToString();
                string sdt = dgvgv.CurrentRow.Cells["sdt"].Value.ToString();
                string mon = dgvgv.CurrentRow.Cells["mon"].Value.ToString();

                frmsuaxoagv form = new frmsuaxoagv(magv, tengv, gioitinh, sdt, mon);
                form.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnxoas_Click(object sender, EventArgs e)
{
  
    if (dgvgv.CurrentRow != null)
    {
        string magv = dgvgv.CurrentRow.Cells["magv"].Value.ToString();

        // Xác nhận việc xóa
        var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa giáo viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (confirm == DialogResult.Yes)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "DELETE FROM giaovien WHERE magv = @magv";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@magv", magv);

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Xóa thành công!");
                        LoadData();  
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy giáo viên để xóa.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa giáo viên: " + ex.Message);
                }
            }
        }
    }
    else
    {
        MessageBox.Show("Vui lòng chọn một giáo viên để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}

        private void btnin_Click(object sender, EventArgs e)
        {
            if (dgvgv.Rows.Count > 0)
            {
                ExcelApp excelApp = new ExcelApp();
                excelApp.Visible = true; 

                var workbook = excelApp.Workbooks.Add();
                var worksheet = workbook.Sheets[1]; 

                for (int i = 0; i < dgvgv.Columns.Count; i++)
                {
                    worksheet.Cells[1, i + 1] = dgvgv.Columns[i].HeaderText;
                }

                for (int i = 0; i < dgvgv.Rows.Count; i++)
                {
                    for (int j = 0; j < dgvgv.Columns.Count; j++)
                    {
                        worksheet.Cells[i + 2, j + 1] = dgvgv.Rows[i].Cells[j].Value?.ToString();
                    }
                }

               
            }
            else
            {
                MessageBox.Show("Không có dữ liệu để in ra Excel.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        

        private void dgvgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
