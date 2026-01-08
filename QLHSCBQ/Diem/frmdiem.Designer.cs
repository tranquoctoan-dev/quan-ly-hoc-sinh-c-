namespace QLHSCBQ.Diem
{
    partial class frmdiem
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
            this.label2 = new System.Windows.Forms.Label();
            this.rdotenhs = new System.Windows.Forms.RadioButton();
            this.rdomahs = new System.Windows.Forms.RadioButton();
            this.dgvdiem = new System.Windows.Forms.DataGridView();
            this.mahs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tenhs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mamon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.namhoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hocky = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.diem15p = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.diem1t = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.diemthi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.diemtb = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnxoa = new Guna.UI2.WinForms.Guna2Button();
            this.btnindl = new Guna.UI2.WinForms.Guna2Button();
            this.btnloaddl = new Guna.UI2.WinForms.Guna2Button();
            this.btnsua = new Guna.UI2.WinForms.Guna2Button();
            this.btnthem = new Guna.UI2.WinForms.Guna2Button();
            this.cbonamhoc = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cbohocky = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btntim = new Guna.UI2.WinForms.Guna2Button();
            this.txttim = new Guna.UI2.WinForms.Guna2TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvdiem)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(72, 280);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 16);
            this.label2.TabIndex = 25;
            // 
            // rdotenhs
            // 
            this.rdotenhs.AutoSize = true;
            this.rdotenhs.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdotenhs.Location = new System.Drawing.Point(744, 88);
            this.rdotenhs.Name = "rdotenhs";
            this.rdotenhs.Size = new System.Drawing.Size(173, 32);
            this.rdotenhs.TabIndex = 26;
            this.rdotenhs.TabStop = true;
            this.rdotenhs.Text = "Tìm theo tên HS";
            this.rdotenhs.UseVisualStyleBackColor = true;
            // 
            // rdomahs
            // 
            this.rdomahs.AutoSize = true;
            this.rdomahs.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdomahs.Location = new System.Drawing.Point(744, 29);
            this.rdomahs.Name = "rdomahs";
            this.rdomahs.Size = new System.Drawing.Size(174, 32);
            this.rdomahs.TabIndex = 27;
            this.rdomahs.TabStop = true;
            this.rdomahs.Text = "Tìm theo mã HS";
            this.rdomahs.UseVisualStyleBackColor = true;
            // 
            // dgvdiem
            // 
            this.dgvdiem.AllowUserToAddRows = false;
            this.dgvdiem.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvdiem.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvdiem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvdiem.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.mahs,
            this.tenhs,
            this.mamon,
            this.namhoc,
            this.hocky,
            this.diem15p,
            this.diem1t,
            this.diemthi,
            this.diemtb});
            this.dgvdiem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvdiem.Location = new System.Drawing.Point(0, 0);
            this.dgvdiem.Name = "dgvdiem";
            this.dgvdiem.RowHeadersVisible = false;
            this.dgvdiem.RowHeadersWidth = 51;
            this.dgvdiem.RowTemplate.Height = 24;
            this.dgvdiem.Size = new System.Drawing.Size(1139, 339);
            this.dgvdiem.TabIndex = 14;
            this.dgvdiem.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvdiem_CellClick);
            this.dgvdiem.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvdiem_CellContentClick);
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
            // mamon
            // 
            this.mamon.DataPropertyName = "mamon";
            this.mamon.HeaderText = "Mã Môn";
            this.mamon.MinimumWidth = 6;
            this.mamon.Name = "mamon";
            // 
            // namhoc
            // 
            this.namhoc.DataPropertyName = "namhoc";
            this.namhoc.HeaderText = "Năm Học";
            this.namhoc.MinimumWidth = 6;
            this.namhoc.Name = "namhoc";
            // 
            // hocky
            // 
            this.hocky.DataPropertyName = "hocky";
            this.hocky.HeaderText = "Học Kỳ";
            this.hocky.MinimumWidth = 6;
            this.hocky.Name = "hocky";
            // 
            // diem15p
            // 
            this.diem15p.DataPropertyName = "diem15p";
            this.diem15p.HeaderText = "Điểm 15 Phút";
            this.diem15p.MinimumWidth = 6;
            this.diem15p.Name = "diem15p";
            // 
            // diem1t
            // 
            this.diem1t.DataPropertyName = "diem1t";
            this.diem1t.HeaderText = "Điểm 1 Tiết";
            this.diem1t.MinimumWidth = 6;
            this.diem1t.Name = "diem1t";
            // 
            // diemthi
            // 
            this.diemthi.DataPropertyName = "diemthi";
            this.diemthi.HeaderText = "Điểm Thi";
            this.diemthi.MinimumWidth = 6;
            this.diemthi.Name = "diemthi";
            // 
            // diemtb
            // 
            this.diemtb.DataPropertyName = "diemtb";
            this.diemtb.HeaderText = "Điểm Trung Bình";
            this.diemtb.MinimumWidth = 6;
            this.diemtb.Name = "diemtb";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnxoa);
            this.panel1.Controls.Add(this.btnindl);
            this.panel1.Controls.Add(this.btnloaddl);
            this.panel1.Controls.Add(this.btnsua);
            this.panel1.Controls.Add(this.btnthem);
            this.panel1.Controls.Add(this.cbonamhoc);
            this.panel1.Controls.Add(this.cbohocky);
            this.panel1.Controls.Add(this.btntim);
            this.panel1.Controls.Add(this.txttim);
            this.panel1.Controls.Add(this.rdotenhs);
            this.panel1.Controls.Add(this.rdomahs);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1139, 597);
            this.panel1.TabIndex = 32;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint_1);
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
            this.btnxoa.Location = new System.Drawing.Point(941, 160);
            this.btnxoa.Name = "btnxoa";
            this.btnxoa.Size = new System.Drawing.Size(47, 45);
            this.btnxoa.TabIndex = 41;
            this.btnxoa.Click += new System.EventHandler(this.btnxoa_Click);
            // 
            // btnindl
            // 
            this.btnindl.BorderRadius = 5;
            this.btnindl.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnindl.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnindl.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnindl.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnindl.FillColor = System.Drawing.Color.White;
            this.btnindl.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnindl.ForeColor = System.Drawing.Color.White;
            this.btnindl.Image = global::QLHSCBQ.Properties.Resources.icons8_excel_48;
            this.btnindl.ImageSize = new System.Drawing.Size(28, 28);
            this.btnindl.Location = new System.Drawing.Point(1009, 160);
            this.btnindl.Name = "btnindl";
            this.btnindl.Size = new System.Drawing.Size(50, 45);
            this.btnindl.TabIndex = 40;
            this.btnindl.Click += new System.EventHandler(this.btnindl_Click);
            // 
            // btnloaddl
            // 
            this.btnloaddl.BorderRadius = 5;
            this.btnloaddl.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnloaddl.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnloaddl.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnloaddl.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnloaddl.FillColor = System.Drawing.Color.White;
            this.btnloaddl.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnloaddl.ForeColor = System.Drawing.Color.White;
            this.btnloaddl.Image = global::QLHSCBQ.Properties.Resources.icons8_refresh_48;
            this.btnloaddl.ImageSize = new System.Drawing.Size(28, 28);
            this.btnloaddl.Location = new System.Drawing.Point(867, 160);
            this.btnloaddl.Name = "btnloaddl";
            this.btnloaddl.Size = new System.Drawing.Size(50, 45);
            this.btnloaddl.TabIndex = 39;
            this.btnloaddl.Click += new System.EventHandler(this.btnloaddl_Click_1);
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
            this.btnsua.Location = new System.Drawing.Point(796, 159);
            this.btnsua.Name = "btnsua";
            this.btnsua.Size = new System.Drawing.Size(50, 45);
            this.btnsua.TabIndex = 38;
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
            this.btnthem.Location = new System.Drawing.Point(727, 160);
            this.btnthem.Name = "btnthem";
            this.btnthem.Size = new System.Drawing.Size(47, 45);
            this.btnthem.TabIndex = 37;
            this.btnthem.Click += new System.EventHandler(this.btnthem_Click_1);
            // 
            // cbonamhoc
            // 
            this.cbonamhoc.BackColor = System.Drawing.Color.Transparent;
            this.cbonamhoc.BorderColor = System.Drawing.Color.DodgerBlue;
            this.cbonamhoc.BorderRadius = 5;
            this.cbonamhoc.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbonamhoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbonamhoc.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbonamhoc.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbonamhoc.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbonamhoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbonamhoc.ItemHeight = 30;
            this.cbonamhoc.Location = new System.Drawing.Point(266, 80);
            this.cbonamhoc.Name = "cbonamhoc";
            this.cbonamhoc.Size = new System.Drawing.Size(218, 36);
            this.cbonamhoc.TabIndex = 36;
            // 
            // cbohocky
            // 
            this.cbohocky.BackColor = System.Drawing.Color.Transparent;
            this.cbohocky.BorderColor = System.Drawing.Color.DodgerBlue;
            this.cbohocky.BorderRadius = 5;
            this.cbohocky.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbohocky.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbohocky.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbohocky.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbohocky.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbohocky.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbohocky.ItemHeight = 30;
            this.cbohocky.Location = new System.Drawing.Point(266, 29);
            this.cbohocky.Name = "cbohocky";
            this.cbohocky.Size = new System.Drawing.Size(218, 36);
            this.cbohocky.TabIndex = 35;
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
            this.btntim.Location = new System.Drawing.Point(559, 159);
            this.btntim.Name = "btntim";
            this.btntim.Size = new System.Drawing.Size(137, 45);
            this.btntim.TabIndex = 34;
            this.btntim.Text = "Tìm Kiếm";
            this.btntim.Click += new System.EventHandler(this.btntim_Click_1);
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
            this.txttim.Location = new System.Drawing.Point(31, 159);
            this.txttim.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txttim.Name = "txttim";
            this.txttim.PlaceholderForeColor = System.Drawing.Color.DodgerBlue;
            this.txttim.PlaceholderText = "Tìm Kiếm";
            this.txttim.SelectedText = "";
            this.txttim.Size = new System.Drawing.Size(497, 46);
            this.txttim.TabIndex = 33;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(124, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 28);
            this.label3.TabIndex = 31;
            this.label3.Text = "Năm Học";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(124, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 28);
            this.label1.TabIndex = 30;
            this.label1.Text = "Học Kỳ";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgvdiem);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 258);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1139, 339);
            this.panel2.TabIndex = 32;
            // 
            // frmdiem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1139, 597);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmdiem";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Điểm";
            this.Load += new System.EventHandler(this.frmdiem_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvdiem)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton rdotenhs;
        private System.Windows.Forms.RadioButton rdomahs;
        private System.Windows.Forms.DataGridView dgvdiem;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private Guna.UI2.WinForms.Guna2Button btntim;
        private Guna.UI2.WinForms.Guna2TextBox txttim;
        private Guna.UI2.WinForms.Guna2Button btnthem;
        private Guna.UI2.WinForms.Guna2Button btnsua;
        private Guna.UI2.WinForms.Guna2Button btnloaddl;
        private Guna.UI2.WinForms.Guna2Button btnindl;
        private System.Windows.Forms.DataGridViewTextBoxColumn mahs;
        private System.Windows.Forms.DataGridViewTextBoxColumn tenhs;
        private System.Windows.Forms.DataGridViewTextBoxColumn mamon;
        private System.Windows.Forms.DataGridViewTextBoxColumn namhoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn hocky;
        private System.Windows.Forms.DataGridViewTextBoxColumn diem15p;
        private System.Windows.Forms.DataGridViewTextBoxColumn diem1t;
        private System.Windows.Forms.DataGridViewTextBoxColumn diemthi;
        private System.Windows.Forms.DataGridViewTextBoxColumn diemtb;
        private Guna.UI2.WinForms.Guna2Button btnxoa;
        private Guna.UI2.WinForms.Guna2ComboBox cbonamhoc;
        private Guna.UI2.WinForms.Guna2ComboBox cbohocky;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
    }
}