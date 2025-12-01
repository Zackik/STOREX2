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
    public partial class Form4 : Form
    {
        SqlConnection conn = new SqlConnection(@"Server=THANH\SQLEXPRESS;Database=maw_easy;Integrated Security=True");
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'maw_easyDataSet3.Product' table. You can move, or remove it, as needed.
            this.productTableAdapter.Fill(this.maw_easyDataSet3.Product);
            LoadProducts();
        }
        private void LoadProducts()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Product", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
                int qty = Convert.ToInt32(textBox1.Text);
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Product SET Quantity=@q WHERE ProductID=@id", conn);
                cmd.Parameters.AddWithValue("@q", qty);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                conn.Close();
                LoadProducts();
            }
        }
    }
}
