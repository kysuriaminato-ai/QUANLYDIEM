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
    public partial class QLD_LoginForm : Form
    {
        IQLD_QuanLySinhVien db = new QLD_DatabaseHelper();

        public QLD_LoginForm() { InitializeComponent(); }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            QLD_TaiKhoan user = db.KiemTraDangNhap(txtUser.Text, txtPass.Text);
            if (user != null)
            {
                this.Hide();
                QLD_MainForm main = new QLD_MainForm(user);
                main.Closed += (s, args) => this.Close();
                main.Show();
            }
            else MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
