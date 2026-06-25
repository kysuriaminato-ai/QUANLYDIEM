namespace QLD_WinForms
{
    partial class QLD_SinhVienForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtMa, txtTen, txtThuocTinh, txtMonHoc;
        private System.Windows.Forms.ComboBox cmbHe;
        private System.Windows.Forms.Button btnSave, btnCancel;
        private System.Windows.Forms.Label lblMa, lblTen, lblHe, lblThuocTinh, lblHD;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.txtMa = new System.Windows.Forms.TextBox(); this.txtTen = new System.Windows.Forms.TextBox(); this.txtThuocTinh = new System.Windows.Forms.TextBox(); this.txtMonHoc = new System.Windows.Forms.TextBox(); this.cmbHe = new System.Windows.Forms.ComboBox(); this.btnSave = new System.Windows.Forms.Button(); this.btnCancel = new System.Windows.Forms.Button(); this.lblMa = new System.Windows.Forms.Label(); this.lblTen = new System.Windows.Forms.Label(); this.lblHe = new System.Windows.Forms.Label(); this.lblThuocTinh = new System.Windows.Forms.Label(); this.lblHD = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.lblMa.Location = new System.Drawing.Point(20, 25); this.lblMa.Text = "Mã SV:"; this.txtMa.Location = new System.Drawing.Point(120, 20); this.txtMa.Size = new System.Drawing.Size(250, 22);
            this.lblTen.Location = new System.Drawing.Point(20, 65); this.lblTen.Text = "Họ Tên:"; this.txtTen.Location = new System.Drawing.Point(120, 60); this.txtTen.Size = new System.Drawing.Size(250, 22);
            this.lblHe.Location = new System.Drawing.Point(20, 105); this.lblHe.Text = "Hệ ĐT:"; this.cmbHe.Location = new System.Drawing.Point(120, 100); this.cmbHe.Size = new System.Drawing.Size(250, 24); this.cmbHe.Items.AddRange(new object[] { "Chính Quy", "Quốc Tế" }); this.cmbHe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cmbHe.SelectedIndexChanged += new System.EventHandler(this.cmbHe_SelectedIndexChanged);
            this.lblThuocTinh.Location = new System.Drawing.Point(20, 145); this.lblThuocTinh.Text = "Thực tập / QG:"; this.txtThuocTinh.Location = new System.Drawing.Point(120, 140); this.txtThuocTinh.Size = new System.Drawing.Size(250, 22);

            this.lblHD.Location = new System.Drawing.Point(20, 180); this.lblHD.Size = new System.Drawing.Size(350, 40); this.lblHD.Text = "Nhập môn học (Tên Môn,Tín Chỉ,Điểm | ...):\nVD: Toán,3,8.5|Lý,2,7";
            this.txtMonHoc.Location = new System.Drawing.Point(20, 230); this.txtMonHoc.Size = new System.Drawing.Size(350, 80); this.txtMonHoc.Multiline = true;

            this.btnSave.Location = new System.Drawing.Point(120, 330); this.btnSave.Size = new System.Drawing.Size(100, 35); this.btnSave.Text = "Lưu lại"; this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnCancel.Location = new System.Drawing.Point(230, 330); this.btnCancel.Size = new System.Drawing.Size(100, 35); this.btnCancel.Text = "Hủy"; this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            this.ClientSize = new System.Drawing.Size(400, 400); this.Controls.Add(this.btnCancel); this.Controls.Add(this.btnSave); this.Controls.Add(this.txtMonHoc); this.Controls.Add(this.lblHD); this.Controls.Add(this.txtThuocTinh); this.Controls.Add(this.lblThuocTinh); this.Controls.Add(this.cmbHe); this.Controls.Add(this.lblHe); this.Controls.Add(this.txtTen); this.Controls.Add(this.lblTen); this.Controls.Add(this.txtMa); this.Controls.Add(this.lblMa); this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent; this.Text = "Thông Tin Sinh Viên";
            this.ResumeLayout(false); this.PerformLayout();
        }
    }
}