namespace Bai01
{
    partial class FormQuanLyKhoaHoc
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblMaKhoaHoc = new System.Windows.Forms.Label();
            this.txtMaKhoaHoc = new System.Windows.Forms.TextBox();
            this.lblTenKhoaHoc = new System.Windows.Forms.Label();
            this.txtTenKhoaHoc = new System.Windows.Forms.TextBox();
            this.lblSoTinChi = new System.Windows.Forms.Label();
            this.nudSoTinChi = new System.Windows.Forms.NumericUpDown();
            this.btnThemKhoaHoc = new System.Windows.Forms.Button();
            this.lblDanhSach = new System.Windows.Forms.Label();
            this.lstKhoaHoc = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // lblMaKhoaHoc
            this.lblMaKhoaHoc.Name = "lblMaKhoaHoc";
            this.lblMaKhoaHoc.Location = new System.Drawing.Point(20, 23);
            this.lblMaKhoaHoc.Size = new System.Drawing.Size(90, 15);
            this.lblMaKhoaHoc.TabIndex = 0;
            this.lblMaKhoaHoc.AutoSize = true;
            this.lblMaKhoaHoc.Text = "Mã khóa học:";
            // txtMaKhoaHoc
            this.txtMaKhoaHoc.Name = "txtMaKhoaHoc";
            this.txtMaKhoaHoc.Location = new System.Drawing.Point(120, 20);
            this.txtMaKhoaHoc.Size = new System.Drawing.Size(150, 23);
            this.txtMaKhoaHoc.TabIndex = 1;
            // lblTenKhoaHoc
            this.lblTenKhoaHoc.Name = "lblTenKhoaHoc";
            this.lblTenKhoaHoc.Location = new System.Drawing.Point(20, 60);
            this.lblTenKhoaHoc.Size = new System.Drawing.Size(90, 15);
            this.lblTenKhoaHoc.TabIndex = 2;
            this.lblTenKhoaHoc.AutoSize = true;
            this.lblTenKhoaHoc.Text = "Tên khóa học:";
            // txtTenKhoaHoc
            this.txtTenKhoaHoc.Name = "txtTenKhoaHoc";
            this.txtTenKhoaHoc.Location = new System.Drawing.Point(120, 57);
            this.txtTenKhoaHoc.Size = new System.Drawing.Size(260, 23);
            this.txtTenKhoaHoc.TabIndex = 3;
            this.txtTenKhoaHoc.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            // lblSoTinChi
            this.lblSoTinChi.Name = "lblSoTinChi";
            this.lblSoTinChi.Location = new System.Drawing.Point(20, 97);
            this.lblSoTinChi.Size = new System.Drawing.Size(70, 15);
            this.lblSoTinChi.TabIndex = 4;
            this.lblSoTinChi.AutoSize = true;
            this.lblSoTinChi.Text = "Số tín chỉ:";
            // nudSoTinChi
            this.nudSoTinChi.Name = "nudSoTinChi";
            this.nudSoTinChi.Location = new System.Drawing.Point(120, 94);
            this.nudSoTinChi.Size = new System.Drawing.Size(70, 23);
            this.nudSoTinChi.TabIndex = 5;
            this.nudSoTinChi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoTinChi.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.nudSoTinChi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // btnThemKhoaHoc
            this.btnThemKhoaHoc.Name = "btnThemKhoaHoc";
            this.btnThemKhoaHoc.Location = new System.Drawing.Point(205, 90);
            this.btnThemKhoaHoc.Size = new System.Drawing.Size(100, 30);
            this.btnThemKhoaHoc.TabIndex = 6;
            this.btnThemKhoaHoc.Text = "➕ Thêm";
            this.btnThemKhoaHoc.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            this.btnThemKhoaHoc.ForeColor = System.Drawing.Color.White;
            this.btnThemKhoaHoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemKhoaHoc.UseVisualStyleBackColor = false;
            this.btnThemKhoaHoc.Click += new System.EventHandler(this.btnThemKhoaHoc_Click);
            // lblDanhSach
            this.lblDanhSach.Name = "lblDanhSach";
            this.lblDanhSach.Location = new System.Drawing.Point(20, 135);
            this.lblDanhSach.Size = new System.Drawing.Size(130, 15);
            this.lblDanhSach.TabIndex = 7;
            this.lblDanhSach.AutoSize = true;
            this.lblDanhSach.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDanhSach.Text = "Danh sách khóa học:";
            // lstKhoaHoc
            this.lstKhoaHoc.Name = "lstKhoaHoc";
            this.lstKhoaHoc.Location = new System.Drawing.Point(20, 160);
            this.lstKhoaHoc.Size = new System.Drawing.Size(360, 229);
            this.lstKhoaHoc.TabIndex = 8;
            this.lstKhoaHoc.ItemHeight = 15;
            this.lstKhoaHoc.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            // FormQuanLyKhoaHoc
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ClientSize = new System.Drawing.Size(400, 405);
            this.Controls.Add(this.lblMaKhoaHoc);
            this.Controls.Add(this.txtMaKhoaHoc);
            this.Controls.Add(this.lblTenKhoaHoc);
            this.Controls.Add(this.txtTenKhoaHoc);
            this.Controls.Add(this.lblSoTinChi);
            this.Controls.Add(this.nudSoTinChi);
            this.Controls.Add(this.btnThemKhoaHoc);
            this.Controls.Add(this.lblDanhSach);
            this.Controls.Add(this.lstKhoaHoc);
            this.MinimumSize = new System.Drawing.Size(416, 380);
            this.Name = "FormQuanLyKhoaHoc";
            this.Text = "Quản lý Khóa học";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblMaKhoaHoc;
        private System.Windows.Forms.TextBox txtMaKhoaHoc;
        private System.Windows.Forms.Label lblTenKhoaHoc;
        private System.Windows.Forms.TextBox txtTenKhoaHoc;
        private System.Windows.Forms.Label lblSoTinChi;
        private System.Windows.Forms.NumericUpDown nudSoTinChi;
        private System.Windows.Forms.Button btnThemKhoaHoc;
        private System.Windows.Forms.Label lblDanhSach;
        private System.Windows.Forms.ListBox lstKhoaHoc;
    }
}
