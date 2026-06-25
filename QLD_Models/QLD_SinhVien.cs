using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLD_Models
{
    public abstract class QLD_SinhVien
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public List<QLD_MonHoc> CacMonDaHoc { get; set; } = new List<QLD_MonHoc>();

        public QLD_SinhVien(string ma, string ten, List<QLD_MonHoc> dsMon)
        {
            MaSV = ma; HoTen = ten; CacMonDaHoc = dsMon;
        }

        public int TinhTongTinChi() => CacMonDaHoc.Where(m => m.Diem >= 4.0f).Sum(m => m.SoTinChi);

        public float TinhDiemTrungBinh()
        {
            if (CacMonDaHoc.Count == 0) return 0;
            return CacMonDaHoc.Sum(m => m.Diem * m.SoTinChi) / TinhTongTinChi();
        }

        public bool LaSinhVienNamBa() => TinhTongTinChi() >= 85;

        // Tính Đa Hình
        public virtual string HienThiThongTin()
        {
            string info = $"Mã SV: {MaSV}\nHọ Tên: {HoTen}\nTổng Tín Chỉ: {TinhTongTinChi()}\nĐiểm TB: {TinhDiemTrungBinh():F2}\n--- CÁC MÔN ĐÃ HỌC ---\n";
            foreach (var m in CacMonDaHoc) info += $"- {m.TenMon}: {m.SoTinChi} TC | Điểm: {m.Diem}\n";
            return info;
        }
    }
}