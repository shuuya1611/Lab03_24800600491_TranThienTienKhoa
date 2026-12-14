namespace Bai01
{
    partial class FormChinh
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
            this.menuStripChinh = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMoSinhVien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMoKhoaHoc = new System.Windows.Forms.ToolStripMenuItem();
            this.sepHeThong = new System.Windows.Forms.ToolStripSeparator();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCuaSo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSapXepTang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSapXepNgang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSapXepDoc = new System.Windows.Forms.ToolStripMenuItem();
            this.sepCuaSo = new System.Windows.Forms.ToolStripSeparator();
            this.mnuDongTatCa = new System.Windows.Forms.ToolStripMenuItem();
            this.SuspendLayout();
            // menuStripChinh
            this.menuStripChinh.Name = "menuStripChinh";
            // mnuHeThong
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Text = "Hệ thống";
            // mnuMoSinhVien
            this.mnuMoSinhVien.Name = "mnuMoSinhVien";
            this.mnuMoSinhVien.Text = "Quản lý Sinh viên";
            this.mnuMoSinhVien.Click += new System.EventHandler(this.mnuMoSinhVien_Click);
            // mnuMoKhoaHoc
            this.mnuMoKhoaHoc.Name = "mnuMoKhoaHoc";
            this.mnuMoKhoaHoc.Text = "Quản lý Khóa học";
            this.mnuMoKhoaHoc.Click += new System.EventHandler(this.mnuMoKhoaHoc_Click);
            // sepHeThong
            this.sepHeThong.Name = "sepHeThong";
            // mnuThoat
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // mnuCuaSo
            this.mnuCuaSo.Name = "mnuCuaSo";
            this.mnuCuaSo.Text = "Cửa sổ";
            // mnuSapXepTang
            this.mnuSapXepTang.Name = "mnuSapXepTang";
            this.mnuSapXepTang.Text = "Sắp xếp tầng";
            this.mnuSapXepTang.Click += new System.EventHandler(this.mnuSapXepTang_Click);
            // mnuSapXepNgang
            this.mnuSapXepNgang.Name = "mnuSapXepNgang";
            this.mnuSapXepNgang.Text = "Sắp xếp ngang";
            this.mnuSapXepNgang.Click += new System.EventHandler(this.mnuSapXepNgang_Click);
            // mnuSapXepDoc
            this.mnuSapXepDoc.Name = "mnuSapXepDoc";
            this.mnuSapXepDoc.Text = "Sắp xếp dọc";
            this.mnuSapXepDoc.Click += new System.EventHandler(this.mnuSapXepDoc_Click);
            // sepCuaSo
            this.sepCuaSo.Name = "sepCuaSo";
            // mnuDongTatCa
            this.mnuDongTatCa.Name = "mnuDongTatCa";
            this.mnuDongTatCa.Text = "Đóng tất cả";
            this.mnuDongTatCa.Click += new System.EventHandler(this.mnuDongTatCa_Click);
            this.menuStripChinh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuHeThong, this.mnuCuaSo });
            this.menuStripChinh.MdiWindowListItem = this.mnuCuaSo;
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuMoSinhVien, this.mnuMoKhoaHoc, this.sepHeThong, this.mnuThoat });
            this.mnuCuaSo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuSapXepTang, this.mnuSapXepNgang, this.mnuSapXepDoc, this.sepCuaSo, this.mnuDongTatCa });
            // FormChinh
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ClientSize = new System.Drawing.Size(959, 533);
            this.Controls.Add(this.menuStripChinh);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStripChinh;
            this.Name = "FormChinh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ Thống Quản Lý — HUTECH";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripChinh;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuMoSinhVien;
        private System.Windows.Forms.ToolStripMenuItem mnuMoKhoaHoc;
        private System.Windows.Forms.ToolStripSeparator sepHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem mnuCuaSo;
        private System.Windows.Forms.ToolStripMenuItem mnuSapXepTang;
        private System.Windows.Forms.ToolStripMenuItem mnuSapXepNgang;
        private System.Windows.Forms.ToolStripMenuItem mnuSapXepDoc;
        private System.Windows.Forms.ToolStripSeparator sepCuaSo;
        private System.Windows.Forms.ToolStripMenuItem mnuDongTatCa;
    }
}
