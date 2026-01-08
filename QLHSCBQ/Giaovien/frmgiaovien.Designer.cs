namespace QLHSCBQ
{
    partial class frmgiaovien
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
            this.dgvgv = new System.Windows.Forms.DataGridView();
            this.magv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tengv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gioitinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sdt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rdomagv = new System.Windows.Forms.RadioButton();
            this.rdotengv = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnin = new Guna.UI2.WinForms.Guna2Button();
            this.btnxoas = new Guna.UI2.WinForms.Guna2Button();
            this.btnloaddl = new Guna.UI2.WinForms.Guna2Button();
            this.btnsua = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button4 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.txttim = new Guna.UI2.WinForms.Guna2TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvgv)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvgv
            // 
            this.dgvgv.AllowUserToAddRows = false;
            this.dgvgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvgv.BackgroundColor = System.Drawing.Color.White;
            this.dgvgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.magv,
            this.tengv,
            this.gioitinh,
            this.sdt,
            this.mon});
            this.dgvgv.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvgv.Location = new System.Drawing.Point(0, 0);
            this.dgvgv.Name = "dgvgv";
            this.dgvgv.RowHeadersVisible = false;
            this.dgvgv.RowHeadersWidth = 51;
            this.dgvgv.RowTemplate.Height = 24;
            this.dgvgv.Size = new System.Drawing.Size(1061, 334);
            this.dgvgv.TabIndex = 1;
            this.dgvgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvgv_CellContentClick);
            // 
            // magv
            // 
            this.magv.DataPropertyName = "magv";
            this.magv.HeaderText = "Mã Giáo Viên";
            this.magv.MinimumWidth = 6;
            this.magv.Name = "magv";
            // 
            // tengv
            // 
            this.tengv.DataPropertyName = "tengv";
            this.tengv.HeaderText = "Tên Giáo Viên";
            this.tengv.MinimumWidth = 6;
            this.tengv.Name = "tengv";
            // 
            // gioitinh
            // 
            this.gioitinh.DataPropertyName = "gioitinh";
            this.gioitinh.HeaderText = "Giới Tính";
            this.gioitinh.MinimumWidth = 6;
            this.gioitinh.Name = "gioitinh";
            // 
            // sdt
            // 
            this.sdt.DataPropertyName = "sdt";
            this.sdt.HeaderText = "Số Điện Thoại";
            this.sdt.MinimumWidth = 6;
            this.sdt.Name = "sdt";
            // 
            // mon
            // 
            this.mon.DataPropertyName = "mon";
            this.mon.HeaderText = "Môn";
            this.mon.MinimumWidth = 6;
            this.mon.Name = "mon";
            // 
            // rdomagv
            // 
            this.rdomagv.AutoSize = true;
            this.rdomagv.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdomagv.Location = new System.Drawing.Point(299, 106);
            this.rdomagv.Name = "rdomagv";
            this.rdomagv.Size = new System.Drawing.Size(160, 29);
            this.rdomagv.TabIndex = 18;
            this.rdomagv.TabStop = true;
            this.rdomagv.Text = "Tìm theo mã GV";
            this.rdomagv.UseVisualStyleBackColor = true;
            // 
            // rdotengv
            // 
            this.rdotengv.AutoSize = true;
            this.rdotengv.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdotengv.Location = new System.Drawing.Point(634, 106);
            this.rdotengv.Name = "rdotengv";
            this.rdotengv.Size = new System.Drawing.Size(160, 29);
            this.rdotengv.TabIndex = 17;
            this.rdotengv.TabStop = true;
            this.rdotengv.Text = "Tìm theo tên GV";
            this.rdotengv.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnin);
            this.panel1.Controls.Add(this.btnxoas);
            this.panel1.Controls.Add(this.btnloaddl);
            this.panel1.Controls.Add(this.btnsua);
            this.panel1.Controls.Add(this.guna2Button4);
            this.panel1.Controls.Add(this.guna2Button1);
            this.panel1.Controls.Add(this.txttim);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.rdotengv);
            this.panel1.Controls.Add(this.rdomagv);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1061, 614);
            this.panel1.TabIndex = 25;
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
            this.btnin.Location = new System.Drawing.Point(913, 173);
            this.btnin.Name = "btnin";
            this.btnin.Size = new System.Drawing.Size(50, 45);
            this.btnin.TabIndex = 46;
            this.btnin.Click += new System.EventHandler(this.btnin_Click);
            // 
            // btnxoas
            // 
            this.btnxoas.BorderRadius = 5;
            this.btnxoas.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnxoas.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnxoas.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnxoas.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnxoas.FillColor = System.Drawing.Color.White;
            this.btnxoas.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnxoas.ForeColor = System.Drawing.Color.White;
            this.btnxoas.Image = global::QLHSCBQ.Properties.Resources.icons8_delete_50;
            this.btnxoas.Location = new System.Drawing.Point(790, 173);
            this.btnxoas.Name = "btnxoas";
            this.btnxoas.Size = new System.Drawing.Size(47, 45);
            this.btnxoas.TabIndex = 45;
            this.btnxoas.Click += new System.EventHandler(this.btnxoas_Click);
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
            this.btnloaddl.Location = new System.Drawing.Point(661, 173);
            this.btnloaddl.Name = "btnloaddl";
            this.btnloaddl.Size = new System.Drawing.Size(50, 45);
            this.btnloaddl.TabIndex = 44;
            this.btnloaddl.Click += new System.EventHandler(this.btnloaddl_Click);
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
            this.btnsua.Location = new System.Drawing.Point(531, 173);
            this.btnsua.Name = "btnsua";
            this.btnsua.Size = new System.Drawing.Size(50, 45);
            this.btnsua.TabIndex = 43;
            this.btnsua.Click += new System.EventHandler(this.btnsua_Click_1);
            // 
            // guna2Button4
            // 
            this.guna2Button4.BorderRadius = 5;
            this.guna2Button4.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button4.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button4.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button4.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button4.FillColor = System.Drawing.Color.White;
            this.guna2Button4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button4.ForeColor = System.Drawing.Color.White;
            this.guna2Button4.Image = global::QLHSCBQ.Properties.Resources.istockphoto_692279506_170667a;
            this.guna2Button4.Location = new System.Drawing.Point(412, 173);
            this.guna2Button4.Name = "guna2Button4";
            this.guna2Button4.Size = new System.Drawing.Size(47, 45);
            this.guna2Button4.TabIndex = 42;
            this.guna2Button4.Click += new System.EventHandler(this.guna2Button4_Click);
            // 
            // guna2Button1
            // 
            this.guna2Button1.BorderRadius = 10;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.Location = new System.Drawing.Point(161, 173);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(162, 45);
            this.guna2Button1.TabIndex = 35;
            this.guna2Button1.Text = "Tìm Kiếm";
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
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
            this.txttim.Location = new System.Drawing.Point(19, 35);
            this.txttim.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txttim.Name = "txttim";
            this.txttim.PlaceholderForeColor = System.Drawing.Color.DodgerBlue;
            this.txttim.PlaceholderText = "Tìm Kiếm";
            this.txttim.SelectedText = "";
            this.txttim.Size = new System.Drawing.Size(1042, 46);
            this.txttim.TabIndex = 34;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgvgv);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 280);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1061, 334);
            this.panel2.TabIndex = 24;
            // 
            // frmgiaovien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1061, 614);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmgiaovien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giáo viên";
            ((System.ComponentModel.ISupportInitialize)(this.dgvgv)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvgv;
        private System.Windows.Forms.RadioButton rdomagv;
        private System.Windows.Forms.RadioButton rdotengv;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private Guna.UI2.WinForms.Guna2TextBox txttim;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2Button btnxoas;
        private Guna.UI2.WinForms.Guna2Button btnloaddl;
        private Guna.UI2.WinForms.Guna2Button btnsua;
        private Guna.UI2.WinForms.Guna2Button guna2Button4;
        private System.Windows.Forms.DataGridViewTextBoxColumn magv;
        private System.Windows.Forms.DataGridViewTextBoxColumn tengv;
        private System.Windows.Forms.DataGridViewTextBoxColumn gioitinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn sdt;
        private System.Windows.Forms.DataGridViewTextBoxColumn mon;
        private Guna.UI2.WinForms.Guna2Button btnin;
    }
}