using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLD_Models
{
    public class QLD_DatabaseHelper : IQLD_QuanLySinhVien
    {
        private string connStr = @"Server=ADMIN-PC;Database=QLD_MIEDU_DB;Trusted_Connection=True;TrustServerCertificate=True;";

        private List<QLD_MonHoc> ParseDanhSachMonHoc(string chuoi)
        {
            var ds = new List<QLD_MonHoc>();
            if (string.IsNullOrEmpty(chuoi)) return ds;
            var cacMon = chuoi.Split('|');
            foreach (var m in cacMon)
            {
                var info = m.Split(',');
                if (info.Length == 3) ds.Add(new QLD_MonHoc(info[0], int.Parse(info[1]), float.Parse(info[2])));
            }
            return ds;
        }

        private string TaoChuoiMonHoc(List<QLD_MonHoc> ds) => string.Join("|", ds.Select(m => $"{m.TenMon},{m.SoTinChi},{m.Diem}"));

        public QLD_TaiKhoan KiemTraDangNhap(string u, string p)
        {
            using (var conn = new SqlConnection(connStr))
            {
                var cmd = new SqlCommand("SELECT * FROM QLD_TaiKhoan WHERE TenDangNhap=@u AND MatKhau=@p", conn);
                cmd.Parameters.AddWithValue("@u", u); cmd.Parameters.AddWithValue("@p", p);
                conn.Open(); var r = cmd.ExecuteReader();
                if (r.Read()) return new QLD_TaiKhoan(r["TenDangNhap"].ToString(), "", r["HoTen"].ToString(), r["Quyen"].ToString());
                return null;
            }
        }

        private List<QLD_SinhVien> ExecuteQuery(string query)
        {
            var list = new List<QLD_SinhVien>();
            using (var conn = new SqlConnection(connStr))
            {
                var cmd = new SqlCommand(query, conn); conn.Open(); var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    string ma = r["MaSV"].ToString(), ten = r["HoTen"].ToString(), he = r["HeDaoTao"].ToString();
                    string ttRieng = r["ThuocTinhRieng"].ToString();
                    List<QLD_MonHoc> dsMon = ParseDanhSachMonHoc(r["DanhSachMonHoc"].ToString());

                    if (he == "ChinhQuy") list.Add(new QLD_SinhVienChinhQuy(ma, ten, dsMon, ttRieng));
                    else list.Add(new QLD_SinhVienQuocTe(ma, ten, dsMon, ttRieng));
                }
            }
            return list;
        }

        public List<QLD_SinhVien> LayDanhSach() => ExecuteQuery("SELECT * FROM QLD_SinhVien");

        public void NhapSinhVien(QLD_SinhVien sv)
        {
            using (var conn = new SqlConnection(connStr))
            {
                var cmd = new SqlCommand("INSERT INTO QLD_SinhVien VALUES (@ma, @ten, @he, @tt, @ds)", conn);
                cmd.Parameters.AddWithValue("@ma", sv.MaSV); cmd.Parameters.AddWithValue("@ten", sv.HoTen);
                cmd.Parameters.AddWithValue("@he", sv is QLD_SinhVienChinhQuy ? "ChinhQuy" : "QuocTe");
                cmd.Parameters.AddWithValue("@tt", sv is QLD_SinhVienChinhQuy cq ? cq.NoiThucTap : ((QLD_SinhVienQuocTe)sv).QuocGia);
                cmd.Parameters.AddWithValue("@ds", TaoChuoiMonHoc(sv.CacMonDaHoc));
                conn.Open(); cmd.ExecuteNonQuery();
            }
        }

        public void SuaSinhVien(QLD_SinhVien sv)
        {
            using (var conn = new SqlConnection(connStr))
            {
                var cmd = new SqlCommand("UPDATE QLD_SinhVien SET HoTen=@ten, HeDaoTao=@he, ThuocTinhRieng=@tt, DanhSachMonHoc=@ds WHERE MaSV=@ma", conn);
                cmd.Parameters.AddWithValue("@ma", sv.MaSV); cmd.Parameters.AddWithValue("@ten", sv.HoTen);
                cmd.Parameters.AddWithValue("@he", sv is QLD_SinhVienChinhQuy ? "ChinhQuy" : "QuocTe");
                cmd.Parameters.AddWithValue("@tt", sv is QLD_SinhVienChinhQuy cq ? cq.NoiThucTap : ((QLD_SinhVienQuocTe)sv).QuocGia);
                cmd.Parameters.AddWithValue("@ds", TaoChuoiMonHoc(sv.CacMonDaHoc));
                conn.Open(); cmd.ExecuteNonQuery();
            }
        }

        public void XoaSinhVien(string ma)
        {
            using (var conn = new SqlConnection(connStr))
            {
                var cmd = new SqlCommand("DELETE FROM QLD_SinhVien WHERE MaSV=@ma", conn);
                cmd.Parameters.AddWithValue("@ma", ma); conn.Open(); cmd.ExecuteNonQuery();
            }
        }

        public List<QLD_SinhVien> TimKiem(string tk) => ExecuteQuery($"SELECT * FROM QLD_SinhVien WHERE HoTen LIKE N'%{tk}%' OR MaSV LIKE '%{tk}%'");
        public List<QLD_SinhVien> LayDanhSachNamBa() => LayDanhSach().Where(sv => sv.LaSinhVienNamBa()).ToList();
        public List<QLD_SinhVien> SapXepTheoTen() => LayDanhSach().OrderBy(sv => sv.HoTen.Split(' ').Last()).ToList();
    }
}