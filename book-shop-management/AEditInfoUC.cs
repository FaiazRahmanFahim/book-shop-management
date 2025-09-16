using BookShopManagement;
using System;
using System.Windows.Forms;

namespace book_shop_management
{
    public partial class AEditInfoUC : UserControl
    {
        public AEditInfoUC()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.dgvLib.AutoGenerateColumns = false;
            this.PopulateGridView();

        }
        private void PopulateGridView(string sql = "select * from UserInfo where Role = 'Librarian' and Status = 'Active';")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvLib.DataSource = ds.Tables[0];
        }
        private DataAccess Da { get; set; }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtSearchID_Enter(object sender, EventArgs e)
        {
            if (this.txtSearchID.Text == "Search by ID")
            {

                this.txtSearchID.Text = "";
                this.txtSearchID.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;

            }
        }

        private void txtSearchID_Leave(object sender, EventArgs e)
        {
            if (this.txtSearchID.Text == "")
            {

                this.txtSearchID.Text = "Search by ID";
                this.txtSearchID.ForeColor = System.Drawing.SystemColors.GrayText;
                this.PopulateGridView();
            }
        }

        private void txtSearchID_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchID.Text != "Search By ID" || string.IsNullOrEmpty(txtSearchID.Text) == false || string.IsNullOrWhiteSpace(txtSearchID.Text) == false)
            {
                var sql = "select * from UserInfo where U_ID like '%" + this.txtSearchID.Text + "%' and Role = 'Librarian' and Status = 'Active';";
                this.PopulateGridView(sql);
            }
        }

        private void txtSearchName_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchName.Text != "Search By Name" || string.IsNullOrEmpty(txtSearchName.Text) == false || string.IsNullOrWhiteSpace(txtSearchName.Text) == false)
            {
                var sql = "select * from UserInfo where Name like '%" + this.txtSearchName.Text + "%' and Role = 'Librarian' and Status = 'Active';";
                this.PopulateGridView(sql);
            }
        }

        private void dgvLib_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtSearchName_Enter(object sender, EventArgs e)
        {
            if (this.txtSearchName.Text == "Search by Name")
            {

                this.txtSearchName.Text = "";
                this.txtSearchName.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;

            }
        }

        private void txtSearchName_Leave(object sender, EventArgs e)
        {
            if (this.txtSearchName.Text == "")
            {

                this.txtSearchName.Text = "Search by Name";
                this.txtSearchName.ForeColor = System.Drawing.SystemColors.GrayText;
                this.PopulateGridView();
            }
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearSelection();
        }
        public void ClearSelection()
        {

            txtEmail.Clear();
            txtPhn.Clear();
            txtAdd.Clear();
            txtPassword.Clear();
            guna2DateTimePicker1.Value = DateTime.Today.AddDays(-1);
            cmbGender.SelectedIndex = -1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            TurnOffReadOnly();
            if (string.IsNullOrEmpty(txtPhn.Text) == true)
            {
                lblPhoneError.Visible = true;


            }
            else
            {

                lblPhoneError.Visible = false;
            }

            if (string.IsNullOrEmpty(txtPassword.Text) == true)
            {

                lblPassError.Visible = true;

            }

            else
            {

                lblPassError.Visible = false;
            }
            if (string.IsNullOrEmpty(txtAdd.Text) == true)
            {

                lblAddressError.Visible = true;

            }

            else
            {

                lblAddressError.Visible = false;
            }
            if (string.IsNullOrEmpty(cmbGender.Text))
            {
                lblGenderError.Visible = true;
            }
            else
            {
                lblGenderError.Visible = false;


            }
            if (string.IsNullOrEmpty(txtEmail.Text))
            {
                lblMailError.Visible = true;
            }
            else
            {
                lblMailError.Visible = false;


            }

            if (txtPhn.Text.Length != 11)
            {
                lblPhoneError.Visible = true;
                MessageBox.Show("Invalid phone number");
                return;
            }
            else
            {
                lblPhoneError.Visible = false;
            }
            if (lblAddressError.Visible == true || lblMailError.Visible == true || lblPhoneError.Visible == true || lblPassError.Visible == true || lblGenderError.Visible == true)
            {
                return;
            }

            var query = "select * from UserInfo where U_ID = '" + this.dgvLib.CurrentRow.Cells["U_ID"].Value.ToString() + "' and Status = 'Active';";
            var ds = this.Da.ExecuteQuery(query);

            if (ds.Tables[0].Rows.Count == 1)
            {
                var sql = @"update UserInfo set Password = '" + this.txtPassword.Text + @"',
                                Phone = '" + this.txtPhn.Text + @"',
                                Gender = '" + this.cmbGender.Text + @"',
                                Address = '" + this.txtAdd.Text + @"'
                                where U_ID = '" + this.dgvLib.CurrentRow.Cells["U_ID"].Value.ToString() + "';";
                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Data updated properly");
                else
                    MessageBox.Show("Data upgradation failed");
            }

            this.PopulateGridView();
            TurnOnReadOnly();
            ClearSelection();
        }

        private void dgvLib_DoubleClick(object sender, EventArgs e)
        {
            if (this.dgvLib.SelectedRows.Count == 0) { return; }
            this.TurnOffReadOnly();

            this.txtPhn.Text = this.dgvLib.CurrentRow.Cells["Phone"].Value.ToString();
            this.txtEmail.Text = this.dgvLib.CurrentRow.Cells["Email"].Value.ToString();

            this.cmbGender.Text = this.dgvLib.CurrentRow.Cells["Gender"].Value.ToString();
            this.txtAdd.Text = this.dgvLib.CurrentRow.Cells["Address"].Value.ToString();
            this.txtPassword.Text = this.dgvLib.CurrentRow.Cells["Password"].Value.ToString();
        }

        private void TurnOffReadOnly()
        {
            txtPassword.ReadOnly = false;
            txtPhn.ReadOnly = false;
            txtEmail.ReadOnly = false;
            txtAdd.ReadOnly = false;
            cmbGender.Enabled = true;
        }
        private void TurnOnReadOnly()
        {
            txtPassword.ReadOnly = true;
            txtPhn.ReadOnly = true;
            txtAdd.ReadOnly = true;
            txtEmail.ReadOnly = true;
            cmbGender.Enabled = false;
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
