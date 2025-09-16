using BookShopManagement;
using System;
using System.Windows.Forms;

namespace book_shop_management
{
    public partial class AAddUC : UserControl
    {
        public AAddUC()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }

        private DataAccess Da { get; set; }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }



        private void txtPasswordL_TextChanged(object sender, EventArgs e)
        {

        }

        private string AutoId()
        {
            var dt = Da.ExecuteQueryTable(@"Select * from UserInfo order by U_ID Desc;");
            string lastId = dt.Rows[0][0].ToString();
            string[] id = lastId.Split('-');
            int newIdNum = Convert.ToInt32(id[1]);
            return (++newIdNum).ToString("d3");
        }

        private void btnAddL_Click(object sender, EventArgs e)
        {
            string UID = "U-" + this.AutoId();
            string fullName = txtNameL.Text;

            string phoneNumber = txtPhnL.Text;
            string password = txtPasswordL.Text;
            string gender = "null";
            string role = "Librarian";
            string email = txtEmailL.Text;
            string status = "Active";

            if (rdbFemale.Checked == true)
            {
                gender = "Female";
            }
            else if (rdbMale.Checked == true)
            {
                gender = "Male";
            }

            //Exceptions
            if (rdbMale.Checked == false && rdbFemale.Checked == false)
            {
                lblGenderError.Visible = true;
            }
            else
            {

                lblGenderError.Visible = false;

            }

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

            if (string.IsNullOrEmpty(txtPasswordL.Text) == true)
            {

                lblPassError.Visible = true;

            }
            else
            {

                lblPassError.Visible = false;
            }
            if (string.IsNullOrEmpty(txtAddressL.Text) == true)
            {

                lblAddressError.Visible = true;

            }
            else
            {

                lblAddressError.Visible = false;
            }

            if (string.IsNullOrEmpty(txtEmailL.Text) == true)
            {

                lblMailError.Visible = true;

            }
            else
            {

                lblMailError.Visible = false;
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

            //Username Existance Check

            var sql = "select * from UserInfo where name = '" + fullName + "';";
            var ds = this.Da.ExecuteQuery(sql);
            if (ds.Tables[0].Rows.Count == 1)
            {
                lblNameError.Visible = true;
                MessageBox.Show("This name has been taken");
                return;

            }


            if (lblNameError.Visible == true || lblPhoneError.Visible == true || lblPassError.Visible == true || lblGenderError.Visible == true)
            {
                return;
            }

            //Seller Add SQL

            sql = "insert into UserInfo values ('" + UID + "', '" + fullName + "',  '" + phoneNumber + "', '" + email + "', '" + password + "', '" + gender + "', '" + status + "', '" + role + "', '" + txtAddressL.Text + "')  ;";
            ds = this.Da.ExecuteQuery(sql);

            MessageBox.Show("Librarian Added Successfully");
            Clear();
        }

        private void txtPhnL_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnResetL_Click(object sender, EventArgs e)
        {
            Clear();
        }
        private void Clear()
        {

            txtNameL.Clear();
            txtEmailL.Clear();
            txtPhnL.Clear();
            txtAddressL.Clear();
            txtPasswordL.Clear();
            guna2DateTimePicker1.Value = DateTime.Today.AddDays(-1);
            rdbFemale.Checked = false;
            rdbMale.Checked = false;

        }
    }
}