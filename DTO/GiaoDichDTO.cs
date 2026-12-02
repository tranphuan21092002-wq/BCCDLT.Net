using System;

namespace ATM_Simulation.DTO
{
    public class GiaoDichDTO
    {
        public int MaGD { get; set; }
        public string SoThe { get; set; }
        public string LoaiGiaoDich { get; set; }
        public decimal SoTien { get; set; }
        public string TaiKhoanNhan { get; set; }
        public DateTime ThoiGian { get; set; }
        public string NoiDung { get; set; }
        public string TrangThaiGD { get; set; }
    }
}