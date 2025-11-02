using System;
using System.Drawing;
using System.Windows.Forms;

namespace Trying_Crud
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.TransparencyKey = Color.Empty;
            this.Opacity = 1.0;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtbox1.Text = "Email";
            txtbox1.ForeColor = Color.DarkGray;

            txtb2.Text = "Password";
            txtb2.ForeColor = Color.DarkGray;
            txtb2.UseSystemPasswordChar = false;

            txtbox1.GotFocus += RemoveEmailText;
            txtbox1.LostFocus += AddEmailText;

            txtb2.GotFocus += RemovePasswordText;
            txtb2.LostFocus += AddPasswordText;
        }

        private void RemoveEmailText(object sender, EventArgs e)
        {
            if (txtbox1.Text == "Email")
            {
                txtbox1.Text = "";
                txtbox1.ForeColor = Color.Black;
                lbl1.Text = "";
            }
        }

        private void AddEmailText(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtbox1.Text))
            {
                txtbox1.Text = "Email";
                txtbox1.ForeColor = Color.DarkGray;
            }
        }

        private void RemovePasswordText(object sender, EventArgs e)
        {
            if (txtb2.Text == "Password")
            {
                txtb2.Text = "";
                txtb2.ForeColor = Color.Black;
            
                lbl2.Text = "";
            }
        }

        private void AddPasswordText(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtb2.Text))
            {
                txtb2.UseSystemPasswordChar = false;
                txtb2.Text = "Password";
                txtb2.ForeColor = Color.DarkGray;
            }
        }

        private void btnclick_Click(object sender, EventArgs e)
        {
            bool hasError = false;

            // ✅ Check kung may laman
            if (txtbox1.Text == "" || txtbox1.Text == "Email")
            {
                lbl1.Text = "⚠ Please enter your email";
                lbl1.ForeColor = Color.Red;
                hasError = true;
            }
            else if (!txtbox1.Text.EndsWith("@gmail.com")) // 🔸 Gmail-only validation
            {
                lbl1.Text = "⚠ Email must end with @gmail.com";
                lbl1.ForeColor = Color.Red;
                hasError = true;
            }
            else
            {
                lbl1.Text = "";
            }

            if (txtb2.Text == "" || txtb2.Text == "Password")
            {
                lbl2.Text = "⚠ Please enter your password";
                lbl2.ForeColor = Color.Red;
                hasError = true;
            }
            else
            {
                lbl2.Text = "";
            }

            if (hasError)
            {
                MessageBox.Show("Invalid Login! Please fill in all fields correctly.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ Kapag may laman at tama ang email → proceed
            main a = new main();
            a.Show();
            this.Hide();
        }
    }
}
