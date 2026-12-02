
using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using ATM_Simulation.DTO;

namespace ATM_Simulation.DAL
{
    public class GiaoDichDAL
    {
        public GiaoDichDTO ThucHienRutTien(
            string soThe, string soTaiKhoan, decimal soTien, string noiDung)
        {
            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (MySqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlTruTien = @"
                            UPDATE TaiKhoan
                            SET SoDu = SoDu - @SoTien
                            WHERE SoTaiKhoan = @SoTaiKhoan
                            AND SoDu >= @SoTien
                            AND TrangThai = 'Hoạt động'";

                        using (MySqlCommand cmdTru =
                            new MySqlCommand(sqlTruTien, conn, tran))
                        {
                            cmdTru.Parameters.AddWithValue("@SoTien", soTien);
                            cmdTru.Parameters.AddWithValue("@SoTaiKhoan", soTaiKhoan);

                            if (cmdTru.ExecuteNonQuery() == 0)
                                throw new Exception(
                                    "Số dư không đủ hoặc tài khoản không hoạt động.");
                        }

                        string sqlGD = @"
                            INSERT INTO GiaoDich
                            (SoThe, LoaiGiaoDich, SoTien, TaiKhoanNhan, NoiDung, TrangThaiGD)
                            VALUES
                            (@SoThe, 'Rút tiền', @SoTien, NULL, @NoiDung, 'Thành công')";

                        int maGD;
                        DateTime thoiGian;

                        using (MySqlCommand cmdGD =
                            new MySqlCommand(sqlGD, conn, tran))
                        {
                            cmdGD.Parameters.AddWithValue("@SoThe", soThe);
                            cmdGD.Parameters.AddWithValue("@SoTien", soTien);
                            cmdGD.Parameters.AddWithValue("@NoiDung", noiDung);

                            cmdGD.ExecuteNonQuery();
                            maGD = Convert.ToInt32(cmdGD.LastInsertedId);
                        }

                        using (MySqlCommand cmdTime = new MySqlCommand(
                            "SELECT ThoiGian FROM GiaoDich WHERE MaGD = @MaGD",
                            conn, tran))
                        {
                            cmdTime.Parameters.AddWithValue("@MaGD", maGD);
                            thoiGian = Convert.ToDateTime(cmdTime.ExecuteScalar());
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
        }

        public GiaoDichDTO ThucHienChuyenTien(
            string soThe, string soTkNguon, string soTkNhan,
            decimal soTien, string noiDung)
        {
            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (MySqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlTru = @"
                            UPDATE TaiKhoan
                            SET SoDu = SoDu - @SoTien
                            WHERE SoTaiKhoan = @SoTkNguon
                            AND SoDu >= @SoTien
                            AND TrangThai = 'Hoạt động'";

                        using (MySqlCommand cmdTru =
                            new MySqlCommand(sqlTru, conn, tran))
                        {
                            cmdTru.Parameters.AddWithValue("@SoTien", soTien);
                            cmdTru.Parameters.AddWithValue("@SoTkNguon", soTkNguon);

                            if (cmdTru.ExecuteNonQuery() == 0)
                                throw new Exception(
                                    "Số dư tài khoản nguồn không đủ hoặc tài khoản đã bị khóa.");
                        }

                        string sqlCong = @"
                            UPDATE TaiKhoan
                            SET SoDu = SoDu + @SoTien
                            WHERE SoTaiKhoan = @SoTkNhan
                            AND TrangThai = 'Hoạt động'";

                        using (MySqlCommand cmdCong =
                            new MySqlCommand(sqlCong, conn, tran))
                        {
                            cmdCong.Parameters.AddWithValue("@SoTien", soTien);
                            cmdCong.Parameters.AddWithValue("@SoTkNhan", soTkNhan);

                            if (cmdCong.ExecuteNonQuery() == 0)
                                throw new Exception(
                                    "Tài khoản nhận không tồn tại hoặc không hoạt động.");
                        }

                        string sqlGD = @"
                            INSERT INTO GiaoDich
                            (SoThe, LoaiGiaoDich, SoTien, TaiKhoanNhan, NoiDung, TrangThaiGD)
                            VALUES
                            (@SoThe, 'Chuyển khoản', @SoTien, @TaiKhoanNhan, @NoiDung, 'Thành công')";

                        int maGD;
                        DateTime thoiGian;

                        using (MySqlCommand cmdGD =
                            new MySqlCommand(sqlGD, conn, tran))
                        {
                            cmdGD.Parameters.AddWithValue("@SoThe", soThe);
                            cmdGD.Parameters.AddWithValue("@SoTien", soTien);
                            cmdGD.Parameters.AddWithValue("@TaiKhoanNhan", soTkNhan);
                            cmdGD.Parameters.AddWithValue("@NoiDung", noiDung);

                            cmdGD.ExecuteNonQuery();
                            maGD = Convert.ToInt32(cmdGD.LastInsertedId);
                        }

                        using (MySqlCommand cmdTime = new MySqlCommand(
                            "SELECT ThoiGian FROM GiaoDich WHERE MaGD = @MaGD",
                            conn, tran))
                        {
                            cmdTime.Parameters.AddWithValue("@MaGD", maGD);
                            thoiGian = Convert.ToDateTime(cmdTime.ExecuteScalar());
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
        }

        public List<GiaoDichDTO> LayLichSuTheoThe(string soThe)
        {
            string sql = @"
                SELECT MaGD, SoThe, LoaiGiaoDich, SoTien,
                       TaiKhoanNhan, ThoiGian, NoiDung, TrangThaiGD
                FROM GiaoDich
                WHERE SoThe = @SoThe
                ORDER BY ThoiGian DESC, MaGD DESC";

            DataTable dt = DatabaseHelper.ExecuteQuery(
                sql,
                new[] { new MySqlParameter("@SoThe", soThe) });

            List<GiaoDichDTO> list = new List<GiaoDichDTO>();

            foreach (DataRow r in dt.Rows)
            {
                list.Add(new GiaoDichDTO
                {
                    MaGD = Convert.ToInt32(r["MaGD"]),
                    SoThe = r["SoThe"].ToString(),
                    LoaiGiaoDich = r["LoaiGiaoDich"].ToString(),
                    SoTien = Convert.ToDecimal(r["SoTien"]),
                    TaiKhoanNhan = r["TaiKhoanNhan"] == DBNull.Value
                        ? ""
                        : r["TaiKhoanNhan"].ToString(),
                    ThoiGian = Convert.ToDateTime(r["ThoiGian"]),
                    NoiDung = r["NoiDung"] == DBNull.Value
                        ? ""
                        : r["NoiDung"].ToString(),
                    TrangThaiGD = r["TrangThaiGD"].ToString()
                });
            }

            return list;
        }
    }
}
