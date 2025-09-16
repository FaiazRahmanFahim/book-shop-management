namespace book_shop_management
{
    partial class AHistoryUC
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvTransaction = new System.Windows.Forms.DataGridView();
            this.Transaction_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.U_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Customer_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.phn_no = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtSearchLibID = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtSearchISBN = new Guna.UI2.WinForms.Guna2TextBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransaction)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.dgvTransaction);
            this.panel1.Controls.Add(this.txtSearchLibID);
            this.panel1.Controls.Add(this.txtSearchISBN);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(832, 652);
            this.panel1.TabIndex = 0;
            // 
            // dgvTransaction
            // 
            this.dgvTransaction.AllowUserToAddRows = false;
            this.dgvTransaction.AllowUserToDeleteRows = false;
            this.dgvTransaction.AllowUserToResizeColumns = false;
            this.dgvTransaction.AllowUserToResizeRows = false;
            this.dgvTransaction.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvTransaction.ColumnHeadersHeight = 29;
            this.dgvTransaction.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTransaction.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Transaction_ID,
            this.U_ID,
            this.Customer_name,
            this.Price,
            this.phn_no,
            this.Date});
            this.dgvTransaction.Location = new System.Drawing.Point(33, 215);
            this.dgvTransaction.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvTransaction.Name = "dgvTransaction";
            this.dgvTransaction.ReadOnly = true;
            this.dgvTransaction.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvTransaction.RowHeadersVisible = false;
            this.dgvTransaction.RowHeadersWidth = 4;
            this.dgvTransaction.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvTransaction.RowTemplate.Height = 24;
            this.dgvTransaction.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTransaction.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransaction.ShowEditingIcon = false;
            this.dgvTransaction.ShowRowErrors = false;
            this.dgvTransaction.Size = new System.Drawing.Size(763, 410);
            this.dgvTransaction.TabIndex = 8;
            // 
            // Transaction_ID
            // 
            this.Transaction_ID.DataPropertyName = "Transaction_ID";
            this.Transaction_ID.HeaderText = "ID";
            this.Transaction_ID.MinimumWidth = 6;
            this.Transaction_ID.Name = "Transaction_ID";
            this.Transaction_ID.ReadOnly = true;
            this.Transaction_ID.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Transaction_ID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Transaction_ID.Width = 80;
            // 
            // U_ID
            // 
            this.U_ID.DataPropertyName = "U_ID";
            this.U_ID.HeaderText = "U_ID";
            this.U_ID.MinimumWidth = 6;
            this.U_ID.Name = "U_ID";
            this.U_ID.ReadOnly = true;
            this.U_ID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.U_ID.Width = 80;
            // 
            // Customer_name
            // 
            this.Customer_name.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Customer_name.DataPropertyName = "Customer_name";
            this.Customer_name.HeaderText = "Customer Name";
            this.Customer_name.MinimumWidth = 6;
            this.Customer_name.Name = "Customer_name";
            this.Customer_name.ReadOnly = true;
            this.Customer_name.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Price
            // 
            this.Price.DataPropertyName = "Price";
            this.Price.HeaderText = "Price";
            this.Price.MinimumWidth = 6;
            this.Price.Name = "Price";
            this.Price.ReadOnly = true;
            this.Price.Width = 80;
            // 
            // phn_no
            // 
            this.phn_no.DataPropertyName = "phn_no";
            this.phn_no.HeaderText = "Phone";
            this.phn_no.MinimumWidth = 6;
            this.phn_no.Name = "phn_no";
            this.phn_no.ReadOnly = true;
            this.phn_no.Width = 160;
            // 
            // Date
            // 
            this.Date.DataPropertyName = "Date";
            this.Date.HeaderText = "Date";
            this.Date.MinimumWidth = 6;
            this.Date.Name = "Date";
            this.Date.ReadOnly = true;
            this.Date.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Date.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Date.Width = 125;
            // 
            // txtSearchLibID
            // 
            this.txtSearchLibID.BorderRadius = 15;
            this.txtSearchLibID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearchLibID.DefaultText = "Search by Librarian ID";
            this.txtSearchLibID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSearchLibID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSearchLibID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchLibID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchLibID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchLibID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchLibID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchLibID.IconLeftOffset = new System.Drawing.Point(5, 6);
            this.txtSearchLibID.Location = new System.Drawing.Point(33, 103);
            this.txtSearchLibID.Margin = new System.Windows.Forms.Padding(5);
            this.txtSearchLibID.Name = "txtSearchLibID";
            this.txtSearchLibID.PasswordChar = '\0';
            this.txtSearchLibID.PlaceholderText = "";
            this.txtSearchLibID.SelectedText = "";
            this.txtSearchLibID.SelectionStart = 22;
            this.txtSearchLibID.Size = new System.Drawing.Size(264, 47);
            this.txtSearchLibID.TabIndex = 7;
            this.txtSearchLibID.TextOffset = new System.Drawing.Point(5, 0);
            this.txtSearchLibID.TextChanged += new System.EventHandler(this.txtSearchLibID_TextChanged);
            this.txtSearchLibID.Enter += new System.EventHandler(this.txtSearchLibID_Enter);
            this.txtSearchLibID.Leave += new System.EventHandler(this.txtSearchLibID_Leave);
            // 
            // txtSearchISBN
            // 
            this.txtSearchISBN.BorderRadius = 15;
            this.txtSearchISBN.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearchISBN.DefaultText = "Search by Transaction ID";
            this.txtSearchISBN.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSearchISBN.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSearchISBN.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchISBN.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchISBN.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchISBN.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchISBN.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchISBN.IconLeftOffset = new System.Drawing.Point(5, 6);
            this.txtSearchISBN.Location = new System.Drawing.Point(33, 33);
            this.txtSearchISBN.Margin = new System.Windows.Forms.Padding(5);
            this.txtSearchISBN.Name = "txtSearchISBN";
            this.txtSearchISBN.PasswordChar = '\0';
            this.txtSearchISBN.PlaceholderText = "";
            this.txtSearchISBN.SelectedText = "";
            this.txtSearchISBN.Size = new System.Drawing.Size(264, 48);
            this.txtSearchISBN.TabIndex = 6;
            this.txtSearchISBN.TextOffset = new System.Drawing.Point(5, 0);
            this.txtSearchISBN.TextChanged += new System.EventHandler(this.txtSearchISBN_TextChanged);
            this.txtSearchISBN.Enter += new System.EventHandler(this.txtSearchISBN_Enter);
            this.txtSearchISBN.Leave += new System.EventHandler(this.txtSearchISBN_Leave);
            // 
            // AHistoryUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::book_shop_management.Properties.Resources.pngtree_background_blue_watercolor_with_unique_shape_for_powerpoint_banner_backdrop_poster_image_7408273;
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "AHistoryUC";
            this.Size = new System.Drawing.Size(832, 656);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransaction)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchISBN;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchLibID;
        private System.Windows.Forms.DataGridView dgvTransaction;
        private System.Windows.Forms.DataGridViewTextBoxColumn Transaction_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn U_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Customer_name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Price;
        private System.Windows.Forms.DataGridViewTextBoxColumn phn_no;
        private System.Windows.Forms.DataGridViewTextBoxColumn Date;
    }
}
