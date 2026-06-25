namespace QLD_WinForms
{
    partial class QLD_ucSinhVien
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Button btnThem, btnSua, btnXoa, btnNamBa, btnSapXep, btnTim, btnRefresh;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.DataGridView dgvData;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel(); this.btnThem = new System.Windows.Forms.Button(); this.btnSua = new System.Windows.Forms.Button(); this.btnXoa = new System.Windows.Forms.Button(); this.btnNamBa = new System.Windows.Forms.Button(); this.btnSapXep = new System.Windows.Forms.Button(); this.txtTimKiem = new System.Windows.Forms.TextBox(); this.btnTim = new System.Windows.Forms.Button(); this.btnRefresh = new System.Windows.Forms.Button(); this.dgvData = new System.Windows.Forms.DataGridView();
            this.pnlTop.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit(); this.SuspendLayout();

            this.pnlTop.BackColor = System.Drawing.Color.WhiteSmoke; this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top; this.pnlTop.Size = new System.Drawing.Size(862, 70);
            this.pnlTop.Controls.Add(this.btnRefresh); this.pnlTop.Controls.Add(this.btnTim); this.pnlTop.Controls.Add(this.txtTimKiem); this.pnlTop.Controls.Add(this.btnSapXep); this.pnlTop.Controls.Add(this.btnNamBa); this.pnlTop.Controls.Add(this.btnXoa); this.pnlTop.Controls.Add(this.btnSua); this.pnlTop.Controls.Add(this.btnThem);

            this.btnThem.Location = new System.Drawing.Point(10, 15); this.btnThem.Size = new System.Drawing.Size(70, 40); this.btnThem.Text = "Thêm"; this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnSua.Location = new System.Drawing.Point(85, 15); this.btnSua.Size = new System.Drawing.Size(70, 40); this.btnSua.Text = "Sửa"; this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            this.btnXoa.Location = new System.Drawing.Point(160, 15); this.btnXoa.Size = new System.Drawing.Size(70, 40); this.btnXoa.Text = "Xóa"; this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.btnNamBa.Location = new System.Drawing.Point(235, 15); this.btnNamBa.Size = new System.Drawing.Size(120, 40); this.btnNamBa.Text = "Lọc SV Năm 3"; this.btnNamBa.Click += new System.EventHandler(this.btnNamBa_Click);
            this.btnSapXep.Location = new System.Drawing.Point(360, 15); this.btnSapXep.Size = new System.Drawing.Size(120, 40); this.btnSapXep.Text = "Sắp xếp Tên"; this.btnSapXep.Click += new System.EventHandler(this.btnSapXep_Click);

            this.txtTimKiem.Location = new System.Drawing.Point(490, 20); this.txtTimKiem.Size = new System.Drawing.Size(130, 22);
            this.btnTim.Location = new System.Drawing.Point(630, 15); this.btnTim.Size = new System.Drawing.Size(70, 40); this.btnTim.Text = "Tìm"; this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            this.btnRefresh.Location = new System.Drawing.Point(710, 15); this.btnRefresh.Size = new System.Drawing.Size(70, 40); this.btnRefresh.Text = "Mới"; this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.dgvData.Dock = System.Windows.Forms.DockStyle.Fill; this.dgvData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill; this.dgvData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.dgvData.ReadOnly = true; this.dgvData.AllowUserToAddRows = false; this.dgvData.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvData_CellDoubleClick);

            this.Controls.Add(this.dgvData); this.Controls.Add(this.pnlTop); this.Size = new System.Drawing.Size(862, 603);
            this.pnlTop.ResumeLayout(false); this.pnlTop.PerformLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit(); this.ResumeLayout(false);
        }
    }
}
