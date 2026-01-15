using System;
using System.Data;
using MySql.Data.MySqlClient;               // Thay SqlClient bằng MySqlClient
using QLphongkham.Dto;
using QLphongkham.Model;                    // Để dùng ConnectToMySQL

namespace QLphongkham.Model
{
    public class ThuocMod
    {
        private ConnectToMySQL con = new ConnectToMySQL("localhost", "QLphongkham", "root", "duongchidung34@"); // Thay "" bằng mật khẩu nếu có
        private MySqlCommand cmd = new MySqlCommand();

        // Lấy tất cả thuốc
        public DataTable GetData()
        {
            DataTable dt = new DataTable();
            cmd.CommandText = "SELECT * FROM Thuoc";
            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi GetData Thuoc: " + ex.Message);
            }
            finally
            {
                con.CloseConn();
            }
            return dt;
        }

        // Thêm thuốc mới
        public bool AddData(ThuocDto thObj)
        {
            cmd.CommandText = @"
                INSERT INTO Thuoc 
                (MaThuoc, TenThuoc, DonVi, DonGia, NSX, HSD) 
                VALUES 
                (@MaThuoc, @TenThuoc, @DonVi, @DonGia, @NSX, @HSD)";

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@MaThuoc", thObj.MaThuoc);
            cmd.Parameters.AddWithValue("@TenThuoc", thObj.TenThuoc);
            cmd.Parameters.AddWithValue("@DonVi", thObj.DonVi);
            cmd.Parameters.AddWithValue("@DonGia", thObj.DonGia);
            cmd.Parameters.AddWithValue("@NSX", thObj.NSX.ToString("yyyy-MM-dd"));  // ✅ định dạng chuẩn
            cmd.Parameters.AddWithValue("@HSD", thObj.HSD.ToString("yyyy-MM-dd"));

            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi AddData Thuoc: " + ex.Message);
                return false;
            }

            finally
            {
                con.CloseConn();
            }

        }

        // Sửa thông tin thuốc
        public bool UpdData(ThuocDto thObj)
        {
            cmd.CommandText = @"
                UPDATE Thuoc 
                SET TenThuoc = @TenThuoc, 
                    DonVi = @DonVi, 
                    DonGia = @DonGia, 
                    NSX = @NSX, 
                    HSD = @HSD 
                WHERE MaThuoc = @MaThuoc";

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@MaThuoc", thObj.MaThuoc);
            cmd.Parameters.AddWithValue("@TenThuoc", thObj.TenThuoc);
            cmd.Parameters.AddWithValue("@DonVi", thObj.DonVi);
            cmd.Parameters.AddWithValue("@DonGia", thObj.DonGia);
            cmd.Parameters.AddWithValue("@NSX", thObj.NSX);
            cmd.Parameters.AddWithValue("@HSD", thObj.HSD);

            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi UpdData Thuoc: " + ex.Message);
                return false;
            }
            finally
            {
                con.CloseConn();
            }
        }

        // Xóa thuốc theo MaThuoc
        public bool DelData(string mathuoc)
        {
            cmd.CommandText = "DELETE FROM Thuoc WHERE MaThuoc = @MaThuoc";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@MaThuoc", mathuoc);

            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi DelData Thuoc: " + ex.Message);
                return false;
            }
            finally
            {
                con.CloseConn();
            }
        }
    }
}