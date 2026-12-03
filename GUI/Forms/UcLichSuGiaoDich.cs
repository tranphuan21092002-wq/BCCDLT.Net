using ATM_Simulation.BLL;
using ATM_Simulation.DTO;
using ATM_Simulation.GUI.Forms;
using ATM_Simulation.GUI.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ATM_Simulation.GUI.UserControls
{
    public class UcLichSuGiaoDich : UserControl
    {
        private readonly GiaoDichBLL _giaoDichBLL = new GiaoDichBLL();
        private List<GiaoDichDTO> _danhSachGoc = new List<GiaoDichDTO>();
        private BindingList<GiaoDichDTO> _bindingList = new BindingList<GiaoDichDTO>();
        private BindingSource _bindingSource = new BindingSource();

        public event EventHandler<string> CapNhatTrangThaiLoc;
        public event EventHandler QuayLaiTrangChu;

        private DateTimePicker dtpTuNgay, dtpDenNgay;
        private ComboBox cboLoaiGD;
        private TextBox txtTimKiem;
        private DataGridView dgvLichSu;
        private Label lblTongHop;
        private Button btnXemBienLai;
        private ErrorProvider errorProvider;

        public UcLichSuGiaoDich()
        {
            InitializeUI();
            TaiDuLieu();
        }

        private void InitializeUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Padding = new Padding(15);
            errorProvider = new ErrorProvider { ContainerControl = this };

            TableLayoutPanel tlpMain = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 85F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));

            // Tầng 1: Bộ lọc & tìm kiếm
            GroupBox grpFilter = new GroupBox { Text = "Bộ lọc & Tra cứu giao dịch", Dock = DockStyle.Fill, BackColor = Color.White, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            TableLayoutPanel tlpFilter = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10, 5, 20, 5), ColumnCount = 8, RowCount = 1 };
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            dtpTuNgay = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = DateTime.Today.AddMonths(-1), Dock = DockStyle.Fill };
            dtpDenNgay = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = DateTime.Today, Dock = DockStyle.Fill };

            cboLoaiGD = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            cboLoaiGD.Items.AddRange(new object[] { "Tất cả", "Rút tiền", "Nạp tiền", "Chuyển khoản" });
            cboLoaiGD.SelectedIndex = 0;

            txtTimKiem = new TextBox { Dock = DockStyle.Fill };

            dtpTuNgay.ValueChanged += (s, e) => ApDungBoLoc();
            dtpDenNgay.ValueChanged += (s, e) => ApDungBoLoc();
            cboLoaiGD.SelectedIndexChanged += (s, e) => ApDungBoLoc();
            txtTimKiem.TextChanged += (s, e) => ApDungBoLoc();

            tlpFilter.Controls.Add(new Label { Text = "Từ ngày:", AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI", 9.5F) }, 0, 0);
            tlpFilter.Controls.Add(dtpTuNgay, 1, 0);
            tlpFilter.Controls.Add(new Label { Text = "Đến ngày:", AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(8, 0, 0, 0) }, 2, 0);
            tlpFilter.Controls.Add(dtpDenNgay, 3, 0);
            tlpFilter.Controls.Add(new Label { Text = "Loại GD:", AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(8, 0, 0, 0) }, 4, 0);
            tlpFilter.Controls.Add(cboLoaiGD, 5, 0);
            tlpFilter.Controls.Add(new Label { Text = "Tìm nội dung/TK:", AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(8, 0, 0, 0) }, 6, 0);
            tlpFilter.Controls.Add(txtTimKiem, 7, 0);
            grpFilter.Controls.Add(tlpFilter);

            // Tầng 2: DataGridView
            dgvLichSu = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaGD", HeaderText = "Mã GD", FillWeight = 10 });
            dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ThoiGian", HeaderText = "Thời gian", FillWeight = 18, DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm" } });
            dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LoaiGiaoDich", HeaderText = "Loại giao dịch", FillWeight = 15 });
            dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoTien", HeaderText = "Số tiền (VNĐ)", FillWeight = 16, DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TaiKhoanNhan", HeaderText = "Tài khoản nhận", FillWeight = 15 });
            dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NoiDung", HeaderText = "Nội dung", FillWeight = 26 });
            dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TrangThaiGD", HeaderText = "Trạng thái", FillWeight = 12 });

            _bindingSource.DataSource = _bindingList;
            dgvLichSu.DataSource = _bindingSource;
            dgvLichSu.SelectionChanged += (s, e) => btnXemBienLai.Enabled = dgvLichSu.CurrentRow != null;
            dgvLichSu.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) MoBienLaiDangChon(); };

            // Tầng 3: Thanh thao tác & Tổng hợp
            TableLayoutPanel tlpBottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));

            lblTongHop = new Label { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(13, 71, 161), TextAlign = ContentAlignment.MiddleLeft };

            FlowLayoutPanel flpActions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 8, 0, 0) };
            btnXemBienLai = new Button { Text = "Xem biên lai", Size = new Size(130, 38), BackColor = Color.FromArgb(2, 132, 199), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Enabled = false };
            Button btnXuatCSV = new Button { Text = "Xuất CSV", Size = new Size(115, 38), BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Margin = new Padding(0, 0, 8, 0) };
            Button btnLamMoi = new Button { Text = "Làm mới", Size = new Size(105, 38), BackColor = Color.FromArgb(245, 158, 11), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Margin = new Padding(0, 0, 8, 0) };
            Button btnQuayLai = new Button { Text = "Quay lại", Size = new Size(110, 38), BackColor = Color.FromArgb(100, 116, 139), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Margin = new Padding(0, 0, 8, 0) };

            btnXemBienLai.Click += (s, e) => MoBienLaiDangChon();
            btnXuatCSV.Click += BtnXuatCSV_Click;
            btnLamMoi.Click += (s, e) => TaiDuLieu();
            btnQuayLai.Click += (s, e) => QuayLaiTrangChu?.Invoke(this, EventArgs.Empty);

            flpActions.Controls.Add(btnXemBienLai);
            flpActions.Controls.Add(btnXuatCSV);
            flpActions.Controls.Add(btnLamMoi);
            flpActions.Controls.Add(btnQuayLai);

            tlpBottom.Controls.Add(lblTongHop, 0, 0);
            tlpBottom.Controls.Add(flpActions, 1, 0);

            tlpMain.Controls.Add(grpFilter, 0, 0);
            tlpMain.Controls.Add(dgvLichSu, 0, 1);
            tlpMain.Controls.Add(tlpBottom, 0, 2);
            this.Controls.Add(tlpMain);
        }

        private void TaiDuLieu()
        {
            try
            {
                _danhSachGoc = _giaoDichBLL.LayLichSuGiaoDich(PhienDangNhap.SoThe);
                ApDungBoLoc();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch sử giao dịch: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApDungBoLoc()
        {
            errorProvider.Clear();
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                errorProvider.SetError(dtpTuNgay, "Từ ngày không được lớn hơn Đến ngày.");
                return;
            }

            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddTicks(-1);
            string loai = cboLoaiGD.SelectedItem?.ToString() ?? "Tất cả";
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();

            var ketQua = _danhSachGoc.Where(gd =>
                gd.ThoiGian >= tuNgay && gd.ThoiGian <= denNgay &&
                (loai == "Tất cả" || gd.LoaiGiaoDich == loai) &&
                (string.IsNullOrEmpty(tuKhoa) ||
                 (gd.NoiDung != null && gd.NoiDung.ToLower().Contains(tuKhoa)) ||
                 (gd.TaiKhoanNhan != null && gd.TaiKhoanNhan.ToLower().Contains(tuKhoa)))
            ).ToList();

            _bindingList.Clear();
            foreach (var item in ketQua)
                _bindingList.Add(item);

            decimal tongTien = ketQua.Sum(x => x.SoTien);
            string thongTin = $"Tìm thấy {ketQua.Count} giao dịch | Tổng tiền: {tongTien:N0} VNĐ";
            lblTongHop.Text = thongTin;
            CapNhatTrangThaiLoc?.Invoke(this, thongTin);
        }

        private void MoBienLaiDangChon()
        {
            if (dgvLichSu.CurrentRow?.DataBoundItem is GiaoDichDTO gd)
            {
                using (FrmBienLai frm = new FrmBienLai(gd, PhienDangNhap.HoTen))
                    frm.ShowDialog();
            }
        }

        private void BtnXuatCSV_Click(object sender, EventArgs e)
        {
            if (_bindingList.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu giao dịch nào để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV File (*.csv)|*.csv",
                FileName = $"SaoKe_ATM_{PhienDangNhap.SoTaiKhoan}_{DateTime.Now:yyyyMMdd}.csv"
            })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("MaGD,ThoiGian,LoaiGiaoDich,SoTien,TaiKhoanNhan,NoiDung,TrangThai");
                foreach (var gd in _bindingList)
                {
                    string noiDungSafe = $"\"{(gd.NoiDung ?? "").Replace("\"", "\"\"")}\"";
                    sb.AppendLine($"{gd.MaGD},{gd.ThoiGian:dd/MM/yyyy HH:mm},{gd.LoaiGiaoDich},{gd.SoTien},{gd.TaiKhoanNhan},{noiDungSafe},{gd.TrangThaiGD}");
                }

                // UTF8 with BOM để mở bằng Excel không bị lỗi phông tiếng Việt
                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Xuất sao kê CSV thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}