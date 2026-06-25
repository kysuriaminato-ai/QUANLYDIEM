using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLD_Models
{
    public class QLD_SinhVienChinhQuy : QLD_SinhVien
    {
        public string NoiThucTap { get; set; }
        public QLD_SinhVienChinhQuy(string ma, string ten, List<QLD_MonHoc> ds, string noi) : base(ma, ten, ds) { NoiThucTap = noi; }
        public override string HienThiThongTin() => $"[SINH VIÊN CHÍNH QUY]\nNơi thực tập: {NoiThucTap}\n" + base.HienThiThongTin();
    }
}