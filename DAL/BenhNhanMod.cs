using System;
using System.Data;
using MySql.Data.MySqlClient;
using QLphongkham.Dto;
using QLphongkham.Model;

namespace QLphongkham.Model
{
    public class BenhNhanMod
    {
        private ConnectToMySQL con = new ConnectToMySQL("localhost", "QLphongkham", "root", "duongchidung34@"); // Thay mật khẩu nếu có
        private MySqlCommand cmd = new MySqlCommand();

        // Lấy tất cả bệnh nhân - ÉP TÊN CỘT VỀ CHỮ THƯỜNG ĐỂ BINDING ỔN ĐỊNH
        public DataTable GetData()
        {
            DataTable dt = new DataTable();
            cmd.CommandText = @"
                SELECT 
                    MaBN AS mabn,
                    HoTen AS hoten,
                    GioiTinh AS gioitinh,
                    NgaySinh AS ngaysinh,
                    DiaChi AS diachi,
                    SDT AS sdt
                FROM BenhNhan";

            cmd.Connection = con.GetConnection();
            try
            {
                con.OpenConn();
                MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi GetData BenhNhan: " + ex.Message);
            }
            finally
            {
                con.CloseConn();
            }
            return dt;
        }

        // Thêm bệnh nhân mới
        public bool AddData(BenhNhanDto bnObj)
        {
            cmd.CommandText = @"INSERT INTO BenhNhan
                                (MaBN, HoTen, GioiTinh, NgaySinh, DiaChi, SDT)
                                VALUES
                                (@MaBN, @HoTen, @GioiTinh, @NgaySinh, @DiaChi, @SDT)";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@MaBN", bnObj.MaBN);
            cmd.Parameters.AddWithValue("@HoTen", bnObj.HoTen);
            cmd.Parameters.AddWithValue("@GioiTinh", bnObj.GioiTinh);
            cmd.Parameters.AddWithValue("@NgaySinh", bnObj.NgaySinh);
            cmd.Parameters.AddWithValue("@DiaChi", bnObj.DiaChi);
            cmd.Parameters.AddWithValue("@SDT", bnObj.SDT);
            cmd.Connection = con.GetConnection();
            try
            {
                con.OpenConn();
                if (cmd.ExecuteNonQuery() > 0)
                    return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi AddData BenhNhan: " + ex.Message);
            }
            finally
            {
                con.CloseConn();
            }
            return false;
        }

        // Sửa bệnh nhân
        public bool UpdData(BenhNhanDto bnObj)
        {
            cmd.CommandText = @"UPDATE BenhNhan
                                SET HoTen = @HoTen,
                                    GioiTinh = @GioiTinh,
                                    NgaySinh = @NgaySinh,
                                    DiaChi = @DiaChi,
                                    SDT = @SDT
                                WHERE MaBN = @MaBN";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@MaBN", bnObj.MaBN);
            cmd.Parameters.AddWithValue("@HoTen", bnObj.HoTen);
            cmd.Parameters.AddWithValue("@GioiTinh", bnObj.GioiTinh);
            cmd.Parameters.AddWithValue("@NgaySinh", bnObj.NgaySinh);
            cmd.Parameters.AddWithValue("@DiaChi", bnObj.DiaChi);
            cmd.Parameters.AddWithValue("@SDT", bnObj.SDT);
            cmd.Connection = con.GetConnection();
            try
            {
                con.OpenConn();
                if (cmd.ExecuteNonQuery() > 0)
                    return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi UpdData BenhNhan: " + ex.Message);
            }
            finally
            {
                con.CloseConn();
            }
            return false;
        }

        // Xóa bệnh nhân
        public bool DelData(string mabn)
        {
            cmd.CommandText = "DELETE FROM BenhNhan WHERE MaBN = @MaBN";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@MaBN", mabn);
            cmd.Connection = con.GetConnection();
            try
            {
                con.OpenConn();
                if (cmd.ExecuteNonQuery() > 0)
                    return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi DelData BenhNhan: " + ex.Message);
            }
            finally
            {
                con.CloseConn();
            }
            return false;
        }
    }
}