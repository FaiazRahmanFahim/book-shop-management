using System;
using System.Windows.Forms;

namespace book_shop_management
{
    public partial class CustomerInfo : Form
    {
        public CustomerInfo()
        {
            InitializeComponent();
        }
        public string CustomerName { get; set; }
        public string Number { get; set; }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNameL.Text) == true)
            {
                lblNameError.Visible = true;

            }
            else
            {
                lblNameError.Visible = false;
            }
            if (string.IsNullOrEmpty(txtPhnL.Text) == true)
            {
                lblPhoneError.Visible = true;

            }
            else
            {
                lblPhoneError.Visible = false;
            }
            if (txtPhnL.Text.Length != 11)
            {
                lblPhoneError.Visible = true;
                MessageBox.Show("Invalid Phone Number");
                return;
            }
            else
            {
                lblPhoneError.Visible = false;
            }
            if (lblNameError.Visible == true || lblPhoneError.Visible == true) return;


            CustomerName = this.txtNameL.Text;
            Number = this.txtPhnL.Text;
            ConfirmationBilling a = new ConfirmationBilling(CustomerName);
            a.Show();
            this.Close();
        }

        private void txtPhnL_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
