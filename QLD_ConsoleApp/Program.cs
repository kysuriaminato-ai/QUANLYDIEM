using Terminal.Gui;
using QLD_Models; // Gọi tầng Models để xài Interface CSDL

namespace QLD_ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Application.Init();
            QLD_ThemeManager.Initialize(); // Khởi tạo màu

            // Tính Trừu Tượng: Khởi tạo Database thông qua Interface
            IQLD_QuanLySinhVien db = new QLD_DatabaseHelper();

            while (true)
            {
                var loginDialog = new QLD_LoginDialog(db);
                Application.Run(loginDialog);

                // Nếu bấm nút Thoát ở Login thì dừng chương trình
                if (loginDialog.AuthenticatedUser == null) break;

                // Nếu đăng nhập thành công thì mở Màn hình chính
                var mainWindow = new QLD_MainWindow(loginDialog.AuthenticatedUser, db);
                mainWindow.Run();
            }
            Application.Shutdown();
        }
    }
}