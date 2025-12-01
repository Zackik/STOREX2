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
    public partial class Form2 : Form
    {
        SqlConnection conn = new SqlConnection(@"Server=THANH\SQLEXPRESS;Database=maw_easy;Integrated Security=True");
        public Form2()
        {
            InitializeComponent();
        }
        private void LoadOrders()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Orders", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void LoadEmployees()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Employee", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView2.DataSource = dt;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'maw_easyDataSet1.Employee' table. You can move, or remove it, as needed.
            this.employeeTableAdapter.Fill(this.maw_easyDataSet1.Employee);
            // TODO: This line of code loads data into the 'maw_easyDataSet.Orders' table. You can move, or remove it, as needed.
            this.ordersTableAdapter.Fill(this.maw_easyDataSet.Orders);
            LoadOrders();
            LoadEmployees();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            conn.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Orders(CustomerID, EmployeeID, TotalAmount) VALUES(@c,@e,@t)", conn);
            cmd.Parameters.AddWithValue("@c", textBox1.Text);
            cmd.Parameters.AddWithValue("@e", textBox2.Text);
            cmd.Parameters.AddWithValue("@t", textBox3.Text);
            cmd.ExecuteNonQuery();
            conn.Close();
            LoadOrders();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Orders WHERE OrderID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                conn.Close();
                LoadOrders();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Employee(FullName,Username,Password,Role) VALUES(@f,@u,@p,@r)", conn);
            cmd.Parameters.AddWithValue("@f", textBox4.Text);
            cmd.Parameters.AddWithValue("@u", textBox5.Text);
            cmd.Parameters.AddWithValue("@p", textBox6.Text);
            cmd.Parameters.AddWithValue("@r", textBox7.Text);
            cmd.ExecuteNonQuery();
            conn.Close();
            LoadEmployees();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView2.CurrentRow.Cells[0].Value);
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Employee WHERE EmployeeID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                conn.Close();
                LoadEmployees();
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form5 f = new Form5();
            f.Show();        
            this.Hide();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Form6 f = new Form6();
            f.Show();        
            this.Hide();
        }
    }
}
