using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terminal.Gui;
using QLD_Models;

namespace QLD_ConsoleApp
{
    public class QLD_LoginDialog : Dialog
    {
        public QLD_TaiKhoan AuthenticatedUser { get; private set; } = null;

        public QLD_LoginDialog(IQLD_QuanLySinhVien db) : base("HỆ THỐNG QUẢN LÝ ĐIỂM MIEDU - ĐĂNG NHẬP", 65, 12)
        {
            this.ColorScheme = QLD_ThemeManager.HackerScheme;

            var txtUser = new TextField("") { X = 18, Y = 2, Width = 30, ColorScheme = QLD_ThemeManager.InputScheme };
            var txtPass = new TextField("") { X = 18, Y = 4, Width = 30, Secret = true, ColorScheme = QLD_ThemeManager.InputScheme };

            var btnLogin = new Button("Đăng nhập") { X = 15, Y = 7, IsDefault = true };
            var btnExit = new Button("Thoát") { X = Pos.Right(btnLogin) + 5, Y = 7 };

            btnLogin.Clicked += () => {
                var user = db.KiemTraDangNhap(txtUser.Text.ToString(), txtPass.Text.ToString());
                if (user != null)
                {
                    AuthenticatedUser = user;
                    Application.RequestStop(); // Đóng form đăng nhập
                }
                else MessageBox.ErrorQuery("Lỗi", "Sai tài khoản hoặc mật khẩu!", "OK");
            };
            btnExit.Clicked += () => Application.RequestStop();

            this.Add(new Label("Tài khoản:") { X = 5, Y = 2 }, txtUser, new Label("Mật khẩu:") { X = 5, Y = 4 }, txtPass, btnLogin, btnExit);
        }
    }
}
