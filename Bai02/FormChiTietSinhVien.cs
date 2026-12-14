using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Bai02
{
    public partial class FormChiTietSinhVien : Form
    {
        private readonly List<string> danhSachMaSVHienCo;
        private readonly bool laThemMoi;

        // Kết quả trả về cho Form cha
        public SinhVien KetQua { get; private set; }

        // svCanSua = null nghĩa là thêm mới
        public FormChiTietSinhVien(List<string> danhSachMaSVHienCo, SinhVien svCanSua)
        {
            InitializeComponent();
            this.danhSachMaSVHienCo = danhSachMaSVHienCo;
            laThemMoi = svCanSua == null;

            cboKhoa.Items.AddRange(new object[] {
                "Công nghệ thông tin", "Quản trị kinh doanh", "Kỹ thuật Công trình", "Ngôn ngữ Anh", "Dược" });
            cboKhoa.SelectedIndex = 0;

            if (laThemMoi)
            {
                Text = "Thêm sinh viên mới";
                dtpNgaySinh.Value = new DateTime(2000, 1, 1);
                return;
            }

            Text = "Sửa thông tin sinh viên";
            txtMaSV.Text = svCanSua.MaSV;
            txtMaSV.ReadOnly = true;
            txtHoTen.Text = svCanSua.HoTen;
            dtpNgaySinh.Value = svCanSua.NgaySinh;
            rdoNam.Checked = svCanSua.GioiTinh == "Nam";
            rdoNu.Checked = svCanSua.GioiTinh == "Nữ";
            cboKhoa.SelectedItem = svCanSua.Khoa;
            txtDiemTB.Text = svCanSua.DiemTB?.ToString("0.##", CultureInfo.InvariantCulture) ?? "";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();

            if (maSV == "")
            {
                BaoLoi("Mã SV không được để trống!", txtMaSV);
                return;
            }
            if (laThemMoi && danhSachMaSVHienCo.Any(x => string.Equals(x, maSV, StringComparison.OrdinalIgnoreCase)))
            {
                BaoLoi("Mã SV đã tồn tại!", txtMaSV);
                return;
            }
            if (hoTen == "")
            {
                BaoLoi("Họ tên không được để trống!", txtHoTen);
                return;
            }

            double? diemTB = null;
            if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                // Chấp nhận cả 8.5 và 8,5
                string chuoi = txtDiemTB.Text.Trim().Replace(',', '.');
                if (!double.TryParse(chuoi, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double diem)
                    || !(diem >= 0 && diem <= 10))
                {
                    BaoLoi("Điểm TB phải là số trong khoảng 0 - 10!", txtDiemTB);
                    return;
                }
                diemTB = diem;
            }

            KetQua = new SinhVien
            {
                MaSV = maSV,
                HoTen = hoTen,
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                Khoa = cboKhoa.SelectedItem.ToString(),
                DiemTB = diemTB
            };
            DialogResult = DialogResult.OK;   // đóng Form con
        }

        private void BaoLoi(string thongBao, Control oLoi)
        {
            MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            oLoi.Focus();
        }
    }
}
