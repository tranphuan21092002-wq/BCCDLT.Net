using System;
using System.Data;
using System.Data.SqlClient;
using ATM_Simulation.DTO;

namespace ATM_Simulation.DAL
{
    public class TheATMDAL
    {
        public TheATMDTO LayThongTinThe(string soThe)
        {
            string sql = @"SELECT SoThe, SoTaiKhoan, MaPIN, NgayHetHan, TrangThaiThe, SoLanNhapSai
                           FROM TheATM WHERE SoThe = @SoThe";
            DataTable dt = DatabaseHelper.ExecuteQuery(sql, new[] { new SqlParameter("@SoThe", soThe) });
            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new TheATMDTO
            {
                SoThe = r["SoThe"].ToString(),
                SoTaiKhoan = r["SoTaiKhoan"].ToString(),
                MaPIN = r["MaPIN"].ToString(),
                NgayHetHan = Convert.ToDateTime(r["NgayHetHan"]),
                TrangThaiThe = r["TrangThaiThe"].ToString(),
                SoLanNhapSai = Convert.ToInt32(r["SoLanNhapSai"])
            };
        }

        public bool KiemTraTonTaiSoThe(string soThe)
        {
            string sql = "SELECT COUNT(1) FROM TheATM WHERE SoThe = @SoThe";
            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, new[] { new SqlParameter("@SoThe", soThe) })) > 0;
        }

        public bool CapNhatNhapSai(string soThe, int soLanNhapSai, string trangThaiThe)
        {
            string sql = "UPDATE TheATM SET SoLanNhapSai = @SoLan, TrangThaiThe = @TrangThai WHERE SoThe = @SoThe";
            SqlParameter[] parameters =
            {
                new SqlParameter("@SoLan", soLanNhapSai),
                new SqlParameter("@TrangThai", trangThaiThe),
                new SqlParameter("@SoThe", soThe)
            };
            return DatabaseHelper.ExecuteNonQuery(sql, parameters) > 0;
        }

        public bool DoiMaPIN(string soThe, string maPINMoi)
        {
            string sql = "UPDATE TheATM SET MaPIN = @MaPIN WHERE SoThe = @SoThe";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaPIN", maPINMoi),
                new SqlParameter("@SoThe", soThe)
            };
            return DatabaseHelper.ExecuteNonQuery(sql, parameters) > 0;
        }

        public bool KhoaThe(string soThe)
        {
            string sql = "UPDATE TheATM SET TrangThaiThe = N'Bị khóa' WHERE SoThe = @SoThe";
            return DatabaseHelper.ExecuteNonQuery(sql, new[] { new SqlParameter("@SoThe", soThe) }) > 0;
        }
    }
}