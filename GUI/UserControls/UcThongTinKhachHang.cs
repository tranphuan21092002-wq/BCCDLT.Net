using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using ATM_Simulation.BLL;
using ATM_Simulation.DTO;

namespace ATM_Simulation.GUI.UserControls
{
    public class UcThongTinKhachHang : UserControl
    {
        private readonly KhachHangBLL _khachHangBLL = new KhachHangBLL();
        private KhachHangDTO _khachHangGoc;

        public event EventHandler CapNhatHoTenThanhCong;
        public event EventHandler QuayLaiTrangChu;

        private TextBox txtMaKH, txtCCCD, txtNgayTao, txtHoTen, txtSoDienThoai, txtDiaChi;
        private Button btnSua, btnLuu, btnHuy, btnQuayLai;
        private ErrorProvider errorProvider;

        public UcThongTinKhachHang()
        {
            InitializeUI();
            TaiDuLieu();
        }

        private void InitializeUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(241, 245, 249);
            errorProvider = new ErrorProvider { ContainerControl = this };

            TableLayoutPanel tlpWrapper = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            tlpWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tlpWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tlpWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));

            TableLayoutPanel tlpMain = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10, 20, 10, 20), ColumnCount = 1, RowCount = 3 };
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));

            Label lblHeader = new Label { Text = "HỒ SƠ THÔNG TIN KHÁCH HÀNG", Dock = DockStyle.Fill, BackColor = Color.FromArgb(13, 71, 161), ForeColor = Color.White, Font = new Font("Segoe UI", 14F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };

            GroupBox grp = new GroupBox { Text = "Chi tiết hồ sơ", Dock = DockStyle.Fill, BackColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            TableLayoutPanel tlpForm = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20, 15, 35, 15), ColumnCount = 2, RowCount = 6 };
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            for (int i = 0; i < 6; i++) tlpForm.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66F));

            txtMaKH = TaoTextBox(tlpForm, 0, "Mã khách hàng:", true);
            txtCCCD = TaoTextBox(tlpForm, 1, "Số CCCD:", true);
            txtNgayTao = TaoTextBox(tlpForm, 2, "Ngày tạo hồ sơ:", true);
            txtHoTen = TaoTextBox(tlpForm, 3, "Họ và tên (*):", false);
            txtSoDienThoai = TaoTextBox(tlpForm, 4, "Số điện thoại (*):", false);
            txtDiaChi = TaoTextBox(tlpForm, 5, "Địa chỉ liên hệ:", false);
            grp.Controls.Add(tlpForm);

            FlowLayoutPanel flp = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 8, 0, 0) };
            btnSua = new Button { Text = "Chỉnh sửa", Size = new Size(130, 40), BackColor = Color.FromArgb(2, 132, 199), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnLuu = new Button { Text = "Lưu thay đổi", Size = new Size(140, 40), BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Visible = false };
            btnHuy = new Button { Text = "Hủy", Size = new Size(100, 40), BackColor = Color.FromArgb(245, 158, 11), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Visible = false, Margin = new Padding(0, 0, 8, 0) };
            btnQuayLai = new Button { Text = "Quay lại Trang chủ", Size = new Size(170, 40), BackColor = Color.FromArgb(100, 116, 139), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(0, 0, 8, 0) };

            btnSua.Click += (s, e) => DatCheDoSua(true);
            btnHuy.Click += (s, e) => { NapDuLieuLenForm(); DatCheDoSua(false); };
            btnLuu.Click += BtnLuu_Click;
            btnQuayLai.Click += (s, e) => QuayLaiTrangChu?.Invoke(this, EventArgs.Empty);

            flp.Controls.Add(btnSua);
            flp.Controls.Add(btnLuu);
            flp.Controls.Add(btnHuy);
            flp.Controls.Add(btnQuayLai);

            tlpMain.Controls.Add(lblHeader, 0, 0);
            tlpMain.Controls.Add(grp, 0, 1);
            tlpMain.Controls.Add(flp, 0, 2);
            tlpWrapper.Controls.Add(tlpMain, 1, 0);
            this.Controls.Add(tlpWrapper);
        }

        private TextBox TaoTextBox(TableLayoutPanel tlp, int row, string nhan, bool luonKhoa)
        {
            tlp.Controls.Add(new Label { Text = nhan, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleLeft }, 0, row);
            TextBox txt = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10.5F), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), Tag = luonKhoa };
            tlp.Controls.Add(txt, 1, row);
            return txt;
        }

        private void DatCheDoSua(bool choSua)
        {
            errorProvider.Clear();
            TextBox[] editable = { txtHoTen, txtSoDienThoai, txtDiaChi };
            foreach (var txt in editable)
            {
                txt.ReadOnly = !choSua;
                txt.BackColor = choSua ? Color.White : Color.FromArgb(241, 245, 249);
            }
            btnSua.Visible = !choSua;
            btnLuu.Visible = choSua;
            btnHuy.Visible = choSua;
        }

        private void TaiDuLieu()
        {
            _khachHangGoc = _khachHangBLL.LayThongTinKhachHang(PhienDangNhap.MaKH);
            NapDuLieuLenForm();
            DatCheDoSua(false);
        }

        private void NapDuLieuLenForm()
        {
            if (_khachHangGoc == null) return;
            txtMaKH.Text = _khachHangGoc.MaKH.ToString();
            txtCCCD.Text = _khachHangGoc.CCCD;
            txtNgayTao.Text = _khachHangGoc.NgayTao.ToString("dd/MM/yyyy HH:mm");
            txtHoTen.Text = _khachHangGoc.HoTen;
            txtSoDienThoai.Text = _khachHangGoc.SoDienThoai;
            txtDiaChi.Text = _khachHangGoc.DiaChi;
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            bool valid = true;

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            { errorProvider.SetError(txtHoTen, "Họ tên không được để trống."); valid = false; }

            if (!Regex.IsMatch(txtSoDienThoai.Text.Trim(), @"^0\d{9}$"))
            { errorProvider.SetError(txtSoDienThoai, "Số điện thoại phải gồm 10 chữ số bắt đầu bằng 0."); valid = false; }

            if (!valid) return;

            if (MessageBox.Show("Xác nhận lưu thay đổi thông tin hồ sơ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                KhachHangDTO capNhat = new KhachHangDTO
                {
                    MaKH = _khachHangGoc.MaKH,
                    HoTen = txtHoTen.Text.Trim(),
                    SoDienThoai = txtSoDienThoai.Text.Trim(),
                    DiaChi = txtDiaChi.Text.Trim()
                };

                if (_khachHangBLL.CapNhatThongTin(capNhat))
                {
                    PhienDangNhap.HoTen = capNhat.HoTen;
                    CapNhatHoTenThanhCong?.Invoke(this, EventArgs.Empty);
                    TaiDuLieu();
                    MessageBox.Show("Cập nhật thông tin khách hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}