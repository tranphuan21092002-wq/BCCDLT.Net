using System;
using System.Data;
using System.Data.SqlClient;
using ATM_Simulation.DTO;

namespace ATM_Simulation.DAL
{
    public class KhachHangDAL
    {
        public KhachHangDTO LayTheoMa(int maKH)
        {
            string sql = "SELECT MaKH, HoTen, CCCD, SoDienThoai, DiaChi, NgayTao FROM KhachHang WHERE MaKH = @MaKH";
            DataTable dt = DatabaseHelper.ExecuteQuery(sql, new[] { new SqlParameter("@MaKH", maKH) });

            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new KhachHangDTO
            {
                MaKH = Convert.ToInt32(r["MaKH"]),
                HoTen = r["HoTen"].ToString(),
                CCCD = r["CCCD"].ToString(),
                SoDienThoai = r["SoDienThoai"].ToString(),
                DiaChi = r["DiaChi"] == DBNull.Value ? "" : r["DiaChi"].ToString(),
                NgayTao = Convert.ToDateTime(r["NgayTao"])
            };
        }

        public bool KiemTraTonTaiCCCD(string cccd)
        {
            string sql = "SELECT COUNT(1) FROM KhachHang WHERE CCCD = @CCCD";
            object result = DatabaseHelper.ExecuteScalar(sql, new[] { new SqlParameter("@CCCD", cccd) });
            return Convert.ToInt32(result) > 0;
        }

        public bool CapNhat(KhachHangDTO kh)
        {
            string sql = @"UPDATE KhachHang 
                           SET HoTen = @HoTen, SoDienThoai = @SoDienThoai, DiaChi = @DiaChi 
                           WHERE MaKH = @MaKH";

            SqlParameter[] parameters =
            {
                new SqlParameter("@HoTen", kh.HoTen),
                new SqlParameter("@SoDienThoai", kh.SoDienThoai),
                new SqlParameter("@DiaChi", string.IsNullOrWhiteSpace(kh.DiaChi) ? (object)DBNull.Value : kh.DiaChi),
                new SqlParameter("@MaKH", kh.MaKH)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, parameters) > 0;
        }
    }
}