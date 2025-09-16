using System.Windows.Forms;

namespace book_shop_management
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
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
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAddL_Click(object sender, System.EventArgs e)
        {
            AAddUC addLUC = new AAddUC();
            this.AddUserControl(addLUC);
        }

        private void btnEditL_Click(object sender, System.EventArgs e)
        {
            AEditInfoUC editInfoUC = new AEditInfoUC();
            this.AddUserControl(editInfoUC);
        }

        private void btnRemoveL_Click(object sender, System.EventArgs e)
        {
            ARemoveUC removeLUC = new ARemoveUC();
            this.AddUserControl(removeLUC);
        }

        private void btnRecover_Click(object sender, System.EventArgs e)
        {
            recover recoverLUC = new recover();
            this.AddUserControl(recoverLUC);
        }
    }
}
