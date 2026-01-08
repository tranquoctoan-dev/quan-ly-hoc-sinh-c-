namespace QLHSCBQ
{
    partial class frmhs
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvhs = new System.Windows.Forms.DataGridView();
            this.mahs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tenhs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gioitinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngaysinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quequan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.malop = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rdotenhs = new System.Windows.Forms.RadioButton();
            this.rdomahs = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnchuyen = new Guna.UI2.WinForms.Guna2Button();
            this.btnxoa = new Guna.UI2.WinForms.Guna2Button();
            this.btnin = new Guna.UI2.WinForms.Guna2Button();
            this.btnload = new Guna.UI2.WinForms.Guna2Button();
            this.btnsua = new Guna.UI2.WinForms.Guna2Button();
            this.btnthem = new Guna.UI2.WinForms.Guna2Button();
            this.btntim = new Guna.UI2.WinForms.Guna2Button();
            this.txttim = new Guna.UI2.WinForms.Guna2TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvhs)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvhs
            // 
            this.dgvhs.AllowUserToAddRows = false;
            this.dgvhs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvhs.BackgroundColor = System.Drawing.Color.White;
            this.dgvhs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvhs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.mahs,
            this.tenhs,
            this.gioitinh,
            this.ngaysinh,
            this.quequan,
            this.malop});
            this.dgvhs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvhs.Location = new System.Drawing.Point(0, 0);
            this.dgvhs.Name = "dgvhs";
            this.dgvhs.RowHeadersVisible = false;
            this.dgvhs.RowHeadersWidth = 51;
            this.dgvhs.RowTemplate.Height = 24;
            this.dgvhs.Size = new System.Drawing.Size(1128, 304);
            this.dgvhs.TabIndex = 0;
            this.dgvhs.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvhs_CellContentClick);
            // 
            // mahs
            // 
            this.mahs.DataPropertyName = "mahs";
            this.mahs.HeaderText = "Mã Học Sinh";
            this.mahs.MinimumWidth = 6;
            this.mahs.Name = "mahs";
            // 
            // tenhs
            // 
            this.tenhs.DataPropertyName = "tenhs";
            this.tenhs.HeaderText = "Tên Học Sinh";
            this.tenhs.MinimumWidth = 6;
            this.tenhs.Name = "tenhs";
            // 
            // gioitinh
            // 
            this.gioitinh.DataPropertyName = "gioitinh";
            this.gioitinh.HeaderText = "Giới Tính";
            this.gioitinh.MinimumWidth = 6;
            this.gioitinh.Name = "gioitinh";
            // 
            // ngaysinh
            // 
            this.ngaysinh.DataPropertyName = "ngaysinh";
            this.ngaysinh.HeaderText = "Ngày Sinh";
            this.ngaysinh.MinimumWidth = 6;
            this.ngaysinh.Name = "ngaysinh";
            // 
            // quequan
            // 
            this.quequan.DataPropertyName = "quequan";
            this.quequan.HeaderText = "Quê Quán";
            this.quequan.MinimumWidth = 6;
            this.quequan.Name = "quequan";
            // 
            // malop
            // 
            this.malop.DataPropertyName = "malop";
            this.malop.HeaderText = "Mã lớp";
            this.malop.MinimumWidth = 6;
            this.malop.Name = "malop";
            // 
            // rdotenhs
            // 
            this.rdotenhs.AutoSize = true;
            this.rdotenhs.Location = new System.Drawing.Point(602, 61);
            this.rdotenhs.Name = "rdotenhs";
            this.rdotenhs.Size = new System.Drawing.Size(173, 32);
            this.rdotenhs.TabIndex = 1;
            this.rdotenhs.TabStop = true;
            this.rdotenhs.Text = "Tìm theo tên HS";
            this.rdotenhs.UseVisualStyleBackColor = true;
            this.rdotenhs.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rdomahs
            // 
            this.rdomahs.AutoSize = true;
            this.rdomahs.Location = new System.Drawing.Point(253, 61);
            this.rdomahs.Name = "rdomahs";
            this.rdomahs.Size = new System.Drawing.Size(174, 32);
            this.rdomahs.TabIndex = 2;
            this.rdomahs.TabStop = true;
            this.rdomahs.Text = "Tìm theo mã HS";
            this.rdomahs.UseVisualStyleBackColor = true;
            this.rdomahs.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnchuyen);
            this.panel1.Controls.Add(this.btnxoa);
            this.panel1.Controls.Add(this.btnin);
            this.panel1.Controls.Add(this.btnload);
            this.panel1.Controls.Add(this.btnsua);
            this.panel1.Controls.Add(this.btnthem);
            this.panel1.Controls.Add(this.btntim);
            this.panel1.Controls.Add(this.txttim);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.rdomahs);
            this.panel1.Controls.Add(this.rdotenhs);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1128, 610);
            this.panel1.TabIndex = 14;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnchuyen
            // 
            this.btnchuyen.BorderRadius = 5;
            this.btnchuyen.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnchuyen.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnchuyen.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnchuyen.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnchuyen.FillColor = System.Drawing.Color.White;
            this.btnchuyen.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnchuyen.ForeColor = System.Drawing.Color.White;
            this.btnchuyen.Image = global::QLHSCBQ.Properties.Resources.icons8_data_transfer_50;
            this.btnchuyen.ImageSize = new System.Drawing.Size(28, 28);
            this.btnchuyen.Location = new System.Drawing.Point(739, 229);
            this.btnchuyen.Name = "btnchuyen";
            this.btnchuyen.Size = new System.Drawing.Size(50, 45);
            this.btnchuyen.TabIndex = 47;
            this.btnchuyen.Click += new System.EventHandler(this.guna2Button7_Click);
            // 
            // btnxoa
            // 
            this.btnxoa.BorderRadius = 5;
            this.btnxoa.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnxoa.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnxoa.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnxoa.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnxoa.FillColor = System.Drawing.Color.White;
            this.btnxoa.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnxoa.ForeColor = System.Drawing.Color.White;
            this.btnxoa.Image = global::QLHSCBQ.Properties.Resources.icons8_delete_50;
            this.btnxoa.Location = new System.Drawing.Point(478, 229);
            this.btnxoa.Name = "btnxoa";
            this.btnxoa.Size = new System.Drawing.Size(47, 45);
            this.btnxoa.TabIndex = 46;
            this.btnxoa.Click += new System.EventHandler(this.btnxoa_Click);
            // 
            // btnin
            // 
            this.btnin.BorderRadius = 5;
            this.btnin.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnin.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnin.FillColor = System.Drawing.Color.White;
            this.btnin.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnin.ForeColor = System.Drawing.Color.White;
            this.btnin.Image = global::QLHSCBQ.Properties.Resources.icons8_excel_48;
            this.btnin.ImageSize = new System.Drawing.Size(28, 28);
            this.btnin.Location = new System.Drawing.Point(602, 229);
            this.btnin.Name = "btnin";
            this.btnin.Size = new System.Drawing.Size(50, 45);
            this.btnin.TabIndex = 45;
            this.btnin.Click += new System.EventHandler(this.guna2Button3_Click);
            // 
            // btnload
            // 
            this.btnload.BorderRadius = 5;
            this.btnload.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnload.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnload.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnload.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnload.FillColor = System.Drawing.Color.White;
            this.btnload.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnload.ForeColor = System.Drawing.Color.White;
            this.btnload.Image = global::QLHSCBQ.Properties.Resources.icons8_refresh_48;
            this.btnload.ImageSize = new System.Drawing.Size(28, 28);
            this.btnload.Location = new System.Drawing.Point(355, 229);
            this.btnload.Name = "btnload";
            this.btnload.Size = new System.Drawing.Size(50, 45);
            this.btnload.TabIndex = 44;
            this.btnload.Click += new System.EventHandler(this.guna2Button4_Click);
            // 
            // btnsua
            // 
            this.btnsua.BorderRadius = 5;
            this.btnsua.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnsua.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnsua.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnsua.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnsua.FillColor = System.Drawing.Color.White;
            this.btnsua.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsua.ForeColor = System.Drawing.Color.White;
            this.btnsua.Image = global::QLHSCBQ.Properties.Resources.icons8_inscription_48;
            this.btnsua.ImageSize = new System.Drawing.Size(28, 28);
            this.btnsua.Location = new System.Drawing.Point(234, 228);
            this.btnsua.Name = "btnsua";
            this.btnsua.Size = new System.Drawing.Size(50, 45);
            this.btnsua.TabIndex = 43;
            this.btnsua.Click += new System.EventHandler(this.btnsua_Click_1);
            // 
            // btnthem
            // 
            this.btnthem.BorderRadius = 5;
            this.btnthem.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnthem.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnthem.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnthem.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnthem.FillColor = System.Drawing.Color.White;
            this.btnthem.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnthem.ForeColor = System.Drawing.Color.White;
            this.btnthem.Image = global::QLHSCBQ.Properties.Resources.istockphoto_692279506_170667a;
            this.btnthem.Location = new System.Drawing.Point(111, 228);
            this.btnthem.Name = "btnthem";
            this.btnthem.Size = new System.Drawing.Size(47, 45);
            this.btnthem.TabIndex = 42;
            this.btnthem.Click += new System.EventHandler(this.guna2Button6_Click);
            // 
            // btntim
            // 
            this.btntim.BorderRadius = 10;
            this.btntim.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btntim.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btntim.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btntim.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btntim.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btntim.ForeColor = System.Drawing.Color.White;
            this.btntim.Location = new System.Drawing.Point(849, 229);
            this.btntim.Name = "btntim";
            this.btntim.Size = new System.Drawing.Size(162, 45);
            this.btntim.TabIndex = 36;
            this.btntim.Text = "Tìm Kiếm";
            this.btntim.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // txttim
            // 
            this.txttim.BorderRadius = 10;
            this.txttim.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txttim.DefaultText = "";
            this.txttim.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txttim.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txttim.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txttim.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txttim.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txttim.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txttim.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txttim.Location = new System.Drawing.Point(39, 155);
            this.txttim.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txttim.Name = "txttim";
            this.txttim.PlaceholderForeColor = System.Drawing.Color.DodgerBlue;
            this.txttim.PlaceholderText = "Tìm Kiếm";
            this.txttim.SelectedText = "";
            this.txttim.Size = new System.Drawing.Size(1077, 46);
            this.txttim.TabIndex = 35;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgvhs);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 306);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1128, 304);
            this.panel2.TabIndex = 14;
            // 
            // frmhs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1128, 610);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmhs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thông tin học sinh";
            this.Load += new System.EventHandler(this.frmhs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvhs)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvhs;
        private System.Windows.Forms.RadioButton rdotenhs;
        private System.Windows.Forms.RadioButton rdomahs;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private Guna.UI2.WinForms.Guna2TextBox txttim;
        private Guna.UI2.WinForms.Guna2Button btntim;
        private Guna.UI2.WinForms.Guna2Button btnxoa;
        private Guna.UI2.WinForms.Guna2Button btnin;
        private Guna.UI2.WinForms.Guna2Button btnload;
        private Guna.UI2.WinForms.Guna2Button btnsua;
        private Guna.UI2.WinForms.Guna2Button btnthem;
        private Guna.UI2.WinForms.Guna2Button btnchuyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn mahs;
        private System.Windows.Forms.DataGridViewTextBoxColumn tenhs;
        private System.Windows.Forms.DataGridViewTextBoxColumn gioitinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngaysinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn quequan;
        private System.Windows.Forms.DataGridViewTextBoxColumn malop;
    }
}