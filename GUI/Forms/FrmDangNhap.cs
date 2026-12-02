using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ATM_Simulation.BLL;
using ATM_Simulation.DTO;

namespace ATM_Simulation.GUI.Forms
{
    public class FrmDangNhap : Form
    {
        private readonly TheATMBLL _theATMBLL;

        private TextBox txtSoThe;
        private TextBox txtMaPIN;
        private CheckBox chkHienMaPIN;
        private Button btnDangNhap;
        private Button btnDangKy;
        private Button btnThoat;
        private ErrorProvider errorProvider;

        public FrmDangNhap()
        {
            _theATMBLL = new TheATMBLL();
            InitializeUI();
            DangKySuKien();
        }

        private void InitializeUI()
        {
            this.BackColor = Color.FromArgb(226, 232, 240);
            this.ClientSize = new Size(760, 500);
            this.MinimumSize = new Size(640, 450);
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.Name = "FrmDangNhap";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Hệ thống ATM Mô phỏng - Đăng nhập";

            errorProvider = new ErrorProvider { ContainerControl = this };

            // Căn giữa khung đăng nhập khi phóng to Form
            TableLayoutPanel tlpWrapper = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 3
            };
            tlpWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 500F));
            tlpWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpWrapper.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpWrapper.RowStyles.Add(new RowStyle(SizeType.Absolute, 390F));
            tlpWrapper.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            Panel pnlCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            TableLayoutPanel tlpMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4
            };
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 85F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 95F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));

            // Header
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(13, 71, 161),
                Margin = new Padding(0)
            };

            Label lblBankName = new Label
            {
                Dock = DockStyle.Top,
                Height = 46,
                Padding = new Padding(0, 8, 0, 0),
                Text = "ATM SIMULATION BANK",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblSubTitle = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Vui lòng đưa thẻ và nhập mã PIN để giao dịch",
                ForeColor = Color.FromArgb(191, 219, 254),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                TextAlign = ContentAlignment.TopCenter
            };

            pnlHeader.Controls.Add(lblSubTitle);
            pnlHeader.Controls.Add(lblBankName);

            // Khu vực nhập liệu
            TableLayoutPanel tlpInputs = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25, 20, 35, 5),
                ColumnCount = 2,
                RowCount = 3
            };
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 135F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));

            Label lblSoThe = new Label
            {
                Text = "Số thẻ ATM (*):",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(30, 41, 59)
            };

            txtSoThe = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 0, 6),
                Font = new Font("Consolas", 12F, FontStyle.Bold),
                MaxLength = 16
            };

            Label lblMaPIN = new Label
            {
                Text = "Mã PIN (*):",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(30, 41, 59)
            };

            txtMaPIN = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 0, 6),
                Font = new Font("Consolas", 12F, FontStyle.Bold),
                MaxLength = 6,
                UseSystemPasswordChar = true
            };

            chkHienMaPIN = new CheckBox
            {
                Text = "Hiện mã PIN",
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Cursor = Cursors.Hand
            };

            tlpInputs.Controls.Add(lblSoThe, 0, 0);
            tlpInputs.Controls.Add(txtSoThe, 1, 0);
            tlpInputs.Controls.Add(lblMaPIN, 0, 1);
            tlpInputs.Controls.Add(txtMaPIN, 1, 1);
            tlpInputs.Controls.Add(chkHienMaPIN, 1, 2);

            // Khu vực nút bấm
            TableLayoutPanel tlpButtons = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25, 0, 25, 8),
                ColumnCount = 2,
                RowCount = 2
            };
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));

            btnDangNhap = new Button
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 6),
                Text = "ĐĂNG NHẬP",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDangNhap.FlatAppearance.BorderSize = 0;
            tlpButtons.SetColumnSpan(btnDangNhap, 2);

            btnDangKy = new Button
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 6, 0),
                Text = "Đăng ký mở thẻ mới",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(2, 132, 199),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDangKy.FlatAppearance.BorderSize = 0;

            btnThoat = new Button
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(6, 0, 0, 0),
                Text = "Thoát",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnThoat.FlatAppearance.BorderSize = 0;

            tlpButtons.Controls.Add(btnDangNhap, 0, 0);
            tlpButtons.Controls.Add(btnDangKy, 0, 1);
            tlpButtons.Controls.Add(btnThoat, 1, 1);

            Label lblFooterNote = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Lưu ý: Thẻ sẽ tự động khóa nếu nhập sai mã PIN quá 3 lần liên tiếp.",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 116, 139),
                TextAlign = ContentAlignment.MiddleCenter
            };

            tlpMain.Controls.Add(pnlHeader, 0, 0);
            tlpMain.Controls.Add(tlpInputs, 0, 1);
            tlpMain.Controls.Add(tlpButtons, 0, 2);
            tlpMain.Controls.Add(lblFooterNote, 0, 3);

            pnlCard.Controls.Add(tlpMain);
            tlpWrapper.Controls.Add(pnlCard, 1, 1);
            this.Controls.Add(tlpWrapper);

            this.AcceptButton = btnDangNhap;
        }

        private void DangKySuKien()
        {
            this.Load += (s, e) => txtSoThe.Focus();

            txtSoThe.KeyPress += ChiChoNhapSo_KeyPress;
            txtMaPIN.KeyPress += ChiChoNhapSo_KeyPress;

            txtSoThe.TextChanged += (s, e) => errorProvider.SetError(txtSoThe, string.Empty);
            txtMaPIN.TextChanged += (s, e) => errorProvider.SetError(txtMaPIN, string.Empty);

            chkHienMaPIN.CheckedChanged += (s, e) =>
            {
                txtMaPIN.UseSystemPasswordChar = !chkHienMaPIN.Checked;
            };

            btnDangNhap.Click += BtnDangNhap_Click;
            btnDangKy.Click += BtnDangKy_Click;
            btnThoat.Click += BtnThoat_Click;
        }

        private void ChiChoNhapSo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private bool ValidateDuLieu()
        {
            bool isValid = true;
            errorProvider.Clear();

            string soThe = txtSoThe.Text.Trim();
            string maPIN = txtMaPIN.Text.Trim();

            if (string.IsNullOrEmpty(soThe))
            {
                errorProvider.SetError(txtSoThe, "Vui lòng nhập số thẻ ATM.");
                isValid = false;
            }
            else if (soThe.Length != 16 || !soThe.All(char.IsDigit))
            {
                errorProvider.SetError(txtSoThe, "Số thẻ ATM phải gồm đúng 16 chữ số.");
                isValid = false;
            }

            if (string.IsNullOrEmpty(maPIN))
            {
                errorProvider.SetError(txtMaPIN, "Vui lòng nhập mã PIN.");
                isValid = false;
            }
            else if (maPIN.Length != 6 || !maPIN.All(char.IsDigit))
            {
                errorProvider.SetError(txtMaPIN, "Mã PIN phải gồm đúng 6 chữ số.");
                isValid = false;
            }

            return isValid;
        }

        private void BtnDangNhap_Click(object sender, EventArgs e)
        {
            if (!ValidateDuLieu()) return;

            string soThe = txtSoThe.Text.Trim();
            string maPIN = txtMaPIN.Text.Trim();

            try
            {
                TaiKhoanDTO taiKhoan = _theATMBLL.DangNhap(soThe, maPIN);
                if (taiKhoan == null)
                {
                    MessageBox.Show("Đăng nhập thất bại. Vui lòng kiểm tra lại thông tin.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                PhienDangNhap.MaKH = taiKhoan.MaKH;
                PhienDangNhap.HoTen = taiKhoan.HoTenChuTaiKhoan;
                PhienDangNhap.SoTaiKhoan = taiKhoan.SoTaiKhoan;
                PhienDangNhap.SoThe = soThe;
                PhienDangNhap.SoDu = taiKhoan.SoDu;

                this.Hide();
                FrmTrangChu frmTrangChu = new FrmTrangChu();
                frmTrangChu.FormClosed += (s, args) =>
                {
                    if (string.IsNullOrEmpty(PhienDangNhap.SoThe))
                    {
                        txtMaPIN.Clear();
                        chkHienMaPIN.Checked = false;
                        this.Show();
                        txtSoThe.Focus();
                    }
                    else
                    {
                        Application.Exit();
                    }
                };
                frmTrangChu.Show();
            }
            catch (Exception ex)
            {
                txtMaPIN.Clear();
                txtMaPIN.Focus();
                MessageBox.Show(ex.Message, "Xác thực thất bại",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDangKy_Click(object sender, EventArgs e)
        {
            using (FrmDangKy frmDangKy = new FrmDangKy())
            {
                if (frmDangKy.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(frmDangKy.SoTheMoiCap))
                {
                    txtSoThe.Text = frmDangKy.SoTheMoiCap;
                    txtMaPIN.Clear();
                    txtMaPIN.Focus();
                }
            }
        }

        private void BtnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình ATM không?", "Xác nhận thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}