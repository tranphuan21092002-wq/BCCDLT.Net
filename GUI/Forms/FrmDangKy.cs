using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using ATM_Simulation.BLL;
using ATM_Simulation.DTO;

namespace ATM_Simulation.GUI.Forms
{
    public class FrmDangKy : Form
    {
        private readonly TaiKhoanBLL _taiKhoanBLL = new TaiKhoanBLL();
        public string SoTheMoiCap { get; private set; }

        private TextBox txtHoTen, txtCCCD, txtSoDienThoai, txtDiaChi, txtSoDuBanDau, txtMaPIN, txtXacNhanPIN;
        private Button btnDangKy, btnHuy;
        private ErrorProvider errorProvider;

        public FrmDangKy()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Đăng ký mở tài khoản & Phát hành thẻ ATM";
            this.Size = new Size(580, 560);
            this.MinimumSize = new Size(520, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Segoe UI", 10F);

            errorProvider = new ErrorProvider { ContainerControl = this };

            TableLayoutPanel tlpMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 15, 30, 15),
                ColumnCount = 1,
                RowCount = 4
            };
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));

            Label lblHeader = new Label
            {
                Text = "ĐĂNG KÝ KHÁCH HÀNG & THẺ ATM MỚI",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(13, 71, 161),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Group 1: Thông tin cá nhân
            GroupBox grpCaNhan = new GroupBox { Text = "Thông tin cá nhân", Dock = DockStyle.Fill, BackColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            TableLayoutPanel tlpKH = TaoBangNhap(4);
            txtHoTen = ThemDongNhap(tlpKH, 0, "Họ và tên (*):", 100);
            txtCCCD = ThemDongNhap(tlpKH, 1, "Số CCCD (12 số) (*):", 12, chiSo: true);
            txtSoDienThoai = ThemDongNhap(tlpKH, 2, "Số điện thoại (*):", 10, chiSo: true);
            txtDiaChi = ThemDongNhap(tlpKH, 3, "Địa chỉ liên hệ:", 255);
            grpCaNhan.Controls.Add(tlpKH);

            // Group 2: Thiết lập thẻ
            GroupBox grpThe = new GroupBox { Text = "Thiết lập tài khoản & Mã PIN", Dock = DockStyle.Fill, BackColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            TableLayoutPanel tlpThe = TaoBangNhap(3);
            txtSoDuBanDau = ThemDongNhap(tlpThe, 0, "Số dư nộp ban đầu (*):", 15, chiSo: true);
            txtSoDuBanDau.Text = "50000";
            txtMaPIN = ThemDongNhap(tlpThe, 1, "Mã PIN (6 số) (*):", 6, chiSo: true, matKhau: true);
            txtXacNhanPIN = ThemDongNhap(tlpThe, 2, "Xác nhận mã PIN (*):", 6, chiSo: true, matKhau: true);
            grpThe.Controls.Add(tlpThe);

            // Buttons
            FlowLayoutPanel flpBtn = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 8, 0, 0) };
            btnDangKy = new Button { Text = "Hoàn tất đăng ký", Size = new Size(165, 40), BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnHuy = new Button { Text = "Quay lại", Size = new Size(120, 40), BackColor = Color.FromArgb(100, 116, 139), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(0, 0, 10, 0) };

            btnDangKy.Click += BtnDangKy_Click;
            btnHuy.Click += (s, e) => this.Close();

            flpBtn.Controls.Add(btnDangKy);
            flpBtn.Controls.Add(btnHuy);

            tlpMain.Controls.Add(lblHeader, 0, 0);
            tlpMain.Controls.Add(grpCaNhan, 0, 1);
            tlpMain.Controls.Add(grpThe, 0, 2);
            tlpMain.Controls.Add(flpBtn, 0, 3);
            this.Controls.Add(tlpMain);
        }

        private TableLayoutPanel TaoBangNhap(int soDong)
        {
            TableLayoutPanel tlp = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12, 8, 25, 8), ColumnCount = 2, RowCount = soDong };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            for (int i = 0; i < soDong; i++)
                tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / soDong));
            return tlp;
        }

        private TextBox ThemDongNhap(TableLayoutPanel tlp, int row, string nhan, int maxLen, bool chiSo = false, bool matKhau = false)
        {
            Label lbl = new Label { Text = nhan, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F), TextAlign = ContentAlignment.MiddleLeft };
            TextBox txt = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), MaxLength = maxLen, UseSystemPasswordChar = matKhau };
            if (chiSo)
                txt.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
            tlp.Controls.Add(lbl, 0, row);
            tlp.Controls.Add(txt, 1, row);
            return txt;
        }

        private void BtnDangKy_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            bool valid = true;

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            { errorProvider.SetError(txtHoTen, "Vui lòng nhập họ tên."); valid = false; }

            if (!Regex.IsMatch(txtCCCD.Text.Trim(), @"^\d{12}$"))
            { errorProvider.SetError(txtCCCD, "CCCD phải gồm đúng 12 chữ số."); valid = false; }

            if (!Regex.IsMatch(txtSoDienThoai.Text.Trim(), @"^0\d{9}$"))
            { errorProvider.SetError(txtSoDienThoai, "Số điện thoại phải gồm 10 chữ số bắt đầu bằng 0."); valid = false; }

            if (!decimal.TryParse(txtSoDuBanDau.Text.Trim(), out decimal soDu) || soDu < 50000)
            { errorProvider.SetError(txtSoDuBanDau, "Số dư tối thiểu là 50.000 VNĐ."); valid = false; }

            if (!Regex.IsMatch(txtMaPIN.Text.Trim(), @"^\d{6}$"))
            { errorProvider.SetError(txtMaPIN, "Mã PIN phải gồm đúng 6 chữ số."); valid = false; }

            if (txtXacNhanPIN.Text.Trim() != txtMaPIN.Text.Trim())
            { errorProvider.SetError(txtXacNhanPIN, "Xác nhận mã PIN không khớp."); valid = false; }

            if (!valid) return;

            try
            {
                KhachHangDTO kh = new KhachHangDTO
                {
                    HoTen = txtHoTen.Text.Trim(),
                    CCCD = txtCCCD.Text.Trim(),
                    SoDienThoai = txtSoDienThoai.Text.Trim(),
                    DiaChi = txtDiaChi.Text.Trim()
                };

                var ketQua = _taiKhoanBLL.DangKyMoi(kh, soDu, txtMaPIN.Text.Trim());
                SoTheMoiCap = ketQua.SoThe;

                MessageBox.Show(
                    $"Đăng ký tài khoản và thẻ ATM thành công!\n\n" +
                    $"• Chủ tài khoản: {kh.HoTen}\n" +
                    $"• Số tài khoản mới: {ketQua.SoTaiKhoan}\n" +
                    $"• Số thẻ ATM mới: {ketQua.SoThe}\n" +
                    $"• Số dư ban đầu: {soDu:N0} VNĐ\n\n" +
                    $"Số thẻ đã được điền sẵn tại màn hình Đăng nhập.",
                    "Đăng ký thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi đăng ký", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}