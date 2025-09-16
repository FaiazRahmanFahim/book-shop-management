using BookShopManagement;
using System;
using System.Windows.Forms;

namespace book_shop_management
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }
        private DataAccess Da
        {
            get;
            set;
        }
        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var sql = "select * from UserInfo where Name = '" + this.txtUsername.Text + "' and Password = '" + this.txtPassword.Text + "' and Status = 'Active';";
            var ds = this.Da.ExecuteQuery(sql);

            if (ds.Tables[0].Rows.Count == 1)
            {
                if (ds.Tables[0].Rows[0][7].ToString() == "Admin")
                {

                    new Form1().Show();
                    this.Hide();

                }

                else if (ds.Tables[0].Rows[0][7].ToString() == "Librarian")
                {

                    new LibrarianHome(txtUsername.Text, txtPassword.Text).Show();
                    this.Hide();

                }
            }
            else
            {
                lblError.Visible = true;
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUsername_Enter(object sender, EventArgs e)
        {
            if (this.txtUsername.Text == "Username")
            {

                this.txtUsername.Text = "";
                this.txtUsername.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;

            }
        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {
            if (this.txtUsername.Text == "")
            {

                this.txtUsername.Text = "Username";
                this.txtUsername.ForeColor = System.Drawing.SystemColors.GrayText;

            }
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (this.txtPassword.Text == "Password")
            {

                this.txtPassword.Text = "";
                this.txtPassword.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;

            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (this.txtPassword.Text == "")
            {
                ///
                this.txtPassword.Text = "Password";
                this.txtPassword.ForeColor = System.Drawing.SystemColors.GrayText;

            }
        }
    }
}
