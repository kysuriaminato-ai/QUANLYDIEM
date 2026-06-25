using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLD_Models
{
    public interface IQLD_QuanLySinhVien
    {
        QLD_TaiKhoan KiemTraDangNhap(string u, string p);
        List<QLD_SinhVien> LayDanhSach();
        void NhapSinhVien(QLD_SinhVien sv);
        void SuaSinhVien(QLD_SinhVien sv);
        void XoaSinhVien(string maSV);
        List<QLD_SinhVien> TimKiem(string tuKhoa);
        List<QLD_SinhVien> LayDanhSachNamBa();
        List<QLD_SinhVien> SapXepTheoTen();
    }
}