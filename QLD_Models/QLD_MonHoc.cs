using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLD_Models
{
    public class QLD_MonHoc
    {
        public string TenMon { get; set; }
        public int SoTinChi { get; set; }
        public float Diem { get; set; }

        public QLD_MonHoc(string ten, int tinChi, float diem)
        {
            TenMon = ten; SoTinChi = tinChi; Diem = diem;
        }
    }
}
