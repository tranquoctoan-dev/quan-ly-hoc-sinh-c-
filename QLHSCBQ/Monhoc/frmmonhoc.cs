using System;
using System.Data;
using System.Data.SqlClient;
using Excel = Microsoft.Office.Interop.Excel;
using System.Windows.Forms;

namespace QLHSCBQ.monhoc
{
    public partial class frmmonhoc : Form
    {

        string connectionString = @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";
        public frmmonhoc()
        {
            InitializeComponent();
        }


        private void btntim_Click(object sender, EventArgs e)
        {

        }

        private void frmmonhoc_Load(object sender, EventArgs e)
        {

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

        private void btnthem_Click(object sender, EventArgs e)
        {

        }

        private void btnsua_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            frmthemmh frmthem = new frmthemmh();
            frmthem.ShowDialog();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {

            string searchTerm = txttim.Text.Trim();


            if (string.IsNullOrEmpty(searchTerm))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!");
                return;
            }


            string query = "";


            if (rdomamh.Checked)
            {
                query = "SELECT mamon, tenmon, heso FROM monhoc WHERE mamon LIKE @searchTerm";
            }
            else if (rdotenmh.Checked)
            {
                query = "SELECT mamon, tenmon, heso FROM monhoc WHERE tenmon LIKE @searchTerm";
            }
            else
            {
                MessageBox.Show("Vui lòng chọn loại tìm kiếm: Mã môn hoặc Tên môn!");
                return;
            }

            try
            {

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {

                        cmd.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");


                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);


                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Không tìm thấy dữ liệu phù hợp!");
                            dgvmh.DataSource = null;
                        }
                        else
                        {

                            dgvmh.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }



        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;

        }

        private void btnload_Click(object sender, EventArgs e)
        {
            string query = "SELECT mamon, tenmon, heso FROM monhoc";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, conn);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);

                    // Đưa dữ liệu vào DataGridView
                    dgvmh.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnsua_Click_1(object sender, EventArgs e)
        {
            if (dgvmh.CurrentRow != null)

            {
                DataGridViewRow selectedRow = dgvmh.CurrentRow;
                string mamon = selectedRow.Cells["mamon"].Value.ToString();
                string tenmon = selectedRow.Cells["tenmon"].Value.ToString();
                string heso = selectedRow.Cells["heso"].Value.ToString();


                frmsuaxoamh frmSua = new frmsuaxoamh(mamon, tenmon, heso);

             
                if (frmSua.ShowDialog() == DialogResult.OK)
                {
                    btnload.PerformClick();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn môn học để sửa!");
            }
        }


        private void dgvmh_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (dgvmh.CurrentRow != null)
            {
                DataGridViewRow selectedRow = dgvmh.CurrentRow;
                string mamon = selectedRow.Cells["mamon"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa môn học có mã '{mamon}' không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            conn.Open();

                            string query = "DELETE FROM monhoc WHERE mamon = @mamon";

                            using (SqlCommand cmd = new SqlCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@mamon", mamon);
                                int rowsAffected = cmd.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Xóa thành công!");
                                    btnload.PerformClick();
                                }
                                else
                                {
                                    MessageBox.Show("Không tìm thấy môn học để xóa!");
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn môn học để xóa!");
            }
        }

        private void btnin_Click(object sender, EventArgs e)
        {
            if (dgvmh.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để in ra Excel!");
                return;
            }

            try
            {
                Excel.Application excelApp = new Excel.Application();
                Excel.Workbook workbook = excelApp.Workbooks.Add(Type.Missing);
                Excel.Worksheet worksheet = workbook.ActiveSheet;
                worksheet.Name = "DanhSachMonHoc";

              
                for (int i = 0; i < dgvmh.Columns.Count; i++)
                {
                    worksheet.Cells[1, i + 1] = dgvmh.Columns[i].HeaderText;
                }

                for (int i = 0; i < dgvmh.Rows.Count; i++)
                {
                    for (int j = 0; j < dgvmh.Columns.Count; j++)
                    {
                        if (dgvmh.Rows[i].Cells[j].Value != null)
                        {
                            worksheet.Cells[i + 2, j + 1] = dgvmh.Rows[i].Cells[j].Value.ToString();
                        }
                    }
                }

                excelApp.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message);
            }
        }

    }
}

