using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ATM_Simulation.DTO;

namespace ATM_Simulation.DAL
{
    public class GiaoDichDAL
    {
        public GiaoDichDTO ThucHienRutTien(string soThe, string soTaiKhoan, decimal soTien, string noiDung)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // 1. Trừ tiền tài khoản (đảm bảo số dư >= số tiền rút)
                    string sqlTruTien = @"UPDATE TaiKhoan 
                                          SET SoDu = SoDu - @SoTien 
                                          WHERE SoTaiKhoan = @SoTaiKhoan AND SoDu >= @SoTien AND TrangThai = N'Hoạt động'";
                    using (SqlCommand cmdTru = new SqlCommand(sqlTruTien, conn, tran))
                    {
                        cmdTru.Parameters.AddWithValue("@SoTien", soTien);
                        cmdTru.Parameters.AddWithValue("@SoTaiKhoan", soTaiKhoan);
                        if (cmdTru.ExecuteNonQuery() == 0)
                            throw new Exception("Số dư không đủ hoặc tài khoản không ở trạng thái hoạt động.");
                    }

                    // 2. Ghi lịch sử giao dịch và lấy MaGD, ThoiGian vừa tạo
                    string sqlGD = @"INSERT INTO GiaoDich (SoThe, LoaiGiaoDich, SoTien, TaiKhoanNhan, NoiDung, TrangThaiGD)
                                     OUTPUT INSERTED.MaGD, INSERTED.ThoiGian
                                     VALUES (@SoThe, N'Rút tiền', @SoTien, NULL, @NoiDung, N'Thành công')";
                    int maGD;
                    DateTime thoiGian;
                    using (SqlCommand cmdGD = new SqlCommand(sqlGD, conn, tran))
                    {
                        cmdGD.Parameters.AddWithValue("@SoThe", soThe);
                        cmdGD.Parameters.AddWithValue("@SoTien", soTien);
                        cmdGD.Parameters.AddWithValue("@NoiDung", noiDung);
                        using (SqlDataReader reader = cmdGD.ExecuteReader())
                        {
                            reader.Read();
                            maGD = reader.GetInt32(0);
                            thoiGian = reader.GetDateTime(1);
                        }
                    }

                    tran.Commit();
                    return new GiaoDichDTO
                    {
                        MaGD = maGD,
                        SoThe = soThe,
                        LoaiGiaoDich = "Rút tiền",
                        SoTien = soTien,
                        TaiKhoanNhan = null,
                        ThoiGian = thoiGian,
                        NoiDung = noiDung,
                        TrangThaiGD = "Thành công"
                    };
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public GiaoDichDTO ThucHienChuyenTien(string soThe, string soTkNguon, string soTkNhan, decimal soTien, string noiDung)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // 1. Trừ tiền tài khoản nguồn
                    string sqlTru = @"UPDATE TaiKhoan 
                                      SET SoDu = SoDu - @SoTien 
                                      WHERE SoTaiKhoan = @SoTkNguon AND SoDu >= @SoTien AND TrangThai = N'Hoạt động'";
                    using (SqlCommand cmdTru = new SqlCommand(sqlTru, conn, tran))
                    {
                        cmdTru.Parameters.AddWithValue("@SoTien", soTien);
                        cmdTru.Parameters.AddWithValue("@SoTkNguon", soTkNguon);
                        if (cmdTru.ExecuteNonQuery() == 0)
                            throw new Exception("Số dư tài khoản nguồn không đủ hoặc tài khoản đã bị khóa.");
                    }

                    // 2. Cộng tiền tài khoản nhận
                    string sqlCong = @"UPDATE TaiKhoan 
                                       SET SoDu = SoDu + @SoTien 
                                       WHERE SoTaiKhoan = @SoTkNhan AND TrangThai = N'Hoạt động'";
                    using (SqlCommand cmdCong = new SqlCommand(sqlCong, conn, tran))
                    {
                        cmdCong.Parameters.AddWithValue("@SoTien", soTien);
                        cmdCong.Parameters.AddWithValue("@SoTkNhan", soTkNhan);
                        if (cmdCong.ExecuteNonQuery() == 0)
                            throw new Exception("Tài khoản nhận không tồn tại hoặc không hoạt động.");
                    }

                    // 3. Lưu lịch sử giao dịch
                    string sqlGD = @"INSERT INTO GiaoDich (SoThe, LoaiGiaoDich, SoTien, TaiKhoanNhan, NoiDung, TrangThaiGD)
                                     OUTPUT INSERTED.MaGD, INSERTED.ThoiGian
                                     VALUES (@SoThe, N'Chuyển khoản', @SoTien, @TaiKhoanNhan, @NoiDung, N'Thành công')";
                    int maGD;
                    DateTime thoiGian;
                    using (SqlCommand cmdGD = new SqlCommand(sqlGD, conn, tran))
                    {
                        cmdGD.Parameters.AddWithValue("@SoThe", soThe);
                        cmdGD.Parameters.AddWithValue("@SoTien", soTien);
                        cmdGD.Parameters.AddWithValue("@TaiKhoanNhan", soTkNhan);
                        cmdGD.Parameters.AddWithValue("@NoiDung", noiDung);
                        using (SqlDataReader reader = cmdGD.ExecuteReader())
                        {
                            reader.Read();
                            maGD = reader.GetInt32(0);
                            thoiGian = reader.GetDateTime(1);
                        }
                    }

                    tran.Commit();
                    return new GiaoDichDTO
                    {
                        MaGD = maGD,
                        SoThe = soThe,
                        LoaiGiaoDich = "Chuyển khoản",
                        SoTien = soTien,
                        TaiKhoanNhan = soTkNhan,
                        ThoiGian = thoiGian,
                        NoiDung = noiDung,
                        TrangThaiGD = "Thành công"
                    };
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public List<GiaoDichDTO> LayLichSuTheoThe(string soThe)
        {
            string sql = @"SELECT MaGD, SoThe, LoaiGiaoDich, SoTien, TaiKhoanNhan, ThoiGian, NoiDung, TrangThaiGD
                           FROM GiaoDich
                           WHERE SoThe = @SoThe
                           ORDER BY ThoiGian DESC, MaGD DESC";

            DataTable dt = DatabaseHelper.ExecuteQuery(sql, new[] { new SqlParameter("@SoThe", soThe) });
            List<GiaoDichDTO> list = new List<GiaoDichDTO>();

            foreach (DataRow r in dt.Rows)
            {
                list.Add(new GiaoDichDTO
                {
                    MaGD = Convert.ToInt32(r["MaGD"]),
                    SoThe = r["SoThe"].ToString(),
                    LoaiGiaoDich = r["LoaiGiaoDich"].ToString(),
                    SoTien = Convert.ToDecimal(r["SoTien"]),
                    TaiKhoanNhan = r["TaiKhoanNhan"] == DBNull.Value ? "" : r["TaiKhoanNhan"].ToString(),
                    ThoiGian = Convert.ToDateTime(r["ThoiGian"]),
                    NoiDung = r["NoiDung"] == DBNull.Value ? "" : r["NoiDung"].ToString(),
                    TrangThaiGD = r["TrangThaiGD"].ToString()
                });
            }
            return list;
        }
    }
}