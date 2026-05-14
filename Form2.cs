using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Project
{
    public partial class Form2 : Form
    {
        DataSet dataset = new DataSet();
        SqlDataAdapter adapter;
        SqlConnection connection;

        public Form2()
        {
            InitializeComponent();
            this.SizeChanged += Form2_SizeChanged;
            this.AutoScaleMode = AutoScaleMode.None;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                connection = new SqlConnection(@"Data Source=DESKTOP-VU77QA6;Initial Catalog=Shipment;Integrated Security=True");
                adapter = new SqlDataAdapter("select * from library", connection);
                SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

                dataset.Tables.Clear();
                adapter.Fill(dataset, "library");

                AdjustLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل الاتصال بقاعدة البيانات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form2_SizeChanged(object sender, EventArgs e)
        {
             if (this.ClientSize.Width < 100) return;

            try
            {
                float ratio = Math.Max(0.8f, Math.Min(1.2f, (float)this.ClientSize.Width / 800f));

                int centerX = this.ClientSize.Width / 2;
                int centerY = this.ClientSize.Height / 2;

                Font dynamicFont = new Font("Segoe UI", 12f * ratio, FontStyle.Bold);


                IDTextBox.Size = new Size((int)(220 * ratio), (int)(32 * ratio));
                IDTextBox.Font = dynamicFont;
                IDTextBox.Location = new Point(centerX - (IDTextBox.Width / 2), centerY - 60);
                foreach (Control c in this.Controls)
                {
                    if (c is Label && (c.Text.Contains("ID") || c.Name.Contains("ID")))
                    {
                        c.Font = dynamicFont;
                        c.Location = new Point(IDTextBox.Right + 10, IDTextBox.Top + 5);
                    }
                }

                int btnWidth = (int)(160 * ratio);
                int btnHeight = (int)(45 * ratio);

                DeleteShip.Size = new Size(btnWidth, btnHeight);
                DeleteShip.Font = dynamicFont;
                DeleteShip.Location = new Point(centerX - (DeleteShip.Width / 2), IDTextBox.Bottom + 30);
                Back.Size = DeleteShip.Size;
                Back.Font = dynamicFont;
                Back.Location = new Point(centerX - (Back.Width / 2), DeleteShip.Bottom + 15);
            }
            catch { }
            if (this.Owner != null) this.Owner.WindowState = this.WindowState;
        }

        private void AdjustLayout()
        {
            if (this.ClientSize.Width < 100) return;

            try
            {
                float ratio = Math.Max(0.8f, Math.Min(1.2f, (float)this.ClientSize.Width / 800f));

                int centerX = this.ClientSize.Width / 2;
                int centerY = this.ClientSize.Height / 2;

                Font dynamicFont = new Font("Segoe UI", 12f * ratio, FontStyle.Bold);


                IDTextBox.Size = new Size((int)(220 * ratio), (int)(32 * ratio));
                IDTextBox.Font = dynamicFont;
                IDTextBox.Location = new Point(centerX - (IDTextBox.Width / 2), centerY - 60);
                foreach (Control c in this.Controls)
                {
                    if (c is Label && (c.Text.Contains("ID") || c.Name.Contains("ID")))
                    {
                        c.Font = dynamicFont;
                        c.Location = new Point(IDTextBox.Right + 10, IDTextBox.Top + 5);
                    }
                }

                int btnWidth = (int)(160 * ratio);
                int btnHeight = (int)(45 * ratio);

                DeleteShip.Size = new Size(btnWidth, btnHeight);
                DeleteShip.Font = dynamicFont;
                DeleteShip.Location = new Point(centerX - (DeleteShip.Width / 2), IDTextBox.Bottom + 30);
                Back.Size = DeleteShip.Size;
                Back.Font = dynamicFont;
                Back.Location = new Point(centerX - (Back.Width / 2), DeleteShip.Bottom + 15);
            }
            catch { }
        }

        private void DeleteShip_Click(object sender, EventArgs e)
        {
            string idInput = IDTextBox.Text.Trim();

            if (string.IsNullOrEmpty(idInput))
            {
                MessageBox.Show("يرجى إدخال رقم الـ ID أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(idInput, out int id))
            {
                MessageBox.Show("يرجى إدخال أرقام فقط في خانة الـ ID", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                DataRow[] foundRows = dataset.Tables["library"].Select("ID = " + id);

                if (foundRows.Length > 0)
                {
                    DialogResult result = MessageBox.Show("هل أنت متأكد من حذف هذه الشحنة؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        foundRows[0].Delete();
                        adapter.Update(dataset, "library"); 
                        MessageBox.Show("تم الحذف بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        IDTextBox.Clear();
                    }
                }
                else
                {
                    MessageBox.Show("عفواً، لا يوجد شحنة بهذا الرقم", "غير موجود", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء الحذف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}