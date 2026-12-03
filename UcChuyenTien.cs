using System;
using System.Drawing;
using System.Windows.Forms;
using ATM_Simulation.BLL;
using ATM_Simulation.DTO;
using ATM_Simulation.GUI.Forms;

namespace ATM_Simulation.GUI.UserControls
{
    public class UcChuyenTien : UserControl
    {
        private readonly TaiKhoanBLL _taiKhoanBLL;
        private readonly GiaoDichBLL _giaoDichBLL;

        private bool _isTaiKhoanNhanHopLe = false;

        public event EventHandler<decimal> GiaoDichThanhCong;
        public event EventHandler QuayLaiTrangChu;

        private Label lblSoTaiKhoanNguon;
        private Label lblSoDuHienTai;
        private Panel pnlTkNhanInput;
        private TextBox txtTaiKhoanNhan;
        private Button btnKiemTra;
        private TextBox txtTenNguoiNhan;
        private TextBox txtSoTien;
        private Label lblSoTienFormatted;
        private TextBox txtNoiDung;
        private Button btnXacNhan;
        private Button btnNhapLai;
        private Button btnQuayLai;
        private ErrorProvider errorProvider;

        public UcChuyenTien()
        {
            _taiKhoanBLL = new TaiKhoanBLL();
            _giaoDichBLL = new GiaoDichBLL();

            InitializeUI();
            DangKySuKien();
            KhoiTaoDuLieuPhien();
        }

        private void InitializeUI()
        {
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Dock = DockStyle.Fill;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.Name = "UcChuyenTien";
            this.Size = new Size(900, 620);

            errorProvider = new ErrorProvider { ContainerControl = this };

            TableLayoutPanel tlpWrapper = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1
            };
            tlpWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            tlpWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76F));
            tlpWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            tlpWrapper.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel tlpMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 15, 10, 15),
                ColumnCount = 1,
                RowCount = 4
            };
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));

            // Header
            Panel pnlHeader = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(13, 71, 161) };
            Label lblTitle = new Label
            {
                Dock = DockStyle.Fill,
                Text = "CHUYỂN KHOẢN NỘI BỘ",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlHeader.Controls.Add(lblTitle);

            // Group Tài khoản nguồn
            GroupBox grpTaiKhoanNguon = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Thông tin tài khoản nguồn",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                BackColor = Color.White,
                Margin = new Padding(0, 10, 0, 5)
            };

            TableLayoutPanel tlpNguon = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15, 5, 15, 5),
                ColumnCount = 4,
                RowCount = 1
            };
            tlpNguon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tlpNguon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpNguon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tlpNguon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpNguon.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblSoTaiKhoanNguon = new Label
            {
                Text = "---",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(13, 71, 161),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            lblSoDuHienTai = new Label
            {
                Text = "0 VNĐ",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(22, 163, 74),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            tlpNguon.Controls.Add(new Label { Text = "Số tài khoản:", Font = new Font("Segoe UI", 10F), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            tlpNguon.Controls.Add(lblSoTaiKhoanNguon, 1, 0);
            tlpNguon.Controls.Add(new Label { Text = "Số dư khả dụng:", Font = new Font("Segoe UI", 10F), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 2, 0);
            tlpNguon.Controls.Add(lblSoDuHienTai, 3, 0);
            grpTaiKhoanNguon.Controls.Add(tlpNguon);

            // Group Thông tin chuyển
            GroupBox grpThongTinChuyen = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Thông tin người nhận và giao dịch",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                BackColor = Color.White,
                Margin = new Padding(0, 5, 0, 10)
            };

            TableLayoutPanel tlpNhapLieu = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15, 10, 30, 10),
                ColumnCount = 2,
                RowCount = 5
            };
            tlpNhapLieu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpNhapLieu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            tlpNhapLieu.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpNhapLieu.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpNhapLieu.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tlpNhapLieu.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpNhapLieu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlTkNhanInput = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 5, 0, 5) };
            txtTaiKhoanNhan = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11F), MaxLength = 20 };
            btnKiemTra = new Button
            {
                Dock = DockStyle.Right,
                Width = 110,
                Text = "Kiểm tra",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(2, 132, 199),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnKiemTra.FlatAppearance.BorderSize = 0;
            pnlTkNhanInput.Controls.Add(txtTaiKhoanNhan);
            pnlTkNhanInput.Controls.Add(btnKiemTra);

            txtTenNguoiNhan = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 0, 6),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(13, 71, 161),
                BackColor = Color.FromArgb(241, 245, 249),
                ReadOnly = true,
                TabStop = false
            };

            txtSoTien = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 0, 2),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                MaxLength = 15
            };

            lblSoTienFormatted = new Label
            {
                Text = "Số tiền bằng số: 0 VNĐ",
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 116, 139),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft
            };

            txtNoiDung = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 5, 0, 5),
                Font = new Font("Segoe UI", 10.5F),
                Multiline = true,
                MaxLength = 255
            };
            tlpNhapLieu.Controls.Add(new Label { Text = "Số tài khoản nhận (*):", Font = new Font("Segoe UI", 10F), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            tlpNhapLieu.Controls.Add(pnlTkNhanInput, 1, 0);
            tlpNhapLieu.Controls.Add(new Label { Text = "Tên người thụ hưởng:", Font = new Font("Segoe UI", 10F), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
            tlpNhapLieu.Controls.Add(txtTenNguoiNhan, 1, 1);
            tlpNhapLieu.Controls.Add(new Label { Text = "Số tiền chuyển (*):", Font = new Font("Segoe UI", 10F), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 2);
            tlpNhapLieu.Controls.Add(txtSoTien, 1, 2);
            tlpNhapLieu.Controls.Add(lblSoTienFormatted, 1, 3);
            tlpNhapLieu.Controls.Add(new Label { Text = "Nội dung chuyển khoản (*):", Font = new Font("Segoe UI", 10F), Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopLeft, Padding = new Padding(0, 8, 0, 0) }, 0, 4);
            tlpNhapLieu.Controls.Add(txtNoiDung, 1, 4);
            grpThongTinChuyen.Controls.Add(tlpNhapLieu);

            // Buttons
            FlowLayoutPanel flpButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 8, 0, 0)
            };

            btnXacNhan = new Button
            {
                Size = new Size(175, 44),
                Text = "Xác nhận chuyển",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(10, 0, 0, 0)
            };
            btnXacNhan.FlatAppearance.BorderSize = 0;

            btnNhapLai = new Button
            {
                Size = new Size(130, 44),
                Text = "Nhập lại",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(245, 158, 11),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(10, 0, 0, 0)
            };
            btnNhapLai.FlatAppearance.BorderSize = 0;

            btnQuayLai = new Button
            {
                Size = new Size(180, 44),
                Text = "Quay lại Trang chủ",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnQuayLai.FlatAppearance.BorderSize = 0;

            flpButtons.Controls.Add(btnXacNhan);
            flpButtons.Controls.Add(btnNhapLai);
            flpButtons.Controls.Add(btnQuayLai);

            tlpMain.Controls.Add(pnlHeader, 0, 0);
            tlpMain.Controls.Add(grpTaiKhoanNguon, 0, 1);
            tlpMain.Controls.Add(grpThongTinChuyen, 0, 2);
            tlpMain.Controls.Add(flpButtons, 0, 3);

            tlpWrapper.Controls.Add(tlpMain, 1, 0);
            this.Controls.Add(tlpWrapper);
        }

        private void DangKySuKien()
        {
            this.Load += (s, e) =>
            {
                KhoiTaoDuLieuPhien();
                txtTaiKhoanNhan.Focus();
            };

            btnKiemTra.Click += (s, e) => TraCuuTaiKhoanNhan();
            txtTaiKhoanNhan.Leave += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(txtTaiKhoanNhan.Text))
                    TraCuuTaiKhoanNhan();
            };

            txtTaiKhoanNhan.TextChanged += (s, e) =>
            {
                _isTaiKhoanNhanHopLe = false;
                txtTenNguoiNhan.Clear();
                errorProvider.SetError(pnlTkNhanInput, string.Empty);
            };

            txtTaiKhoanNhan.KeyPress += ChiChoNhapSo_KeyPress;
            txtSoTien.KeyPress += ChiChoNhapSo_KeyPress;
            txtSoTien.TextChanged += TxtSoTien_TextChanged;

            btnXacNhan.Click += BtnXacNhan_Click;
            btnNhapLai.Click += (s, e) => LamMoiForm();
            btnQuayLai.Click += (s, e) => QuayLaiTrangChu?.Invoke(this, EventArgs.Empty);
        }

        public void KhoiTaoDuLieuPhien()
        {
            lblSoTaiKhoanNguon.Text = PhienDangNhap.SoTaiKhoan;
            lblSoDuHienTai.Text = $"{PhienDangNhap.SoDu:N0} VNĐ";
            txtNoiDung.Text = $"{PhienDangNhap.HoTen} chuyen khoan";
        }

        private void ChiChoNhapSo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void TxtSoTien_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtSoTien, string.Empty);
            if (decimal.TryParse(txtSoTien.Text.Trim(), out decimal soTien) && soTien > 0)
                lblSoTienFormatted.Text = $"Số tiền bằng số: {soTien:N0} VNĐ";
            else
                lblSoTienFormatted.Text = "Số tiền bằng số: 0 VNĐ";
        }

        private bool TraCuuTaiKhoanNhan()
        {
            errorProvider.SetError(pnlTkNhanInput, string.Empty);
            txtTenNguoiNhan.Clear();
            _isTaiKhoanNhanHopLe = false;

            string soTkNhan = txtTaiKhoanNhan.Text.Trim();

            if (string.IsNullOrEmpty(soTkNhan))
            {
                errorProvider.SetError(pnlTkNhanInput, "Vui lòng nhập số tài khoản nhận.");
                return false;
            }

            if (soTkNhan == PhienDangNhap.SoTaiKhoan)
            {
                errorProvider.SetError(pnlTkNhanInput, "Không thể chuyển tiền cho chính tài khoản của bạn.");
                return false;
            }

            try
            {
                TaiKhoanDTO tkNhan = _taiKhoanBLL.LayThongTinTaiKhoan(soTkNhan);
                if (tkNhan == null)
                {
                    errorProvider.SetError(pnlTkNhanInput, "Số tài khoản nhận không tồn tại trong hệ thống.");
                    return false;
                }

                if (!string.Equals(tkNhan.TrangThai, "Hoạt động", StringComparison.OrdinalIgnoreCase))
                {
                    errorProvider.SetError(pnlTkNhanInput, $"Tài khoản nhận hiện đang ở trạng thái '{tkNhan.TrangThai}', không thể giao dịch.");
                    return false;
                }

                txtTenNguoiNhan.Text = tkNhan.HoTenChuTaiKhoan.ToUpper();
                _isTaiKhoanNhanHopLe = true;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tra cứu tài khoản: " + ex.Message, "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool ValidateDuLieu(out decimal soTien)
        {
            soTien = 0;
            bool isValid = true;
            errorProvider.Clear();

            if (!_isTaiKhoanNhanHopLe && !TraCuuTaiKhoanNhan())
                isValid = false;

            if (string.IsNullOrWhiteSpace(txtSoTien.Text))
            {
                errorProvider.SetError(txtSoTien, "Vui lòng nhập số tiền cần chuyển.");
                isValid = false;
            }
            else if (!decimal.TryParse(txtSoTien.Text.Trim(), out soTien) || soTien <= 0)
            {
                errorProvider.SetError(txtSoTien, "Số tiền chuyển phải lớn hơn 0 VNĐ.");
                isValid = false;
            }
            else if (soTien > PhienDangNhap.SoDu)
            {
                errorProvider.SetError(txtSoTien, $"Số dư không đủ (Số dư hiện tại: {PhienDangNhap.SoDu:N0} VNĐ).");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtNoiDung.Text))
            {
                errorProvider.SetError(txtNoiDung, "Vui lòng nhập nội dung chuyển khoản.");
                isValid = false;
            }

            return isValid;
        }

        private void BtnXacNhan_Click(object sender, EventArgs e)
        {
            if (!ValidateDuLieu(out decimal soTien)) return;

            string soTkNhan = txtTaiKhoanNhan.Text.Trim();
            string tenNguoiNhan = txtTenNguoiNhan.Text.Trim();
            string noiDung = txtNoiDung.Text.Trim();

            string thongTinXacNhan =
                $"XÁC NHẬN THÔNG TIN CHUYỂN KHOẢN\n\n" +
                $"• Tài khoản nguồn: {PhienDangNhap.SoTaiKhoan}\n" +
$"• Người thụ hưởng: {tenNguoiNhan}\n" +
                $"• Số tài khoản nhận: {soTkNhan}\n" +
                $"• Số tiền chuyển: {soTien:N0} VNĐ\n" +
                $"• Nội dung: {noiDung}\n\n" +
                $"Bạn có chắc chắn muốn thực hiện giao dịch này không?";

            if (MessageBox.Show(thongTinXacNhan, "Xác nhận chuyển tiền",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                GiaoDichDTO giaoDichMoi = _giaoDichBLL.ChuyenTien(
                    PhienDangNhap.SoThe,
                    PhienDangNhap.SoTaiKhoan,
                    soTkNhan,
                    soTien,
                    noiDung
                );

                PhienDangNhap.SoDu -= soTien;
                lblSoDuHienTai.Text = $"{PhienDangNhap.SoDu:N0} VNĐ";
                GiaoDichThanhCong?.Invoke(this, PhienDangNhap.SoDu);

                DialogResult xemBienLai = MessageBox.Show(
                    $"Chuyển khoản thành công {soTien:N0} VNĐ tới {tenNguoiNhan}!\n" +
                    $"Số dư còn lại: {PhienDangNhap.SoDu:N0} VNĐ.\n\n" +
                    $"Bạn có muốn xem và in biên lai giao dịch không?",
                    "Giao dịch thành công",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information
                );

                if (xemBienLai == DialogResult.Yes && giaoDichMoi != null)
                {
                    using (FrmBienLai frmBienLai = new FrmBienLai(giaoDichMoi, PhienDangNhap.HoTen, PhienDangNhap.SoDu))
                        frmBienLai.ShowDialog();
                }

                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giao dịch thất bại: " + ex.Message, "Lỗi giao dịch",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiForm()
        {
            errorProvider.Clear();
            txtTaiKhoanNhan.Clear();
            txtTenNguoiNhan.Clear();
            txtSoTien.Clear();
            txtNoiDung.Text = $"{PhienDangNhap.HoTen} chuyen khoan";
            _isTaiKhoanNhanHopLe = false;
            txtTaiKhoanNhan.Focus();
        }
    }
}