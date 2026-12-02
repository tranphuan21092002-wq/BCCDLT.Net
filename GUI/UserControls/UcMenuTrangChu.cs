using System;
using System.Drawing;
using System.Windows.Forms;

namespace ATM_Simulation.GUI.UserControls
{
    public class UcMenuTrangChu : UserControl
    {
        public event EventHandler ChonRutTien;
        public event EventHandler ChonChuyenTien;
        public event EventHandler ChonLichSu;
        public event EventHandler ChonThongTinKH;
        public event EventHandler ChonThongTinTK;
        public event EventHandler ChonDangXuat;

        public UcMenuTrangChu()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Padding = new Padding(40, 30, 40, 30);

            TableLayoutPanel tlpMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Label lblPrompt = new Label
            {
                Text = "VUI LÒNG LỰA CHỌN GIAO DỊCH",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(13, 71, 161),
                TextAlign = ContentAlignment.MiddleCenter
            };

            TableLayoutPanel tlpGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Padding = new Padding(10)
            };
            tlpGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tlpGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tlpGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));

            Button btnRutTien = TaoNutChucNang("RÚT TIỀN MẶT", "Rút tiền nhanh theo mệnh giá hoặc số tùy chọn", Color.FromArgb(2, 132, 199));
            Button btnChuyenTien = TaoNutChucNang("CHUYỂN KHOẢN", "Chuyển tiền nội bộ nhanh chóng 24/7", Color.FromArgb(13, 71, 161));
            Button btnLichSu = TaoNutChucNang("LỊCH SỬ GIAO DỊCH", "Tra cứu sao kê, lọc giao dịch & xuất CSV", Color.FromArgb(15, 118, 110));
            Button btnThongTinKH = TaoNutChucNang("THÔNG TIN KHÁCH HÀNG", "Xem và cập nhật hồ sơ cá nhân", Color.FromArgb(67, 56, 202));
            Button btnThongTinTK = TaoNutChucNang("THÔNG TIN TÀI KHOẢN & THẺ", "Kiểm tra tài khoản, đổi mã PIN, khóa thẻ", Color.FromArgb(180, 83, 9));
            Button btnDangXuat = TaoNutChucNang("ĐĂNG XUẤT / TRẢ THẺ", "Kết thúc phiên giao dịch an toàn", Color.FromArgb(185, 28, 28));

            btnRutTien.Click += (s, e) => ChonRutTien?.Invoke(this, EventArgs.Empty);
            btnChuyenTien.Click += (s, e) => ChonChuyenTien?.Invoke(this, EventArgs.Empty);
            btnLichSu.Click += (s, e) => ChonLichSu?.Invoke(this, EventArgs.Empty);
            btnThongTinKH.Click += (s, e) => ChonThongTinKH?.Invoke(this, EventArgs.Empty);
            btnThongTinTK.Click += (s, e) => ChonThongTinTK?.Invoke(this, EventArgs.Empty);
            btnDangXuat.Click += (s, e) => ChonDangXuat?.Invoke(this, EventArgs.Empty);

            tlpGrid.Controls.Add(btnRutTien, 0, 0);
            tlpGrid.Controls.Add(btnChuyenTien, 1, 0);
            tlpGrid.Controls.Add(btnLichSu, 0, 1);
            tlpGrid.Controls.Add(btnThongTinKH, 1, 1);
            tlpGrid.Controls.Add(btnThongTinTK, 0, 2);
            tlpGrid.Controls.Add(btnDangXuat, 1, 2);

            tlpMain.Controls.Add(lblPrompt, 0, 0);
            tlpMain.Controls.Add(tlpGrid, 0, 1);
            this.Controls.Add(tlpMain);
        }

        private Button TaoNutChucNang(string tieuDe, string moTa, Color mauNen)
        {
            Button btn = new Button
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(14),
                BackColor = mauNen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Text = $"{tieuDe}\n({moTa})",
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}