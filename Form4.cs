using Project;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace DRLOBNApj
{
    public partial class Form4 : Form
    {
        string connectionString = "Server=DESKTOP-VU77QA6;Database=Shipment;Trusted_Connection=True;";

        public Form4()
        {
            InitializeComponent();
            txtpassword.PasswordChar = '*';
            this.AutoScaleMode = AutoScaleMode.None;
            this.SizeChanged += new EventHandler(Form4_Resize);
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            AdjustLayout();
        }

        private void Form4_Resize(object sender, EventArgs e)
        {
            AdjustLayout();
        }

        private void AdjustLayout()
        {
            if (this.ClientSize.Width < 50) return;
            try
            {
                float scale = (float)this.ClientSize.Width / 850f;
                if (scale < 1) scale = 1;

                int centerX = this.ClientSize.Width / 2;
                int centerY = this.ClientSize.Height / 2;

                float fontSize = 11f * scale;
                if (fontSize > 16) fontSize = 16;
                Font dynamicFont = new Font("Segoe UI", fontSize, FontStyle.Bold);
                txtusername.Anchor = AnchorStyles.None;
                txtpassword.Anchor = AnchorStyles.None;
                Login.Anchor = AnchorStyles.None;
                Clear.Anchor = AnchorStyles.None;
                Reqister.Anchor = AnchorStyles.None;

                txtusername.Size = new Size((int)(220 * scale), (int)(32 * scale));
                txtusername.Font = dynamicFont;
                txtusername.Location = new Point(centerX - (txtusername.Width / 2), centerY - 100);

                UserName.Font = dynamicFont;
                UserName.AutoSize = true;
                UserName.Location = new Point(txtusername.Right + 15, txtusername.Top + 5);

                txtpassword.Size = txtusername.Size;
                txtpassword.Font = dynamicFont;
                txtpassword.Location = new Point(txtusername.Left, txtusername.Bottom + 25);

                Password.Font = dynamicFont;
                Password.AutoSize = true;
                Password.Location = new Point(txtpassword.Right + 15, txtpassword.Top + 5);

                int btnWidth = (int)(110 * scale);
                int btnHeight = (int)(45 * scale);

                Clear.Size = new Size(btnWidth, btnHeight);
                Clear.Font = dynamicFont;
                Clear.Location = new Point(centerX - (Clear.Width / 2), txtpassword.Bottom + 45);

                Login.Size = Clear.Size;
                Login.Font = dynamicFont;
                Login.Location = new Point(Clear.Left - Login.Width - 25, Clear.Top);

                Reqister.Size = Clear.Size;
                Reqister.Font = dynamicFont;
                Reqister.Location = new Point(Clear.Right + 25, Clear.Top);
            }
            catch { }
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("من فضلك أدخل اسم المستخدم وكلمة المرور", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM Users WHERE Username = @user AND Password = @pass";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);

                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("تم تسجيل الدخول بنجاح .. أهلاً بك", "نجاح");
                        Form3 searchPage = new Form3();
                        searchPage.WindowState = this.WindowState;

                        this.Hide();
                        searchPage.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة", "فشل الدخول");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الاتصال: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtusername.Clear();
            txtpassword.Clear();
            txtusername.Focus();
        }

        private void Reqister_Click(object sender, EventArgs e)
        {
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text.Trim();
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("الرجاء إدخال اسمك وكلمة المرور", "إشعار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @user";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@user", username);
                    int exists = (int)checkCmd.ExecuteScalar();

                    if (exists > 0)
                    {
                        MessageBox.Show("اسم المستخدم هذا موجود بالفعل", "إشعار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    string insertQuery = "INSERT INTO Users (Username, Password) VALUES (@user, @pass)";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@user", username);
                    insertCmd.Parameters.AddWithValue("@pass", password);

                    int rowsAffected = insertCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("لقد تم التسجيل بنجاح، يمكنك تسجيل الدخول الآن", "تهانينا", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtusername.Clear();
                        txtpassword.Clear();
                    }
                    else
                    {
                        MessageBox.Show("حدث خطأ أثناء إنشاء حسابك", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    
}