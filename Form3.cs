using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;

namespace Project
{
    public partial class Form3 : Form
    {
        DataSet dataset = new DataSet();
        SqlDataAdapter adapter;
        SqlConnection connection;

        public Form3()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.None;
            this.Resize += Form3_Resize;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            DataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            connection = new SqlConnection(@"Data Source=DESKTOP-VU77QA6;Initial Catalog=Shipment;Integrated Security=True");

            RefreshData(); 
        }
        private void RefreshData()
        {
            try
            {
                adapter = new SqlDataAdapter("SELECT * FROM library", connection);
                if (dataset.Tables.Contains("library"))
                {
                    dataset.Tables["library"].Clear();
                }
                else
                {
                    dataset.Tables.Add("library");
                }
                adapter.Fill(dataset.Tables["library"]);

                DataGridView.DataSource = dataset.Tables["library"];
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل البيانات: " + ex.Message);
            }
        }

        private void Form3_Resize(object sender, EventArgs e)
        {
            AdjustLayout();
        }

        private void AdjustLayout()
        {
            if (this.ClientSize.Width < 50) return;
            try
            {
                float ratio = (float)this.ClientSize.Width / 1000f;
                if (ratio < 1) ratio = 1;
                label1.Left = this.ClientSize.Width - label1.Width - (int)(25 * ratio);
                label1.Top = (int)(55 * ratio);

                IDTextBox.Width = (int)(200 * ratio);
                IDTextBox.Left = label1.Left - IDTextBox.Width - 10;
                IDTextBox.Top = label1.Top;

                Search.Width = (int)(100 * ratio);
                Search.Height = (int)(30 * ratio);
                Search.Left = IDTextBox.Left - Search.Width - 10;
                Search.Top = IDTextBox.Top - 2;
                ButtonGoTOAdd.Size = new Size((int)(140 * ratio), (int)(40 * ratio));
                ButtonGoTOAdd.Location = new Point(20, 15);

                ButtonGoToDelete.Size = ButtonGoTOAdd.Size;
                ButtonGoToDelete.Location = new Point(20, ButtonGoTOAdd.Bottom + 10);
                DataGridView.Location = new Point(15, Math.Max(label1.Bottom, ButtonGoToDelete.Bottom) + 20);
                DataGridView.Size = new Size(this.ClientSize.Width - 30, this.ClientSize.Height - DataGridView.Top - 15);
            }
            catch { }
        }

        private void Search_Click(object sender, EventArgs e)
        {
            string val = IDTextBox.Text.Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(val))
            {
                dataset.Tables["library"].DefaultView.RowFilter = "";
                return;
            }

            try
            {
                DataView dv = dataset.Tables["library"].DefaultView;
                if (val.Length == 11 && long.TryParse(val, out _))
                    dv.RowFilter = $"Convert(TelephoneNumber, 'System.String') = '{val}'";
                else if (int.TryParse(val, out _))
                    dv.RowFilter = $"ID = {val}";
                else
                    dv.RowFilter = $"SenderName LIKE '%{val}%' OR Governorate LIKE '%{val}%'";

                if (dv.Count == 0)
                {
                    MessageBox.Show("لا توجد نتائج مطابقة.", "البحث");
                    dv.RowFilter = "";
                }
            }
            catch (Exception ex) { MessageBox.Show("خطأ في البحث: " + ex.Message); }
        }

        private void ButtonGoTOAdd_Click_1(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Owner = this;
            f.WindowState = this.WindowState;

            this.Hide();
            f.ShowDialog();
            this.WindowState = f.WindowState;
            this.Show();
            RefreshData(); 
        }

        private void ButtonGoToDelete_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.Owner = this;
            f.WindowState = this.WindowState;

            this.Hide();
            f.ShowDialog();

            this.WindowState = f.WindowState;
            this.Show();
            RefreshData(); 
        }

        private void Form3_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit(); 
        }
    }
}