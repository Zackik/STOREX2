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
    public partial class Form6 : Form
    {
        SqlConnection conn = new SqlConnection(@"Server=THANH\SQLEXPRESS;Database=maw_easy;Integrated Security=True");
        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'maw_easyDataSet7.OrderDetail' table. You can move, or remove it, as needed.
            this.orderDetailTableAdapter2.Fill(this.maw_easyDataSet7.OrderDetail);
            // TODO: This line of code loads data into the 'maw_easyDataSet6.OrderDetail' table. You can move, or remove it, as needed.
            LoadOrderDetails();


        }
        private void LoadOrderDetails()
        {
            string query = @"SELECT od.OrderDetailID, od.OrderID, o.CustomerID, o.EmployeeID,
                                    od.ProductID, od.Quantity, od.UnitPrice
                             FROM OrderDetail od
                             JOIN Orders o ON od.OrderID = o.OrderID";
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }


        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text)
                || string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("Enter all fields!");
                return;
            }

            conn.Open();
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO OrderDetail(OrderID, ProductID, Quantity, UnitPrice) VALUES(@oid,@pid,@qty,@price)", conn);
            cmd.Parameters.AddWithValue("@oid", textBox1.Text.Trim());
            cmd.Parameters.AddWithValue("@pid", textBox2.Text.Trim());
            cmd.Parameters.AddWithValue("@qty", textBox3.Text.Trim());
            cmd.Parameters.AddWithValue("@price", textBox4.Text.Trim());
            cmd.ExecuteNonQuery();
            conn.Close();
            LoadOrderDetails();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["OrderDetailID"].Value);
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM OrderDetail WHERE OrderDetailID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                conn.Close();
                LoadOrderDetails();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.Show();        // mở form 6
            this.Hide();
        }
    }
}
