using BookShopManagement;
using System;
using System.Windows.Forms;

namespace book_shop_management
{
    public partial class ARemoveUC : UserControl
    {
        public ARemoveUC()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.dgvLib.AutoGenerateColumns = false;
            this.PopulateGridView();
        }
        private DataAccess Da { get; set; }
        private void PopulateGridView(string sql = "select * from UserInfo where Role = 'Librarian' and Status = 'Active';")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvLib.DataSource = ds.Tables[0];
        }

        private void ARemoveUC_Leave(object sender, EventArgs e)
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

        private void txtSearchID_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchID.Text != "Search By ID" || string.IsNullOrEmpty(txtSearchID.Text) == false || string.IsNullOrWhiteSpace(txtSearchID.Text) == false)
            {
                var sql = "select * from UserInfo where U_ID like '%" + this.txtSearchID.Text + "%' and Role = 'Librarian' and Status = 'Active';";
                this.PopulateGridView(sql);
            }
        }

        private void dgvLib_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvLib.Columns[e.ColumnIndex].Name.Equals("Del"))
            {
                DialogResult dr = MessageBox.Show("Delete Librarian?", "Confirmation!", MessageBoxButtons.YesNo);

                if (dr == DialogResult.Yes)
                {

                    var sql = "update UserInfo set Status = 'Inactive' where U_ID  = '" + this.dgvLib.CurrentRow.Cells["U_ID"].Value.ToString() + "' and Role = 'Librarian';";
                    this.Da.ExecuteDMLQuery(sql);
                    this.PopulateGridView();
                }
                else return;


            }
        }

        private void dgvLib_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
