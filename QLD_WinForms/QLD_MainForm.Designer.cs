namespace QLD_WinForms
{
    partial class QLD_MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar, pnlContent;
        private System.Windows.Forms.Label lblXinChao;
        private System.Windows.Forms.Button btnQuanLy;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel(); this.btnQuanLy = new System.Windows.Forms.Button(); this.lblXinChao = new System.Windows.Forms.Label(); this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout(); this.SuspendLayout();

            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(44, 62, 80); this.pnlSidebar.Controls.Add(this.btnQuanLy); this.pnlSidebar.Controls.Add(this.lblXinChao); this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left; this.pnlSidebar.Size = new System.Drawing.Size(220, 603);
            this.lblXinChao.Dock = System.Windows.Forms.DockStyle.Top; this.lblXinChao.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold); this.lblXinChao.ForeColor = System.Drawing.Color.White; this.lblXinChao.Size = new System.Drawing.Size(220, 80); this.lblXinChao.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnQuanLy.Dock = System.Windows.Forms.DockStyle.Top; this.btnQuanLy.FlatAppearance.BorderSize = 0; this.btnQuanLy.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnQuanLy.Font = new System.Drawing.Font("Segoe UI", 11F); this.btnQuanLy.ForeColor = System.Drawing.Color.White; this.btnQuanLy.Size = new System.Drawing.Size(220, 60); this.btnQuanLy.Text = "🎓 Quản lý Sinh Viên"; this.btnQuanLy.Click += new System.EventHandler(this.btnQuanLy_Click);

            this.pnlContent.BackColor = System.Drawing.Color.White; this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill; this.pnlContent.Location = new System.Drawing.Point(220, 0); this.pnlContent.Size = new System.Drawing.Size(862, 603);

            this.ClientSize = new System.Drawing.Size(1082, 603); this.Controls.Add(this.pnlContent); this.Controls.Add(this.pnlSidebar); this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "Hệ thống MIEDU";
            this.pnlSidebar.ResumeLayout(false); this.ResumeLayout(false);
        }
    }
}