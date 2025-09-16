namespace book_shop_management
{
    partial class AManageBooksUC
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
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnUpdateBooks = new Guna.UI2.WinForms.Guna2Button();
            this.btnAddBook = new Guna.UI2.WinForms.Guna2Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::book_shop_management.Properties.Resources.pngtree_background_blue_watercolor_with_unique_shape_for_powerpoint_banner_backdrop_poster_image_7408272;
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(832, 656);
            this.panel1.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Transparent;
            this.panel3.Location = new System.Drawing.Point(0, 82);
            this.panel3.Margin = new System.Windows.Forms.Padding(4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(832, 574);
            this.panel3.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.SkyBlue;
            this.panel2.Controls.Add(this.btnUpdateBooks);
            this.panel2.Controls.Add(this.btnAddBook);
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(832, 86);
            this.panel2.TabIndex = 0;
            // 
            // btnUpdateBooks
            // 
            this.btnUpdateBooks.BackColor = System.Drawing.Color.SkyBlue;
            this.btnUpdateBooks.BorderRadius = 20;
            this.btnUpdateBooks.FillColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnUpdateBooks.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateBooks.ForeColor = System.Drawing.Color.White;
            this.btnUpdateBooks.Location = new System.Drawing.Point(528, 16);
            this.btnUpdateBooks.Margin = new System.Windows.Forms.Padding(4);
            this.btnUpdateBooks.Name = "btnUpdateBooks";
            this.btnUpdateBooks.Size = new System.Drawing.Size(173, 59);
            this.btnUpdateBooks.TabIndex = 3;
            this.btnUpdateBooks.Text = "Update Book";
            this.btnUpdateBooks.Click += new System.EventHandler(this.btnUpdateBooks_Click);
            // 
            // btnAddBook
            // 
            this.btnAddBook.BackColor = System.Drawing.Color.SkyBlue;
            this.btnAddBook.BorderRadius = 20;
            this.btnAddBook.FillColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddBook.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBook.ForeColor = System.Drawing.Color.White;
            this.btnAddBook.Location = new System.Drawing.Point(137, 16);
            this.btnAddBook.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddBook.Name = "btnAddBook";
            this.btnAddBook.Size = new System.Drawing.Size(173, 59);
            this.btnAddBook.TabIndex = 2;
            this.btnAddBook.Text = "Add Book";
            this.btnAddBook.Click += new System.EventHandler(this.btnAddBook_Click);
            // 
            // AManageBooksUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "AManageBooksUC";
            this.Size = new System.Drawing.Size(832, 656);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private Guna.UI2.WinForms.Guna2Button btnUpdateBooks;
        private Guna.UI2.WinForms.Guna2Button btnAddBook;
    }
}
