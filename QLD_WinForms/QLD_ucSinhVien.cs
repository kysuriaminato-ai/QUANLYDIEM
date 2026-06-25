using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLD_Models;

namespace QLD_WinForms
{
    public partial class QLD_ucSinhVien : UserControl
    {
        IQLD_QuanLySinhVien db = new QLD_DatabaseHelper();

        public QLD_ucSinhVien() { InitializeComponent(); LoadData(db.LayDanhSach()); }

        private void LoadData(List<QLD_SinhVien> list)
        {
            dgvData.DataSource = list.Select(s => new {
                MaSV = s.MaSV,
                HoTen = s.HoTen,
                HeDaoTao = s is QLD_SinhVienChinhQuy ? "Chính Quy" : "Quốc Tế",
                TongTinChi = s.TinhTongTinChi(),
                DiemTB = s.TinhDiemTrungBinh().ToString("F2"),
                ThuocTinhThem = s is QLD_SinhVienChinhQuy cq ? cq.NoiThucTap : ((QLD_SinhVienQuocTe)s).QuocGia
            }).ToList();
        }

        private QLD_SinhVien GetSelected()
        {
            if (dgvData.SelectedRows.Count == 0) return null;
            string ma = dgvData.SelectedRows[0].Cells["MaSV"].Value.ToString();
            return db.LayDanhSach().FirstOrDefault(x => x.MaSV == ma);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var form = new QLD_SinhVienForm(db, null);
            if (form.ShowDialog() == DialogResult.OK) LoadData(db.LayDanhSach());
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            var sv = GetSelected();
            if (sv != null)
            {
                var form = new QLD_SinhVienForm(db, sv);
                if (form.ShowDialog() == DialogResult.OK) LoadData(db.LayDanhSach());
            }
            else MessageBox.Show("Chọn 1 sinh viên!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            var sv = GetSelected();
            if (sv != null && MessageBox.Show("Xóa sinh viên này?", "Cảnh báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                db.XoaSinhVien(sv.MaSV); LoadData(db.LayDanhSach());
            }
        }

        private void btnNamBa_Click(object sender, EventArgs e) => LoadData(db.LayDanhSachNamBa());
        private void btnSapXep_Click(object sender, EventArgs e) => LoadData(db.SapXepTheoTen());
        private void btnTim_Click(object sender, EventArgs e) => LoadData(db.TimKiem(txtTimKiem.Text));
        private void btnRefresh_Click(object sender, EventArgs e) { txtTimKiem.Clear(); LoadData(db.LayDanhSach()); }

        // TÍNH ĐA HÌNH KHI DOUBLE CLICK
        private void dgvData_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            var sv = GetSelected();
            if (sv != null) MessageBox.Show(sv.HienThiThongTin(), "Chi tiết Điểm & Đa Hình");
        }
    }
}