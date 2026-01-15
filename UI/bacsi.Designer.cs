using System;
using System.Drawing;
using System.Windows.Forms;

namespace QLphongkham.view
{
    partial class bacsi
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblMaBS;
        private System.Windows.Forms.Label lblTenBS;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.Label lblChuyenKhoa;

        private System.Windows.Forms.TextBox txtMaBS;
        private System.Windows.Forms.TextBox txtTenBS;
        private System.Windows.Forms.TextBox txtGioiTinh;
        private System.Windows.Forms.DateTimePicker dtNgaySinh;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.TextBox txtChuyenKhoa;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDel;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        private System.Windows.Forms.DataGridView dgvBacSi;
        private System.Windows.Forms.GroupBox groupBoxThongTin;
        private System.Windows.Forms.GroupBox groupBoxDanhSach;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupBoxThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaBS = new System.Windows.Forms.Label();
            this.txtMaBS = new System.Windows.Forms.TextBox();
            this.lblTenBS = new System.Windows.Forms.Label();
            this.txtTenBS = new System.Windows.Forms.TextBox();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.txtGioiTinh = new System.Windows.Forms.TextBox();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.dtNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblChuyenKhoa = new System.Windows.Forms.Label();
            this.txtChuyenKhoa = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.groupBoxDanhSach = new System.Windows.Forms.GroupBox();
            this.dgvBacSi = new System.Windows.Forms.DataGridView();
            this.lblquanlybacsi = new System.Windows.Forms.Label();
            this.groupBoxThongTin.SuspendLayout();
            this.groupBoxDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBacSi)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxThongTin
            // 
            this.groupBoxThongTin.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBoxThongTin.Controls.Add(this.lblMaBS);
            this.groupBoxThongTin.Controls.Add(this.txtMaBS);
            this.groupBoxThongTin.Controls.Add(this.lblTenBS);
            this.groupBoxThongTin.Controls.Add(this.txtTenBS);
            this.groupBoxThongTin.Controls.Add(this.lblGioiTinh);
            this.groupBoxThongTin.Controls.Add(this.txtGioiTinh);
            this.groupBoxThongTin.Controls.Add(this.lblNgaySinh);
            this.groupBoxThongTin.Controls.Add(this.dtNgaySinh);
            this.groupBoxThongTin.Controls.Add(this.lblSDT);
            this.groupBoxThongTin.Controls.Add(this.txtSDT);
            this.groupBoxThongTin.Controls.Add(this.lblChuyenKhoa);
            this.groupBoxThongTin.Controls.Add(this.txtChuyenKhoa);
            this.groupBoxThongTin.Controls.Add(this.btnAdd);
            this.groupBoxThongTin.Controls.Add(this.btnEdit);
            this.groupBoxThongTin.Controls.Add(this.btnDel);
            this.groupBoxThongTin.Controls.Add(this.btnSave);
            this.groupBoxThongTin.Controls.Add(this.btnCancel);
            this.groupBoxThongTin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBoxThongTin.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.groupBoxThongTin.Location = new System.Drawing.Point(20, 66);
            this.groupBoxThongTin.Name = "groupBoxThongTin";
            this.groupBoxThongTin.Size = new System.Drawing.Size(980, 200);
            this.groupBoxThongTin.TabIndex = 0;
            this.groupBoxThongTin.TabStop = false;
            this.groupBoxThongTin.Text = "Thông tin bác sĩ";
            // 
            // lblMaBS
            // 
            this.lblMaBS.Location = new System.Drawing.Point(30, 35);
            this.lblMaBS.Name = "lblMaBS";
            this.lblMaBS.Size = new System.Drawing.Size(100, 23);
            this.lblMaBS.TabIndex = 0;
            this.lblMaBS.Text = "Mã BS:";
            // 
            // txtMaBS
            // 
            this.txtMaBS.Location = new System.Drawing.Point(130, 32);
            this.txtMaBS.Name = "txtMaBS";
            this.txtMaBS.Size = new System.Drawing.Size(176, 30);
            this.txtMaBS.TabIndex = 1;
            this.txtMaBS.TextChanged += new System.EventHandler(this.txtMaBS_TextChanged);
            // 
            // lblTenBS
            // 
            this.lblTenBS.Location = new System.Drawing.Point(30, 70);
            this.lblTenBS.Name = "lblTenBS";
            this.lblTenBS.Size = new System.Drawing.Size(100, 23);
            this.lblTenBS.TabIndex = 2;
            this.lblTenBS.Text = "Tên BS:";
            // 
            // txtTenBS
            // 
            this.txtTenBS.Location = new System.Drawing.Point(130, 67);
            this.txtTenBS.Name = "txtTenBS";
            this.txtTenBS.Size = new System.Drawing.Size(176, 30);
            this.txtTenBS.TabIndex = 3;
            // 
            // lblGioiTinh
            // 
            this.lblGioiTinh.Location = new System.Drawing.Point(30, 105);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Size = new System.Drawing.Size(100, 23);
            this.lblGioiTinh.TabIndex = 4;
            this.lblGioiTinh.Text = "Giới Tính:";
            // 
            // txtGioiTinh
            // 
            this.txtGioiTinh.Location = new System.Drawing.Point(130, 102);
            this.txtGioiTinh.Name = "txtGioiTinh";
            this.txtGioiTinh.Size = new System.Drawing.Size(176, 30);
            this.txtGioiTinh.TabIndex = 5;
            // 
            // lblNgaySinh
            // 
            this.lblNgaySinh.Location = new System.Drawing.Point(30, 140);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Size = new System.Drawing.Size(100, 23);
            this.lblNgaySinh.TabIndex = 6;
            this.lblNgaySinh.Text = "Ngày Sinh:";
            // 
            // dtNgaySinh
            // 
            this.dtNgaySinh.Location = new System.Drawing.Point(130, 137);
            this.dtNgaySinh.Name = "dtNgaySinh";
            this.dtNgaySinh.Size = new System.Drawing.Size(294, 30);
            this.dtNgaySinh.TabIndex = 7;
            // 
            // lblSDT
            // 
            this.lblSDT.Location = new System.Drawing.Point(466, 35);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(131, 23);
            this.lblSDT.TabIndex = 8;
            this.lblSDT.Text = "Số Điện Thoại:";
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(624, 28);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(199, 30);
            this.txtSDT.TabIndex = 9;
            this.txtSDT.TextChanged += new System.EventHandler(this.txtSDT_TextChanged);
            // 
            // lblChuyenKhoa
            // 
            this.lblChuyenKhoa.Location = new System.Drawing.Point(475, 70);
            this.lblChuyenKhoa.Name = "lblChuyenKhoa";
            this.lblChuyenKhoa.Size = new System.Drawing.Size(122, 23);
            this.lblChuyenKhoa.TabIndex = 10;
            this.lblChuyenKhoa.Text = "Chuyên Khoa:";
            // 
            // txtChuyenKhoa
            // 
            this.txtChuyenKhoa.Location = new System.Drawing.Point(624, 67);
            this.txtChuyenKhoa.Name = "txtChuyenKhoa";
            this.txtChuyenKhoa.Size = new System.Drawing.Size(199, 30);
            this.txtChuyenKhoa.TabIndex = 11;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(436, 120);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 43);
            this.btnAdd.TabIndex = 12;
            this.btnAdd.Text = "Thêm";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(540, 120);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 43);
            this.btnEdit.TabIndex = 13;
            this.btnEdit.Text = "Sửa";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDel
            // 
            this.btnDel.Location = new System.Drawing.Point(645, 120);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(75, 43);
            this.btnDel.TabIndex = 14;
            this.btnDel.Text = "Xóa";
            this.btnDel.Click += new System.EventHandler(this.btnDel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(748, 120);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 43);
            this.btnSave.TabIndex = 15;
            this.btnSave.Text = "Lưu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(851, 120);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 43);
            this.btnCancel.TabIndex = 16;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // groupBoxDanhSach
            // 
            this.groupBoxDanhSach.Controls.Add(this.dgvBacSi);
            this.groupBoxDanhSach.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBoxDanhSach.ForeColor = System.Drawing.SystemColors.Highlight;
            this.groupBoxDanhSach.Location = new System.Drawing.Point(20, 272);
            this.groupBoxDanhSach.Name = "groupBoxDanhSach";
            this.groupBoxDanhSach.Size = new System.Drawing.Size(980, 227);
            this.groupBoxDanhSach.TabIndex = 1;
            this.groupBoxDanhSach.TabStop = false;
            this.groupBoxDanhSach.Text = "Danh sách bác sĩ";
            // 
            // dgvBacSi
            // 
            this.dgvBacSi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBacSi.BackgroundColor = System.Drawing.Color.DarkGray;
            this.dgvBacSi.ColumnHeadersHeight = 29;
            this.dgvBacSi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBacSi.Location = new System.Drawing.Point(3, 26);
            this.dgvBacSi.Name = "dgvBacSi";
            this.dgvBacSi.RowHeadersWidth = 51;
            this.dgvBacSi.Size = new System.Drawing.Size(974, 198);
            this.dgvBacSi.TabIndex = 0;
            // 
            // lblquanlybacsi
            // 
            this.lblquanlybacsi.AutoSize = true;
            this.lblquanlybacsi.Font = new System.Drawing.Font("Segoe UI", 20F);
            this.lblquanlybacsi.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lblquanlybacsi.Location = new System.Drawing.Point(399, 9);
            this.lblquanlybacsi.Name = "lblquanlybacsi";
            this.lblquanlybacsi.Size = new System.Drawing.Size(236, 46);
            this.lblquanlybacsi.TabIndex = 2;
            this.lblquanlybacsi.Text = "Quản Lý Bác Sĩ";
            this.lblquanlybacsi.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblquanlybacsi.Click += new System.EventHandler(this.label1_Click);
            // 
            // bacsi
            // 
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1026, 500);
            this.Controls.Add(this.lblquanlybacsi);
            this.Controls.Add(this.groupBoxThongTin);
            this.Controls.Add(this.groupBoxDanhSach);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "bacsi";
            this.Text = "QUẢN LÝ BÁC SĨ";
            this.Load += new System.EventHandler(this.bacsi_Load);
            this.groupBoxThongTin.ResumeLayout(false);
            this.groupBoxThongTin.PerformLayout();
            this.groupBoxDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBacSi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Label lblquanlybacsi;
    }
}
