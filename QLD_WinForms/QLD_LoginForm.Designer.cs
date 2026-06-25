namespace QLD_WinForms
{
    partial class QLD_LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle, lblUser, lblPass;
        private System.Windows.Forms.TextBox txtUser, txtPass;
        private System.Windows.Forms.Button btnLogin;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label(); this.lblUser = new System.Windows.Forms.Label(); this.lblPass = new System.Windows.Forms.Label(); this.txtUser = new System.Windows.Forms.TextBox(); this.txtPass = new System.Windows.Forms.TextBox(); this.btnLogin = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true; this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold); this.lblTitle.ForeColor = System.Drawing.Color.SteelBlue; this.lblTitle.Location = new System.Drawing.Point(50, 30); this.lblTitle.Name = "lblTitle"; this.lblTitle.Size = new System.Drawing.Size(350, 41); this.lblTitle.Text = "HỆ THỐNG MIEDU";
            this.lblUser.AutoSize = true; this.lblUser.Font = new System.Drawing.Font("Segoe UI", 10F); this.lblUser.Location = new System.Drawing.Point(50, 105); this.lblUser.Name = "lblUser"; this.lblUser.Text = "Tài khoản:";
            this.lblPass.AutoSize = true; this.lblPass.Font = new System.Drawing.Font("Segoe UI", 10F); this.lblPass.Location = new System.Drawing.Point(50, 155); this.lblPass.Name = "lblPass"; this.lblPass.Text = "Mật khẩu:";
            this.txtUser.Font = new System.Drawing.Font("Segoe UI", 12F); this.txtUser.Location = new System.Drawing.Point(150, 100); this.txtUser.Name = "txtUser"; this.txtUser.Size = new System.Drawing.Size(200, 34);
            this.txtPass.Font = new System.Drawing.Font("Segoe UI", 12F); this.txtPass.Location = new System.Drawing.Point(150, 150); this.txtPass.Name = "txtPass"; this.txtPass.Size = new System.Drawing.Size(200, 34); this.txtPass.UseSystemPasswordChar = true;
            this.btnLogin.BackColor = System.Drawing.Color.SteelBlue; this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); this.btnLogin.ForeColor = System.Drawing.Color.White; this.btnLogin.Location = new System.Drawing.Point(150, 210); this.btnLogin.Name = "btnLogin"; this.btnLogin.Size = new System.Drawing.Size(200, 40); this.btnLogin.Text = "Đăng nhập"; this.btnLogin.UseVisualStyleBackColor = false; this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font; this.BackColor = System.Drawing.Color.WhiteSmoke; this.ClientSize = new System.Drawing.Size(432, 303);
            this.Controls.Add(this.btnLogin); this.Controls.Add(this.txtPass); this.Controls.Add(this.txtUser); this.Controls.Add(this.lblPass); this.Controls.Add(this.lblUser); this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog; this.MaximizeBox = false; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "Đăng nhập";
            this.ResumeLayout(false); this.PerformLayout();
        }
    }
}
