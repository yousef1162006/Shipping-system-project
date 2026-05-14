namespace Project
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
            this.components = new System.ComponentModel.Container();
            this.SenderNameTextBox = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ReceiverNameTextBox = new System.Windows.Forms.TextBox();
            this.AddressTextBox = new System.Windows.Forms.TextBox();
            this.SenderName = new System.Windows.Forms.Label();
            this.ReceiverName = new System.Windows.Forms.Label();
            this.Address = new System.Windows.Forms.Label();
            this.AddShip = new System.Windows.Forms.Button();
            this.IDTextBox = new System.Windows.Forms.TextBox();
            this.ID = new System.Windows.Forms.Label();
            this.GovernorateComboBox = new System.Windows.Forms.ComboBox();
            this.Governorate = new System.Windows.Forms.Label();
            this.TelephoneNumberTextBox = new System.Windows.Forms.TextBox();
            this.TelephoneNumber = new System.Windows.Forms.Label();
            this.CostTextBox = new System.Windows.Forms.TextBox();
            this.Cost = new System.Windows.Forms.Label();
            this.Back = new System.Windows.Forms.Button();
            this.DriverTextBox = new System.Windows.Forms.TextBox();
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.Driver = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // SenderNameTextBox
            // 
            this.SenderNameTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.SenderNameTextBox.Location = new System.Drawing.Point(419, 106);
            this.SenderNameTextBox.Name = "SenderNameTextBox";
            this.SenderNameTextBox.Size = new System.Drawing.Size(100, 22);
            this.SenderNameTextBox.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // ReceiverNameTextBox
            // 
            this.ReceiverNameTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ReceiverNameTextBox.Location = new System.Drawing.Point(419, 183);
            this.ReceiverNameTextBox.Name = "ReceiverNameTextBox";
            this.ReceiverNameTextBox.Size = new System.Drawing.Size(100, 22);
            this.ReceiverNameTextBox.TabIndex = 2;
            // 
            // AddressTextBox
            // 
            this.AddressTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.AddressTextBox.Location = new System.Drawing.Point(130, 112);
            this.AddressTextBox.Name = "AddressTextBox";
            this.AddressTextBox.Size = new System.Drawing.Size(100, 22);
            this.AddressTextBox.TabIndex = 3;
            // 
            // SenderName
            // 
            this.SenderName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.SenderName.AutoSize = true;
            this.SenderName.Location = new System.Drawing.Point(525, 112);
            this.SenderName.Name = "SenderName";
            this.SenderName.Size = new System.Drawing.Size(41, 16);
            this.SenderName.TabIndex = 5;
            this.SenderName.Text = "المرسل";
            // 
            // ReceiverName
            // 
            this.ReceiverName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ReceiverName.AutoSize = true;
            this.ReceiverName.Location = new System.Drawing.Point(525, 189);
            this.ReceiverName.Name = "ReceiverName";
            this.ReceiverName.Size = new System.Drawing.Size(59, 16);
            this.ReceiverName.TabIndex = 6;
            this.ReceiverName.Text = "المرسل اليه";
            // 
            // Address
            // 
            this.Address.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Address.AutoSize = true;
            this.Address.Location = new System.Drawing.Point(231, 118);
            this.Address.Name = "Address";
            this.Address.Size = new System.Drawing.Size(39, 16);
            this.Address.TabIndex = 7;
            this.Address.Text = "العنوان";
            // 
            // AddShip
            // 
            this.AddShip.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.AddShip.Location = new System.Drawing.Point(293, 299);
            this.AddShip.Name = "AddShip";
            this.AddShip.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.AddShip.Size = new System.Drawing.Size(75, 23);
            this.AddShip.TabIndex = 9;
            this.AddShip.Text = "AddShip";
            this.AddShip.UseVisualStyleBackColor = true;
            this.AddShip.Click += new System.EventHandler(this.AddShip_Click);
            // 
            // IDTextBox
            // 
            this.IDTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.IDTextBox.Location = new System.Drawing.Point(419, 45);
            this.IDTextBox.Name = "IDTextBox";
            this.IDTextBox.Size = new System.Drawing.Size(100, 22);
            this.IDTextBox.TabIndex = 11;
            // 
            // ID
            // 
            this.ID.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ID.AutoSize = true;
            this.ID.Location = new System.Drawing.Point(525, 51);
            this.ID.Name = "ID";
            this.ID.Size = new System.Drawing.Size(20, 16);
            this.ID.TabIndex = 12;
            this.ID.Text = "ID";
            // 
            // GovernorateComboBox
            // 
            this.GovernorateComboBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.GovernorateComboBox.FormattingEnabled = true;
            this.GovernorateComboBox.Items.AddRange(new object[] {
            "القاهرة",
            "الجيزة",
            "الإسكندرية",
            "القليوبية",
            "المنوفية",
            "الشرقية",
            "الغربية",
            "الدقهلية",
            "البحيرة",
            "كفر الشيخ",
            "دمياط",
            "بورسعيد",
            "الإسماعيلية",
            "السويس",
            "مطروح",
            "جنوب سيناء",
            "شمال سيناء",
            "الفيوم",
            "بني سويف",
            "المنيا",
            "أسيوط",
            "سوهاج",
            "قنا",
            "الأقصر",
            "أسوان",
            "البحر الأحمر",
            "الوادي الجديد"});
            this.GovernorateComboBox.Location = new System.Drawing.Point(130, 48);
            this.GovernorateComboBox.Name = "GovernorateComboBox";
            this.GovernorateComboBox.Size = new System.Drawing.Size(100, 24);
            this.GovernorateComboBox.TabIndex = 15;
            // 
            // Governorate
            // 
            this.Governorate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Governorate.AutoSize = true;
            this.Governorate.Location = new System.Drawing.Point(231, 56);
            this.Governorate.Name = "Governorate";
            this.Governorate.Size = new System.Drawing.Size(50, 16);
            this.Governorate.TabIndex = 16;
            this.Governorate.Text = "المحافظة";
            // 
            // TelephoneNumberTextBox
            // 
            this.TelephoneNumberTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.TelephoneNumberTextBox.Location = new System.Drawing.Point(419, 255);
            this.TelephoneNumberTextBox.Name = "TelephoneNumberTextBox";
            this.TelephoneNumberTextBox.Size = new System.Drawing.Size(100, 22);
            this.TelephoneNumberTextBox.TabIndex = 17;
            // 
            // TelephoneNumber
            // 
            this.TelephoneNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.TelephoneNumber.AutoSize = true;
            this.TelephoneNumber.Location = new System.Drawing.Point(525, 261);
            this.TelephoneNumber.Name = "TelephoneNumber";
            this.TelephoneNumber.Size = new System.Drawing.Size(38, 16);
            this.TelephoneNumber.TabIndex = 18;
            this.TelephoneNumber.Text = "التلفون";
            // 
            // CostTextBox
            // 
            this.CostTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.CostTextBox.Location = new System.Drawing.Point(130, 189);
            this.CostTextBox.Name = "CostTextBox";
            this.CostTextBox.Size = new System.Drawing.Size(100, 22);
            this.CostTextBox.TabIndex = 19;
            // 
            // Cost
            // 
            this.Cost.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Cost.AutoSize = true;
            this.Cost.Location = new System.Drawing.Point(231, 195);
            this.Cost.Name = "Cost";
            this.Cost.Size = new System.Drawing.Size(34, 16);
            this.Cost.TabIndex = 20;
            this.Cost.Text = "السعر";
            // 
            // Back
            // 
            this.Back.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Back.Location = new System.Drawing.Point(293, 339);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(75, 23);
            this.Back.TabIndex = 21;
            this.Back.Text = "رجوع";
            this.Back.UseVisualStyleBackColor = true;
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // DriverTextBox
            // 
            this.DriverTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.DriverTextBox.Location = new System.Drawing.Point(130, 258);
            this.DriverTextBox.Name = "DriverTextBox";
            this.DriverTextBox.Size = new System.Drawing.Size(100, 22);
            this.DriverTextBox.TabIndex = 22;
            // 
            // contextMenuStrip2
            // 
            this.contextMenuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip2.Name = "contextMenuStrip2";
            this.contextMenuStrip2.Size = new System.Drawing.Size(61, 4);
            // 
            // Driver
            // 
            this.Driver.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Driver.AutoSize = true;
            this.Driver.Location = new System.Drawing.Point(231, 264);
            this.Driver.Name = "Driver";
            this.Driver.Size = new System.Drawing.Size(39, 16);
            this.Driver.TabIndex = 24;
            this.Driver.Text = "السائق";
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(676, 417);
            this.Controls.Add(this.Driver);
            this.Controls.Add(this.DriverTextBox);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.Cost);
            this.Controls.Add(this.CostTextBox);
            this.Controls.Add(this.TelephoneNumber);
            this.Controls.Add(this.TelephoneNumberTextBox);
            this.Controls.Add(this.Governorate);
            this.Controls.Add(this.GovernorateComboBox);
            this.Controls.Add(this.ID);
            this.Controls.Add(this.IDTextBox);
            this.Controls.Add(this.AddShip);
            this.Controls.Add(this.Address);
            this.Controls.Add(this.ReceiverName);
            this.Controls.Add(this.SenderName);
            this.Controls.Add(this.AddressTextBox);
            this.Controls.Add(this.ReceiverNameTextBox);
            this.Controls.Add(this.SenderNameTextBox);
            this.Name = "Form1";
            this.Text = "أضافة_شحنة";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox SenderNameTextBox;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TextBox ReceiverNameTextBox;
        private System.Windows.Forms.TextBox AddressTextBox;
        private System.Windows.Forms.Label SenderName;
        private System.Windows.Forms.Label ReceiverName;
        private System.Windows.Forms.Label Address;
        private System.Windows.Forms.Button AddShip;
        private System.Windows.Forms.TextBox IDTextBox;
        private System.Windows.Forms.Label ID;
        private System.Windows.Forms.ComboBox GovernorateComboBox;
        private System.Windows.Forms.Label Governorate;
        private System.Windows.Forms.TextBox TelephoneNumberTextBox;
        private System.Windows.Forms.Label TelephoneNumber;
        private System.Windows.Forms.TextBox CostTextBox;
        private System.Windows.Forms.Label Cost;
        private System.Windows.Forms.Button Back;
        private System.Windows.Forms.TextBox DriverTextBox;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.Label Driver;
    }
}

