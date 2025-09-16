using System;
using System.Windows.Forms;

namespace book_shop_management
{
    public partial class LibrarianHome : Form
    {
        public LibrarianHome(String u, String p)
        {
            InitializeComponent();
            Username = u;
            Password = p;
            txtLibrarianname.Text = u;
        }
        public String Username { get; set; }
        public String Password { get; set; }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void AddUserControl(UserControl userControl)
        {

            userControl.Dock = DockStyle.Fill;
            panelLib.Controls.Clear();
            panelLib.Controls.Add(userControl);
            userControl.BringToFront();

        }
        private void btnOrder_Click(object sender, EventArgs e)
        {
            LTakeOrderUC lTakeOrderUC = new LTakeOrderUC(Username, Password);
            this.AddUserControl(lTakeOrderUC);
        }



        private void btnHistoryL_Click(object sender, EventArgs e)
        {
            LHistoryUC lHistoryUC = new LHistoryUC();
            this.AddUserControl(lHistoryUC);
        }

        private void panelLib_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtLibrarianname_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
