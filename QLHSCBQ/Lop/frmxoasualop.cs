    using System;
    using System.Data;
    using System.Data.SqlClient;
    using System.Windows.Forms;

    namespace QLHSCBQ
    {
    public partial class frmxoasualop : Form
    {
        public frmxoasualop()
        {
            InitializeComponent(); 
         


        }
        string connectionString = @"Data Source=QuocToandz2003;Initial Catalog=QLHSTHPT;Integrated Security=True";
        SqlConnection conn;
        SqlDataAdapter adapter;
        DataTable dt;

        void LoadData()
        {
            conn = new SqlConnection(connectionString);
            conn.Open();
            string sql = "SELECT * FROM lop";
            adapter = new SqlDataAdapter(sql, conn);
            dt = new DataTable();
            adapter.Fill(dt);
        
            conn.Close();
        }


        private void frmxoasualop_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadNamHoc();

        }




        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xoá lớp này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                conn = new SqlConnection(connectionString);
                conn.Open();
                string sql = "DELETE FROM lop WHERE malop=@malop";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@malop", txtmalop.Text);
                cmd.ExecuteNonQuery();
                conn.Close();
                LoadData();
                MessageBox.Show("Xoá thành công!");
            }
        }


        public frmxoasualop(string malop, string tenlop, string khoi, string namhoc, string gvcn)
        {
            InitializeComponent();

            txtmalop.Text = malop;
            txttenlop.Text = tenlop;
            txtkhoi.Text = khoi;
            cbonamhoc.Text = namhoc;
            txtgvcn.Text = gvcn;
        }



        private void txtmalop_TextChanged(object sender, EventArgs e)
        {
            string malop = txtmalop.Text.Trim();

            if (malop.Length >= 2)
            {
               
                txttenlop.Text = "Lớp " + malop;

               
                string khoi = malop.Substring(0, 2);
                txtkhoi.Text = khoi;
            }
            else
            {
                txttenlop.Text = "";
                txtkhoi.Text = "";
            }
        }


        private void txttenlop_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtkhoi_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbonamhoc_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtgvcn_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            
        }

        private void dgvlop_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }


        private void LoadNamHoc()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT DISTINCT namhoc FROM lop ORDER BY namhoc DESC";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    cbonamhoc.Items.Clear();
                    while (reader.Read())
                    {
                        cbonamhoc.Items.Add(reader["namhoc"].ToString());
                    }
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải năm học: " + ex.Message);
                }
            }
        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvlop_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            conn = new SqlConnection(connectionString);
            conn.Open();
            string sql = "UPDATE lop SET tenlop=@tenlop, khoi=@khoi, namhoc=@namhoc, GVCN=@GVCN WHERE malop=@malop";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@malop", txtmalop.Text);
            cmd.Parameters.AddWithValue("@tenlop", txttenlop.Text);
            cmd.Parameters.AddWithValue("@khoi", txtkhoi.Text);
            cmd.Parameters.AddWithValue("@namhoc", cbonamhoc.Text);
            cmd.Parameters.AddWithValue("@GVCN", txtgvcn.Text);
            cmd.ExecuteNonQuery();
            conn.Close();
            LoadData();
            MessageBox.Show("Cập nhật thành công!");
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            DialogResult h = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thông Báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (h == DialogResult.OK)
            {
                this.Close();
            }
        }

        private void txtmalop_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void cbonamhoc_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void txttenlop_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void txtkhoi_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void txtgvcn_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
    }
