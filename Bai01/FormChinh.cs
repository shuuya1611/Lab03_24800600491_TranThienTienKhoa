using System;
using System.Linq;
using System.Windows.Forms;

namespace Bai01
{
    public partial class FormChinh : Form
    {
        private const string TIEU_DE = "Hệ Thống Quản Lý — HUTECH";

        public FormChinh()
        {
            InitializeComponent();
            this.MdiChildActivate += FormChinh_MdiChildActivate;
            this.FormClosing += FormChinh_FormClosing;
        }

        // Đã mở thì chỉ kích hoạt lại, không mở trùng
        private void MoFormKhongTrung<T>() where T : Form, new()
        {
            foreach (Form formCon in this.MdiChildren)
            {
                if (formCon is T)
                {
                    formCon.Activate();
                    return;
                }
            }

            T formMoi = new T();
            formMoi.MdiParent = this;
            formMoi.Show();
        }

        private void mnuMoSinhVien_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung<FormQuanLySinhVien>();
        }

        private void mnuMoKhoaHoc_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung<FormQuanLyKhoaHoc>();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ===================== Sắp xếp cửa sổ =====================
        private bool KiemTraCoCuaSoDangMo()
        {
            if (this.MdiChildren.Length == 0)
            {
                MessageBox.Show("Chưa có cửa sổ nào để sắp xếp!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            return true;
        }

        private void mnuSapXepTang_Click(object sender, EventArgs e)
        {
            if (!KiemTraCoCuaSoDangMo()) return;
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void mnuSapXepNgang_Click(object sender, EventArgs e)
        {
            if (!KiemTraCoCuaSoDangMo()) return;
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuSapXepDoc_Click(object sender, EventArgs e)
        {
            if (!KiemTraCoCuaSoDangMo()) return;
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void mnuDongTatCa_Click(object sender, EventArgs e)
        {
            if (this.MdiChildren.Length == 0)
            {
                MessageBox.Show("Không có cửa sổ nào đang mở!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult traLoi = MessageBox.Show(
                $"Bạn có chắc muốn đóng tất cả {this.MdiChildren.Length} cửa sổ đang mở?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (traLoi == DialogResult.Yes)
            {
                // ToList() vì đóng form làm thay đổi MdiChildren khi đang lặp
                foreach (Form formCon in this.MdiChildren.ToList())
                    formCon.Close();
            }
        }

        // ===================== Sự kiện MDI =====================
        private void FormChinh_MdiChildActivate(object sender, EventArgs e)
        {
            this.Text = this.ActiveMdiChild != null
                ? $"{TIEU_DE} | Đang xem: {this.ActiveMdiChild.Text}"
                : TIEU_DE;
        }

        private void FormChinh_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.MdiChildren.Length == 0)
                return;

            DialogResult traLoi = MessageBox.Show(
                "Vẫn còn cửa sổ con đang mở. Bạn có chắc muốn thoát ứng dụng?",
                "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            e.Cancel = traLoi == DialogResult.No;
        }
    }
}
