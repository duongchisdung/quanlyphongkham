using MySql.Data.MySqlClient;
using QLphongkham.Dto;
using System;
using System.Data;

namespace QLphongkham.Model
{
    public class BacSiMod
    {
        private ConnectToMySQL con = new ConnectToMySQL("localhost", "QLphongkham", "root", "duongchidung34@");
        private MySqlCommand cmd = new MySqlCommand();

        public DataTable GetData()
        {
            DataTable dt = new DataTable();
            cmd.CommandText = "SELECT * FROM BacSi";
            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi GetData BacSi: " + ex.Message);
            }
            finally
            {
                con.CloseConn();
            }
            return dt;
        }

        public bool AddData(BacSiDto bs)
        {
            cmd.CommandText = "INSERT INTO BacSi VALUES (@ma, @ten, @gt, @ns, @sdt, @ck)";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@ma", bs.MaBS);
            cmd.Parameters.AddWithValue("@ten", bs.TenBS);
            cmd.Parameters.AddWithValue("@gt", bs.GioiTinh);
            cmd.Parameters.AddWithValue("@ns", bs.NgaySinh);
            cmd.Parameters.AddWithValue("@sdt", bs.SDT);
            cmd.Parameters.AddWithValue("@ck", bs.ChuyenKhoa);
            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                con.CloseConn();
            }
        }

        public bool UpdData(BacSiDto bs)
        {
            cmd.CommandText = "UPDATE BacSi SET TenBS=@ten, GioiTinh=@gt, NgaySinh=@ns, SDT=@sdt, ChuyenKhoa=@ck WHERE MaBS=@ma";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@ma", bs.MaBS);
            cmd.Parameters.AddWithValue("@ten", bs.TenBS);
            cmd.Parameters.AddWithValue("@gt", bs.GioiTinh);
            cmd.Parameters.AddWithValue("@ns", bs.NgaySinh);
            cmd.Parameters.AddWithValue("@sdt", bs.SDT);
            cmd.Parameters.AddWithValue("@ck", bs.ChuyenKhoa);
            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                con.CloseConn();
            }
        }

        public bool DelData(string maBS)
        {
            cmd.CommandText = "DELETE FROM BacSi WHERE MaBS=@ma";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@ma", maBS);
            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                con.CloseConn();
            }
        }
    }
}
