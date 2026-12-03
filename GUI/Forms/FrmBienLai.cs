using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using ATM_Simulation.DTO;

namespace ATM_Simulation.GUI.Forms
{
    public class FrmBienLai : Form
    {
        private readonly GiaoDichDTO _gd;
        private readonly string _hoTen;
        private readonly decimal? _soDuConLai;
        private RichTextBox rtbBienLai;

        public FrmBienLai(GiaoDichDTO giaoDich, string hoTenChuThe, decimal? soDuConLai = null)
        {
            _gd = giaoDich;
            _hoTen = hoTenChuThe;
            _soDuConLai = soDuConLai;
            InitializeUI();
            rtbBienLai.Text = TaoNoiDungBienLai();
        }

        private void InitializeUI()
        {
            this.Text = $"Biên lai giao dịch #{_gd.MaGD}";
            this.Size = new Size(480, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(241, 245, 249);

            TableLayoutPanel tlp = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(15), ColumnCount = 1, RowCount = 2 };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));

            rtbBienLai = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.White,
                Font = new Font("Consolas", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };

            FlowLayoutPanel flp = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 8, 0, 0) };
            Button btnDong = new Button { Text = "Đóng", Size = new Size(100, 36), BackColor = Color.FromArgb(100, 116, 139), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnIn = new Button { Text = "In biên lai", Size = new Size(120, 36), BackColor = Color.FromArgb(2, 132, 199), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Margin = new Padding(0, 0, 8, 0) };
            Button btnLuuTxt = new Button { Text = "Lưu file (.txt)", Size = new Size(130, 36), BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Margin = new Padding(0, 0, 8, 0) };

            btnDong.Click += (s, e) => this.Close();
            btnLuuTxt.Click += BtnLuuTxt_Click;
            btnIn.Click += BtnIn_Click;

            flp.Controls.Add(btnDong);
            flp.Controls.Add(btnIn);
            flp.Controls.Add(btnLuuTxt);

            tlp.Controls.Add(rtbBienLai, 0, 0);
            tlp.Controls.Add(flp, 0, 1);
            this.Controls.Add(tlp);
            this.CancelButton = btnDong;
        }
        private string TaoNoiDungBienLai()
        {
            string soTheChe = (!string.IsNullOrEmpty(_gd.SoThe) && _gd.SoThe.Length == 16)
                ? $"**** **** **** {_gd.SoThe.Substring(12)}"
                : _gd.SoThe;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("==============================================");
            sb.AppendLine("            ATM SIMULATION BANK               ");
            sb.AppendLine("          BIÊN LAI GIAO DỊCH ATM              ");
            sb.AppendLine("==============================================");
            sb.AppendLine($"Mã giao dịch   : #{_gd.MaGD}");
            sb.AppendLine($"Thời gian      : {_gd.ThoiGian:dd/MM/yyyy HH:mm:ss}");
            sb.AppendLine($"Loại giao dịch : {_gd.LoaiGiaoDich.ToUpper()}");
            sb.AppendLine("----------------------------------------------");
            sb.AppendLine($"Khách hàng     : {_hoTen}");
            sb.AppendLine($"Số thẻ         : {soTheChe}");
            if (_gd.LoaiGiaoDich == "Chuyển khoản" && !string.IsNullOrEmpty(_gd.TaiKhoanNhan))
                sb.AppendLine($"TK thụ hưởng   : {_gd.TaiKhoanNhan}");
            sb.AppendLine($"Số tiền        : {_gd.SoTien:N0} VNĐ");
            sb.AppendLine($"Bằng chữ       : {DocSoTienBangChu((long)_gd.SoTien)}");
            sb.AppendLine($"Nội dung       : {_gd.NoiDung}");
            sb.AppendLine($"Trạng thái     : {_gd.TrangThaiGD}");
            if (_soDuConLai.HasValue)
                sb.AppendLine($"Số dư còn lại  : {_soDuConLai.Value:N0} VNĐ");
            sb.AppendLine("==============================================");
            sb.AppendLine("   Cảm ơn Quý khách đã sử dụng dịch vụ!      ");
            return sb.ToString();
        }

        private void BtnLuuTxt_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Text File (*.txt)|*.txt", FileName = $"BienLai_GD_{_gd.MaGD}.txt" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, rtbBienLai.Text, Encoding.UTF8);
                    MessageBox.Show("Đã lưu biên lai thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnIn_Click(object sender, EventArgs e)
        {
            PrintDocument doc = new PrintDocument();
            doc.PrintPage += (s, ev) => ev.Graphics.DrawString(rtbBienLai.Text, new Font("Consolas", 11F), Brushes.Black, 40, 40);
            using (PrintPreviewDialog preview = new PrintPreviewDialog { Document = doc, Width = 600, Height = 650 })
                preview.ShowDialog();
        }

        private string DocSoTienBangChu(long soTien)
        {
            if (soTien == 0) return "Không đồng";
            string[] dv = { "", "nghìn", "triệu", "tỷ" };
            string[] cs = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
            string ketQua = "";
            int i = 0;
            while (soTien > 0)
            {
                int block = (int)(soTien % 1000);
                if (block > 0)
                {
                    int tram = block / 100, chuc = (block % 100) / 10, donVi = block % 10;
                    string s = "";
                    if (tram > 0 || soTien >= 1000) s += cs[tram] + " trăm ";
                    if (chuc > 1) s += cs[chuc] + " mươi ";
                    else if (chuc == 1) s += "mười ";
                    else if (tram > 0 && donVi > 0) s += "lẻ ";

                    if (donVi == 1 && chuc > 1) s += "mốt";
                    else if (donVi == 5 && chuc >= 1) s += "lăm";
                    else if (donVi > 0) s += cs[donVi];

                    ketQua = $"{s.Trim()} {dv[i]} {ketQua}".Trim();
                }
                soTien /= 1000;
                i++;
            }
            return char.ToUpper(ketQua[0]) + ketQua.Substring(1) + " đồng";
        }
    }
}