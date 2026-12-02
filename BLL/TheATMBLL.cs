using System;
using System.Text.RegularExpressions;
using ATM_Simulation.DAL;
using ATM_Simulation.DTO;

namespace ATM_Simulation.BLL
{
    public class TheATMBLL
    {
        private readonly TheATMDAL _theATMDAL = new TheATMDAL();
        private readonly TaiKhoanDAL _taiKhoanDAL = new TaiKhoanDAL();

        public TaiKhoanDTO DangNhap(string soThe, string maPIN)
        {
            TheATMDTO the = _theATMDAL.LayThongTinThe(soThe);
            if (the == null)
                throw new Exception("Số thẻ ATM không tồn tại trong hệ thống.");

            if (!string.Equals(the.TrangThaiThe, "Hoạt động", StringComparison.OrdinalIgnoreCase))
                throw new Exception($"Thẻ của bạn hiện đang ở trạng thái '{the.TrangThaiThe}'. Vui lòng liên hệ ngân hàng để được hỗ trợ.");

            if (the.NgayHetHan.Date < DateTime.Today)
                throw new Exception("Thẻ ATM của bạn đã hết hạn sử dụng.");

            if (the.MaPIN != maPIN)
            {
                int soLanSaiMoi = the.SoLanNhapSai + 1;
                if (soLanSaiMoi >= 3)
                {
                    _theATMDAL.CapNhatNhapSai(soThe, 3, "Bị khóa");
                    throw new Exception("Bạn đã nhập sai mã PIN 3 lần liên tiếp. Thẻ ATM đã bị khóa để đảm bảo an toàn!");
                }
                else
                {
                    _theATMDAL.CapNhatNhapSai(soThe, soLanSaiMoi, "Hoạt động");
                    throw new Exception($"Mã PIN không chính xác! Bạn còn {3 - soLanSaiMoi} lần thử trước khi thẻ bị khóa.");
                }
            }

            // Đăng nhập đúng -> reset số lần nhập sai về 0
            if (the.SoLanNhapSai > 0)
                _theATMDAL.CapNhatNhapSai(soThe, 0, "Hoạt động");

            TaiKhoanDTO taiKhoan = _taiKhoanDAL.LayThongTinTaiKhoan(the.SoTaiKhoan);
            if (taiKhoan == null)
                throw new Exception("Không tìm thấy tài khoản ngân hàng liên kết với thẻ này.");

            if (!string.Equals(taiKhoan.TrangThai, "Hoạt động", StringComparison.OrdinalIgnoreCase))
                throw new Exception($"Tài khoản ngân hàng đang ở trạng thái '{taiKhoan.TrangThai}'.");

            return taiKhoan;
        }

        public TheATMDTO LayThongTinThe(string soThe)
        {
            return _theATMDAL.LayThongTinThe(soThe);
        }

        public bool DoiMaPIN(string soThe, string pinCu, string pinMoi)
        {
            if (!Regex.IsMatch(pinMoi ?? "", @"^\d{6}$"))
                throw new Exception("Mã PIN mới phải gồm đúng 6 chữ số.");

            if (pinCu == pinMoi)
                throw new Exception("Mã PIN mới không được trùng với mã PIN hiện tại.");

            TheATMDTO the = _theATMDAL.LayThongTinThe(soThe);
            if (the == null)
                throw new Exception("Không tìm thấy thông tin thẻ.");

            if (the.MaPIN != pinCu)
                throw new Exception("Mã PIN hiện tại không chính xác.");

            return _theATMDAL.DoiMaPIN(soThe, pinMoi);
        }

        public bool KhoaThe(string soThe)
        {
            return _theATMDAL.KhoaThe(soThe);
        }
    }
}