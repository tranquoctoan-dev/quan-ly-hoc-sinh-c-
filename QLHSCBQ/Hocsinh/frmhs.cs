using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace QLHSCBQ
{
    public partial class frmhs : Form
    {
        public frmhs()
        {
            InitializeComponent();
        }

        string connectionString = @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";

        public void LoadHocSinhData(string mahs)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT mahs, tenhs, gioitinh, ngaysinh, quequan, malop FROM hocsinh WHERE mahs = @mahs";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@mahs", mahs);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvhs.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải học sinh mới thêm: " + ex.Message);
                }
            }
        }


        private void LoadAllHocSinhData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT mahs, tenhs, gioitinh, ngaysinh, quequan, malop FROM hocsinh";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvhs.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải toàn bộ dữ liệu học sinh: " + ex.Message);
                }
            }
        }

        private void frmhs_Load(object sender, EventArgs e)
        {
            dgvhs.DataSource = null;
            dgvhs.Rows.Clear();

            dgvhs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvhs.MultiSelect = false;

           
        }



        private void btntim_Click(object sender, EventArgs e)
        {

        }

        private void btnloaddl_Click(object sender, EventArgs e)
        {
            LoadAllHocSinhData();  
        }

        private void txttim_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txttim.Text))
            {
                dgvhs.DataSource = null;
                dgvhs.Rows.Clear();
            }
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            frmthemhs form = new frmthemhs(this);
            form.ShowDialog();
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            frmsuaxoa frmsuaxoa = new frmsuaxoa();
            frmsuaxoa.ShowDialog();
        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvhs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e) { }

        private void radioButton2_CheckedChanged(object sender, EventArgs e) { }

        private void cbolop_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnchuyen_Click(object sender, EventArgs e)
        {
            frmchuyenlop frmchuyen = new frmchuyenlop();
            frmchuyen.ShowDialog();
        }



        private void btnindl_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string tukhoa = txttim.Text.Trim();
           
            if (string.IsNullOrEmpty(tukhoa))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "";
                    SqlCommand cmd;

                    if (rdomahs.Checked)
                    {
                        query = "SELECT mahs, tenhs, gioitinh, ngaysinh, quequan, malop FROM hocsinh WHERE mahs LIKE @keyword";
                    }
                    else if (rdotenhs.Checked)
                    {
                        query = "SELECT mahs, tenhs, gioitinh, ngaysinh, quequan, malop FROM hocsinh WHERE tenhs LIKE @keyword";
                    }
                    else
                    {
                        MessageBox.Show("Vui lòng chọn kiểu tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                   

                    cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@keyword", "%" + tukhoa + "%");
                  

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        dgvhs.DataSource = dt;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy học sinh nào!", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dgvhs.DataSource = null;
                        dgvhs.Rows.Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
                }
            }
        }


        private void guna2Button5_Click(object sender, EventArgs e)
        {
        }



        private void guna2Button6_Click(object sender, EventArgs e)
        {
            frmthemhs form = new frmthemhs(this);
            form.ShowDialog();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            if (dgvhs.Rows.Count > 0)
            {
                try
                {
                    Excel.Application excelApp = new Excel.Application();
                    excelApp.Visible = true;
                    Excel.Workbook workbook = excelApp.Workbooks.Add();
                    Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];

                    for (int col = 0; col < dgvhs.Columns.Count; col++)
                    {
                        worksheet.Cells[1, col + 1] = dgvhs.Columns[col].HeaderText;
                    }

                    for (int row = 0; row < dgvhs.Rows.Count; row++)
                    {
                        for (int col = 0; col < dgvhs.Columns.Count; col++)
                        {
                            if (dgvhs.Rows[row].Cells[col].Value != null)
                            {
                                worksheet.Cells[row + 2, col + 1] = dgvhs.Rows[row].Cells[col].Value.ToString();
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất dữ liệu ra Excel: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            LoadAllHocSinhData();
        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            frmchuyenlop frmchuyenlop = new frmchuyenlop();
            frmchuyenlop.Show();
        }


        private void btnsua_Click_1(object sender, EventArgs e)
        {
            if (dgvhs.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một học sinh để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = dgvhs.SelectedRows[0];
            string mahs = selectedRow.Cells["mahs"].Value.ToString();
            string tenhs = selectedRow.Cells["tenhs"].Value.ToString();
            string gioitinh = selectedRow.Cells["gioitinh"].Value.ToString();
            string ngaysinh = selectedRow.Cells["ngaysinh"].Value.ToString();
            string quequan = selectedRow.Cells["quequan"].Value.ToString();
            string malop = selectedRow.Cells["malop"].Value.ToString();

            frmsuaxoa formSua = new frmsuaxoa(mahs, tenhs, gioitinh, ngaysinh, quequan, malop);
            formSua.ShowDialog();
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (dgvhs.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một học sinh để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa học sinh này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                DataGridViewRow selectedRow = dgvhs.SelectedRows[0];
                string mahs = selectedRow.Cells["mahs"].Value.ToString();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "DELETE FROM hocsinh WHERE mahs = @mahs";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@mahs", mahs);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa học sinh thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadAllHocSinhData(); 
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy học sinh để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa học sinh: " + ex.Message);
                    }
                }
            }
        }

    }





}

