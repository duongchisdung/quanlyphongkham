using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLphongkham.view;

namespace QLphongkham
{
    public partial class qlpk : Form
    {
        public qlpk()
        {
            InitializeComponent();
        }
        public void SetRole(string role)
        {
            if (role == "User")
            {
                bacsi.Enabled = false;
                // hoadon.Enabled = false;
                bÁOCÁOToolStripMenuItem.Enabled = false;
                // toathuoc.Enabled = false;
                thuoctonkho.Enabled = false;
            }
        }


        private void home_Click(object sender, EventArgs e)
        {
            
        }

        private void benhnhan_Click(object sender, EventArgs e)
        {
            thongtinbenhnhan f = new view.thongtinbenhnhan();
            f.Show();
        }

        private void phieukham_Click(object sender, EventArgs e)
        {
            phieukham f = new view.phieukham();
            f.Show();
        }

        private void thuoc_Click(object sender, EventArgs e)
        {
            thuoc f = new view.thuoc();
            f.Show();
        }

        private void toathuoc_Click(object sender, EventArgs e)
        {
            laptoathuoc f = new view.laptoathuoc();
            f.Show();
        }

        private void hoadon_Click(object sender, EventArgs e)
        {
            hoadon f = new view.hoadon();
            f.Show();
        }

        private void doanhthu_Click(object sender, EventArgs e)
        {

        }

        private void qlpk_Load(object sender, EventArgs e)
        {

        }

        private void thuoctonkho_Click(object sender, EventArgs e)
        {
            tonkho f = new view.tonkho();
            f.Show();
        }

        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void bÁOCÁOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            baocaodoanhthu f = new view.baocaodoanhthu();
            f.Show();
        }

        private void bacsi_Click(object sender, EventArgs e)
        {
            bacsi f = new view.bacsi();
            f.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
