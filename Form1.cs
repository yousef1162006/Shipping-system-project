using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Project
{
    public partial class Form1 : Form
    {
        DataSet dataset = new DataSet();
        SqlDataAdapter adapter;
        SqlConnection connection;

        public Form1()
        {
            InitializeComponent();
            this.SizeChanged += new EventHandler(Form1_SizeChanged);
            this.AutoScaleMode = AutoScaleMode.None;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            connection = new SqlConnection(@"Data Source=DESKTOP-VU77QA6;Initial Catalog=Shipment;Integrated Security=True");
            try
            {
                if (connection.State != ConnectionState.Open) connection.Open();
                adapter = new SqlDataAdapter("select * from library", connection);
                SqlCommandBuilder x = new SqlCommandBuilder(adapter);
                dataset.Tables.Clear();
                adapter.Fill(dataset, "library");

                AdjustLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل الاتصال بقاعدة البيانات: " + ex.Message);
            }

            GovernorateComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            TelephoneNumberTextBox.MaxLength = 11;
            this.BeginInvoke(new Action(() => IDTextBox.Focus()));
        }

        private void Form1_SizeChanged(object sender, EventArgs e)
        {
            AdjustLayout();
            if (this.Owner != null)
            {
                this.Owner.WindowState = this.WindowState;
            }
        }

        private void AdjustLayout()
        {
            if (this.ClientSize.Width < 100) return;

            try
            {
                float ratio = (float)this.ClientSize.Width / 1100f;
                if (ratio < 0.7f) ratio = 0.7f;
                if (ratio > 1.2f) ratio = 1.2f;

                int centerX = this.ClientSize.Width / 2;
                int centerY = this.ClientSize.Height / 2;

                float fontSize = 10f * ratio;
                if (fontSize < 9) fontSize = 9;
                Font dynamicFont = new Font("Segoe UI", fontSize, FontStyle.Bold);

                int bWidth = (int)(210 * ratio);
                int bHeight = (int)(30 * ratio);
                int vSpace = (int)(50 * ratio);
                Control[] rightSide = { IDTextBox, SenderNameTextBox, ReceiverNameTextBox, TelephoneNumberTextBox };
                string[] rightLabelsText = { "ID", "المرسل", "المرسل اليه", "التلفون" };

                for (int i = 0; i < rightSide.Length; i++)
                {
                    rightSide[i].Size = new Size(bWidth, bHeight);
                    rightSide[i].Font = dynamicFont;
                    rightSide[i].Location = new Point(centerX + 30, (centerY - 180) + (i * vSpace));
                    foreach (Control c in this.Controls)
                    {
                        if (c is Label && c.Text.Trim() == rightLabelsText[i])
                        {
                            c.Font = dynamicFont;
                            c.AutoSize = true;
                            c.Location = new Point(rightSide[i].Right + 10, rightSide[i].Top + 5);
                            break;
                        }
                    }
                }
                Control[] leftSide = { GovernorateComboBox, AddressTextBox, CostTextBox, DriverTextBox };
                string[] leftLabelsText = { "المحافظة", "العنوان", "السعر", "السائق" };

                for (int i = 0; i < leftSide.Length; i++)
                {
                    leftSide[i].Size = new Size(bWidth, bHeight);
                    leftSide[i].Font = dynamicFont;
                    leftSide[i].Location = new Point(centerX - bWidth - 110, (centerY - 180) + (i * vSpace));

                    foreach (Control c in this.Controls)
                    {
                        if (c is Label && c.Text.Trim() == leftLabelsText[i])
                        {
                            c.Font = dynamicFont;
                            c.AutoSize = true;
                            c.Location = new Point(leftSide[i].Right + 10, leftSide[i].Top + 5);
                            break;
                        }
                    }
                }

                AddShip.Size = new Size((int)(150 * ratio), (int)(45 * ratio));
                AddShip.Font = dynamicFont;
                AddShip.Location = new Point(centerX - (AddShip.Width / 2), TelephoneNumberTextBox.Bottom + 40);

                Back.Size = AddShip.Size;
                Back.Font = dynamicFont;
                Back.Location = new Point(centerX - (Back.Width / 2), AddShip.Bottom + 10);
            }
            catch { }
        }

        private void AddShip_Click(object sender, EventArgs e)
        {
            List<string> errors = new List<string>();
            if (string.IsNullOrWhiteSpace(IDTextBox.Text) || !int.TryParse(IDTextBox.Text, out _))
                errors.Add("- يرجى إدخال ID صحيح.");

            if (string.IsNullOrWhiteSpace(SenderNameTextBox.Text)) errors.Add("- يرجى إدخال اسم المرسل.");
            if (string.IsNullOrWhiteSpace(ReceiverNameTextBox.Text)) errors.Add("- يرجى إدخال اسم المرسل إليه.");

            if (TelephoneNumberTextBox.Text.Length != 11 || !long.TryParse(TelephoneNumberTextBox.Text, out _))
                errors.Add("- رقم التليفون يجب أن يكون 11 رقم.");

            if (GovernorateComboBox.SelectedIndex == -1) errors.Add("- يرجى اختيار محافظة.");
            if (string.IsNullOrWhiteSpace(AddressTextBox.Text)) errors.Add("- يرجى إدخال العنوان.");
            if (!decimal.TryParse(CostTextBox.Text, out _)) errors.Add("- السعر غير صحيح.");

            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join("\n", errors), "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataRow r = dataset.Tables["library"].NewRow();
                r["ID"] = IDTextBox.Text.Trim();
                r["SenderName"] = SenderNameTextBox.Text.Trim();
                r["ReceiverName"] = ReceiverNameTextBox.Text.Trim();
                r["Address"] = AddressTextBox.Text.Trim();
                r["TelephoneNumber"] = TelephoneNumberTextBox.Text.Trim();
                r["Governorate"] = GovernorateComboBox.Text;
                r["Cost"] = CostTextBox.Text.Trim();
                r["Driver"] = DriverTextBox.Text.Trim();

                dataset.Tables["library"].Rows.Add(r);
                adapter.Update(dataset, "library");
                MessageBox.Show("تمت الإضافة بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء الحفظ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dataset.Tables["library"].RejectChanges();
            }
        }

        private void Back_Click(object sender, EventArgs e)
        {
            if (this.Owner != null) this.Owner.WindowState = this.WindowState;
            this.Close();
        }

        void clear()
        {
            IDTextBox.Clear();
            SenderNameTextBox.Clear();
            ReceiverNameTextBox.Clear();
            AddressTextBox.Clear();
            TelephoneNumberTextBox.Clear();
            CostTextBox.Clear();
            DriverTextBox.Clear();
            GovernorateComboBox.SelectedIndex = -1;
            IDTextBox.Focus();
        }
    }
}