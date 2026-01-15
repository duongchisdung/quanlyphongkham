using System;
using System.Data;
using System.Windows.Forms;
using QLphongkham.Control;

namespace QLphongkham.view
{
    public partial class tonkho : Form
    {
        TonKhoCtrl ctrl = new TonKhoCtrl();

        public tonkho()
        {
            InitializeComponent();
        }

        private void tonkho_Load(object sender, EventArgs e)
        {
            dgvTonKho.DataSource = ctrl.GetData();
            binding();
            DisEnl(false);
        }

        void binding()
        {
            txtMaThuoc.DataBindings.Clear();
            txtMaThuoc.DataBindings.Add("Text", dgvTonKho.DataSource, "MaThuoc");
            txtTenThuoc.DataBindings.Clear();
            txtTenThuoc.DataBindings.Add("Text", dgvTonKho.DataSource, "TenThuoc");
            txtDonVi.DataBindings.Clear();
            txtDonVi.DataBindings.Add("Text", dgvTonKho.DataSource, "DonVi");
            txtDonGia.DataBindings.Clear();
            txtDonGia.DataBindings.Add("Text", dgvTonKho.DataSource, "DonGia");
            txtSoLuongTon.DataBindings.Clear();
            txtSoLuongTon.DataBindings.Add("Text", dgvTonKho.DataSource, "SoLuongTon");
           
        }

        private void clearData()
        {
            txtMaThuoc.Text = "";
            txtTenThuoc.Text = "";
            txtDonVi.Text = "";
            txtDonGia.Text = "";
            txtSoLuongTon.Text = "";
           
        }

        private void DisEnl(bool e)
        {
            
            btnEdit.Enabled = !e;
            
            btnSave.Enabled = e;
            btnCancel.Enabled = e;
            txtMaThuoc.Enabled = e;
            txtTenThuoc.Enabled = e;
            txtDonVi.Enabled = e;
            txtDonGia.Enabled = e;
            txtSoLuongTon.Enabled = e;
            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            clearData();
            DisEnl(true);
            txtMaThuoc.Enabled = false; // không cho nhập mã ở tồn kho
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            DisEnl(true);
            txtMaThuoc.Enabled = false; // không cho sửa mã thuốc
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Xóa thuốc khỏi tồn kho cần thực hiện ở form Thuốc, vì TonKho chỉ quản lý số lượng.");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtSoLuongTon.Text.Trim(), out int sl))
            {
                string ma = txtMaThuoc.Text.Trim();
                if (ctrl.UpdateSoLuong(ma, sl))
                    MessageBox.Show("Cập nhật số lượng tồn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Cập nhật không thành công!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Số lượng tồn phải là số nguyên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            tonkho_Load(sender, e);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn chắc chắn muốn hủy thao tác đang làm?", "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
                tonkho_Load(sender, e);
        }

        private void dgvTonKho_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // có thể dùng để chọn dòng hiển thị chi tiết
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
