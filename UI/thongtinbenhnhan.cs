using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLphongkham.Control;
using QLphongkham.Dto;

namespace QLphongkham.view
{
    public partial class thongtinbenhnhan : Form
    {
        BenhNhanCtrl BNCtr = new BenhNhanCtrl();
        private int flagLuu = 0;

        // === DÒNG QUAN TRỌNG NHẤT: Khai báo và khởi tạo BindingSource bằng code ===
        private BindingSource bnBindingSource = new BindingSource();

        public thongtinbenhnhan()
        {
            InitializeComponent();
        }

        private void thongtinbenhnhan_Load(object sender, EventArgs e)
        {
            DataTable dtDS = BNCtr.GetData();

            // Gán dữ liệu vào BindingSource
            bnBindingSource.DataSource = dtDS;

            // Gán BindingSource cho DataGridView
            dgvListBN.DataSource = bnBindingSource;

            // Binding các control
            binding();

           
        }

       void binding()
{
    txtHoten.DataBindings.Clear();
    txtMabn.DataBindings.Clear();
    cmbGioitinh.DataBindings.Clear();
    txtDiachi.DataBindings.Clear();
    txtSdt.DataBindings.Clear();
    dateNgaysinh.DataBindings.Clear();

    // CHỮ THƯỜNG - ĐÚNG 100% VỚI DATATABLE TỪ MYSQL CONNECTOR
    txtHoten.DataBindings.Add("Text", bnBindingSource, "hoten");
    txtMabn.DataBindings.Add("Text", bnBindingSource, "mabn");
    cmbGioitinh.DataBindings.Add("Text", bnBindingSource, "gioitinh");
    txtDiachi.DataBindings.Add("Text", bnBindingSource, "diachi");
    txtSdt.DataBindings.Add("Text", bnBindingSource, "sdt");
    dateNgaysinh.DataBindings.Add("Value", bnBindingSource, "ngaysinh");
}
        private void loadCMB()
        {
            cmbGioitinh.Items.Clear();
            cmbGioitinh.Items.Add("Nam");
            cmbGioitinh.Items.Add("Nữ");
            cmbGioitinh.SelectedIndex = 0;
        }

        private void clearData()
        {
            txtMabn.Text = "";
            txtHoten.Text = "";
            txtDiachi.Text = "";
            txtSdt.Text = "";
            dateNgaysinh.Value = DateTime.Now.Date;
            loadCMB();
        }

        private void addData(BenhNhanDto bn)
        {
            bn.MaBN = txtMabn.Text.Trim();
            bn.GioiTinh = cmbGioitinh.SelectedIndex == 0 ? "Nam" : "Nữ";
            bn.DiaChi = txtDiachi.Text.Trim();
            bn.SDT = txtSdt.Text.Trim();
            bn.HoTen = txtHoten.Text.Trim();
            bn.NgaySinh = dateNgaysinh.Value.ToString("yyyy-MM-dd");
        }

        private void DisEnl(bool e)
        {
            btnAdd.Enabled = !e;
            btntEdit.Enabled = !e;
            btnDel.Enabled = !e;
            btnSave.Enabled = e;
            btnCancel.Enabled = e;
            txtMabn.Enabled = e;
            txtHoten.Enabled = e;
            txtDiachi.Enabled = e;
            txtSdt.Enabled = e;
            cmbGioitinh.Enabled = e;
            dateNgaysinh.Enabled = e;
        }

        private void disTxtMabn(bool e)
        {
            btnAdd.Enabled = !e;
            btntEdit.Enabled = !e;
            btnDel.Enabled = !e;
            btnSave.Enabled = e;
            btnCancel.Enabled = e;
            txtMabn.Enabled = !e; // Không cho sửa mã BN khi edit
            txtHoten.Enabled = e;
            txtDiachi.Enabled = e;
            txtSdt.Enabled = e;
            cmbGioitinh.Enabled = e;
            dateNgaysinh.Enabled = e;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            flagLuu = 0;
            clearData();
            DisEnl(true);
            bnBindingSource.AddNew(); // Tạo dòng trống mới trên grid
        }

        private void btntEdit_Click(object sender, EventArgs e)
        {
            flagLuu = 1;
            disTxtMabn(true);
            loadCMB();
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMabn.Text.Trim()))
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = MessageBox.Show("Bạn chắc chắn muốn xóa bệnh nhân này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                if (BNCtr.DelData(txtMabn.Text.Trim()))
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    bnBindingSource.RemoveCurrent();
                }
                else
                {
                    MessageBox.Show("Xóa không thành công!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                thongtinbenhnhan_Load(sender, e);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            BenhNhanDto bnObj = new BenhNhanDto();
            addData(bnObj);

            bool success = flagLuu == 0 ? BNCtr.AddData(bnObj) : BNCtr.UpdData(bnObj);

            MessageBox.Show(success ? (flagLuu == 0 ? "Thêm thành công!" : "Sửa thành công!")
                                   : (flagLuu == 0 ? "Thêm không thành công!" : "Sửa không thành công!"),
                            success ? "Thông báo" : "Lỗi",
                            MessageBoxButtons.OK,
                            success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

            if (success)
            {
                bnBindingSource.EndEdit();
            }

            thongtinbenhnhan_Load(sender, e);
            DisEnl(false);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn chắc chắn muốn hủy thao tác đang làm?", "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                bnBindingSource.CancelEdit();
                thongtinbenhnhan_Load(sender, e);
            }
        }

        private void txtSdt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && !Char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Các event trống (giữ nguyên)
        private void cmbSex_Enter(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void txtMabn_TextChanged(object sender, EventArgs e) { }
        private void txtDiachi_TextChanged(object sender, EventArgs e) { }
        private void txtHoten_TextChanged(object sender, EventArgs e) { }
        private void dgvListBN_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}