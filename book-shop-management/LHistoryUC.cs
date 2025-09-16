using BookShopManagement;
using System.Windows.Forms;

namespace book_shop_management
{
    public partial class LHistoryUC : UserControl
    {
        public LHistoryUC()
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
    }
}
