using ATM_Simulation.BLL;
using ATM_Simulation.DTO;
using ATM_Simulation.GUI.Forms;
using ATM_Simulation.GUI.Forms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ATM_Simulation.GUI.UserControls
{
    public class UcRutTien : UserControl
    {
        private readonly GiaoDichBLL _giaoDichBLL = new GiaoDichBLL();

        public event EventHandler<decimal> GiaoDichThanhCong;
        public event EventHandler QuayLaiTrangChu;

        private Label lblSoDuHienTai;
        private TextBox txtSoTien, txtNoiDung;
        private ErrorProvider errorProvider;

        public UcRutTien()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(241, 245, 249);
            errorProvider = new ErrorProvider { ContainerControl = this };

            TableLayoutPanel tlpWrapper = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            tlpWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            tlpWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76F));
            tlpWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));

            TableLayoutPanel tlpMain = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10, 15, 10, 15), ColumnCount = 1, RowCount = 4 };
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 185F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));

            Label lblHeader = new Label
            {
                Text = "RÚT TIỀN MẶT ATM",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(13, 71, 161),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Group chọn nhanh mệnh giá
            GroupBox grpNhanh = new GroupBox { Text = "Chọn nhanh mệnh giá", Dock = DockStyle.Fill, BackColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            TableLayoutPanel tlpMenhGia = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 3, RowCount = 2 };
            for (int c = 0; c < 3; c++) tlpMenhGia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            for (int r = 0; r < 2; r++) tlpMenhGia.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            decimal[] menhGias = { 500000, 1000000, 2000000, 3000000, 5000000, 10000000 };
            for (int i = 0; i < menhGias.Length; i++)
            {
                decimal val = menhGias[i];
                Button btn = new Button
                {
                    Text = $"{val:N0} VNĐ",
                    Dock = DockStyle.Fill,
                    Margin = new Padding(6),
                    BackColor = Color.FromArgb(2, 132, 199),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) =>
                {
                    errorProvider.SetError(txtSoTien, "");
                    txtSoTien.Text = val.ToString("0");
                };
                tlpMenhGia.Controls.Add(btn, i % 3, i / 3);
            }
            grpNhanh.Controls.Add(tlpMenhGia);

            // Group nhập số tiền tùy chọn
            GroupBox grpNhap = new GroupBox { Text = "Nhập số tiền rút (Bội số 50.000 VNĐ, tối đa 10.000.000 VNĐ/lần)", Dock = DockStyle.Fill, BackColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            TableLayoutPanel tlpNhap = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(15, 10, 30, 10), ColumnCount = 2, RowCount = 3 };
            tlpNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            tlpNhap.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpNhap.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpNhap.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblSoDuHienTai = new Label
            {
                Text = $"{PhienDangNhap.SoDu:N0} VNĐ",
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(22, 163, 74),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            txtSoTien = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11F, FontStyle.Bold), MaxLength = 12 };
            txtSoTien.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
            txtSoTien.TextChanged += (s, e) => errorProvider.SetError(txtSoTien, "");

            txtNoiDung = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), Text = "Rút tiền mặt tại ATM", MaxLength = 255 };

            tlpNhap.Controls.Add(new Label { Text = "Số dư khả dụng:", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            tlpNhap.Controls.Add(lblSoDuHienTai, 1, 0);
            tlpNhap.Controls.Add(new Label { Text = "Số tiền cần rút (*):", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
            tlpNhap.Controls.Add(txtSoTien, 1, 1);
            tlpNhap.Controls.Add(new Label { Text = "Ghi chú giao dịch:", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleLeft }, 0, 2);
            tlpNhap.Controls.Add(txtNoiDung, 1, 2);
            grpNhap.Controls.Add(tlpNhap);

            // Buttons
            FlowLayoutPanel flpBtn = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 8, 0, 0) };
            Button btnXacNhan = new Button { Text = "Xác nhận rút tiền", Size = new Size(175, 42), BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            Button btnXoa = new Button { Text = "Xóa chọn", Size = new Size(120, 42), BackColor = Color.FromArgb(245, 158, 11), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(0, 0, 10, 0) };
            Button btnQuayLai = new Button { Text = "Quay lại Trang chủ", Size = new Size(175, 42), BackColor = Color.FromArgb(100, 116, 139), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(0, 0, 10, 0) };

            btnXacNhan.Click += BtnXacNhan_Click;
            btnXoa.Click += (s, e) => { errorProvider.Clear(); txtSoTien.Clear(); txtNoiDung.Text = "Rút tiền mặt tại ATM"; };
            btnQuayLai.Click += (s, e) => QuayLaiTrangChu?.Invoke(this, EventArgs.Empty);

            flpBtn.Controls.Add(btnXacNhan);
            flpBtn.Controls.Add(btnXoa);
            flpBtn.Controls.Add(btnQuayLai);

            tlpMain.Controls.Add(lblHeader, 0, 0);
            tlpMain.Controls.Add(grpNhanh, 0, 1);
            tlpMain.Controls.Add(grpNhap, 0, 2);
            tlpMain.Controls.Add(flpBtn, 0, 3);

            tlpWrapper.Controls.Add(tlpMain, 1, 0);
            this.Controls.Add(tlpWrapper);
        }

        private void BtnXacNhan_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            if (!decimal.TryParse(txtSoTien.Text.Trim(), out decimal soTien) || soTien <= 0)
            {
                errorProvider.SetError(txtSoTien, "Vui lòng nhập số tiền hợp lệ lớn hơn 0.");
                return;
            }
            if (soTien % 50000 != 0)
            {
                errorProvider.SetError(txtSoTien, "Số tiền rút phải là bội số của 50.000 VNĐ.");
                return;
            }
            if (soTien > 10000000)
            {
                errorProvider.SetError(txtSoTien, "Hạn mức rút tối đa 10.000.000 VNĐ/lần.");
                return;
            }
            if (soTien > PhienDangNhap.SoDu)
            {
                errorProvider.SetError(txtSoTien, "Số dư khả dụng không đủ.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
$"Xác nhận rút số tiền: {soTien:N0} VNĐ?\nSố dư dự kiến còn lại: {(PhienDangNhap.SoDu - soTien):N0} VNĐ",
                "Xác nhận rút tiền", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                GiaoDichDTO gd = _giaoDichBLL.RutTien(PhienDangNhap.SoThe, PhienDangNhap.SoTaiKhoan, soTien, txtNoiDung.Text);
                PhienDangNhap.SoDu -= soTien;
                lblSoDuHienTai.Text = $"{PhienDangNhap.SoDu:N0} VNĐ";
                GiaoDichThanhCong?.Invoke(this, PhienDangNhap.SoDu);

                if (MessageBox.Show($"Rút tiền thành công {soTien:N0} VNĐ!\nBạn có muốn xem biên lai giao dịch không?",
                    "Thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    using (FrmBienLai frm = new FrmBienLai(gd, PhienDangNhap.HoTen, PhienDangNhap.SoDu))
                        frm.ShowDialog();
                }

                txtSoTien.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi rút tiền", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}