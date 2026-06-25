using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLD_Models;

namespace QLD_WinForms
{
    public partial class QLD_MainForm : Form
    {
        public QLD_MainForm(QLD_TaiKhoan user)
        {
            InitializeComponent();
            lblXinChao.Text = "👤 Xin chào:\n" + user.HoTen;
            OpenControl(new QLD_ucSinhVien());
        }

        private void OpenControl(UserControl uc)
        {
            pnlContent.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(uc);
        }

        private void btnQuanLy_Click(object sender, EventArgs e) => OpenControl(new QLD_ucSinhVien());
    }
}