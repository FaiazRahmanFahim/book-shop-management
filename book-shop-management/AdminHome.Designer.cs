namespace book_shop_management
{
    partial class Form1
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
            this.btnHistory = new Guna.UI2.WinForms.Guna2Button();
            this.btnManagebooks = new Guna.UI2.WinForms.Guna2Button();
            this.btnManagelibrariyan = new Guna.UI2.WinForms.Guna2Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.txtAdmin = new Guna.UI2.WinForms.Guna2TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnExit = new Guna.UI2.WinForms.Guna2Button();
            this.btnAdmin = new Guna.UI2.WinForms.Guna2Button();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SkyBlue;
            this.panel1.Controls.Add(this.btnExit);
            this.panel1.Controls.Add(this.btnHistory);
            this.panel1.Controls.Add(this.btnManagebooks);
            this.panel1.Controls.Add(this.btnManagelibrariyan);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panel1.Location = new System.Drawing.Point(-1, -3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(292, 538);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnHistory
            // 
            this.btnHistory.BackColor = System.Drawing.Color.SkyBlue;
            this.btnHistory.BorderRadius = 20;
            this.btnHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHistory.FillColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnHistory.FocusedColor = System.Drawing.Color.Transparent;
            this.btnHistory.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHistory.ForeColor = System.Drawing.Color.Black;
            this.btnHistory.Location = new System.Drawing.Point(50, 325);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(180, 45);
            this.btnHistory.TabIndex = 3;
            this.btnHistory.Text = "History";
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // btnManagebooks
            // 
            this.btnManagebooks.BackColor = System.Drawing.Color.SkyBlue;
            this.btnManagebooks.BorderRadius = 20;
            this.btnManagebooks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManagebooks.FillColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnManagebooks.FocusedColor = System.Drawing.Color.Transparent;
            this.btnManagebooks.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManagebooks.ForeColor = System.Drawing.Color.Black;
            this.btnManagebooks.Location = new System.Drawing.Point(50, 247);
            this.btnManagebooks.Name = "btnManagebooks";
            this.btnManagebooks.Size = new System.Drawing.Size(180, 45);
            this.btnManagebooks.TabIndex = 2;
            this.btnManagebooks.Text = "Manage Books";
            this.btnManagebooks.Click += new System.EventHandler(this.btnManagebooks_Click);
            // 
            // btnManagelibrariyan
            // 
            this.btnManagelibrariyan.BackColor = System.Drawing.Color.SkyBlue;
            this.btnManagelibrariyan.BorderColor = System.Drawing.Color.SkyBlue;
            this.btnManagelibrariyan.BorderRadius = 20;
            this.btnManagelibrariyan.BorderStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            this.btnManagelibrariyan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManagelibrariyan.FillColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnManagelibrariyan.FocusedColor = System.Drawing.Color.Transparent;
            this.btnManagelibrariyan.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnManagelibrariyan.ForeColor = System.Drawing.Color.Black;
            this.btnManagelibrariyan.Location = new System.Drawing.Point(50, 177);
            this.btnManagelibrariyan.Margin = new System.Windows.Forms.Padding(0);
            this.btnManagelibrariyan.Name = "btnManagelibrariyan";
            this.btnManagelibrariyan.Size = new System.Drawing.Size(180, 45);
            this.btnManagelibrariyan.TabIndex = 1;
            this.btnManagelibrariyan.Text = "Manage Librarian";
            this.btnManagelibrariyan.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.btnManagelibrariyan.Click += new System.EventHandler(this.btnManagelibrariyan_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.txtAdmin);
            this.panel3.Controls.Add(this.btnAdmin);
            this.panel3.Location = new System.Drawing.Point(0, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(292, 102);
            this.panel3.TabIndex = 0;
            // 
            // txtAdmin
            // 
            this.txtAdmin.BorderRadius = 13;
            this.txtAdmin.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAdmin.DefaultText = "Admin";
            this.txtAdmin.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtAdmin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtAdmin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAdmin.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAdmin.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAdmin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdmin.ForeColor = System.Drawing.Color.Black;
            this.txtAdmin.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAdmin.Location = new System.Drawing.Point(105, 27);
            this.txtAdmin.Margin = new System.Windows.Forms.Padding(4);
            this.txtAdmin.Name = "txtAdmin";
            this.txtAdmin.PasswordChar = '\0';
            this.txtAdmin.PlaceholderText = "";
            this.txtAdmin.SelectedText = "";
            this.txtAdmin.SelectionStart = 5;
            this.txtAdmin.Size = new System.Drawing.Size(141, 51);
            this.txtAdmin.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            this.txtAdmin.TabIndex = 6;
            this.txtAdmin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // panel2
            // 
            this.panel2.BackgroundImage = global::book_shop_management.Properties.Resources.pngtree_background_blue_watercolor_with_unique_shape_for_powerpoint_banner_backdrop_poster_image_740827;
            this.panel2.Location = new System.Drawing.Point(289, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(622, 530);
            this.panel2.TabIndex = 1;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnExit.BackgroundImage = global::book_shop_management.Properties.Resources.exit_icon_vector_22391092;
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FillColor = System.Drawing.Color.Transparent;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(214, 456);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(70, 68);
            this.btnExit.TabIndex = 4;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnAdmin
            // 
            this.btnAdmin.BackColor = System.Drawing.Color.SkyBlue;
            this.btnAdmin.BackgroundImage = global::book_shop_management.Properties.Resources.img_3257883;
            this.btnAdmin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAdmin.FillColor = System.Drawing.Color.Transparent;
            this.btnAdmin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAdmin.ForeColor = System.Drawing.Color.White;
            this.btnAdmin.Location = new System.Drawing.Point(30, 27);
            this.btnAdmin.Name = "btnAdmin";
            this.btnAdmin.Size = new System.Drawing.Size(49, 51);
            this.btnAdmin.TabIndex = 5;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(911, 533);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private Guna.UI2.WinForms.Guna2Button btnAdmin;
        private Guna.UI2.WinForms.Guna2TextBox txtAdmin;
        private Guna.UI2.WinForms.Guna2Button btnHistory;
        private Guna.UI2.WinForms.Guna2Button btnManagebooks;
        private Guna.UI2.WinForms.Guna2Button btnManagelibrariyan;
        private Guna.UI2.WinForms.Guna2Button btnExit;
    }
}