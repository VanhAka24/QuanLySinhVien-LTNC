namespace UI
{
    partial class fLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new System.Windows.Forms.Label();
            lblUsername = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            lblPassword = new System.Windows.Forms.Label();
            txtPassword = new System.Windows.Forms.TextBox();
            btnLogin = new System.Windows.Forms.Button();
            btnExit = new System.Windows.Forms.Button();
            SuspendLayout();
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(135, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(169, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ĐĂNG NHẬP";
            lblUsername.AutoSize = true;
            lblUsername.Location = new System.Drawing.Point(40, 95);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new System.Drawing.Size(103, 20);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Tên đăng nhập";
            txtUsername.Location = new System.Drawing.Point(40, 120);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(360, 27);
            txtUsername.TabIndex = 2;
            lblPassword.AutoSize = true;
            lblPassword.Location = new System.Drawing.Point(40, 165);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(70, 20);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Mật khẩu";
            txtPassword.Location = new System.Drawing.Point(40, 190);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new System.Drawing.Size(360, 27);
            txtPassword.TabIndex = 4;
            btnLogin.Location = new System.Drawing.Point(40, 245);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new System.Drawing.Size(170, 40);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = true;
            btnExit.Location = new System.Drawing.Point(230, 245);
            btnExit.Name = "btnExit";
            btnExit.Size = new System.Drawing.Size(170, 40);
            btnExit.TabIndex = 6;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = true;
            AcceptButton = btnLogin;
            CancelButton = btnExit;
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(445, 330);
            Controls.Add(btnExit);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(lblTitle);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "fLogin";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnExit;
    }
}
