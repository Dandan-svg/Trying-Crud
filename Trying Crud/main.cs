using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Trying_Crud
{
    public partial class main : Form
    {
        private Timer fadeTimer;
        private float panelOpacity = 0f;
        private datagrid dataForm;

        private string connectionString = "server=localhost;port=3306;database=bankdb;user=root;password=aguilar123;";

        public main()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            panel1.BackColor = Color.FromArgb(60, 130, 200);
        }

        private void main_Load(object sender, EventArgs e)
        {
            panel1.Visible = true;
            panel1.BackColor = Color.FromArgb(0, panel1.BackColor);

            fadeTimer = new Timer();
            fadeTimer.Interval = 30;
            fadeTimer.Tick += FadeInPanel;
            fadeTimer.Start();
        }

        private void FadeInPanel(object sender, EventArgs e)
        {
            if (panelOpacity < 1f)
            {
                panelOpacity += 0.05f;
                int alpha = (int)(panelOpacity * 255);
                panel1.BackColor = Color.FromArgb(alpha, 60, 130, 200);
            }
            else
            {
                fadeTimer.Stop();
            }
        }

        private void gunaButton1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                string.IsNullOrWhiteSpace(txtContact.Text))
            {
                MessageBox.Show("Please fill all fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 🔹 Insert data to MySQL
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();
                    string insertQuery = "INSERT INTO customers (FullName, Address, Contact) VALUES (@FullName, @Address, @Contact)";
                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                        cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                        cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
                        cmd.ExecuteNonQuery();
                    }
                }

                // 🔹 Open datagrid form (and refresh)
                if (dataForm == null || dataForm.IsDisposed)
                    dataForm = new datagrid(connectionString);

                dataForm.LoadDataFromDatabase();
                dataForm.Show();
                this.Hide();

                txtFullName.Clear();
                txtAddress.Clear();
                txtContact.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("MySQL Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
