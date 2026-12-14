namespace Bai02
{
    partial class FormChiTietSinhVien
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
            this.lblMaSV = new System.Windows.Forms.Label();
            this.txtMaSV = new System.Windows.Forms.TextBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.rdoNam = new System.Windows.Forms.RadioButton();
            this.rdoNu = new System.Windows.Forms.RadioButton();
            this.lblKhoa = new System.Windows.Forms.Label();
            this.cboKhoa = new System.Windows.Forms.ComboBox();
            this.lblDiemTB = new System.Windows.Forms.Label();
            this.txtDiemTB = new System.Windows.Forms.TextBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblMaSV
            this.lblMaSV.Name = "lblMaSV";
            this.lblMaSV.Location = new System.Drawing.Point(25, 28);
            this.lblMaSV.Size = new System.Drawing.Size(80, 15);
            this.lblMaSV.TabIndex = 0;
            this.lblMaSV.AutoSize = true;
            this.lblMaSV.Text = "Mã SV:";
            // txtMaSV
            this.txtMaSV.Name = "txtMaSV";
            this.txtMaSV.Location = new System.Drawing.Point(130, 25);
            this.txtMaSV.Size = new System.Drawing.Size(210, 23);
            this.txtMaSV.TabIndex = 1;
            // lblHoTen
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Location = new System.Drawing.Point(25, 68);
            this.lblHoTen.Size = new System.Drawing.Size(80, 15);
            this.lblHoTen.TabIndex = 2;
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Text = "Họ và tên:";
            // txtHoTen
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Location = new System.Drawing.Point(130, 65);
            this.txtHoTen.Size = new System.Drawing.Size(210, 23);
            this.txtHoTen.TabIndex = 3;
            // lblNgaySinh
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Location = new System.Drawing.Point(25, 108);
            this.lblNgaySinh.Size = new System.Drawing.Size(80, 15);
            this.lblNgaySinh.TabIndex = 4;
            this.lblNgaySinh.AutoSize = true;
            this.lblNgaySinh.Text = "Ngày sinh:";
            // dtpNgaySinh
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Location = new System.Drawing.Point(130, 105);
            this.dtpNgaySinh.Size = new System.Drawing.Size(210, 23);
            this.dtpNgaySinh.TabIndex = 5;
            this.dtpNgaySinh.CustomFormat = "dd'/'MM'/'yyyy";
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            // lblGioiTinh
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Location = new System.Drawing.Point(25, 148);
            this.lblGioiTinh.Size = new System.Drawing.Size(80, 15);
            this.lblGioiTinh.TabIndex = 6;
            this.lblGioiTinh.AutoSize = true;
            this.lblGioiTinh.Text = "Giới tính:";
            // rdoNam
            this.rdoNam.Name = "rdoNam";
            this.rdoNam.Location = new System.Drawing.Point(130, 146);
            this.rdoNam.Size = new System.Drawing.Size(55, 19);
            this.rdoNam.TabIndex = 7;
            this.rdoNam.Text = "Nam";
            this.rdoNam.Checked = true;
            // rdoNu
            this.rdoNu.Name = "rdoNu";
            this.rdoNu.Location = new System.Drawing.Point(200, 146);
            this.rdoNu.Size = new System.Drawing.Size(50, 19);
            this.rdoNu.TabIndex = 8;
            this.rdoNu.Text = "Nữ";
            // lblKhoa
            this.lblKhoa.Name = "lblKhoa";
            this.lblKhoa.Location = new System.Drawing.Point(25, 188);
            this.lblKhoa.Size = new System.Drawing.Size(80, 15);
            this.lblKhoa.TabIndex = 9;
            this.lblKhoa.AutoSize = true;
            this.lblKhoa.Text = "Khoa:";
            // cboKhoa
            this.cboKhoa.Name = "cboKhoa";
            this.cboKhoa.Location = new System.Drawing.Point(130, 185);
            this.cboKhoa.Size = new System.Drawing.Size(210, 23);
            this.cboKhoa.TabIndex = 10;
            this.cboKhoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // lblDiemTB
            this.lblDiemTB.Name = "lblDiemTB";
            this.lblDiemTB.Location = new System.Drawing.Point(25, 228);
            this.lblDiemTB.Size = new System.Drawing.Size(80, 15);
            this.lblDiemTB.TabIndex = 11;
            this.lblDiemTB.AutoSize = true;
            this.lblDiemTB.Text = "Điểm TB:";
            // txtDiemTB
            this.txtDiemTB.Name = "txtDiemTB";
            this.txtDiemTB.Location = new System.Drawing.Point(130, 225);
            this.txtDiemTB.Size = new System.Drawing.Size(90, 23);
            this.txtDiemTB.TabIndex = 12;
            // btnLuu
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Location = new System.Drawing.Point(130, 270);
            this.btnLuu.Size = new System.Drawing.Size(100, 35);
            this.btnLuu.TabIndex = 13;
            this.btnLuu.Text = "💾 Lưu";
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // btnHuy
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Location = new System.Drawing.Point(240, 270);
            this.btnHuy.Size = new System.Drawing.Size(100, 35);
            this.btnHuy.TabIndex = 14;
            this.btnHuy.Text = "✕ Hủy";
            this.btnHuy.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnHuy.ForeColor = System.Drawing.Color.White;
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormChiTietSinhVien";
            this.AcceptButton = this.btnLuu;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(370, 330);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thông tin sinh viên";
            this.Controls.Add(this.lblMaSV);
            this.Controls.Add(this.txtMaSV);
            this.Controls.Add(this.lblHoTen);
            this.Controls.Add(this.txtHoTen);
            this.Controls.Add(this.lblNgaySinh);
            this.Controls.Add(this.dtpNgaySinh);
            this.Controls.Add(this.lblGioiTinh);
            this.Controls.Add(this.rdoNam);
            this.Controls.Add(this.rdoNu);
            this.Controls.Add(this.lblKhoa);
            this.Controls.Add(this.cboKhoa);
            this.Controls.Add(this.lblDiemTB);
            this.Controls.Add(this.txtDiemTB);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblMaSV;
        private System.Windows.Forms.TextBox txtMaSV;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.RadioButton rdoNam;
        private System.Windows.Forms.RadioButton rdoNu;
        private System.Windows.Forms.Label lblKhoa;
        private System.Windows.Forms.ComboBox cboKhoa;
        private System.Windows.Forms.Label lblDiemTB;
        private System.Windows.Forms.TextBox txtDiemTB;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
    }
}
