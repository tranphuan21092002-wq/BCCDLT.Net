using System;

namespace ATM_Simulation.DTO
{
    public class TaiKhoanDTO
    {
        public string SoTaiKhoan { get; set; }
        public int MaKH { get; set; }
        public string HoTenChuTaiKhoan { get; set; }
        public decimal SoDu { get; set; }
        public string TrangThai { get; set; }
        public DateTime NgayMo { get; set; }
    }
}