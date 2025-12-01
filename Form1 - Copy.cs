using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dfdsfds
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password!");
                return;
            }

            // Chuỗi kết nối đến database maw_easy
            string connString = @"Server=THANH\SQLEXPRESS;Database=maw_easy;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT Role FROM Employee WHERE Username=@username AND Password=@password";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        object roleObj = cmd.ExecuteScalar();
                        if (roleObj != null)
                        {
                            string role = roleObj.ToString();
                            MessageBox.Show($"Login successful! Role: {role}");

                            // Mở form theo role (Form2, Form3, Form4 là ví dụ)
                            switch (role)
                            {
                                case "Admin":
                                    new Form2().Show();
                                    break;
                                case "Sales":
                                    new Form3().Show();
                                    break;
                                case "Warehouse":
                                    new Form4().Show();
                                    break;
                            }

                            this.Hide(); // Ẩn form login
                        }
                        else
                        {
                            MessageBox.Show("Username or password incorrect!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            }
        }

        private void SIGNUP_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
