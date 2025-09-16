using BookShopManagement;
using System;
using System.Windows.Forms;

namespace book_shop_management
{
    public partial class AHistoryUC : UserControl
    {
        public AHistoryUC()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
        }
        private DataAccess Da { get; set; }
        private void PopulateGridView(string sql = "select * from TransactionHistory;")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvTransaction.AutoGenerateColumns = false;
            this.dgvTransaction.DataSource = ds.Tables[0];
        }
        private void txtSearchISBN_Enter(object sender, EventArgs e)
        {
            if (this.txtSearchISBN.Text == "Search by Transaction ID")
            {

                this.txtSearchISBN.Text = "";
                this.txtSearchISBN.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;

            }
        }

        private void txtSearchISBN_Leave(object sender, EventArgs e)
        {
            if (this.txtSearchISBN.Text == "")
            {

                this.txtSearchISBN.Text = "Search by Transaction ID";
                this.txtSearchISBN.ForeColor = System.Drawing.SystemColors.GrayText;
                this.PopulateGridView();
            }
        }

        private void txtSearchLibID_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchLibID.Text != "Search by Librarian ID" || string.IsNullOrEmpty(txtSearchLibID.Text) == false || string.IsNullOrWhiteSpace(txtSearchLibID.Text) == false)
            {
                var sql = "select * from TransactionHistory where U_ID like '%" + this.txtSearchLibID.Text + "%';";
                this.PopulateGridView(sql);
            }
        }

        private void txtSearchLibID_Enter(object sender, EventArgs e)
        {
            if (this.txtSearchLibID.Text == "Search by Librarian ID")
            {

                this.txtSearchLibID.Text = "";
                this.txtSearchLibID.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;

            }
        }

        private void txtSearchLibID_Leave(object sender, EventArgs e)
        {
            if (this.txtSearchLibID.Text == "")
            {

                this.txtSearchLibID.Text = "Search by Librarian ID";
                this.txtSearchLibID.ForeColor = System.Drawing.SystemColors.GrayText;
                this.PopulateGridView();
            }
        }

        private void txtSearchISBN_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchISBN.Text != "Search by Transaction ID" || string.IsNullOrEmpty(txtSearchISBN.Text) == false || string.IsNullOrWhiteSpace(txtSearchISBN.Text) == false)
            {
                var sql = "select * from TransactionHistory where Transaction_ID like '%" + this.txtSearchISBN.Text + "%';";
                this.PopulateGridView(sql);
            }
        }
    }
}
