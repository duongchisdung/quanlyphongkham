using QLphongkham.Control;
using System;
using System.Data;
using System.Windows.Forms;

namespace QLphongkham.view
{
    public partial class baocaodoanhthu : Form
    {
        HoaDonCtrl hdCtr = new HoaDonCtrl();

        public baocaodoanhthu()
        {
            InitializeComponent(); // luôn gọi trước
        }

        private void baocaodoanhthu_Load(object sender, EventArgs e)
        {
            // Khi form load, hiển thị toàn bộ hóa đơn
            LoadDoanhThu(); // gọi hàm hiển thị và tính tổng
        }

        private void LoadDoanhThu(int month = 0, int year = 0)
        {
            DataTable dt = hdCtr.GetData(); // lấy toàn bộ hóa đơn
            DataTable ketQua = dt.Clone();  // tạo bảng kết quả rỗng cùng cấu trúc

            decimal tongDoanhThu = 0;

            foreach (DataRow row in dt.Rows)
            {
                DateTime ngayBan = Convert.ToDateTime(row["NgayBan"]);
                decimal tien = Convert.ToDecimal(row["TienThuoc"]);

                if ((month == 0 || ngayBan.Month == month) &&
                    (year == 0 || ngayBan.Year == year))
                {
                    ketQua.ImportRow(row);
                    tongDoanhThu += tien;
                }
            }

            dgvDoanhThu.DataSource = ketQua;
            lblTongDoanhThu.Text = "Tổng doanh thu: " + tongDoanhThu.ToString("N0") + " VNĐ";
        }

        private void TinhTongDoanhThu()
        {
            decimal tong = 0;

            foreach (DataGridViewRow row in dgvDoanhThu.Rows)
            {
                if (!row.IsNewRow && row.Cells["TienThuoc"].Value != null)
                {
                    if (decimal.TryParse(row.Cells["TienThuoc"].Value.ToString(), out decimal tien))
                    {
                        tong += tien;
                    }
                }
            }

            lblTongDoanhThu.Text = "Tổng doanh thu: " + tong.ToString("N0") + " VNĐ";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Tính doanh thu theo tháng/năm hiện tại
            DateTime now = DateTime.Now;
            LoadDoanhThu(now.Month, now.Year);
        }

        private void lblTongDoanhThu_Click(object sender, EventArgs e)
        {

        }
    }
}
