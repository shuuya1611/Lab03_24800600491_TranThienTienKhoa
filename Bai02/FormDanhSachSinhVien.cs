using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Bai02
{
    public partial class FormDanhSachSinhVien : Form
    {
        private readonly List<SinhVien> danhSachSV = new List<SinhVien>();

        public FormDanhSachSinhVien()
        {
            InitializeComponent();
            dgvSinhVien.AutoGenerateColumns = false;

            danhSachSV.Add(new SinhVien { MaSV = "SV001", HoTen = "Nguyễn Văn An", NgaySinh = new DateTime(2003, 5, 12), GioiTinh = "Nam", Khoa = "Công nghệ thông tin", DiemTB = 8.2 });
            danhSachSV.Add(new SinhVien { MaSV = "SV002", HoTen = "Trần Thị Bích", NgaySinh = new DateTime(2003, 8, 20), GioiTinh = "Nữ", Khoa = "Quản trị kinh doanh", DiemTB = 7.5 });
            danhSachSV.Add(new SinhVien { MaSV = "SV003", HoTen = "Lê Văn Cường", NgaySinh = new DateTime(2004, 1, 15), GioiTinh = "Nam", Khoa = "Kỹ thuật Công trình", DiemTB = null });
        }

        private void FormDanhSachSinhVien_Load(object sender, EventArgs e)
        {
            LoadDanhSach(null);
        }

        // Đổ lại danh sách, chọn sẵn sinh viên vừa thêm/sửa
        private void LoadDanhSach(SinhVien svCanChon)
        {
            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = danhSachSV.ToList();
            lblTongSo.Text = $"Tổng số sinh viên: {danhSachSV.Count}";

            int viTri = danhSachSV.IndexOf(svCanChon);
            if (viTri >= 0)
                dgvSinhVien.CurrentCell = dgvSinhVien.Rows[viTri].Cells[0];
        }

        private SinhVien LaySinhVienDangChon()
        {
            if (dgvSinhVien.SelectedRows.Count == 0)
                return null;
            return dgvSinhVien.SelectedRows[0].DataBoundItem as SinhVien;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Truyền danh sách mã hiện có để Form con kiểm tra trùng
            List<string> maHienCo = danhSachSV.Select(sv => sv.MaSV).ToList();

            using (FormChiTietSinhVien form = new FormChiTietSinhVien(maHienCo, null))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;

                danhSachSV.Add(form.KetQua);
                LoadDanhSach(form.KetQua);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            SinhVien svCu = LaySinhVienDangChon();
            if (svCu == null)
            {
                BaoChuaChon("Vui lòng chọn sinh viên cần sửa!");
                return;
            }

            List<string> maHienCo = danhSachSV.Select(sv => sv.MaSV).ToList();

            using (FormChiTietSinhVien form = new FormChiTietSinhVien(maHienCo, svCu))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;

                danhSachSV[danhSachSV.IndexOf(svCu)] = form.KetQua;
                LoadDanhSach(form.KetQua);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            SinhVien sv = LaySinhVienDangChon();
            if (sv == null)
            {
                BaoChuaChon("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            DialogResult traLoi = MessageBox.Show($"Bạn có chắc muốn xóa sinh viên \"{sv.HoTen}\"?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (traLoi != DialogResult.Yes)
                return;

            danhSachSV.Remove(sv);
            LoadDanhSach(null);
        }

        private void BaoChuaChon(string thongBao)
        {
            MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void dgvSinhVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string cot = dgvSinhVien.Columns[e.ColumnIndex].Name;

            if (cot == "colDiemTB")
            {
                e.Value = e.Value is double diem ? diem.ToString("0.##", CultureInfo.InvariantCulture) : "Chưa có";
                e.FormattingApplied = true;
            }
            else if (cot == "colNgaySinh" && e.Value is DateTime ngay)
            {
                e.Value = ngay.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                e.FormattingApplied = true;
            }
        }
    }
}
