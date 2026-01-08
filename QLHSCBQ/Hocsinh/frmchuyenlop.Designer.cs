namespace QLHSCBQ
{
    partial class frmchuyenlop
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
            this.dgvlop2 = new System.Windows.Forms.DataGridView();
            this.mahs2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tenhs2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gioitinh2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngaysinh2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quequan2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.malop2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvlop1 = new System.Windows.Forms.DataGridView();
            this.mahs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tenhs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gioitinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngaysinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quequan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnchuyenlop = new System.Windows.Forms.Panel();
            this.btnthoat = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.cbolop2 = new Guna.UI2.WinForms.Guna2ComboBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.cbolop = new Guna.UI2.WinForms.Guna2ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvlop2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvlop1)).BeginInit();
            this.pnchuyenlop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvlop2
            // 
            this.dgvlop2.AllowUserToAddRows = false;
            this.dgvlop2.BackgroundColor = System.Drawing.Color.White;
            this.dgvlop2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvlop2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.mahs2,
            this.tenhs2,
            this.gioitinh2,
            this.ngaysinh2,
            this.quequan2,
            this.malop2});
            this.dgvlop2.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvlop2.Location = new System.Drawing.Point(0, 0);
            this.dgvlop2.Name = "dgvlop2";
            this.dgvlop2.RowHeadersVisible = false;
            this.dgvlop2.RowHeadersWidth = 51;
            this.dgvlop2.RowTemplate.Height = 24;
            this.dgvlop2.Size = new System.Drawing.Size(493, 325);
            this.dgvlop2.TabIndex = 0;
            this.dgvlop2.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvlop2_CellContentClick);
            // 
            // mahs2
            // 
            this.mahs2.DataPropertyName = "mahs";
            this.mahs2.HeaderText = "Mã Học Sinh";
            this.mahs2.MinimumWidth = 6;
            this.mahs2.Name = "mahs2";
            this.mahs2.Width = 125;
            // 
            // tenhs2
            // 
            this.tenhs2.DataPropertyName = "tenhs";
            this.tenhs2.HeaderText = "Tên Học Sinh ";
            this.tenhs2.MinimumWidth = 6;
            this.tenhs2.Name = "tenhs2";
            this.tenhs2.Width = 125;
            // 
            // gioitinh2
            // 
            this.gioitinh2.DataPropertyName = "gioitinh";
            this.gioitinh2.HeaderText = "Giới Tính";
            this.gioitinh2.MinimumWidth = 6;
            this.gioitinh2.Name = "gioitinh2";
            this.gioitinh2.Width = 125;
            // 
            // ngaysinh2
            // 
            this.ngaysinh2.DataPropertyName = "ngaysinh";
            this.ngaysinh2.HeaderText = "Ngày Sinh";
            this.ngaysinh2.MinimumWidth = 6;
            this.ngaysinh2.Name = "ngaysinh2";
            this.ngaysinh2.Width = 125;
            // 
            // quequan2
            // 
            this.quequan2.DataPropertyName = "quequan";
            this.quequan2.HeaderText = "Quê Quán";
            this.quequan2.MinimumWidth = 6;
            this.quequan2.Name = "quequan2";
            this.quequan2.Width = 125;
            // 
            // malop2
            // 
            this.malop2.DataPropertyName = "malop";
            this.malop2.HeaderText = "Mã Lớp";
            this.malop2.MinimumWidth = 6;
            this.malop2.Name = "malop2";
            this.malop2.Width = 125;
            // 
            // dgvlop1
            // 
            this.dgvlop1.AllowUserToAddRows = false;
            this.dgvlop1.BackgroundColor = System.Drawing.Color.White;
            this.dgvlop1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvlop1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.mahs,
            this.tenhs,
            this.gioitinh,
            this.ngaysinh,
            this.quequan});
            this.dgvlop1.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvlop1.Location = new System.Drawing.Point(0, 0);
            this.dgvlop1.Name = "dgvlop1";
            this.dgvlop1.RowHeadersVisible = false;
            this.dgvlop1.RowHeadersWidth = 51;
            this.dgvlop1.RowTemplate.Height = 24;
            this.dgvlop1.Size = new System.Drawing.Size(493, 325);
            this.dgvlop1.TabIndex = 1;
            this.dgvlop1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvlop1_CellClick);
            this.dgvlop1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvlop1_CellContentClick);
            // 
            // mahs
            // 
            this.mahs.DataPropertyName = "mahs";
            this.mahs.HeaderText = "Mã Học Sinh";
            this.mahs.MinimumWidth = 6;
            this.mahs.Name = "mahs";
            this.mahs.Width = 125;
            // 
            // tenhs
            // 
            this.tenhs.DataPropertyName = "tenhs";
            this.tenhs.HeaderText = "Tên Học Sinh";
            this.tenhs.MinimumWidth = 6;
            this.tenhs.Name = "tenhs";
            this.tenhs.Width = 125;
            // 
            // gioitinh
            // 
            this.gioitinh.DataPropertyName = "gioitinh";
            this.gioitinh.HeaderText = "Giới Tính";
            this.gioitinh.MinimumWidth = 6;
            this.gioitinh.Name = "gioitinh";
            this.gioitinh.Width = 125;
            // 
            // ngaysinh
            // 
            this.ngaysinh.DataPropertyName = "ngaysinh";
            this.ngaysinh.HeaderText = "Ngày Sinh";
            this.ngaysinh.MinimumWidth = 6;
            this.ngaysinh.Name = "ngaysinh";
            this.ngaysinh.Width = 125;
            // 
            // quequan
            // 
            this.quequan.DataPropertyName = "quequan";
            this.quequan.HeaderText = "Quê Quán";
            this.quequan.MinimumWidth = 6;
            this.quequan.Name = "quequan";
            this.quequan.Width = 125;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 353);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(222, 31);
            this.label1.TabIndex = 4;
            this.label1.Text = "Chọn lớp cần chuyển";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(75, 353);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(161, 31);
            this.label2.TabIndex = 6;
            this.label2.Text = "Chọn lớp nhận";
            // 
            // pnchuyenlop
            // 
            this.pnchuyenlop.Controls.Add(this.btnthoat);
            this.pnchuyenlop.Controls.Add(this.guna2Button2);
            this.pnchuyenlop.Controls.Add(this.guna2Button1);
            this.pnchuyenlop.Controls.Add(this.pictureBox1);
            this.pnchuyenlop.Controls.Add(this.panel3);
            this.pnchuyenlop.Controls.Add(this.panel2);
            this.pnchuyenlop.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnchuyenlop.Location = new System.Drawing.Point(-3, 1);
            this.pnchuyenlop.Name = "pnchuyenlop";
            this.pnchuyenlop.Size = new System.Drawing.Size(1212, 575);
            this.pnchuyenlop.TabIndex = 9;
            this.pnchuyenlop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnchuyenlop_Paint);
            // 
            // btnthoat
            // 
            this.btnthoat.BorderRadius = 5;
            this.btnthoat.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnthoat.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnthoat.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnthoat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnthoat.FillColor = System.Drawing.Color.White;
            this.btnthoat.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnthoat.ForeColor = System.Drawing.Color.White;
            this.btnthoat.Image = global::QLHSCBQ.Properties.Resources.icons8_close_50;
            this.btnthoat.Location = new System.Drawing.Point(514, 510);
            this.btnthoat.Name = "btnthoat";
            this.btnthoat.Size = new System.Drawing.Size(180, 54);
            this.btnthoat.TabIndex = 58;
            this.btnthoat.Click += new System.EventHandler(this.btnthoat_Click);
            // 
            // guna2Button2
            // 
            this.guna2Button2.BorderRadius = 10;
            this.guna2Button2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button2.FillColor = System.Drawing.Color.DodgerBlue;
            this.guna2Button2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2Button2.ForeColor = System.Drawing.Color.White;
            this.guna2Button2.Location = new System.Drawing.Point(514, 441);
            this.guna2Button2.Name = "guna2Button2";
            this.guna2Button2.Size = new System.Drawing.Size(180, 45);
            this.guna2Button2.TabIndex = 12;
            this.guna2Button2.Text = "Chuyển Toàn Bộ";
            this.guna2Button2.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // guna2Button1
            // 
            this.guna2Button1.BorderRadius = 10;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.FillColor = System.Drawing.Color.DodgerBlue;
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.Location = new System.Drawing.Point(514, 369);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(180, 45);
            this.guna2Button1.TabIndex = 11;
            this.guna2Button1.Text = "Chuyển 1 Học Sinh";
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::QLHSCBQ.Properties.Resources.icons8_forward_arrow_50;
            this.pictureBox1.Location = new System.Drawing.Point(549, 152);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(118, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.cbolop2);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.dgvlop2);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel3.Location = new System.Drawing.Point(719, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(493, 575);
            this.panel3.TabIndex = 9;
            // 
            // cbolop2
            // 
            this.cbolop2.BackColor = System.Drawing.Color.Transparent;
            this.cbolop2.BorderColor = System.Drawing.Color.DodgerBlue;
            this.cbolop2.BorderRadius = 10;
            this.cbolop2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbolop2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbolop2.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbolop2.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbolop2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbolop2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbolop2.ItemHeight = 30;
            this.cbolop2.Location = new System.Drawing.Point(81, 410);
            this.cbolop2.Name = "cbolop2";
            this.cbolop2.Size = new System.Drawing.Size(310, 36);
            this.cbolop2.TabIndex = 6;
            this.cbolop2.SelectedIndexChanged += new System.EventHandler(this.cbolop2_SelectedIndexChanged_1);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.cbolop);
            this.panel2.Controls.Add(this.dgvlop1);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(493, 575);
            this.panel2.TabIndex = 8;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // cbolop
            // 
            this.cbolop.BackColor = System.Drawing.Color.Transparent;
            this.cbolop.BorderColor = System.Drawing.Color.DodgerBlue;
            this.cbolop.BorderRadius = 10;
            this.cbolop.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbolop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbolop.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbolop.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbolop.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbolop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbolop.ItemHeight = 30;
            this.cbolop.Location = new System.Drawing.Point(35, 410);
            this.cbolop.Name = "cbolop";
            this.cbolop.Size = new System.Drawing.Size(310, 36);
            this.cbolop.TabIndex = 5;
            this.cbolop.SelectedIndexChanged += new System.EventHandler(this.cbolop_SelectedIndexChanged_1);
            // 
            // frmchuyenlop
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1209, 576);
            this.Controls.Add(this.pnchuyenlop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmchuyenlop";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chuyển lớp";
            this.Load += new System.EventHandler(this.frmchuyenlop_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvlop2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvlop1)).EndInit();
            this.pnchuyenlop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvlop2;
        private System.Windows.Forms.DataGridView dgvlop1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnchuyenlop;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Guna.UI2.WinForms.Guna2ComboBox cbolop2;
        private Guna.UI2.WinForms.Guna2ComboBox cbolop;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private System.Windows.Forms.DataGridViewTextBoxColumn mahs2;
        private System.Windows.Forms.DataGridViewTextBoxColumn tenhs2;
        private System.Windows.Forms.DataGridViewTextBoxColumn gioitinh2;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngaysinh2;
        private System.Windows.Forms.DataGridViewTextBoxColumn quequan2;
        private System.Windows.Forms.DataGridViewTextBoxColumn malop2;
        private System.Windows.Forms.DataGridViewTextBoxColumn mahs;
        private System.Windows.Forms.DataGridViewTextBoxColumn tenhs;
        private System.Windows.Forms.DataGridViewTextBoxColumn gioitinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngaysinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn quequan;
        private Guna.UI2.WinForms.Guna2Button btnthoat;
    }
}