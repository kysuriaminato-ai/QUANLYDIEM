using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLD_Models
{
    public class QLD_SinhVienQuocTe : QLD_SinhVien
    {
        public string QuocGia { get; set; }
        public QLD_SinhVienQuocTe(string ma, string ten, List<QLD_MonHoc> ds, string qg) : base(ma, ten, ds) { QuocGia = qg; }
        public override string HienThiThongTin() => $"[SINH VIÊN QUỐC TẾ]\nQuốc gia: {QuocGia}\n" + base.HienThiThongTin();
    }
}
