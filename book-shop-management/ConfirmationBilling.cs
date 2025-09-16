using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace book_shop_management
{
    public partial class ConfirmationBilling : Form
    {

        public ConfirmationBilling(string name)
        {

            InitializeComponent();


        }

        public ConfirmationBilling(string name, List<string[]> cartRows, double totalCartCost) : base()
        {
            InitializeComponent();
            lblName.Text = name;
            this.CartRows = cartRows;
            this.PopulateDGVCart();
            this.lblTotalCostPrice.Text = totalCartCost.ToString() + "$";
            this.lblVatPrice.Text = ((totalCartCost * 5) / 100).ToString() + "$";
            this.lblTotalPrice.Text = (totalCartCost + ((totalCartCost * 5) / 100)).ToString() + "$";
            this.lblDateToday.Text = DateTime.Now.ToString("D");
        }
        private List<string[]> CartRows { set; get; }
        private void PopulateDGVCart()
        {
            try
            {
                int index = 0;
                while (index < CartRows.Count)
                {
                    var name = this.CartRows[index][0];
                    var price = this.CartRows[index][2];
                    var quantity = this.CartRows[index][1];
                    this.dgvFinalCart.Rows.Add(new string[] { name, price, quantity });

                    index++;
                }
            }
            catch (Exception exec)
            {


            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
