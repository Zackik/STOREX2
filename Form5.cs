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
    public partial class Form5 : Form
    {
        SqlConnection conn = new SqlConnection(@"Server=THANH\SQLEXPRESS;Database=maw_easy;Integrated Security=True");
        
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'maw_easyDataSet4.PaymentMethod' table. You can move, or remove it, as needed.
            this.paymentMethodTableAdapter.Fill(this.maw_easyDataSet4.PaymentMethod);

        }
        private void LoadPaymentMethods()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM PaymentMethod", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Enter payment method name!");
                return;
            }

            conn.Open();
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO PaymentMethod(MethodName) VALUES(@name)", conn);
            cmd.Parameters.AddWithValue("@name", textBox1.Text.Trim());
            cmd.ExecuteNonQuery();
            conn.Close();
            LoadPaymentMethods();
            textBox1.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PaymentMethodID"].Value);
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM PaymentMethod WHERE PaymentMethodID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                conn.Close();
                LoadPaymentMethods();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.Show();        
            this.Hide();
        }
    }
}
