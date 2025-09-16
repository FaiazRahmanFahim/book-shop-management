namespace book_shop_management
{
    partial class LibrarianHome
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnHistoryL = new Guna.UI2.WinForms.Guna2Button();
            this.btnOrder = new Guna.UI2.WinForms.Guna2Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.txtLibrarianname = new Guna.UI2.WinForms.Guna2TextBox();
            this.panelLib = new System.Windows.Forms.Panel();
            this.btnExit = new Guna.UI2.WinForms.Guna2Button();
            this.btnLibrarian = new Guna.UI2.WinForms.Guna2Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panelLib);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1215, 658);
            this.panel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnExit);
            this.panel2.Controls.Add(this.btnHistoryL);
            this.panel2.Controls.Add(this.btnOrder);
            this.panel2.Location = new System.Drawing.Point(3, 116);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(363, 543);
            this.panel2.TabIndex = 0;
            // 
            // btnHistoryL
            // 
            this.btnHistoryL.BackColor = System.Drawing.SystemColors.Control;
            this.btnHistoryL.BorderRadius = 20;
            this.btnHistoryL.FillColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnHistoryL.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnHistoryL.ForeColor = System.Drawing.Color.White;
            this.btnHistoryL.Location = new System.Drawing.Point(69, 199);
            this.btnHistoryL.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnHistoryL.Name = "btnHistoryL";
            this.btnHistoryL.Size = new System.Drawing.Size(209, 53);
            this.btnHistoryL.TabIndex = 4;
            this.btnHistoryL.Text = "History";
            this.btnHistoryL.Click += new System.EventHandler(this.btnHistoryL_Click);
            // 
            // btnOrder
            // 
            this.btnOrder.BackColor = System.Drawing.SystemColors.Control;
            this.btnOrder.BorderRadius = 20;
            this.btnOrder.FillColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnOrder.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnOrder.ForeColor = System.Drawing.Color.White;
            this.btnOrder.Location = new System.Drawing.Point(80, 102);
            this.btnOrder.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(199, 57);
            this.btnOrder.TabIndex = 2;
            this.btnOrder.Text = "Take Order";
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.txtLibrarianname);
            this.panel4.Controls.Add(this.btnLibrarian);
            this.panel4.Location = new System.Drawing.Point(3, 2);
            this.panel4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(363, 108);
            this.panel4.TabIndex = 0;
            // 
            // txtLibrarianname
            // 
            this.txtLibrarianname.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLibrarianname.DefaultText = "";
            this.txtLibrarianname.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtLibrarianname.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtLibrarianname.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtLibrarianname.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtLibrarianname.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtLibrarianname.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLibrarianname.ForeColor = System.Drawing.Color.Black;
            this.txtLibrarianname.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtLibrarianname.Location = new System.Drawing.Point(99, 30);
            this.txtLibrarianname.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtLibrarianname.Name = "txtLibrarianname";
            this.txtLibrarianname.PasswordChar = '\0';
            this.txtLibrarianname.PlaceholderText = "";
            this.txtLibrarianname.SelectedText = "";
            this.txtLibrarianname.Size = new System.Drawing.Size(180, 50);
            this.txtLibrarianname.TabIndex = 7;
            this.txtLibrarianname.TextChanged += new System.EventHandler(this.txtLibrarianname_TextChanged);
            // 
            // panelLib
            // 
            this.panelLib.BackgroundImage = global::book_shop_management.Properties.Resources.pngtree_background_blue_watercolor_with_unique_shape_for_powerpoint_banner_backdrop_poster_image_7408274;
            this.panelLib.Location = new System.Drawing.Point(364, 5);
            this.panelLib.Margin = new System.Windows.Forms.Padding(4);
            this.panelLib.Name = "panelLib";
            this.panelLib.Size = new System.Drawing.Size(851, 650);
            this.panelLib.TabIndex = 1;
            this.panelLib.Paint += new System.Windows.Forms.PaintEventHandler(this.panelLib_Paint);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnExit.BackgroundImage = global::book_shop_management.Properties.Resources.exit_icon_vector_22391092;
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnExit.FillColor = System.Drawing.Color.Transparent;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(285, 458);
            this.btnExit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(77, 69);
            this.btnExit.TabIndex = 5;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnLibrarian
            // 
            this.btnLibrarian.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnLibrarian.BackgroundImage = global::book_shop_management.Properties.Resources._3532840;
            this.btnLibrarian.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLibrarian.BorderRadius = 1;
            this.btnLibrarian.BorderThickness = 2;
            this.btnLibrarian.FillColor = System.Drawing.Color.Transparent;
            this.btnLibrarian.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLibrarian.ForeColor = System.Drawing.Color.White;
            this.btnLibrarian.Location = new System.Drawing.Point(23, 30);
            this.btnLibrarian.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLibrarian.Name = "btnLibrarian";
            this.btnLibrarian.Size = new System.Drawing.Size(49, 50);
            this.btnLibrarian.TabIndex = 6;
            // 
            // LibrarianHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1215, 656);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "LibrarianHome";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form2";
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private Guna.UI2.WinForms.Guna2Button btnLibrarian;
        private Guna.UI2.WinForms.Guna2TextBox txtLibrarianname;
        private Guna.UI2.WinForms.Guna2Button btnOrder;
        private Guna.UI2.WinForms.Guna2Button btnHistoryL;
        private Guna.UI2.WinForms.Guna2Button btnExit;
        private System.Windows.Forms.Panel panelLib;
    }
}