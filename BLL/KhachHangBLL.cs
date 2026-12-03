using System;
using System.Text.RegularExpressions;
using ATM_Simulation.DAL;
using ATM_Simulation.DTO;

namespace ATM_Simulation.BLL
{
    public class KhachHangBLL
    {
        private readonly KhachHangDAL _khachHangDAL = new KhachHangDAL();

        public KhachHangDTO LayThongTinKhachHang(int maKH)
        {
            return _khachHangDAL.LayTheoMa(maKH);
        }

        public bool CapNhatThongTin(KhachHangDTO kh)
        {
            if (string.IsNullOrWhiteSpace(kh.HoTen))
                throw new Exception("Họ tên khách hàng không được để trống.");

            if (string.IsNullOrWhiteSpace(kh.SoDienThoai) || !Regex.IsMatch(kh.SoDienThoai.Trim(), @"^0\d{9}$"))
                throw new Exception("Số điện thoại phải gồm đúng 10 chữ số và bắt đầu bằng số 0.");

            kh.HoTen = kh.HoTen.Trim();
            kh.SoDienThoai = kh.SoDienThoai.Trim();
            kh.DiaChi = kh.DiaChi?.Trim();

            return _khachHangDAL.CapNhat(kh);
        }
    }
}