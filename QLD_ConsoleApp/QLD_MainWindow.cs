using QLD_Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terminal.Gui;

namespace QLD_ConsoleApp
{
    public class QLD_MainWindow
    {
        private IQLD_QuanLySinhVien _db;
        private QLD_TaiKhoan _user;
        private TableView _tableView;

        public QLD_MainWindow(QLD_TaiKhoan user, IQLD_QuanLySinhVien db)
        {
            _user = user;
            _db = db;
        }

        public void Run()
        {
            var top = new Toplevel() { ColorScheme = QLD_ThemeManager.HackerScheme };
            var win = new Window($"BẢNG ĐIỀU KHIỂN - Xin chào: {_user.HoTen}") { X = 0, Y = 0, Width = Dim.Fill(), Height = Dim.Fill() };

            var leftPane = new FrameView("Chức năng") { X = 0, Y = 0, Width = Dim.Percent(25), Height = Dim.Fill() };
            var rightPane = new FrameView("Danh sách Sinh Viên") { X = Pos.Right(leftPane), Y = 0, Width = Dim.Fill(), Height = Dim.Fill() };

            var menuList = new ListView(new[] {
                "1. Xem tất cả SV",
                "2. Sắp xếp theo Tên",
                "3. Lọc SV Năm 3 (>=85 TC)",
                "4. Xem Chi tiết (ĐA HÌNH)",
                "0. Đăng xuất"
            })
            { X = 0, Y = 0, Width = Dim.Fill(), Height = Dim.Fill() };

            // Bắt sự kiện khi người dùng Enter vào Menu bên trái
            menuList.OpenSelectedItem += (e) => {
                if (e.Item == 0) RefreshData(_db.LayDanhSach());
                if (e.Item == 1) RefreshData(_db.SapXepTheoTen());
                if (e.Item == 2) RefreshData(_db.LayDanhSachNamBa());
                if (e.Item == 3) HienThiChiTietMonHoc();
                if (e.Item == 4) Application.RequestStop(); // Thoát ra màn hình Đăng nhập
            };

            // Bảng hiển thị dữ liệu
            _tableView = new TableView() { X = 0, Y = 0, Width = Dim.Fill(), Height = Dim.Fill(), FullRowSelect = true };

            leftPane.Add(menuList);
            rightPane.Add(_tableView);
            win.Add(leftPane, rightPane);
            top.Add(win);

            RefreshData(_db.LayDanhSach()); // Load dữ liệu lần đầu
            Application.Run(top);
        }

        private void RefreshData(List<QLD_SinhVien> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Mã SV"); dt.Columns.Add("Họ Tên"); dt.Columns.Add("Hệ ĐT"); dt.Columns.Add("Tổng TC"); dt.Columns.Add("Điểm TB");

            foreach (var s in list)
                dt.Rows.Add(s.MaSV, s.HoTen, s is QLD_SinhVienChinhQuy ? "Chính Quy" : "Quốc Tế", s.TinhTongTinChi(), s.TinhDiemTrungBinh().ToString("F2"));

            _tableView.Table = dt;
            _tableView.Update();
        }

        private void HienThiChiTietMonHoc()
        {
            if (_tableView.SelectedRow < 0)
            {
                MessageBox.ErrorQuery("Thông báo", "Vui lòng dùng phím TAB sang phải và chọn 1 Sinh viên!", "OK");
                return;
            }

            string ma = _tableView.Table.Rows[_tableView.SelectedRow][0].ToString();
            var sv = _db.LayDanhSach().FirstOrDefault(x => x.MaSV == ma);

            if (sv != null)
            {
                // GỌI HÀM ĐA HÌNH OOP
                // Trình biên dịch tự động nhận diện đây là SV Chính quy hay Quốc tế để gọi hàm HienThiThongTin() tương ứng
                MessageBox.Query("Thông tin Đa hình", sv.HienThiThongTin(), "Đóng");
            }
        }
    }
}