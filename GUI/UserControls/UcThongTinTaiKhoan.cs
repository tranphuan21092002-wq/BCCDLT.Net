using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using ATM_Simulation.BLL;
using ATM_Simulation.DTO;

namespace ATM_Simulation.GUI.UserControls
{
    public class UcThongTinTaiKhoan : UserControl
    {
        private readonly TaiKhoanBLL _taiKhoanBLL = new TaiKhoanBLL();
        private readonly TheATMBLL _theATMBLL = new TheATMBLL();

        public event EventHandler YeuCauDangXuat;
        public event EventHandler QuayLaiTrangChu;

        private Label lblSoTK, lblSoDu, lblTrangThaiTK, lblNgayMo, lblSoThe, lblNgayHetHan, lblTrangThaiThe;
        private TextBox txtPinCu, txtPinMoi, txtXacNhanPin;
        private bool _hienFullSoThe = false;
        private ErrorProvider errorProvider;

        public UcThongTinTaiKhoan()
        {
            InitializeUI();
            TaiThongTin();
        }

        private void InitializeUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Padding = new Padding(20, 15, 20, 15);
            errorProvider = new ErrorProvider { ContainerControl = this };

            TableLayoutPanel tlpMain = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));

            Label lblHeader = new Label { Text = "THÔNG TIN TÀI KHOẢN & BẢO MẬT THẺ ATM", Dock = DockStyle.Fill, BackColor = Color.FromArgb(13, 71, 161), ForeColor = Color.White, Font = new Font("Segoe UI", 14F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };
            tlpMain.SetColumnSpan(lblHeader, 2);

            // Cột trái: Thông tin tài khoản & thẻ
            GroupBox grpInfo = new GroupBox { Text = "Chi tiết Tài khoản & Thẻ ATM", Dock = DockStyle.Fill, BackColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(0, 10, 8, 10) };
            TableLayoutPanel tlpInfo = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(15), ColumnCount = 2, RowCount = 8 };
            tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            for (int i = 0; i < 8; i++) tlpInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));

            lblSoTK = ThemDongHienThi(tlpInfo, 0, "Số tài khoản:");
            lblSoDu = ThemDongHienThi(tlpInfo, 1, "Số dư khả dụng:", Color.FromArgb(22, 163, 74));
            lblTrangThaiTK = ThemDongHienThi(tlpInfo, 2, "Trạng thái TK:");
            lblNgayMo = ThemDongHienThi(tlpInfo, 3, "Ngày mở TK:");
            lblSoThe = ThemDongHienThi(tlpInfo, 4, "Số thẻ ATM:");
            lblNgayHetHan = ThemDongHienThi(tlpInfo, 5, "Ngày hết hạn:");
            lblTrangThaiThe = ThemDongHienThi(tlpInfo, 6, "Trạng thái thẻ:");

            Button btnAnHienThe = new Button { Text = "Hiện / Ẩn đủ 16 số thẻ", Dock = DockStyle.Fill, BackColor = Color.FromArgb(226, 232, 240), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F) };
            btnAnHienThe.Click += (s, e) => { _hienFullSoThe = !_hienFullSoThe; CapNhatHienThiSoThe(); };
            tlpInfo.Controls.Add(btnAnHienThe, 1, 7);
            grpInfo.Controls.Add(tlpInfo);

            // Cột phải: Đổi mã PIN & Khóa thẻ khẩn cấp
            GroupBox grpSecurity = new GroupBox { Text = "Bảo mật & Quản lý thẻ", Dock = DockStyle.Fill, BackColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(8, 10, 0, 10) };
            TableLayoutPanel tlpSec = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(15, 15, 30, 15), ColumnCount = 2, RowCount = 6 };
            tlpSec.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpSec.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            for (int i = 0; i < 6; i++) tlpSec.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66F));

            txtPinCu = ThemOPin(tlpSec, 0, "Mã PIN hiện tại:");
            txtPinMoi = ThemOPin(tlpSec, 1, "Mã PIN mới (6 số):");
            txtXacNhanPin = ThemOPin(tlpSec, 2, "Xác nhận PIN mới:");

            CheckBox chkHienPin = new CheckBox { Text = "Hiện mã PIN", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F) };
            chkHienPin.CheckedChanged += (s, e) =>
            {
                bool show = chkHienPin.Checked;
                txtPinCu.UseSystemPasswordChar = !show;
                txtPinMoi.UseSystemPasswordChar = !show;
                txtXacNhanPin.UseSystemPasswordChar = !show;
            };
            tlpSec.Controls.Add(chkHienPin, 1, 3);

            Button btnDoiPin = new Button { Text = "Cập nhật mã PIN", Dock = DockStyle.Fill, BackColor = Color.FromArgb(2, 132, 199), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(0, 4, 0, 4) };
            btnDoiPin.Click += BtnDoiPin_Click;
            tlpSec.SetColumnSpan(btnDoiPin, 2);
            tlpSec.Controls.Add(btnDoiPin, 0, 4);

            Button btnKhoaThe = new Button { Text = "KHÓA THẺ KHẨN CẤP", Dock = DockStyle.Fill, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(0, 4, 0, 4) };
            btnKhoaThe.Click += BtnKhoaThe_Click;
            tlpSec.SetColumnSpan(btnKhoaThe, 2);
            tlpSec.Controls.Add(btnKhoaThe, 0, 5);
            grpSecurity.Controls.Add(tlpSec);

            // Nút quay lại
            FlowLayoutPanel flpBottom = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 6, 0, 0) };
            Button btnQuayLai = new Button { Text = "Quay lại Trang chủ", Size = new Size(175, 40), BackColor = Color.FromArgb(100, 116, 139), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnQuayLai.Click += (s, e) => QuayLaiTrangChu?.Invoke(this, EventArgs.Empty);
            flpBottom.Controls.Add(btnQuayLai);
            tlpMain.SetColumnSpan(flpBottom, 2);

            tlpMain.Controls.Add(lblHeader, 0, 0);
            tlpMain.Controls.Add(grpInfo, 0, 1);
            tlpMain.Controls.Add(grpSecurity, 1, 1);
            tlpMain.Controls.Add(flpBottom, 0, 2);
            this.Controls.Add(tlpMain);
        }

        private Label ThemDongHienThi(TableLayoutPanel tlp, int row, string nhan, Color? mauChu = null)
        {
            tlp.Controls.Add(new Label { Text = nhan, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F), TextAlign = ContentAlignment.MiddleLeft }, 0, row);
            Label val = new Label { Text = "---", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = mauChu ?? Color.FromArgb(30, 41, 59), TextAlign = ContentAlignment.MiddleLeft };
            tlp.Controls.Add(val, 1, row);
            return val;
        }

        private TextBox ThemOPin(TableLayoutPanel tlp, int row, string nhan)
        {
            tlp.Controls.Add(new Label { Text = nhan, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F), TextAlign = ContentAlignment.MiddleLeft }, 0, row);
            TextBox txt = new TextBox { Dock = DockStyle.Fill, Font = new Font("Consolas", 11F, FontStyle.Bold), MaxLength = 6, UseSystemPasswordChar = true };
            txt.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
            tlp.Controls.Add(txt, 1, row);
            return txt;
        }

        private void TaiThongTin()
        {
            TaiKhoanDTO tk = _taiKhoanBLL.LayThongTinTaiKhoan(PhienDangNhap.SoTaiKhoan);
            TheATMDTO the = _theATMBLL.LayThongTinThe(PhienDangNhap.SoThe);
            if (tk != null)
            {
                lblSoTK.Text = tk.SoTaiKhoan;
                lblSoDu.Text = $"{tk.SoDu:N0} VNĐ";
                lblTrangThaiTK.Text = tk.TrangThai;
                lblNgayMo.Text = tk.NgayMo.ToString("dd/MM/yyyy");
            }
            if (the != null)
            {
                CapNhatHienThiSoThe();
                lblNgayHetHan.Text = the.NgayHetHan.ToString("dd/MM/yyyy");
                lblTrangThaiThe.Text = the.TrangThaiThe;
            }
        }

        private void CapNhatHienThiSoThe()
        {
            string soThe = PhienDangNhap.SoThe ?? "";
            lblSoThe.Text = (_hienFullSoThe || soThe.Length != 16)
                ? soThe
                : $"**** **** **** {soThe.Substring(12)}";
        }

        private void BtnDoiPin_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            bool valid = true;

            if (!Regex.IsMatch(txtPinCu.Text, @"^\d{6}$"))
            { errorProvider.SetError(txtPinCu, "Nhập đủ 6 chữ số mã PIN hiện tại."); valid = false; }

            if (!Regex.IsMatch(txtPinMoi.Text, @"^\d{6}$"))
            { errorProvider.SetError(txtPinMoi, "Mã PIN mới phải gồm 6 chữ số."); valid = false; }
            else if (txtPinMoi.Text == txtPinCu.Text)
            { errorProvider.SetError(txtPinMoi, "Mã PIN mới không được trùng mã PIN cũ."); valid = false; }

            if (txtXacNhanPin.Text != txtPinMoi.Text)
            { errorProvider.SetError(txtXacNhanPin, "Xác nhận mã PIN mới không khớp."); valid = false; }

            if (!valid) return;

            try
            {
                if (_theATMBLL.DoiMaPIN(PhienDangNhap.SoThe, txtPinCu.Text, txtPinMoi.Text))
                {
                    txtPinCu.Clear();
                    txtPinMoi.Clear();
                    txtXacNhanPin.Clear();
                    MessageBox.Show("Đổi mã PIN thành công! Vui lòng sử dụng mã PIN mới cho lần đăng nhập tiếp theo.",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi đổi mã PIN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnKhoaThe_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "CẢNH BÁO: Sau khi khóa thẻ khẩn cấp, bạn sẽ bị đăng xuất ngay lập tức và không thể sử dụng thẻ này để giao dịch nữa.\n\nBạn có chắc chắn muốn khóa thẻ?",
                "Xác nhận khóa thẻ khẩn cấp", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                if (_theATMBLL.KhoaThe(PhienDangNhap.SoThe))
                {
                    MessageBox.Show("Thẻ ATM đã được khóa thành công. Hệ thống sẽ tự động đăng xuất.",
                        "Đã khóa thẻ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    YeuCauDangXuat?.Invoke(this, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khóa thẻ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}