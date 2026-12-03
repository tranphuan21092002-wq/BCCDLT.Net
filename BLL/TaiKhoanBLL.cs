using System;
using System.Text.RegularExpressions;
using ATM_Simulation.DAL;
using ATM_Simulation.DTO;

namespace ATM_Simulation.BLL
{
    public class TaiKhoanBLL
    {
        private readonly TaiKhoanDAL _taiKhoanDAL = new TaiKhoanDAL();
        private readonly KhachHangDAL _khachHangDAL = new KhachHangDAL();
        private readonly TheATMDAL _theATMDAL = new TheATMDAL();
        private static readonly Random _random = new Random();

        public TaiKhoanDTO LayThongTinTaiKhoan(string soTaiKhoan)
        {
            if (string.IsNullOrWhiteSpace(soTaiKhoan)) return null;
            return _taiKhoanDAL.LayThongTinTaiKhoan(soTaiKhoan.Trim());
        }

        public decimal LaySoDuMoiNhat(string soTaiKhoan)
        {
            TaiKhoanDTO tk = LayThongTinTaiKhoan(soTaiKhoan);
            if (tk == null) throw new Exception("Không tìm thấy thông tin tài khoản.");
            return tk.SoDu;
        }

        public (string SoTaiKhoan, string SoThe) DangKyMoi(KhachHangDTO kh, decimal soDuBanDau, string maPIN)
        {
            if (string.IsNullOrWhiteSpace(kh.HoTen))
                throw new Exception("Vui lòng nhập họ và tên.");

            if (!Regex.IsMatch(kh.CCCD ?? "", @"^\d{12}$"))
                throw new Exception("Số CCCD phải gồm đúng 12 chữ số.");

            if (_khachHangDAL.KiemTraTonTaiCCCD(kh.CCCD))
                throw new Exception("Số CCCD này đã được đăng ký tài khoản trên hệ thống.");

            if (!Regex.IsMatch(kh.SoDienThoai ?? "", @"^0\d{9}$"))
                throw new Exception("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.");

            if (soDuBanDau < 50000)
                throw new Exception("Số dư nộp ban đầu tối thiểu là 50.000 VNĐ.");

            if (!Regex.IsMatch(maPIN ?? "", @"^\d{6}$"))
                throw new Exception("Mã PIN phải gồm đúng 6 chữ số.");

            // Sinh số tài khoản 9 chữ số duy nhất
            string soTaiKhoan;
            do
            {
                soTaiKhoan = "100" + _random.Next(100000, 999999).ToString();
            } while (_taiKhoanDAL.KiemTraTonTaiSoTaiKhoan(soTaiKhoan));

            // Sinh số thẻ ATM 16 chữ số duy nhất (đầu số NAPAS 9704)
            string soThe;
            do
            {
                soThe = "97040000" + _random.Next(1000, 9999).ToString() + _random.Next(1000, 9999).ToString();
            } while (_theATMDAL.KiemTraTonTaiSoThe(soThe));

            DateTime ngayHetHan = DateTime.Today.AddYears(5);

            bool ok = _taiKhoanDAL.DangKyTaiKhoanVaThe(kh, soTaiKhoan, soDuBanDau, soThe, maPIN, ngayHetHan);
            if (!ok) throw new Exception("Không thể hoàn tất đăng ký tài khoản. Vui lòng thử lại.");

            return (soTaiKhoan, soThe);
        }
    }
}