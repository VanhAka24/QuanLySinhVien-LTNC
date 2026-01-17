using BLL;
using System;
using System.Windows.Forms;

namespace UI
{
    public partial class fLogin : Form
    {
        private readonly IAuthBLL _auth;
        public LoginResult LoginUser { get; private set; }

        public fLogin() : this(null)
        {
        }

        public fLogin(IAuthBLL auth)
        {
            _auth = auth;
            InitializeComponent();
            btnLogin.Click += btnLogin_Click;
            btnExit.Click += btnExit_Click;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var rs = await _auth.LoginAsync(txtUsername.Text, txtPassword.Text);
                LoginUser = rs;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
