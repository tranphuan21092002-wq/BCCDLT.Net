using System;
using System.Data;
using System.Data.SqlClient;
using ATM_Simulation.DTO;

namespace ATM_Simulation.DAL
{
    public class TaiKhoanDAL
    {
        public TaiKhoanDTO LayThongTinTaiKhoan(string soTaiKhoan)
        {
            string sql = @"SELECT tk.SoTaiKhoan, tk.MaKH, kh.HoTen, tk.SoDu, tk.TrangThai, tk.NgayMo
                           FROM TaiKhoan tk
                           INNER JOIN KhachHang kh ON tk.MaKH = kh.MaKH
                           WHERE tk.SoTaiKhoan = @SoTaiKhoan";

            DataTable dt = DatabaseHelper.ExecuteQuery(sql, new[] { new SqlParameter("@SoTaiKhoan", soTaiKhoan) });
            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new TaiKhoanDTO
            {
                SoTaiKhoan = r["SoTaiKhoan"].ToString(),
                MaKH = Convert.ToInt32(r["MaKH"]),
                HoTenChuTaiKhoan = r["HoTen"].ToString(),
                SoDu = Convert.ToDecimal(r["SoDu"]),
                TrangThai = r["TrangThai"].ToString(),
                NgayMo = Convert.ToDateTime(r["NgayMo"])
            };
        }

        public bool KiemTraTonTaiSoTaiKhoan(string soTaiKhoan)
        {
            string sql = "SELECT COUNT(1) FROM TaiKhoan WHERE SoTaiKhoan = @SoTaiKhoan";
            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, new[] { new SqlParameter("@SoTaiKhoan", soTaiKhoan) })) > 0;
        }

        public bool DangKyTaiKhoanVaThe(KhachHangDTO kh, string soTaiKhoan, decimal soDuBanDau, string soThe, string maPIN, DateTime ngayHetHan)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // 1. Thêm khách hàng và lấy MaKH vừa sinh
                    string sqlKH = @"INSERT INTO KhachHang (HoTen, CCCD, SoDienThoai, DiaChi)
                                     VALUES (@HoTen, @CCCD, @SoDienThoai, @DiaChi);
                                     SELECT SCOPE_IDENTITY();";
                    int maKH;
                    using (SqlCommand cmdKH = new SqlCommand(sqlKH, conn, tran))
                    {
                        cmdKH.Parameters.AddWithValue("@HoTen", kh.HoTen);
                        cmdKH.Parameters.AddWithValue("@CCCD", kh.CCCD);
                        cmdKH.Parameters.AddWithValue("@SoDienThoai", kh.SoDienThoai);
                        cmdKH.Parameters.AddWithValue("@DiaChi", string.IsNullOrWhiteSpace(kh.DiaChi) ? (object)DBNull.Value : kh.DiaChi);
                        maKH = Convert.ToInt32(cmdKH.ExecuteScalar());
                    }

                    // 2. Tạo tài khoản ngân hàng
                    string sqlTK = @"INSERT INTO TaiKhoan (SoTaiKhoan, MaKH, SoDu, TrangThai)
                                     VALUES (@SoTaiKhoan, @MaKH, @SoDu, N'Hoạt động')";
                    using (SqlCommand cmdTK = new SqlCommand(sqlTK, conn, tran))
                    {
                        cmdTK.Parameters.AddWithValue("@SoTaiKhoan", soTaiKhoan);
                        cmdTK.Parameters.AddWithValue("@MaKH", maKH);
                        cmdTK.Parameters.AddWithValue("@SoDu", soDuBanDau);
                        cmdTK.ExecuteNonQuery();
                    }

                    // 3. Phát hành thẻ ATM
                    string sqlThe = @"INSERT INTO TheATM (SoThe, SoTaiKhoan, MaPIN, NgayHetHan, TrangThaiThe, SoLanNhapSai)
                                      VALUES (@SoThe, @SoTaiKhoan, @MaPIN, @NgayHetHan, N'Hoạt động', 0)";
                    using (SqlCommand cmdThe = new SqlCommand(sqlThe, conn, tran))
                    {
                        cmdThe.Parameters.AddWithValue("@SoThe", soThe);
                        cmdThe.Parameters.AddWithValue("@SoTaiKhoan", soTaiKhoan);
                        cmdThe.Parameters.AddWithValue("@MaPIN", maPIN);
                        cmdThe.Parameters.AddWithValue("@NgayHetHan", ngayHetHan.Date);
                        cmdThe.ExecuteNonQuery();
                    }

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }
    }
}