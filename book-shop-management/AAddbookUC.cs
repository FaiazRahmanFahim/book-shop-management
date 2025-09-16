using BookShopManagement;
using System;
using System.Windows.Forms;

namespace book_shop_management
{
    public partial class AAddbookUC : UserControl
    {
        public AAddbookUC()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            ClearInfo();
        }
        private DataAccess Da { get; set; }
        private string AutoId()
        {
            var dt = Da.ExecuteQueryTable(@"Select * from BookInfo order by ISBN Desc;");
            string lastId = dt.Rows[0][0].ToString();
            string[] id = lastId.Split('-');
            int newIdNum = Convert.ToInt32(id[1]);
            return (++newIdNum).ToString("d3");
        }
        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInfo();
        }
        public void ClearInfo()
        {
            txtBookName.Clear();
            txtQuantity.Clear();
            txtPrice.Clear();
            cmbCategory.SelectedIndex = -1;

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string ID = "ISBN-" + this.AutoId();

            string bookName = txtBookName.Text;
            string quantity = txtQuantity.Text;
            string price = txtPrice.Text;
            string category = "null";



            if (string.IsNullOrEmpty(txtBookName.Text) == true)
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
            if (cmbCategory.SelectedIndex == -1)
            {

                labelategoryError.Visible = true;

            }
            else
            {

                labelategoryError.Visible = false;
            }
            if (cmbCategory.SelectedIndex == 0)
            {

                category = "Lifestyle";

            }
            else if (cmbCategory.SelectedIndex == 1) { category = "Fantasy"; }
            else if (cmbCategory.SelectedIndex == 2) { category = "Historical fiction"; }
            else if (cmbCategory.SelectedIndex == 3) { category = "Horror"; }
            else if (cmbCategory.SelectedIndex == 4) { category = "Fiction"; }
            else if (cmbCategory.SelectedIndex == 5) { category = "Mystery"; }


            if (lblNameError.Visible == true || labelQuantityError.Visible == true || labelPricceError.Visible == true || labelategoryError.Visible == true)
            {
                return;
            }



            //Seller Add SQL

            string sql = "insert into BookInfo values ('" + ID + "', '" + bookName + "',  '" + quantity + "', " + price + ", '" + category + "')  ;";
            var ds = this.Da.ExecuteQuery(sql);

            MessageBox.Show("Book Added Successfully");
            ClearInfo();
        }

        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
