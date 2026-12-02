using ATM_Simulation.BLL;
using ATM_Simulation.DTO;
using ATM_Simulation.GUI.UserControls;
using ATM_Simulation.GUI.UserControls;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ATM_Simulation.GUI.Forms
{
    public class FrmTrangChu : Form
    {
        private readonly TaiKhoanBLL _taiKhoanBLL = new TaiKhoanBLL();

        private MenuStrip menuStrip;
        private ToolStripMenuItem mnuTrangChu, mnuRutTien, mnuChuyenTien, mnuLichSu, mnuKhachHang, mnuTaiKhoan, mnuLamMoi, mnuDangXuat;

        private Panel pnlHeader;
        private Label lblHoTen, lblSoThe, lblSoTaiKhoan, lblSoDu;
        private Panel pnlContent;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel sslManHinh, sslThoiGian, sslSoDu;
        private Timer timerClock;

        public FrmTrangChu()
        {
            InitializeUI();
            CapNhatThongTinHeader();
            MoMenuTrangChu();
        }

        private void InitializeUI()
        {
            this.Text = "Hệ thống ATM Mô phỏng - Giao dịch Khách hàng";
            this.Size = new Size(1020, 700);
            this.MinimumSize = new Size(880, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10F);

            // 1. MenuStrip
            menuStrip = new MenuStrip { BackColor = Color.FromArgb(15, 23, 42), ForeColor = Color.White };
            mnuTrangChu = new ToolStripMenuItem("Trang chủ") { ForeColor = Color.White };
            mnuRutTien = new ToolStripMenuItem("Rút tiền") { ForeColor = Color.White };
            mnuChuyenTien = new ToolStripMenuItem("Chuyển tiền") { ForeColor = Color.White };
            mnuLichSu = new ToolStripMenuItem("Lịch sử giao dịch") { ForeColor = Color.White };
            mnuKhachHang = new ToolStripMenuItem("Hồ sơ khách hàng") { ForeColor = Color.White };
            mnuTaiKhoan = new ToolStripMenuItem("Tài khoản & Thẻ") { ForeColor = Color.White };
            mnuLamMoi = new ToolStripMenuItem("Làm mới số dư") { ForeColor = Color.FromArgb(125, 211, 252) };
            mnuDangXuat = new ToolStripMenuItem("Đăng xuất") { ForeColor = Color.FromArgb(252, 165, 165) };

            menuStrip.Items.AddRange(new ToolStripItem[]
            {
                mnuTrangChu, mnuRutTien, mnuChuyenTien, mnuLichSu, mnuKhachHang, mnuTaiKhoan, mnuLamMoi, mnuDangXuat
            });

            mnuTrangChu.Click += (s, e) => MoMenuTrangChu();
            mnuRutTien.Click += (s, e) => MoRutTien();
            mnuChuyenTien.Click += (s, e) => MoChuyenTien();
            mnuLichSu.Click += (s, e) => MoLichSuGiaoDich();
            mnuKhachHang.Click += (s, e) => MoThongTinKhachHang();
            mnuTaiKhoan.Click += (s, e) => MoThongTinTaiKhoan();
            mnuLamMoi.Click += (s, e) => LamMoiSoDuTuCSDL();
            mnuDangXuat.Click += (s, e) => ThucHienDangXuat();

            // 2. Header Panel
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = Color.FromArgb(13, 71, 161),
                Padding = new Padding(20, 10, 20, 10)
            };

            TableLayoutPanel tlpHeader = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2
            };
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            lblHoTen = new Label { Dock = DockStyle.Fill, ForeColor = Color.White, Font = new Font("Segoe UI", 12F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
            lblSoThe = new Label { Dock = DockStyle.Fill, ForeColor = Color.FromArgb(191, 219, 254), Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleLeft };
            lblSoTaiKhoan = new Label { Dock = DockStyle.Fill, ForeColor = Color.FromArgb(191, 219, 254), Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleRight };
            lblSoDu = new Label { Dock = DockStyle.Fill, ForeColor = Color.FromArgb(134, 239, 172), Font = new Font("Segoe UI", 12F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };

            tlpHeader.Controls.Add(lblHoTen, 0, 0);
            tlpHeader.Controls.Add(lblSoTaiKhoan, 1, 0);
            tlpHeader.Controls.Add(lblSoThe, 0, 1);
            tlpHeader.Controls.Add(lblSoDu, 1, 1);
            pnlHeader.Controls.Add(tlpHeader);

            // 3. Content Panel
            pnlContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(241, 245, 249) };

            // 4. StatusStrip
            statusStrip = new StatusStrip { BackColor = Color.FromArgb(226, 232, 240) };
            sslManHinh = new ToolStripStatusLabel("Màn hình: Trang chủ") { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
            sslSoDu = new ToolStripStatusLabel("Số dư: 0 VNĐ") { Margin = new Padding(0, 0, 20, 0) };
            sslThoiGian = new ToolStripStatusLabel(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            statusStrip.Items.AddRange(new ToolStripItem[] { sslManHinh, sslSoDu, sslThoiGian });

            timerClock = new Timer { Interval = 1000 };
            timerClock.Tick += (s, e) => sslThoiGian.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            timerClock.Start();

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(menuStrip);
            this.Controls.Add(statusStrip);
            this.MainMenuStrip = menuStrip;
        }

        public void CapNhatThongTinHeader()
        {
            string soTheChe = (!string.IsNullOrEmpty(PhienDangNhap.SoThe) && PhienDangNhap.SoThe.Length == 16)
                            ? $"**** **** **** {PhienDangNhap.SoThe.Substring(12)}"
                            : PhienDangNhap.SoThe;

            lblHoTen.Text = $"Xin chào, {PhienDangNhap.HoTen?.ToUpper()}";
            lblSoThe.Text = $"Số thẻ: {soTheChe}";
            lblSoTaiKhoan.Text = $"Số tài khoản: {PhienDangNhap.SoTaiKhoan}";
            lblSoDu.Text = $"Số dư khả dụng: {PhienDangNhap.SoDu:N0} VNĐ";
            sslSoDu.Text = $"Số dư hiện tại: {PhienDangNhap.SoDu:N0} VNĐ";
        }

        private void LamMoiSoDuTuCSDL()
        {
            try
            {
                PhienDangNhap.SoDu = _taiKhoanBLL.LaySoDuMoiNhat(PhienDangNhap.SoTaiKhoan);
                CapNhatThongTinHeader();
                MessageBox.Show("Đã cập nhật số dư mới nhất từ hệ thống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật số dư: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChuyenManHinh(UserControl uc, string tenManHinh)
        {
            foreach (Control ctrl in pnlContent.Controls)
                ctrl.Dispose();
            pnlContent.Controls.Clear();

            uc.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(uc);
            sslManHinh.Text = $"Màn hình: {tenManHinh}";
        }

        public void MoMenuTrangChu()
        {
            var uc = new UcMenuTrangChu();
            uc.ChonRutTien += (s, e) => MoRutTien();
            uc.ChonChuyenTien += (s, e) => MoChuyenTien();
            uc.ChonLichSu += (s, e) => MoLichSuGiaoDich();
            uc.ChonThongTinKH += (s, e) => MoThongTinKhachHang();
            uc.ChonThongTinTK += (s, e) => MoThongTinTaiKhoan();
            uc.ChonDangXuat += (s, e) => ThucHienDangXuat();
            ChuyenManHinh(uc, "Trang chủ");
        }

        public void MoRutTien()
        {
            var uc = new UcRutTien();
            uc.GiaoDichThanhCong += (s, soDuMoi) => CapNhatThongTinHeader();
            uc.QuayLaiTrangChu += (s, e) => MoMenuTrangChu();
            ChuyenManHinh(uc, "Rút tiền mặt");
        }

        public void MoChuyenTien()
        {
            var uc = new UcChuyenTien();
            uc.GiaoDichThanhCong += (s, soDuMoi) => CapNhatThongTinHeader();
            uc.QuayLaiTrangChu += (s, e) => MoMenuTrangChu();
            ChuyenManHinh(uc, "Chuyển khoản nội bộ");
        }

        public void MoLichSuGiaoDich()
        {
            var uc = new UcLichSuGiaoDich();
            uc.CapNhatTrangThaiLoc += (s, thongTinLoc) => sslManHinh.Text = $"Màn hình: Lịch sử giao dịch ({thongTinLoc})";
            uc.QuayLaiTrangChu += (s, e) => MoMenuTrangChu();
            ChuyenManHinh(uc, "Lịch sử giao dịch");
        }

        public void MoThongTinKhachHang()
        {
            var uc = new UcThongTinKhachHang();
            uc.CapNhatHoTenThanhCong += (s, e) => CapNhatThongTinHeader();
            uc.QuayLaiTrangChu += (s, e) => MoMenuTrangChu();
            ChuyenManHinh(uc, "Thông tin khách hàng");
        }

        public void MoThongTinTaiKhoan()
        {
            var uc = new UcThongTinTaiKhoan();
            uc.YeuCauDangXuat += (s, e) =>
            {
                PhienDangNhap.XoaPhien();
                this.Close();
            };
            uc.QuayLaiTrangChu += (s, e) => MoMenuTrangChu();
            ChuyenManHinh(uc, "Thông tin tài khoản & Bảo mật thẻ");
        }

        private void ThucHienDangXuat()
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất và nhận lại thẻ?", "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                PhienDangNhap.XoaPhien();
                this.Close();
            }
        }
    }
}