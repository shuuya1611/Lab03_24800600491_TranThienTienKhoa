namespace Bai03
{
    partial class Form1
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
            this.btnButVe = new System.Windows.Forms.Button();
            this.btnDuongThang = new System.Windows.Forms.Button();
            this.btnChuNhat = new System.Windows.Forms.Button();
            this.btnHinhTron = new System.Windows.Forms.Button();
            this.btnCucTay = new System.Windows.Forms.Button();
            this.lblMauVe = new System.Windows.Forms.Label();
            this.pnlMauDangChon = new System.Windows.Forms.Panel();
            this.btnChonMau = new System.Windows.Forms.Button();
            this.lblTieuDeDoDay = new System.Windows.Forms.Label();
            this.trkDoDay = new System.Windows.Forms.TrackBar();
            this.lblDoDay = new System.Windows.Forms.Label();
            this.btnXoaTatCa = new System.Windows.Forms.Button();
            this.btnLuuAnh = new System.Windows.Forms.Button();
            this.pnlCongCu = new System.Windows.Forms.Panel();
            this.picCanvas = new System.Windows.Forms.PictureBox();
            this.pnlCongCu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkDoDay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCanvas)).BeginInit();
            this.SuspendLayout();
            // btnButVe
            this.btnButVe.Name = "btnButVe";
            this.btnButVe.Location = new System.Drawing.Point(12, 12);
            this.btnButVe.Size = new System.Drawing.Size(110, 32);
            this.btnButVe.TabIndex = 0;
            this.btnButVe.Text = "✏ Bút vẽ";
            this.btnButVe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnButVe.BackColor = System.Drawing.Color.White;
            this.btnButVe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnButVe.UseVisualStyleBackColor = false;
            this.btnButVe.Click += new System.EventHandler(this.btnCongCu_Click);
            // btnDuongThang
            this.btnDuongThang.Name = "btnDuongThang";
            this.btnDuongThang.Location = new System.Drawing.Point(12, 48);
            this.btnDuongThang.Size = new System.Drawing.Size(110, 32);
            this.btnDuongThang.TabIndex = 1;
            this.btnDuongThang.Text = "╱ Đường thẳng";
            this.btnDuongThang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDuongThang.BackColor = System.Drawing.Color.White;
            this.btnDuongThang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDuongThang.UseVisualStyleBackColor = false;
            this.btnDuongThang.Click += new System.EventHandler(this.btnCongCu_Click);
            // btnChuNhat
            this.btnChuNhat.Name = "btnChuNhat";
            this.btnChuNhat.Location = new System.Drawing.Point(12, 84);
            this.btnChuNhat.Size = new System.Drawing.Size(110, 32);
            this.btnChuNhat.TabIndex = 2;
            this.btnChuNhat.Text = "▭ Chữ nhật";
            this.btnChuNhat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChuNhat.BackColor = System.Drawing.Color.White;
            this.btnChuNhat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnChuNhat.UseVisualStyleBackColor = false;
            this.btnChuNhat.Click += new System.EventHandler(this.btnCongCu_Click);
            // btnHinhTron
            this.btnHinhTron.Name = "btnHinhTron";
            this.btnHinhTron.Location = new System.Drawing.Point(12, 120);
            this.btnHinhTron.Size = new System.Drawing.Size(110, 32);
            this.btnHinhTron.TabIndex = 3;
            this.btnHinhTron.Text = "◯ Hình tròn";
            this.btnHinhTron.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHinhTron.BackColor = System.Drawing.Color.White;
            this.btnHinhTron.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHinhTron.UseVisualStyleBackColor = false;
            this.btnHinhTron.Click += new System.EventHandler(this.btnCongCu_Click);
            // btnCucTay
            this.btnCucTay.Name = "btnCucTay";
            this.btnCucTay.Location = new System.Drawing.Point(12, 156);
            this.btnCucTay.Size = new System.Drawing.Size(110, 32);
            this.btnCucTay.TabIndex = 4;
            this.btnCucTay.Text = "▱ Cục tẩy";
            this.btnCucTay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCucTay.BackColor = System.Drawing.Color.White;
            this.btnCucTay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCucTay.UseVisualStyleBackColor = false;
            this.btnCucTay.Click += new System.EventHandler(this.btnCongCu_Click);
            // lblMauVe
            this.lblMauVe.Name = "lblMauVe";
            this.lblMauVe.Location = new System.Drawing.Point(12, 205);
            this.lblMauVe.Size = new System.Drawing.Size(60, 15);
            this.lblMauVe.TabIndex = 5;
            this.lblMauVe.AutoSize = true;
            this.lblMauVe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMauVe.Text = "Màu vẽ:";
            // pnlMauDangChon
            this.pnlMauDangChon.Name = "pnlMauDangChon";
            this.pnlMauDangChon.Location = new System.Drawing.Point(12, 225);
            this.pnlMauDangChon.Size = new System.Drawing.Size(36, 30);
            this.pnlMauDangChon.TabIndex = 6;
            this.pnlMauDangChon.BackColor = System.Drawing.Color.Black;
            this.pnlMauDangChon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // btnChonMau
            this.btnChonMau.Name = "btnChonMau";
            this.btnChonMau.Location = new System.Drawing.Point(55, 225);
            this.btnChonMau.Size = new System.Drawing.Size(67, 30);
            this.btnChonMau.TabIndex = 7;
            this.btnChonMau.Text = "Chọn...";
            this.btnChonMau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChonMau.Click += new System.EventHandler(this.btnChonMau_Click);
            // lblTieuDeDoDay
            this.lblTieuDeDoDay.Name = "lblTieuDeDoDay";
            this.lblTieuDeDoDay.Location = new System.Drawing.Point(12, 270);
            this.lblTieuDeDoDay.Size = new System.Drawing.Size(70, 15);
            this.lblTieuDeDoDay.TabIndex = 8;
            this.lblTieuDeDoDay.AutoSize = true;
            this.lblTieuDeDoDay.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeDoDay.Text = "Độ dày nét:";
            // trkDoDay
            this.trkDoDay.Name = "trkDoDay";
            this.trkDoDay.Location = new System.Drawing.Point(8, 290);
            this.trkDoDay.Size = new System.Drawing.Size(118, 45);
            this.trkDoDay.TabIndex = 9;
            this.trkDoDay.Minimum = 1;
            this.trkDoDay.Maximum = 20;
            this.trkDoDay.Value = 3;
            this.trkDoDay.ValueChanged += new System.EventHandler(this.trkDoDay_ValueChanged);
            // lblDoDay
            this.lblDoDay.Name = "lblDoDay";
            this.lblDoDay.Location = new System.Drawing.Point(12, 340);
            this.lblDoDay.Size = new System.Drawing.Size(70, 15);
            this.lblDoDay.TabIndex = 10;
            this.lblDoDay.AutoSize = true;
            this.lblDoDay.Text = "Độ dày: 3";
            // btnXoaTatCa
            this.btnXoaTatCa.Name = "btnXoaTatCa";
            this.btnXoaTatCa.Location = new System.Drawing.Point(12, 385);
            this.btnXoaTatCa.Size = new System.Drawing.Size(110, 34);
            this.btnXoaTatCa.TabIndex = 11;
            this.btnXoaTatCa.Text = "🗑 Xóa tất cả";
            this.btnXoaTatCa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaTatCa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnXoaTatCa.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnXoaTatCa.ForeColor = System.Drawing.Color.White;
            this.btnXoaTatCa.UseVisualStyleBackColor = false;
            this.btnXoaTatCa.Click += new System.EventHandler(this.btnXoaTatCa_Click);
            // btnLuuAnh
            this.btnLuuAnh.Name = "btnLuuAnh";
            this.btnLuuAnh.Location = new System.Drawing.Point(12, 426);
            this.btnLuuAnh.Size = new System.Drawing.Size(110, 34);
            this.btnLuuAnh.TabIndex = 12;
            this.btnLuuAnh.Text = "💾 Lưu ảnh";
            this.btnLuuAnh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuAnh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLuuAnh.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            this.btnLuuAnh.ForeColor = System.Drawing.Color.White;
            this.btnLuuAnh.UseVisualStyleBackColor = false;
            this.btnLuuAnh.Click += new System.EventHandler(this.btnLuuAnh_Click);
            // pnlCongCu
            this.pnlCongCu.Name = "pnlCongCu";
            this.pnlCongCu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlCongCu.Width = 136;
            this.pnlCongCu.AutoScroll = true;
            this.pnlCongCu.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.pnlCongCu.Controls.Add(this.btnButVe);
            this.pnlCongCu.Controls.Add(this.btnDuongThang);
            this.pnlCongCu.Controls.Add(this.btnChuNhat);
            this.pnlCongCu.Controls.Add(this.btnHinhTron);
            this.pnlCongCu.Controls.Add(this.btnCucTay);
            this.pnlCongCu.Controls.Add(this.lblMauVe);
            this.pnlCongCu.Controls.Add(this.pnlMauDangChon);
            this.pnlCongCu.Controls.Add(this.btnChonMau);
            this.pnlCongCu.Controls.Add(this.lblTieuDeDoDay);
            this.pnlCongCu.Controls.Add(this.trkDoDay);
            this.pnlCongCu.Controls.Add(this.lblDoDay);
            this.pnlCongCu.Controls.Add(this.btnXoaTatCa);
            this.pnlCongCu.Controls.Add(this.btnLuuAnh);
            // picCanvas
            this.picCanvas.Name = "picCanvas";
            this.picCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picCanvas.BackColor = System.Drawing.Color.White;
            this.picCanvas.Cursor = System.Windows.Forms.Cursors.Cross;
            this.picCanvas.TabStop = false;
            this.picCanvas.SizeChanged += new System.EventHandler(this.picCanvas_SizeChanged);
            this.picCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.picCanvas_Paint);
            this.picCanvas.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picCanvas_MouseDown);
            this.picCanvas.MouseMove += new System.Windows.Forms.MouseEventHandler(this.picCanvas_MouseMove);
            this.picCanvas.MouseUp += new System.Windows.Forms.MouseEventHandler(this.picCanvas_MouseUp);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(860, 560);
            this.Controls.Add(this.picCanvas);
            this.Controls.Add(this.pnlCongCu);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(600, 520);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ứng Dụng Vẽ Tranh Mini";
            this.pnlCongCu.ResumeLayout(false);
            this.pnlCongCu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkDoDay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCanvas)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnButVe;
        private System.Windows.Forms.Button btnDuongThang;
        private System.Windows.Forms.Button btnChuNhat;
        private System.Windows.Forms.Button btnHinhTron;
        private System.Windows.Forms.Button btnCucTay;
        private System.Windows.Forms.Label lblMauVe;
        private System.Windows.Forms.Panel pnlMauDangChon;
        private System.Windows.Forms.Button btnChonMau;
        private System.Windows.Forms.Label lblTieuDeDoDay;
        private System.Windows.Forms.TrackBar trkDoDay;
        private System.Windows.Forms.Label lblDoDay;
        private System.Windows.Forms.Button btnXoaTatCa;
        private System.Windows.Forms.Button btnLuuAnh;
        private System.Windows.Forms.Panel pnlCongCu;
        private System.Windows.Forms.PictureBox picCanvas;
    }
}
