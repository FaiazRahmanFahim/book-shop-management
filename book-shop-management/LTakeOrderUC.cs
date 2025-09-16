using BookShopManagement;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace book_shop_management
{
    public partial class LTakeOrderUC : UserControl
    {
        public LTakeOrderUC(string u, string p)
        {
            InitializeComponent();
            Username = u;
            Password = p;
            this.Da = new DataAccess();
            this.PopulateGridView();
        }
        private void PopulateGridView(string sql = "select * from BookInfo;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvBook.AutoGenerateColumns = false;
            this.dgvBook.DataSource = ds.Tables[0];
        }
        private DataAccess Da { get; set; }
        public String Username { get; set; }
        public String Password { get; set; }

        private void dgvBook_DoubleClick(object sender, EventArgs e)
        {
            if (this.dgvBook.SelectedRows.Count <= 0) return;

            var ISBN = dgvBook.CurrentRow.Cells["ISBN"].Value.ToString();
            this.AddToCart(ISBN);
        }

        private void AddToCart(string ISBN)
        {
            try
            {
                int i = 0;
                while (i < dgvCart.Rows.Count)
                {
                    string val = dgvCart.Rows[i].Cells["B_IDcart"].Value.ToString();
                    if (val.Equals(ISBN))
                    {
                        MessageBox.Show("Product already in cart");
                        return;
                    }
                    i++;
                }


                var sql = $"select ISBN, Book_name, Price, Quantity from BookInfo where ISBN = '" + ISBN + "';";
                var dt = Da.ExecuteQueryTable(sql);
                this.dgvCart.AutoGenerateColumns = false;
                var row = new string[] { dt.Rows[0][0].ToString(), dt.Rows[0][1].ToString(), dt.Rows[0][2].ToString(), "1", dt.Rows[0][3].ToString() };
                this.dgvCart.Rows.Add(row);
                this.SetCost();

            }
            catch (Exception exec)
            {
            }

        }
        private double SetCost(int q = 1)
        {

            int index = 0;
            double total = 0.0;

            while (index < this.dgvCart.RowCount)
            {
                var price = Double.Parse(this.dgvCart.Rows[index].Cells["PriceCart"].Value.ToString());
                var quantity = Double.Parse(this.dgvCart.Rows[index].Cells["QuantityCart"].Value.ToString());
                total += price * quantity;
                index++;
            }


            this.lblTotalCostPrice.Text = total.ToString() + "$";
            var vat = (total * 5) / 100;
            this.lblVatPrice.Text = vat.ToString() + "$";
            this.lblTotalPrice.Text = (vat + total).ToString() + "$";

            return total;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.dgvCart.DataSource = null;
            this.dgvCart.Rows.Clear();
            this.SetCost();
        }

        private void dgvCart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int currentQuantity = 0;
                if (this.dgvCart.Columns[e.ColumnIndex].Name.Equals("Increment"))
                {
                    currentQuantity = Int32.Parse(this.dgvCart.CurrentRow.Cells["QuantityCart"].Value.ToString());
                    var totalQuantity = Int32.Parse(this.dgvCart.CurrentRow.Cells["TotalQuantityCart"].Value.ToString());
                    if (totalQuantity == currentQuantity) return;

                    this.dgvCart.CurrentRow.Cells["QuantityCart"].Value = (++currentQuantity).ToString();
                    this.SetCost(currentQuantity);
                }
                else if (this.dgvCart.Columns[e.ColumnIndex].Name.Equals("Decrement"))
                {
                    currentQuantity = Int32.Parse(this.dgvCart.CurrentRow.Cells["QuantityCart"].Value.ToString());
                    if (currentQuantity == 1) return;
                    this.dgvCart.CurrentRow.Cells["QuantityCart"].Value = (--currentQuantity).ToString();
                    this.SetCost(currentQuantity);
                }
                else if (this.dgvCart.Columns[e.ColumnIndex].Name.Equals("DeleteButton"))
                {
                    if (this.dgvCart.SelectedRows.Count <= 0) return;
                    this.dgvCart.Rows.RemoveAt(e.RowIndex);
                    this.SetCost();
                }
            }
            catch (Exception exec)
            {

            }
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
                this.PopulateGridView();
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
                this.PopulateGridView();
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
            if (txtSearchName.Text != "Search by Name" || string.IsNullOrEmpty(txtSearchName.Text) == false || string.IsNullOrWhiteSpace(txtSearchName.Text) == false)
            {
                var sql = "select * from BookInfo where Book_name like '%" + this.txtSearchName.Text + "%' ;";
                this.PopulateGridView(sql);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            CustomerInfo customerInfo = new CustomerInfo();
            customerInfo.ShowDialog();
            if (string.IsNullOrEmpty(customerInfo.CustomerName)) return;
            else
            {
                string transactionID = "T-" + AutoId();
                var sql = @"select U_ID from UserInfo where Name = '" + Username + "' and Password = '" + Password + "';";
                var ds = Da.ExecuteQuery(sql);
                string uID = ds.Tables[0].Rows[0][0].ToString();
                string customerName = customerInfo.CustomerName;
                string number = customerInfo.Number;
                string[] a = lblTotalPrice.Text.Split('$');
                double totalPrice = Convert.ToDouble(a[0]);
                string purchaseDate = DateTime.Now.ToString("d");
                var query = @"insert into TransactionHistory values('" + transactionID + "', " + totalPrice + ", '" + customerName + "', '" + number + "', '" + purchaseDate + "', '" + uID + "');";
                ds = Da.ExecuteQuery(query);
                List<string[]> cartRows = new List<string[]>();
                int index = 0;
                while (index < this.dgvCart.Rows.Count)
                {
                    var bookName = dgvCart.Rows[index].Cells["BookNameCart"].Value.ToString();
                    var price = dgvCart.Rows[index].Cells["PriceCart"].Value.ToString();
                    var quantity = dgvCart.Rows[index].Cells["QuantityCart"].Value.ToString();
                    cartRows.Add(new string[] { bookName, price, quantity });

                    index++;
                }
                new ConfirmationBilling(customerName, cartRows, this.SetCost()).ShowDialog();
                this.dgvCart.DataSource = null;
                this.dgvCart.Rows.Clear();
                this.SetCost();
            }
        }
        private string AutoId()
        {

            var dt = Da.ExecuteQueryTable(@"Select * from TransactionHistory order by Transaction_ID Desc;");
            string lastId = dt.Rows[0][0].ToString();
            string[] id = lastId.Split('-');
            int newIdNum = Convert.ToInt32(id[1]);
            return (++newIdNum).ToString("d3");
        }
    }
}
