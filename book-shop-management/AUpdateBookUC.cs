using BookShopManagement;
using System;
using System.Windows.Forms;

namespace book_shop_management
{
    public partial class AUpdateBookUC : UserControl
    {
        public AUpdateBookUC()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.dgvBook.AutoGenerateColumns = false;
            this.PopulateGridView();
        }
        private DataAccess Da { get; set; }

        private void PopulateGridView(string sql = "select * from BookInfo;")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvBook.DataSource = ds.Tables[0];
        }

        private void txtSearchISBN_Enter(object sender, EventArgs e)
        {
            if (this.txtSearchISBN.Text == "Search by ISBN")
            {

                this.txtSearchISBN.Text = "";
                this.txtSearchISBN.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;

            }
        }

        private void txtSearchISBN_Leave(object sender, EventArgs e)
        {
            if (this.txtSearchISBN.Text == "")
            {

                this.txtSearchISBN.Text = "Search by ISBN";
                this.txtSearchISBN.ForeColor = System.Drawing.SystemColors.GrayText;
                PopulateGridView();
            }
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
                PopulateGridView();
            }
        }

        private void txtSearchISBN_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchISBN.Text != "Search by ISBN" || string.IsNullOrEmpty(txtSearchISBN.Text) == false || string.IsNullOrWhiteSpace(txtSearchISBN.Text) == false)
            {
                var sql = "select * from BookInfo where ISBN like '%" + this.txtSearchISBN.Text + "%' ;";
                this.PopulateGridView(sql);
            }
        }

        private void txtSearchName_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearchName.Text.Trim();

            if (searchText != "Search by Name" && !string.IsNullOrEmpty(searchText) && !string.IsNullOrWhiteSpace(searchText))
            {
                string sql = "SELECT * FROM BookInfo WHERE Book_name LIKE '%" + searchText + "%';";
                PopulateGridView(sql);
            }
        }

        public void ClearSelection()
        {

            txtBookname.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            cmbCategory.SelectedIndex = -1;
        }

        private void TurnOffReadOnly()
        {
            txtBookname.ReadOnly = false;
            txtPrice.ReadOnly = false;
            txtQuantity.ReadOnly = false;
            cmbCategory.Enabled = true;
        }
        private void TurnOnReadOnly()
        {
            txtBookname.ReadOnly = true;
            txtPrice.ReadOnly = true;
            txtQuantity.ReadOnly = true;
            cmbCategory.Enabled = false;
        }

        private void dgvBook_DoubleClick(object sender, EventArgs e)
        {
            if (this.dgvBook.SelectedRows.Count == 0) { return; }
            this.TurnOffReadOnly();

            this.txtBookname.Text = this.dgvBook.CurrentRow.Cells["Book_name"].Value.ToString();
            this.txtQuantity.Text = this.dgvBook.CurrentRow.Cells["Quantity"].Value.ToString();

            this.cmbCategory.Text = this.dgvBook.CurrentRow.Cells["Category"].Value.ToString();
            this.txtPrice.Text = this.dgvBook.CurrentRow.Cells["Price"].Value.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            TurnOffReadOnly();
            if (string.IsNullOrEmpty(txtBookname.Text) == true)
            {
                lblNameError.Visible = true;
            }
            else
            {
                lblNameError.Visible = false;
            }


            if (string.IsNullOrEmpty(txtQuantity.Text) == true)
            {

                labelQuantityError.Visible = true;

            }

            else
            {

                labelQuantityError.Visible = false;
            }
            if (string.IsNullOrEmpty(txtPrice.Text) == true)
            {

                labelPricceError.Visible = true;

            }

            else
            {

                labelPricceError.Visible = false;
            }
            if (string.IsNullOrEmpty(cmbCategory.Text))
            {
                labelategoryError.Visible = true;
            }
            else
            {
                labelategoryError.Visible = false;


            }

            if (lblNameError.Visible == true || labelQuantityError.Visible == true || labelPricceError.Visible == true || labelategoryError.Visible == true)
            {
                return;
            }

            var query = "select * from BookInfo where ISBN = '" + this.dgvBook.CurrentRow.Cells["ISBN"].Value.ToString() + "';";
            var ds = this.Da.ExecuteQuery(query);

            if (ds.Tables[0].Rows.Count == 1)
            {
                var sql = @"update BookInfo set Book_name = '" + this.txtBookname.Text + @"',
                                Quantity = " + this.txtQuantity.Text + @",
                                Price = " + this.txtPrice.Text + @",
                                Category = '" + this.cmbCategory.Text + @"'
                                where ISBN = '" + this.dgvBook.CurrentRow.Cells["ISBN"].Value.ToString() + "';";
                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Book updated properly");
                else
                    MessageBox.Show("Book upgradation failed");
            }

            this.PopulateGridView();
            TurnOnReadOnly();
            ClearSelection();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearSelection();
            TurnOnReadOnly();
        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void AUpdateBookUC_Load(object sender, EventArgs e)
        {

        }
    }
}
