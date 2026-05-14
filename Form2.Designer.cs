namespace Project
{
    partial class Form2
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
            this.IDTextBox = new System.Windows.Forms.TextBox();
            this.ID = new System.Windows.Forms.Label();
            this.DeleteShip = new System.Windows.Forms.Button();
            this.Back = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // IDTextBox
            // 
            this.IDTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.IDTextBox.Location = new System.Drawing.Point(71, 39);
            this.IDTextBox.Name = "IDTextBox";
            this.IDTextBox.Size = new System.Drawing.Size(100, 22);
            this.IDTextBox.TabIndex = 0;
            // 
            // ID
            // 
            this.ID.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ID.AutoSize = true;
            this.ID.Location = new System.Drawing.Point(177, 45);
            this.ID.Name = "ID";
            this.ID.Size = new System.Drawing.Size(20, 16);
            this.ID.TabIndex = 1;
            this.ID.Text = "ID";
            // 
            // DeleteShip
            // 
            this.DeleteShip.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.DeleteShip.Location = new System.Drawing.Point(86, 110);
            this.DeleteShip.Name = "DeleteShip";
            this.DeleteShip.Size = new System.Drawing.Size(75, 23);
            this.DeleteShip.TabIndex = 2;
            this.DeleteShip.Text = "حذف";
            this.DeleteShip.UseVisualStyleBackColor = true;
            this.DeleteShip.Click += new System.EventHandler(this.DeleteShip_Click);
            // 
            // Back
            // 
            this.Back.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Back.Location = new System.Drawing.Point(86, 139);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(75, 23);
            this.Back.TabIndex = 3;
            this.Back.Text = "رجوع";
            this.Back.UseVisualStyleBackColor = true;
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // Form2
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(258, 169);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.DeleteShip);
            this.Controls.Add(this.ID);
            this.Controls.Add(this.IDTextBox);
            this.Name = "Form2";
            this.Text = "حذف_شحنة";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox IDTextBox;
        private System.Windows.Forms.Label ID;
        private System.Windows.Forms.Button DeleteShip;
        private System.Windows.Forms.Button Back;
    }
}