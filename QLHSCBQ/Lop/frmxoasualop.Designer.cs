namespace QLHSCBQ
{
    partial class frmxoasualop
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.btnthem = new Guna.UI2.WinForms.Guna2Button();
            this.label6 = new System.Windows.Forms.Label();
            this.cbonamhoc = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtkhoi = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtgvcn = new Guna.UI2.WinForms.Guna2TextBox();
            this.txttenlop = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtmalop = new Guna.UI2.WinForms.Guna2TextBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.guna2Button1);
            this.panel1.Controls.Add(this.btnthem);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.cbonamhoc);
            this.panel1.Controls.Add(this.txtkhoi);
            this.panel1.Controls.Add(this.txtgvcn);
            this.panel1.Controls.Add(this.txttenlop);
            this.panel1.Controls.Add(this.txtmalop);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(422, 471);
            this.panel1.TabIndex = 45;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label1.Location = new System.Drawing.Point(240, 109);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 16);
            this.label1.TabIndex = 64;
            this.label1.Text = "Năm Học";
            // 
            // guna2Button1
            // 
            this.guna2Button1.BorderRadius = 5;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.FillColor = System.Drawing.Color.White;
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.Image = global::QLHSCBQ.Properties.Resources.icons8_close_50;
            this.guna2Button1.Location = new System.Drawing.Point(233, 376);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(66, 54);
            this.guna2Button1.TabIndex = 63;
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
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
            this.btnthem.Image = global::QLHSCBQ.Properties.Resources.icons8_update_64;
            this.btnthem.Location = new System.Drawing.Point(125, 376);
            this.btnthem.Name = "btnthem";
            this.btnthem.Size = new System.Drawing.Size(66, 54);
            this.btnthem.TabIndex = 62;
            this.btnthem.Click += new System.EventHandler(this.btnthem_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(118, 38);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(186, 38);
            this.label6.TabIndex = 61;
            this.label6.Text = "Cập Nhật Lớp";
            // 
            // cbonamhoc
            // 
            this.cbonamhoc.BackColor = System.Drawing.Color.Transparent;
            this.cbonamhoc.BorderColor = System.Drawing.Color.DodgerBlue;
            this.cbonamhoc.BorderRadius = 10;
            this.cbonamhoc.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbonamhoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbonamhoc.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbonamhoc.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbonamhoc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbonamhoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbonamhoc.ItemHeight = 30;
            this.cbonamhoc.Location = new System.Drawing.Point(221, 117);
            this.cbonamhoc.Name = "cbonamhoc";
            this.cbonamhoc.Size = new System.Drawing.Size(154, 36);
            this.cbonamhoc.TabIndex = 60;
            this.cbonamhoc.SelectedIndexChanged += new System.EventHandler(this.cbonamhoc_SelectedIndexChanged_1);
            // 
            // txtkhoi
            // 
            this.txtkhoi.BorderColor = System.Drawing.Color.DodgerBlue;
            this.txtkhoi.BorderRadius = 10;
            this.txtkhoi.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtkhoi.DefaultText = "";
            this.txtkhoi.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtkhoi.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtkhoi.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtkhoi.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtkhoi.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtkhoi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtkhoi.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtkhoi.Location = new System.Drawing.Point(38, 238);
            this.txtkhoi.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtkhoi.Name = "txtkhoi";
            this.txtkhoi.PlaceholderText = "Khối";
            this.txtkhoi.SelectedText = "";
            this.txtkhoi.Size = new System.Drawing.Size(337, 44);
            this.txtkhoi.TabIndex = 59;
            this.txtkhoi.TextChanged += new System.EventHandler(this.txtkhoi_TextChanged_1);
            // 
            // txtgvcn
            // 
            this.txtgvcn.BorderColor = System.Drawing.Color.DodgerBlue;
            this.txtgvcn.BorderRadius = 10;
            this.txtgvcn.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtgvcn.DefaultText = "";
            this.txtgvcn.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtgvcn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtgvcn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtgvcn.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtgvcn.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtgvcn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtgvcn.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtgvcn.Location = new System.Drawing.Point(38, 306);
            this.txtgvcn.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtgvcn.Name = "txtgvcn";
            this.txtgvcn.PlaceholderText = "Giáo Viên Chủ Nhiệm";
            this.txtgvcn.SelectedText = "";
            this.txtgvcn.Size = new System.Drawing.Size(337, 44);
            this.txtgvcn.TabIndex = 58;
            this.txtgvcn.TextChanged += new System.EventHandler(this.txtgvcn_TextChanged_1);
            // 
            // txttenlop
            // 
            this.txttenlop.BorderColor = System.Drawing.Color.DodgerBlue;
            this.txttenlop.BorderRadius = 10;
            this.txttenlop.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txttenlop.DefaultText = "";
            this.txttenlop.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txttenlop.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txttenlop.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txttenlop.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txttenlop.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txttenlop.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txttenlop.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txttenlop.Location = new System.Drawing.Point(38, 171);
            this.txttenlop.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txttenlop.Name = "txttenlop";
            this.txttenlop.PlaceholderText = "Tên Lớp";
            this.txttenlop.SelectedText = "";
            this.txttenlop.Size = new System.Drawing.Size(337, 44);
            this.txttenlop.TabIndex = 57;
            this.txttenlop.TextChanged += new System.EventHandler(this.txttenlop_TextChanged_1);
            // 
            // txtmalop
            // 
            this.txtmalop.BorderColor = System.Drawing.Color.DodgerBlue;
            this.txtmalop.BorderRadius = 10;
            this.txtmalop.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtmalop.DefaultText = "";
            this.txtmalop.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtmalop.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtmalop.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtmalop.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtmalop.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtmalop.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtmalop.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtmalop.Location = new System.Drawing.Point(38, 109);
            this.txtmalop.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtmalop.Name = "txtmalop";
            this.txtmalop.PlaceholderText = "Mã Lớp";
            this.txtmalop.SelectedText = "";
            this.txtmalop.Size = new System.Drawing.Size(177, 44);
            this.txtmalop.TabIndex = 56;
            this.txtmalop.TextChanged += new System.EventHandler(this.txtmalop_TextChanged_1);
            // 
            // frmxoasualop
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(422, 471);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmxoasualop";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmxoasualop";
            this.Load += new System.EventHandler(this.frmxoasualop_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2Button btnthem;
        private System.Windows.Forms.Label label6;
        private Guna.UI2.WinForms.Guna2ComboBox cbonamhoc;
        private Guna.UI2.WinForms.Guna2TextBox txtkhoi;
        private Guna.UI2.WinForms.Guna2TextBox txtgvcn;
        private Guna.UI2.WinForms.Guna2TextBox txttenlop;
        private Guna.UI2.WinForms.Guna2TextBox txtmalop;
        private System.Windows.Forms.Label label1;
    }
}