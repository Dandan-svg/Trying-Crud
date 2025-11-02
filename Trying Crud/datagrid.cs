using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Trying_Crud
{
    public partial class datagrid : Form
    {
        private DataGridView dgv;
        private Button btnDelete, btnBack;
        private string connectionString;

        public datagrid(string conn)
        {
            InitializeComponent();
            connectionString = conn;

            StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Customer Records";
            this.Size = new Size(700, 500);
            this.BackColor = Color.White;

            // 🔹 DataGridView setup
            dgv = new DataGridView()
            {
                Location = new Point(30, 30),
                Size = new Size(620, 340),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.Orange,
                BorderStyle = BorderStyle.Fixed3D,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.Controls.Add(dgv);

       
            btnDelete = new Button()
            {
                Text = "Delete ",
                Location = new Point(150, 390),
                Size = new Size(160, 40),
                BackColor = Color.Red,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial Black", 10, FontStyle.Bold)
            };
            btnDelete.Click += BtnDelete_Click;
            this.Controls.Add(btnDelete);

          
            btnBack = new Button()
            {
                Text = "Back",
                Location = new Point(370, 390),
                Size = new Size(160, 40),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial Black", 10, FontStyle.Bold)
            };
            btnBack.Click += BtnBack_Click;
            this.Controls.Add(btnBack);

            LoadDataFromDatabase();
        }

     
        public void LoadDataFromDatabase()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT ID, FullName, Address, Contact FROM customers";
                    using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgv.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to delete.", "Warning",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string contact = dgv.SelectedRows[0].Cells["Contact"].Value.ToString();

            DialogResult confirm = MessageBox.Show($"Are you sure you want to delete contact {contact}?",
                                                   "Confirm Delete",
                                                   MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection con = new MySqlConnection(connectionString))
                    {
                        con.Open();
                        string deleteQuery = "DELETE FROM customers WHERE Contact = @Contact";
                        using (MySqlCommand cmd = new MySqlCommand(deleteQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@Contact", contact);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Record deleted successfully!", "Success",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataFromDatabase();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting record: " + ex.Message, "Database Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        
        private void BtnBack_Click(object sender, EventArgs e)
        {
            main mainForm = new main();
            mainForm.Show();
            this.Hide();
        }
    

public void datagrid_Load(object sender, EventArgs e) { }
    }
}
