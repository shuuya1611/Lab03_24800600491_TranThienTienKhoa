namespace Bai02
{
    partial class FormDanhSachSinhVien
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
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.dgvSinhVien = new System.Windows.Forms.DataGridView();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.colMaSV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgaySinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGioiTinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhoa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiemTB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SuspendLayout();
            // btnThem
            this.btnThem.Name = "btnThem";
            this.btnThem.Location = new System.Drawing.Point(20, 20);
            this.btnThem.Size = new System.Drawing.Size(110, 35);
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "➕ Thêm mới";
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // btnSua
            this.btnSua.Name = "btnSua";
            this.btnSua.Location = new System.Drawing.Point(140, 20);
            this.btnSua.Size = new System.Drawing.Size(110, 35);
            this.btnSua.TabIndex = 1;
            this.btnSua.Text = "✎ Sửa";
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // btnXoa
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Location = new System.Drawing.Point(260, 20);
            this.btnXoa.Size = new System.Drawing.Size(110, 35);
            this.btnXoa.TabIndex = 2;
            this.btnXoa.Text = "✕ Xóa";
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // dgvSinhVien
            this.dgvSinhVien.Name = "dgvSinhVien";
            this.dgvSinhVien.Location = new System.Drawing.Point(20, 70);
            this.dgvSinhVien.Size = new System.Drawing.Size(720, 320);
            this.dgvSinhVien.TabIndex = 3;
            this.dgvSinhVien.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvSinhVien.AllowUserToAddRows = false;
            this.dgvSinhVien.AllowUserToDeleteRows = false;
            this.dgvSinhVien.AllowUserToResizeRows = false;
            this.dgvSinhVien.ReadOnly = true;
            this.dgvSinhVien.MultiSelect = false;
            this.dgvSinhVien.RowHeadersVisible = false;
            this.dgvSinhVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSinhVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSinhVien.BackgroundColor = System.Drawing.Color.White;
            this.dgvSinhVien.EnableHeadersVisualStyles = false;
            this.dgvSinhVien.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.dgvSinhVien.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvSinhVien.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvSinhVien.ColumnHeadersHeight = 30;
            this.dgvSinhVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSinhVien.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvSinhVien_CellFormatting);
            // lblTongSo
            this.lblTongSo.Name = "lblTongSo";
            this.lblTongSo.Location = new System.Drawing.Point(20, 405);
            this.lblTongSo.Size = new System.Drawing.Size(300, 18);
            this.lblTongSo.TabIndex = 4;
            this.lblTongSo.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblTongSo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTongSo.ForeColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.lblTongSo.Text = "Tổng số sinh viên: 0";
            // colMaSV
            this.colMaSV.Name = "colMaSV";
            this.colMaSV.HeaderText = "Mã SV";
            this.colMaSV.DataPropertyName = "MaSV";
            this.colMaSV.FillWeight = 70F;
            this.colMaSV.ReadOnly = true;
            // colHoTen
            this.colHoTen.Name = "colHoTen";
            this.colHoTen.HeaderText = "Họ và Tên";
            this.colHoTen.DataPropertyName = "HoTen";
            this.colHoTen.FillWeight = 150F;
            this.colHoTen.ReadOnly = true;
            // colNgaySinh
            this.colNgaySinh.Name = "colNgaySinh";
            this.colNgaySinh.HeaderText = "Ngày sinh";
            this.colNgaySinh.DataPropertyName = "NgaySinh";
            this.colNgaySinh.FillWeight = 90F;
            this.colNgaySinh.ReadOnly = true;
            // colGioiTinh
            this.colGioiTinh.Name = "colGioiTinh";
            this.colGioiTinh.HeaderText = "Giới tính";
            this.colGioiTinh.DataPropertyName = "GioiTinh";
            this.colGioiTinh.FillWeight = 75F;
            this.colGioiTinh.ReadOnly = true;
            // colKhoa
            this.colKhoa.Name = "colKhoa";
            this.colKhoa.HeaderText = "Khoa";
            this.colKhoa.DataPropertyName = "Khoa";
            this.colKhoa.FillWeight = 140F;
            this.colKhoa.ReadOnly = true;
            // colDiemTB
            this.colDiemTB.Name = "colDiemTB";
            this.colDiemTB.HeaderText = "Điểm TB";
            this.colDiemTB.DataPropertyName = "DiemTB";
            this.colDiemTB.FillWeight = 70F;
            this.colDiemTB.ReadOnly = true;
            this.dgvSinhVien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colMaSV, this.colHoTen, this.colNgaySinh, this.colGioiTinh, this.colKhoa, this.colDiemTB });
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormDanhSachSinhVien";
            this.ClientSize = new System.Drawing.Size(760, 440);
            this.MinimumSize = new System.Drawing.Size(600, 360);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Danh Sách Sinh Viên";
            this.Load += new System.EventHandler(this.FormDanhSachSinhVien_Load);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.dgvSinhVien);
            this.Controls.Add(this.lblTongSo);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.DataGridView dgvSinhVien;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgaySinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioiTinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhoa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiemTB;
    }
}
