using QLphongkham.Control;
using QLphongkham.Dto;
using System;
using System.Data;
using System.Reflection;
using System.Windows.Forms;

namespace QLphongkham.view
{
    public partial class bacsi : Form
    {
        BacSiCtrl ctrl = new BacSiCtrl();
        private int flagLuu = 0;

        public bacsi()
        {
            InitializeComponent();
        }

        private void bacsi_Load(object sender, EventArgs e)
        {
            dgvBacSi.DataSource = ctrl.GetData();
            binding();
            DisEnl(false);
        }

        void binding()
        {
            txtMaBS.DataBindings.Clear();
            txtMaBS.DataBindings.Add("Text", dgvBacSi.DataSource, "MaBS");
            txtTenBS.DataBindings.Clear();
            txtTenBS.DataBindings.Add("Text", dgvBacSi.DataSource, "TenBS");
            txtGioiTinh.DataBindings.Clear();
            txtGioiTinh.DataBindings.Add("Text", dgvBacSi.DataSource, "GioiTinh");
            dtNgaySinh.DataBindings.Clear();
            dtNgaySinh.DataBindings.Add("Text", dgvBacSi.DataSource, "NgaySinh");
            txtSDT.DataBindings.Clear();
            txtSDT.DataBindings.Add("Text", dgvBacSi.DataSource, "SDT");
            txtChuyenKhoa.DataBindings.Clear();
            txtChuyenKhoa.DataBindings.Add("Text", dgvBacSi.DataSource, "ChuyenKhoa");
        }

        private void clearData()
        {
            txtMaBS.Text = "";
            txtTenBS.Text = "";
            txtGioiTinh.Text = "";
            dtNgaySinh.Value = DateTime.Now.Date;
            txtSDT.Text = "";
            txtChuyenKhoa.Text = "";
        }

        private void addData(BacSiDto bs)
        {
            bs.MaBS = txtMaBS.Text.Trim();
            bs.TenBS = txtTenBS.Text.Trim();
            bs.GioiTinh = txtGioiTinh.Text.Trim();
            bs.NgaySinh = dtNgaySinh.Value;
            bs.SDT = txtSDT.Text.Trim();
            bs.ChuyenKhoa = txtChuyenKhoa.Text.Trim();
        }

        private void DisEnl(bool e)
        {
            btnAdd.Enabled = !e;
            btnEdit.Enabled = !e;
            btnDel.Enabled = !e;
            btnSave.Enabled = e;
            btnCancel.Enabled = e;
            txtMaBS.Enabled = e;
            txtTenBS.Enabled = e;
            txtGioiTinh.Enabled = e;
            dtNgaySinh.Enabled = e;
            txtSDT.Enabled = e;
            txtChuyenKhoa.Enabled = e;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            flagLuu = 0;
            clearData();
            DisEnl(true);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            flagLuu = 1;
            DisEnl(true);
            txtMaBS.Enabled = false; // không cho sửa mã bác sĩ
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn chắc chắn muốn xóa bác sĩ này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                if (ctrl.DelData(txtMaBS.Text.Trim()))
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Xóa không thành công!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            bacsi_Load(sender, e);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            BacSiDto bs = new BacSiDto();
            addData(bs);

            if (flagLuu == 0)
            {
                if (ctrl.AddData(bs))
                    MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Thêm không thành công!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (ctrl.UpdData(bs))
                    MessageBox.Show("Sửa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Sửa không thành công!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            bacsi_Load(sender, e);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn chắc chắn muốn hủy thao tác đang làm?", "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
                bacsi_Load(sender, e);
        }

        private void txtMaBS_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSDT_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}