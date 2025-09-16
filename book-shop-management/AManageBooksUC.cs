using System;
using System.Windows.Forms;

namespace book_shop_management
{
    public partial class AManageBooksUC : UserControl
    {
        public AManageBooksUC()
        {
            InitializeComponent();
        }

        private void AddUserControl(UserControl userControl)
        {

            userControl.Dock = DockStyle.Fill;
            panel3.Controls.Clear();
            panel3.Controls.Add(userControl);
            userControl.BringToFront();

        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            AAddbookUC aAddbookUC = new AAddbookUC();
            this.AddUserControl(aAddbookUC);
        }

        private void btnUpdateBooks_Click(object sender, EventArgs e)
        {
            AUpdateBookUC aUpdateBookUC = new AUpdateBookUC();
            this.AddUserControl(aUpdateBookUC);
        }
    }
}
