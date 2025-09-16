namespace book_shop_management
{
    partial class AAddUC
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.rdbFemale = new System.Windows.Forms.RadioButton();
            this.rdbMale = new System.Windows.Forms.RadioButton();
            this.lblGenderError = new System.Windows.Forms.Label();
            this.lblPassError = new System.Windows.Forms.Label();
            this.lblAddressError = new System.Windows.Forms.Label();
            this.lblMailError = new System.Windows.Forms.Label();
            this.lblPhoneError = new System.Windows.Forms.Label();
            this.lblNameError = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAddL = new Guna.UI2.WinForms.Guna2Button();
            this.btnResetL = new Guna.UI2.WinForms.Guna2Button();
            this.lblDB = new System.Windows.Forms.Label();
            this.txtAddressL = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2DateTimePicker1 = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.txtPasswordL = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtEmailL = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPhnL = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtNameL = new Guna.UI2.WinForms.Guna2TextBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.lblGenderError);
            this.panel1.Controls.Add(this.lblPassError);
            this.panel1.Controls.Add(this.lblAddressError);
            this.panel1.Controls.Add(this.lblMailError);
            this.panel1.Controls.Add(this.lblPhoneError);
            this.panel1.Controls.Add(this.lblNameError);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btnAddL);
            this.panel1.Controls.Add(this.btnResetL);
            this.panel1.Controls.Add(this.lblDB);
            this.panel1.Controls.Add(this.txtAddressL);
            this.panel1.Controls.Add(this.guna2DateTimePicker1);
            this.panel1.Controls.Add(this.txtPasswordL);
            this.panel1.Controls.Add(this.txtEmailL);
            this.panel1.Controls.Add(this.txtPhnL);
            this.panel1.Controls.Add(this.txtNameL);
            this.panel1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(829, 571);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.rdbFemale);
            this.panel2.Controls.Add(this.rdbMale);
            this.panel2.Location = new System.Drawing.Point(455, 126);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(225, 45);
            this.panel2.TabIndex = 24;
            // 
            // rdbFemale
            // 
            this.rdbFemale.AutoSize = true;
            this.rdbFemale.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbFemale.Location = new System.Drawing.Point(93, 3);
            this.rdbFemale.Name = "rdbFemale";
            this.rdbFemale.Size = new System.Drawing.Size(90, 26);
            this.rdbFemale.TabIndex = 11;
            this.rdbFemale.TabStop = true;
            this.rdbFemale.Text = "Female";
            this.rdbFemale.UseVisualStyleBackColor = true;
            // 
            // rdbMale
            // 
            this.rdbMale.AutoSize = true;
            this.rdbMale.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbMale.Location = new System.Drawing.Point(6, 3);
            this.rdbMale.Name = "rdbMale";
            this.rdbMale.Size = new System.Drawing.Size(69, 26);
            this.rdbMale.TabIndex = 10;
            this.rdbMale.TabStop = true;
            this.rdbMale.Text = "Male";
            this.rdbMale.UseVisualStyleBackColor = true;
            // 
            // lblGenderError
            // 
            this.lblGenderError.AutoSize = true;
            this.lblGenderError.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGenderError.ForeColor = System.Drawing.Color.Red;
            this.lblGenderError.Location = new System.Drawing.Point(613, 84);
            this.lblGenderError.Name = "lblGenderError";
            this.lblGenderError.Size = new System.Drawing.Size(25, 32);
            this.lblGenderError.TabIndex = 23;
            this.lblGenderError.Text = "*";
            this.lblGenderError.Visible = false;
            // 
            // lblPassError
            // 
            this.lblPassError.AutoSize = true;
            this.lblPassError.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassError.ForeColor = System.Drawing.Color.Red;
            this.lblPassError.Location = new System.Drawing.Point(371, 494);
            this.lblPassError.Name = "lblPassError";
            this.lblPassError.Size = new System.Drawing.Size(25, 32);
            this.lblPassError.TabIndex = 22;
            this.lblPassError.Text = "*";
            this.lblPassError.Visible = false;
            // 
            // lblAddressError
            // 
            this.lblAddressError.AutoSize = true;
            this.lblAddressError.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddressError.ForeColor = System.Drawing.Color.Red;
            this.lblAddressError.Location = new System.Drawing.Point(371, 373);
            this.lblAddressError.Name = "lblAddressError";
            this.lblAddressError.Size = new System.Drawing.Size(25, 32);
            this.lblAddressError.TabIndex = 21;
            this.lblAddressError.Text = "*";
            this.lblAddressError.Visible = false;
            // 
            // lblMailError
            // 
            this.lblMailError.AutoSize = true;
            this.lblMailError.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMailError.ForeColor = System.Drawing.Color.Red;
            this.lblMailError.Location = new System.Drawing.Point(371, 284);
            this.lblMailError.Name = "lblMailError";
            this.lblMailError.Size = new System.Drawing.Size(25, 32);
            this.lblMailError.TabIndex = 20;
            this.lblMailError.Text = "*";
            this.lblMailError.Visible = false;
            // 
            // lblPhoneError
            // 
            this.lblPhoneError.AutoSize = true;
            this.lblPhoneError.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhoneError.ForeColor = System.Drawing.Color.Red;
            this.lblPhoneError.Location = new System.Drawing.Point(371, 181);
            this.lblPhoneError.Name = "lblPhoneError";
            this.lblPhoneError.Size = new System.Drawing.Size(25, 32);
            this.lblPhoneError.TabIndex = 19;
            this.lblPhoneError.Text = "*";
            this.lblPhoneError.Visible = false;
            // 
            // lblNameError
            // 
            this.lblNameError.AutoSize = true;
            this.lblNameError.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNameError.ForeColor = System.Drawing.Color.Red;
            this.lblNameError.Location = new System.Drawing.Point(362, 75);
            this.lblNameError.Name = "lblNameError";
            this.lblNameError.Size = new System.Drawing.Size(25, 32);
            this.lblNameError.TabIndex = 18;
            this.lblNameError.Text = "*";
            this.lblNameError.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(35, 442);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(142, 25);
            this.label6.TabIndex = 17;
            this.label6.Text = "Enter Password";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(35, 336);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(130, 25);
            this.label5.TabIndex = 16;
            this.label5.Text = "Enter Address";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(35, 231);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(132, 25);
            this.label4.TabIndex = 15;
            this.label4.Text = "Enter Email ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(35, 126);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(122, 25);
            this.label3.TabIndex = 14;
            this.label3.Text = "Enter Phn no";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(35, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 25);
            this.label2.TabIndex = 13;
            this.label2.Text = "Enter Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(457, 84);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 25);
            this.label1.TabIndex = 12;
            this.label1.Text = "Select gender";
            // 
            // btnAddL
            // 
            this.btnAddL.BackColor = System.Drawing.Color.Transparent;
            this.btnAddL.BorderRadius = 20;
            this.btnAddL.FillColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddL.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAddL.ForeColor = System.Drawing.Color.White;
            this.btnAddL.Location = new System.Drawing.Point(705, 482);
            this.btnAddL.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAddL.Name = "btnAddL";
            this.btnAddL.Size = new System.Drawing.Size(84, 44);
            this.btnAddL.TabIndex = 9;
            this.btnAddL.Text = "Add";
            this.btnAddL.Click += new System.EventHandler(this.btnAddL_Click);
            // 
            // btnResetL
            // 
            this.btnResetL.BackColor = System.Drawing.Color.Transparent;
            this.btnResetL.BorderRadius = 20;
            this.btnResetL.FillColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnResetL.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnResetL.ForeColor = System.Drawing.Color.White;
            this.btnResetL.Location = new System.Drawing.Point(548, 482);
            this.btnResetL.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnResetL.Name = "btnResetL";
            this.btnResetL.Size = new System.Drawing.Size(84, 44);
            this.btnResetL.TabIndex = 8;
            this.btnResetL.Text = "Reset";
            this.btnResetL.Click += new System.EventHandler(this.btnResetL_Click);
            // 
            // lblDB
            // 
            this.lblDB.AutoSize = true;
            this.lblDB.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDB.Location = new System.Drawing.Point(457, 201);
            this.lblDB.Name = "lblDB";
            this.lblDB.Size = new System.Drawing.Size(123, 25);
            this.lblDB.TabIndex = 7;
            this.lblDB.Text = "Date of Birth";
            // 
            // txtAddressL
            // 
            this.txtAddressL.BorderRadius = 15;
            this.txtAddressL.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAddressL.DefaultText = "";
            this.txtAddressL.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtAddressL.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtAddressL.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAddressL.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAddressL.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAddressL.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddressL.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAddressL.IconLeftOffset = new System.Drawing.Point(5, 6);
            this.txtAddressL.Location = new System.Drawing.Point(39, 373);
            this.txtAddressL.Margin = new System.Windows.Forms.Padding(5);
            this.txtAddressL.Name = "txtAddressL";
            this.txtAddressL.PasswordChar = '\0';
            this.txtAddressL.PlaceholderText = "";
            this.txtAddressL.SelectedText = "";
            this.txtAddressL.Size = new System.Drawing.Size(305, 48);
            this.txtAddressL.TabIndex = 6;
            this.txtAddressL.TextOffset = new System.Drawing.Point(5, 0);
            // 
            // guna2DateTimePicker1
            // 
            this.guna2DateTimePicker1.BorderRadius = 15;
            this.guna2DateTimePicker1.Checked = true;
            this.guna2DateTimePicker1.FillColor = System.Drawing.Color.White;
            this.guna2DateTimePicker1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.guna2DateTimePicker1.Location = new System.Drawing.Point(462, 249);
            this.guna2DateTimePicker1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.guna2DateTimePicker1.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.guna2DateTimePicker1.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.guna2DateTimePicker1.Name = "guna2DateTimePicker1";
            this.guna2DateTimePicker1.Size = new System.Drawing.Size(252, 81);
            this.guna2DateTimePicker1.TabIndex = 5;
            this.guna2DateTimePicker1.Value = new System.DateTime(2023, 4, 27, 11, 57, 10, 731);
            // 
            // txtPasswordL
            // 
            this.txtPasswordL.BorderRadius = 15;
            this.txtPasswordL.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPasswordL.DefaultText = "";
            this.txtPasswordL.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPasswordL.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPasswordL.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPasswordL.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPasswordL.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPasswordL.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPasswordL.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPasswordL.IconLeftOffset = new System.Drawing.Point(5, 6);
            this.txtPasswordL.Location = new System.Drawing.Point(39, 482);
            this.txtPasswordL.Margin = new System.Windows.Forms.Padding(5);
            this.txtPasswordL.Name = "txtPasswordL";
            this.txtPasswordL.PasswordChar = '\0';
            this.txtPasswordL.PlaceholderText = "";
            this.txtPasswordL.SelectedText = "";
            this.txtPasswordL.Size = new System.Drawing.Size(305, 44);
            this.txtPasswordL.TabIndex = 4;
            this.txtPasswordL.TextOffset = new System.Drawing.Point(5, 0);
            this.txtPasswordL.TextChanged += new System.EventHandler(this.txtPasswordL_TextChanged);
            // 
            // txtEmailL
            // 
            this.txtEmailL.BorderRadius = 15;
            this.txtEmailL.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmailL.DefaultText = "";
            this.txtEmailL.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtEmailL.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtEmailL.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtEmailL.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtEmailL.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtEmailL.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmailL.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtEmailL.IconLeftOffset = new System.Drawing.Point(5, 6);
            this.txtEmailL.Location = new System.Drawing.Point(39, 267);
            this.txtEmailL.Margin = new System.Windows.Forms.Padding(5);
            this.txtEmailL.Name = "txtEmailL";
            this.txtEmailL.PasswordChar = '\0';
            this.txtEmailL.PlaceholderText = "";
            this.txtEmailL.SelectedText = "";
            this.txtEmailL.Size = new System.Drawing.Size(305, 49);
            this.txtEmailL.TabIndex = 3;
            this.txtEmailL.TextOffset = new System.Drawing.Point(5, 0);
            // 
            // txtPhnL
            // 
            this.txtPhnL.BorderRadius = 15;
            this.txtPhnL.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPhnL.DefaultText = "";
            this.txtPhnL.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPhnL.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPhnL.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPhnL.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPhnL.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPhnL.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhnL.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPhnL.IconLeftOffset = new System.Drawing.Point(5, 6);
            this.txtPhnL.Location = new System.Drawing.Point(39, 164);
            this.txtPhnL.Margin = new System.Windows.Forms.Padding(5);
            this.txtPhnL.Name = "txtPhnL";
            this.txtPhnL.PasswordChar = '\0';
            this.txtPhnL.PlaceholderText = "";
            this.txtPhnL.SelectedText = "";
            this.txtPhnL.Size = new System.Drawing.Size(305, 49);
            this.txtPhnL.TabIndex = 2;
            this.txtPhnL.TextOffset = new System.Drawing.Point(5, 0);
            this.txtPhnL.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPhnL_KeyPress);
            // 
            // txtNameL
            // 
            this.txtNameL.BorderRadius = 15;
            this.txtNameL.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNameL.DefaultText = "";
            this.txtNameL.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtNameL.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtNameL.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNameL.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNameL.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNameL.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNameL.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNameL.IconLeftOffset = new System.Drawing.Point(5, 6);
            this.txtNameL.Location = new System.Drawing.Point(39, 63);
            this.txtNameL.Margin = new System.Windows.Forms.Padding(5);
            this.txtNameL.Name = "txtNameL";
            this.txtNameL.PasswordChar = '\0';
            this.txtNameL.PlaceholderText = "";
            this.txtNameL.SelectedText = "";
            this.txtNameL.Size = new System.Drawing.Size(305, 46);
            this.txtNameL.TabIndex = 1;
            this.txtNameL.TextOffset = new System.Drawing.Point(5, 0);
            // 
            // AAddUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "AAddUC";
            this.Size = new System.Drawing.Size(829, 571);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblDB;
        private Guna.UI2.WinForms.Guna2TextBox txtAddressL;
        private Guna.UI2.WinForms.Guna2DateTimePicker guna2DateTimePicker1;
        private Guna.UI2.WinForms.Guna2TextBox txtPasswordL;
        private Guna.UI2.WinForms.Guna2TextBox txtEmailL;
        private Guna.UI2.WinForms.Guna2TextBox txtPhnL;
        private Guna.UI2.WinForms.Guna2TextBox txtNameL;
        private Guna.UI2.WinForms.Guna2Button btnAddL;
        private Guna.UI2.WinForms.Guna2Button btnResetL;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblGenderError;
        private System.Windows.Forms.Label lblPassError;
        private System.Windows.Forms.Label lblAddressError;
        private System.Windows.Forms.Label lblMailError;
        private System.Windows.Forms.Label lblPhoneError;
        private System.Windows.Forms.Label lblNameError;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rdbFemale;
        private System.Windows.Forms.RadioButton rdbMale;
    }
}
