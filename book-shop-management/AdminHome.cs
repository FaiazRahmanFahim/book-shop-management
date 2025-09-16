using System.Windows.Forms;

namespace book_shop_management
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void AddUserControl(UserControl userControl)
        {

            userControl.Dock = DockStyle.Fill;
            panel2.Controls.Clear();
            panel2.Controls.Add(userControl);
            userControl.BringToFront();

        }
        private void label1_Click(object sender, System.EventArgs e)
        {

        }

        private void btnExit_Click(object sender, System.EventArgs e)
        {
            Application.Exit();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnManagelibrariyan_Click(object sender, System.EventArgs e)
        {
            UserControl1 userControl = new UserControl1();//AManageLibrarianUC.cs
            this.AddUserControl(userControl);
        }

        private void btnManagebooks_Click(object sender, System.EventArgs e)
        {
            AManageBooksUC aManageBooksUC = new AManageBooksUC();
            this.AddUserControl(aManageBooksUC);
        }

        private void btnHistory_Click(object sender, System.EventArgs e)
        {
            AHistoryUC aHistoryUC = new AHistoryUC();
            this.AddUserControl(aHistoryUC);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
