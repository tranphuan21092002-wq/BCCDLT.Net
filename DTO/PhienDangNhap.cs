namespace ATM_Simulation.DTO
{
    public static class PhienDangNhap
    {
        public static int MaKH { get; set; }
        public static string HoTen { get; set; }
        public static string SoTaiKhoan { get; set; }
        public static string SoThe { get; set; }
        public static decimal SoDu { get; set; }

        public static void XoaPhien()
        {
            MaKH = 0;
            HoTen = null;
            SoTaiKhoan = null;
            SoThe = null;
            SoDu = 0;
        }
    }
}