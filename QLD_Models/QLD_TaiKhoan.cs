using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLD_Models
{
    public class QLD_TaiKhoan
    {
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string HoTen { get; set; }
        public string Quyen { get; set; }

        public QLD_TaiKhoan(string ten, string mk, string hoTen, string quyen)
        {
            TenDangNhap = ten; MatKhau = mk; HoTen = hoTen; Quyen = quyen;
        }
    }
}
