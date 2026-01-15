using System;
using System.Data;
using MySql.Data.MySqlClient;               // Thay SqlClient bằng MySqlClient
using QLphongkham.Dto;
using QLphongkham.Model;                    // Để dùng ConnectToMySQL

namespace QLphongkham.Model
{
    public class PhieuKhamMod
    {
        private ConnectToMySQL con = new ConnectToMySQL("localhost", "QLphongkham", "root", "duongchidung34@"); // Thay "" bằng mật khẩu nếu có
        private MySqlCommand cmd = new MySqlCommand();

        // Lấy danh sách phiếu khám kèm tên bệnh nhân
        public DataTable GetData()
        {
            DataTable dt = new DataTable();
            cmd.CommandText = @"
                SELECT 
                    pk.MaPK, 
                    pk.MaBN, 
                    pk.STT, 
                    pk.NgayKham, 
                    pk.TrieuChung, 
                    pk.ChuanDoan, 
                    bn.HoTen 
                FROM PhieuKham pk
                INNER JOIN BenhNhan bn ON pk.MaBN = bn.MaBN";

            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi GetData PhieuKham: " + ex.Message);
            }
            finally
            {
                con.CloseConn();
            }
            return dt;
        }

        // Thêm phiếu khám mới
        public bool AddData(PhieuKhamDto pkObj)
        {
            cmd.CommandText = @"
                INSERT INTO PhieuKham 
                (MaPK, MaBN, NgayKham, STT, TrieuChung, ChuanDoan) 
                VALUES 
                (@MaPK, @MaBN, @NgayKham, @STT, @TrieuChung, @ChuanDoan)";

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@MaPK", pkObj.MaPK);
            cmd.Parameters.AddWithValue("@MaBN", pkObj.MaBN);
            cmd.Parameters.AddWithValue("@NgayKham", pkObj.NgayKham); // DateTime hoặc string YYYY-MM-DD
            cmd.Parameters.AddWithValue("@STT", pkObj.STT);
            cmd.Parameters.AddWithValue("@TrieuChung", pkObj.TrieuChung);
            cmd.Parameters.AddWithValue("@ChuanDoan", pkObj.ChuanDoan);

            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi AddData PhieuKham: " + ex.Message);
                return false;
            }
            finally
            {
                con.CloseConn();
            }
        }

        // Sửa phiếu khám
        public bool UpdData(PhieuKhamDto pkObj)
        {
            cmd.CommandText = @"
                UPDATE PhieuKham 
                SET NgayKham = @NgayKham, 
                    STT = @STT, 
                    TrieuChung = @TrieuChung, 
                    ChuanDoan = @ChuanDoan 
                WHERE MaPK = @MaPK";

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@MaPK", pkObj.MaPK);
            cmd.Parameters.AddWithValue("@NgayKham", pkObj.NgayKham);
            cmd.Parameters.AddWithValue("@STT", pkObj.STT);
            cmd.Parameters.AddWithValue("@TrieuChung", pkObj.TrieuChung);
            cmd.Parameters.AddWithValue("@ChuanDoan", pkObj.ChuanDoan);

            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi UpdData PhieuKham: " + ex.Message);
                return false;
            }
            finally
            {
                con.CloseConn();
            }
        }

        // Xóa phiếu khám theo MaPK
        public bool DelData(string mapk)
        {
            cmd.CommandText = "DELETE FROM PhieuKham WHERE MaPK = @MaPK";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@MaPK", mapk);

            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi DelData PhieuKham: " + ex.Message);
                return false;
            }
            finally
            {
                con.CloseConn();
            }
        }
    }
}