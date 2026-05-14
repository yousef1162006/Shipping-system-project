namespace Project
{
    partial class Form3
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
            this.DataGridView = new System.Windows.Forms.DataGridView();
            this.IDTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Search = new System.Windows.Forms.Button();
            this.ButtonGoTOAdd = new System.Windows.Forms.Button();
            this.ButtonGoToDelete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // DataGridView
            // 
            this.DataGridView.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.DataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView.Location = new System.Drawing.Point(2, 157);
            this.DataGridView.Name = "DataGridView";
            this.DataGridView.RowHeadersWidth = 51;
            this.DataGridView.RowTemplate.Height = 24;
            this.DataGridView.Size = new System.Drawing.Size(798, 297);
            this.DataGridView.TabIndex = 0;
            // 
            // IDTextBox
            // 
            this.IDTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.IDTextBox.Location = new System.Drawing.Point(462, 12);
            this.IDTextBox.Name = "IDTextBox";
            this.IDTextBox.Size = new System.Drawing.Size(221, 22);
            this.IDTextBox.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(689, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "ألبحث";
            // 
            // Search
            // 
            this.Search.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Search.Location = new System.Drawing.Point(550, 88);
            this.Search.Name = "Search";
            this.Search.Size = new System.Drawing.Size(75, 23);
            this.Search.TabIndex = 3;
            this.Search.Text = "بحث";
            this.Search.UseVisualStyleBackColor = true;
            this.Search.Click += new System.EventHandler(this.Search_Click);
            // 
            // ButtonGoTOAdd
            // 
            this.ButtonGoTOAdd.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ButtonGoTOAdd.Location = new System.Drawing.Point(12, 11);
            this.ButtonGoTOAdd.Name = "ButtonGoTOAdd";
            this.ButtonGoTOAdd.Size = new System.Drawing.Size(126, 43);
            this.ButtonGoTOAdd.TabIndex = 4;
            this.ButtonGoTOAdd.Text = "أضافة_شحنة";
            this.ButtonGoTOAdd.UseVisualStyleBackColor = true;
            this.ButtonGoTOAdd.Click += new System.EventHandler(this.ButtonGoTOAdd_Click_1);
            // 
            // ButtonGoToDelete
            // 
            this.ButtonGoToDelete.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ButtonGoToDelete.Location = new System.Drawing.Point(12, 60);
            this.ButtonGoToDelete.Name = "ButtonGoToDelete";
            this.ButtonGoToDelete.Size = new System.Drawing.Size(126, 41);
            this.ButtonGoToDelete.TabIndex = 5;
            this.ButtonGoToDelete.Text = "حذف_شحنة";
            this.ButtonGoToDelete.UseVisualStyleBackColor = true;
            this.ButtonGoToDelete.Click += new System.EventHandler(this.ButtonGoToDelete_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ButtonGoToDelete);
            this.Controls.Add(this.ButtonGoTOAdd);
            this.Controls.Add(this.Search);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.IDTextBox);
            this.Controls.Add(this.DataGridView);
            this.Name = "Form3";
            this.Text = "بحث";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form3_FormClosed);
            this.Load += new System.EventHandler(this.Form3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView DataGridView;
        private System.Windows.Forms.TextBox IDTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Search;
        private System.Windows.Forms.Button ButtonGoTOAdd;
        private System.Windows.Forms.Button ButtonGoToDelete;
    }
}