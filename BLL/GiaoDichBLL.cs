using System;
using System.Collections.Generic;
using ATM_Simulation.DAL;
using ATM_Simulation.DTO;

namespace ATM_Simulation.BLL
{
    public class GiaoDichBLL
    {
        private readonly GiaoDichDAL _giaoDichDAL = new GiaoDichDAL();
        private readonly TaiKhoanDAL _taiKhoanDAL = new TaiKhoanDAL();

        public GiaoDichDTO RutTien(string soThe, string soTaiKhoan, decimal soTien, string noiDung)
        {
            if (soTien <= 0)
                throw new Exception("Số tiền rút phải lớn hơn 0 VNĐ.");

            if (soTien % 50000 != 0)
                throw new Exception("Số tiền rút phải là bội số của 50.000 VNĐ.");

            if (soTien > 10000000)
                throw new Exception("Hạn mức rút tối đa mỗi lần là 10.000.000 VNĐ.");

            TaiKhoanDTO tk = _taiKhoanDAL.LayThongTinTaiKhoan(soTaiKhoan);
            if (tk == null || soTien > tk.SoDu)
                throw new Exception("Số dư tài khoản không đủ để thực hiện giao dịch này.");

            string ghiChu = string.IsNullOrWhiteSpace(noiDung) ? "Rút tiền mặt tại ATM" : noiDung.Trim();
            return _giaoDichDAL.ThucHienRutTien(soThe, soTaiKhoan, soTien, ghiChu);
        }

        public GiaoDichDTO ChuyenTien(string soThe, string soTkNguon, string soTkNhan, decimal soTien, string noiDung)
        {
            if (string.IsNullOrWhiteSpace(soTkNhan))
                throw new Exception("Vui lòng nhập số tài khoản nhận.");

            if (soTkNguon == soTkNhan)
                throw new Exception("Không thể chuyển tiền cho chính tài khoản của bạn.");

            if (soTien <= 0)
                throw new Exception("Số tiền chuyển phải lớn hơn 0 VNĐ.");

            if (string.IsNullOrWhiteSpace(noiDung))
                throw new Exception("Vui lòng nhập nội dung chuyển khoản.");

            TaiKhoanDTO tkNguon = _taiKhoanDAL.LayThongTinTaiKhoan(soTkNguon);
            if (tkNguon == null || soTien > tkNguon.SoDu)
                throw new Exception("Số dư khả dụng không đủ để thực hiện chuyển khoản.");

            TaiKhoanDTO tkNhan = _taiKhoanDAL.LayThongTinTaiKhoan(soTkNhan);
            if (tkNhan == null)
                throw new Exception("Tài khoản nhận không tồn tại.");

            if (!string.Equals(tkNhan.TrangThai, "Hoạt động", StringComparison.OrdinalIgnoreCase))
                throw new Exception("Tài khoản nhận hiện không hoạt động.");

            return _giaoDichDAL.ThucHienChuyenTien(soThe, soTkNguon, soTkNhan, soTien, noiDung.Trim());
        }

        public List<GiaoDichDTO> LayLichSuGiaoDich(string soThe)
        {
            return _giaoDichDAL.LayLichSuTheoThe(soThe);
        }
    }
}