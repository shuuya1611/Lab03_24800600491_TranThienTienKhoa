using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Bai01
{
    public partial class FormQuanLyKhoaHoc : Form
    {
        private readonly List<string> danhSachMa = new List<string>();

        public FormQuanLyKhoaHoc()
        {
            InitializeComponent();
        }

        private void btnThemKhoaHoc_Click(object sender, EventArgs e)
        {
            string ma = txtMaKhoaHoc.Text.Trim();
            string ten = txtTenKhoaHoc.Text.Trim();

            if (ma == "")
            {
                BaoLoi("Mã khóa học không được để trống!", txtMaKhoaHoc);
                return;
            }
            if (ten == "")
            {
                BaoLoi("Tên khóa học không được để trống!", txtTenKhoaHoc);
                return;
            }
            if (danhSachMa.Any(x => string.Equals(x, ma, StringComparison.OrdinalIgnoreCase)))
            {
                BaoLoi("Mã khóa học đã tồn tại!", txtMaKhoaHoc);
                return;
            }

            danhSachMa.Add(ma);
            lstKhoaHoc.Items.Add($"{ma} - {ten} ({nudSoTinChi.Value} tín chỉ)");

            txtMaKhoaHoc.Clear();
            txtTenKhoaHoc.Clear();
            nudSoTinChi.Value = 1;
            txtMaKhoaHoc.Focus();
        }

        private void BaoLoi(string thongBao, Control oLoi)
        {
            MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            oLoi.Focus();
        }
    }
}
