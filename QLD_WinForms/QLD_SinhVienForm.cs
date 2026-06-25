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
    public partial class QLD_SinhVienForm : Form
    {
        private IQLD_QuanLySinhVien _db;
        private QLD_SinhVien _svEdit;

        public QLD_SinhVienForm(IQLD_QuanLySinhVien db, QLD_SinhVien sv)
        {
            InitializeComponent();
            _db = db; _svEdit = sv;

            if (_svEdit != null)
            {
                txtMa.Text = _svEdit.MaSV; txtMa.Enabled = false;
                txtTen.Text = _svEdit.HoTen;
                cmbHe.SelectedIndex = _svEdit is QLD_SinhVienChinhQuy ? 0 : 1; cmbHe.Enabled = false;
                txtThuocTinh.Text = _svEdit is QLD_SinhVienChinhQuy cq ? cq.NoiThucTap : ((QLD_SinhVienQuocTe)_svEdit).QuocGia;
                txtMonHoc.Text = string.Join("|", _svEdit.CacMonDaHoc.Select(m => $"{m.TenMon},{m.SoTinChi},{m.Diem}"));
            }
            else
            {
                cmbHe.SelectedIndex = 0;
            }
        }

        private void cmbHe_SelectedIndexChanged(object sender, EventArgs e) => lblThuocTinh.Text = cmbHe.SelectedIndex == 0 ? "Nơi Thực Tập:" : "Quốc Gia:";

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                List<QLD_MonHoc> dsMon = new List<QLD_MonHoc>();
                if (!string.IsNullOrEmpty(txtMonHoc.Text))
                {
                    var cacMon = txtMonHoc.Text.Split('|');
                    foreach (var m in cacMon)
                    {
                        var info = m.Split(',');
                        if (info.Length == 3) dsMon.Add(new QLD_MonHoc(info[0], int.Parse(info[1]), float.Parse(info[2])));
                    }
                }

                // KHỞI TẠO ĐỐI TƯỢNG CON (ĐA HÌNH)
                QLD_SinhVien sv = cmbHe.SelectedIndex == 0
                    ? (QLD_SinhVien)new QLD_SinhVienChinhQuy(txtMa.Text, txtTen.Text, dsMon, txtThuocTinh.Text)
                    : (QLD_SinhVien)new QLD_SinhVienQuocTe(txtMa.Text, txtTen.Text, dsMon, txtThuocTinh.Text);

                if (_svEdit != null) _db.SuaSinhVien(sv); else _db.NhapSinhVien(sv);

                this.DialogResult = DialogResult.OK; this.Close();
            }
            catch (Exception) { MessageBox.Show("Sai cú pháp nhập môn học!", "Lỗi"); }
        }

        private void btnCancel_Click(object sender, EventArgs e) => this.Close();
    }
}