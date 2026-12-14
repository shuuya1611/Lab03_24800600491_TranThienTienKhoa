using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Bai03
{
    public partial class Form1 : Form
    {
        private enum CongCuVe { ButVe, DuongThang, HinhChuNhat, HinhTron, CucTay }
        private CongCuVe congCuHienTai = CongCuVe.ButVe;

        private Bitmap canvasBitmap;          // canvas thật, dùng để lưu file
        private Color mauVe = Color.Black;
        private bool dangVe = false;
        private Point diemBatDau;
        private Point diemCuoi;

        public Form1()
        {
            InitializeComponent();
            TaoCanvas();
            ChonCongCu(btnButVe);
        }

        // Tạo (hoặc nới rộng) canvas, giữ lại nét đã vẽ
        private void TaoCanvas()
        {
            int rong = Math.Max(picCanvas.Width, 1);
            int cao = Math.Max(picCanvas.Height, 1);

            if (canvasBitmap != null)
            {
                if (rong <= canvasBitmap.Width && cao <= canvasBitmap.Height)
                    return;
                rong = Math.Max(rong, canvasBitmap.Width);
                cao = Math.Max(cao, canvasBitmap.Height);
            }

            Bitmap moi = new Bitmap(rong, cao);
            using (Graphics g = Graphics.FromImage(moi))
            {
                g.Clear(Color.White);
                if (canvasBitmap != null)
                    g.DrawImageUnscaled(canvasBitmap, 0, 0);
            }

            Bitmap cu = canvasBitmap;
            canvasBitmap = moi;
            picCanvas.Image = canvasBitmap;
            cu?.Dispose();
        }

        private void picCanvas_SizeChanged(object sender, EventArgs e)
        {
            TaoCanvas();
        }

        // 5 nút công cụ dùng chung 1 hàm
        private void btnCongCu_Click(object sender, EventArgs e)
        {
            ChonCongCu((Button)sender);
        }

        private void ChonCongCu(Button nutChon)
        {
            if (nutChon == btnDuongThang) congCuHienTai = CongCuVe.DuongThang;
            else if (nutChon == btnChuNhat) congCuHienTai = CongCuVe.HinhChuNhat;
            else if (nutChon == btnHinhTron) congCuHienTai = CongCuVe.HinhTron;
            else if (nutChon == btnCucTay) congCuHienTai = CongCuVe.CucTay;
            else congCuHienTai = CongCuVe.ButVe;

            // Làm nổi bật nút đang chọn
            foreach (Button nut in new[] { btnButVe, btnDuongThang, btnChuNhat, btnHinhTron, btnCucTay })
            {
                nut.BackColor = nut == nutChon ? Color.FromArgb(184, 218, 255) : Color.White;
                nut.FlatAppearance.BorderSize = nut == nutChon ? 2 : 1;
            }
        }

        private Pen TaoBut()
        {
            bool laTay = congCuHienTai == CongCuVe.CucTay;
            Pen but = new Pen(laTay ? Color.White : mauVe,
                              laTay ? Math.Max(trkDoDay.Value * 4, 10) : trkDoDay.Value);
            but.StartCap = LineCap.Round;
            but.EndCap = LineCap.Round;
            but.LineJoin = LineJoin.Round;
            return but;
        }

        private bool LaVeTuDo()
        {
            return congCuHienTai == CongCuVe.ButVe || congCuHienTai == CongCuVe.CucTay;
        }

        // Vẽ đường thẳng / chữ nhật / hình tròn (dùng cho cả xem trước và vẽ thật)
        private void VeHinh(Graphics g, Pen but, Point a, Point b)
        {
            if (congCuHienTai == CongCuVe.DuongThang)
            {
                g.DrawLine(but, a, b);
            }
            else if (congCuHienTai == CongCuVe.HinhChuNhat)
            {
                g.DrawRectangle(but, Math.Min(a.X, b.X), Math.Min(a.Y, b.Y),
                                Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y));
            }
            else if (congCuHienTai == CongCuVe.HinhTron)
            {
                int canh = Math.Max(Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y));
                int x = b.X >= a.X ? a.X : a.X - canh;
                int y = b.Y >= a.Y ? a.Y : a.Y - canh;
                g.DrawEllipse(but, x, y, canh, canh);
            }
        }

        private void picCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            dangVe = true;
            diemBatDau = diemCuoi = e.Location;

            // Bấm 1 cái cũng ra 1 chấm
            if (LaVeTuDo())
            {
                using (Graphics g = Graphics.FromImage(canvasBitmap))
                using (Pen but = TaoBut())
                using (Brush co = new SolidBrush(but.Color))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.FillEllipse(co, e.X - but.Width / 2, e.Y - but.Width / 2, but.Width, but.Width);
                }
                picCanvas.Invalidate();
            }
        }

        private void picCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!dangVe)
                return;

            if (LaVeTuDo())
            {
                using (Graphics g = Graphics.FromImage(canvasBitmap))
                using (Pen but = TaoBut())
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawLine(but, diemCuoi, e.Location);
                }
            }

            diemCuoi = e.Location;
            picCanvas.Invalidate();
        }

        private void picCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (!dangVe || e.Button != MouseButtons.Left)
                return;

            dangVe = false;

            // Hình học: thả chuột mới vẽ chính thức lên canvas
            if (!LaVeTuDo() && e.Location != diemBatDau)
            {
                using (Graphics g = Graphics.FromImage(canvasBitmap))
                using (Pen but = TaoBut())
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    VeHinh(g, but, diemBatDau, e.Location);
                }
            }
            picCanvas.Invalidate();
        }

        // Xem trước hình khi đang kéo, không đụng vào canvas thật
        private void picCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (!dangVe || LaVeTuDo())
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen but = TaoBut())
                VeHinh(e.Graphics, but, diemBatDau, diemCuoi);
        }

        private void btnChonMau_Click(object sender, EventArgs e)
        {
            using (ColorDialog hopMau = new ColorDialog())
            {
                hopMau.Color = mauVe;
                if (hopMau.ShowDialog() == DialogResult.OK)
                {
                    mauVe = hopMau.Color;
                    pnlMauDangChon.BackColor = mauVe;
                }
            }
        }

        private void trkDoDay_ValueChanged(object sender, EventArgs e)
        {
            lblDoDay.Text = $"Độ dày: {trkDoDay.Value}";
        }

        private void btnXoaTatCa_Click(object sender, EventArgs e)
        {
            DialogResult traLoi = MessageBox.Show("Bạn có chắc muốn xóa toàn bộ bức vẽ?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (traLoi != DialogResult.Yes)
                return;

            using (Graphics g = Graphics.FromImage(canvasBitmap))
                g.Clear(Color.White);
            picCanvas.Invalidate();
        }

        private void btnLuuAnh_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog hopLuu = new SaveFileDialog())
            {
                hopLuu.Filter = "Ảnh PNG (*.png)|*.png";
                hopLuu.DefaultExt = "png";
                hopLuu.FileName = "buc-ve.png";

                if (hopLuu.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    canvasBitmap.Save(hopLuu.FileName, ImageFormat.Png);
                    MessageBox.Show("Lưu ảnh thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không lưu được ảnh: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
