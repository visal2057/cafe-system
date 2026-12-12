using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;


namespace projectc_LNBTI
{
    public partial class product : Form
    {
        Form previousForm;
        MySqlConnection con = new MySqlConnection(Program.DatabaseConnectionString);

        public product(Form prev)
        {
            InitializeComponent();
            this.ClientSize = new Size(1100, 700);
            previousForm = prev;

        }
        private void LoadProducts()
        {
            MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM products", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void product_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            previousForm.Show();
            this.Close();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private bool TryReadProductValues(out decimal price, out int quantity)
        {
            bool priceValid = decimal.TryParse(txtPrice.Text, out price) && price >= 0 && price <= 9999999999.99m && decimal.Round(price, 2) == price;
            bool quantityValid = int.TryParse(txtQty.Text, out quantity) && quantity >= 0;
            if (priceValid && quantityValid && !string.IsNullOrWhiteSpace(txtName.Text))
                return true;

            MessageBox.Show("Enter a name, a valid price with up to two decimal places, and a non-negative whole quantity.");
            return false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            MySqlCommand cmd = new MySqlCommand("INSERT INTO products (product_id,product_name, price, quantity) VALUES (@id,@name,@price,@qty)", con);

            cmd.Parameters.AddWithValue("@id", txtId.Text);
            if (!TryReadProductValues(out decimal price, out int quantity))
                return;
            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@qty", quantity);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("                               Product Added Successfully                              ");
            LoadProducts();

            txtId.Clear();
            txtName.Clear();
            txtPrice.Clear();
            txtQty.Clear();
            txtId.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
                return;
            if (MessageBox.Show("Delete the selected product?", "Confirm deletion",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            MySqlCommand cmd = new MySqlCommand(
                "DELETE FROM products WHERE product_id=@id", con);

            cmd.Parameters.AddWithValue("@id", id);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("                               Deleted                                 ");
            LoadProducts();

            txtId.Clear();
            txtName.Clear();
            txtPrice.Clear();
            txtQty.Clear();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // avoid header click
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtId.Text = row.Cells[0].Value.ToString();
                txtName.Text = row.Cells[1].Value.ToString();
                txtPrice.Text = row.Cells[2].Value.ToString();
                txtQty.Text = row.Cells[3].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
                return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            MySqlCommand cmd = new MySqlCommand(
                "UPDATE products SET product_name=@name, price=@price, quantity=@qty WHERE product_id=@id", con);

            if (!TryReadProductValues(out decimal price, out int quantity))
                return;
            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@qty", quantity);
            cmd.Parameters.AddWithValue("@id", id);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("                               Updated                             ");
            LoadProducts();

            txtId.Clear();
            txtName.Clear();
            txtPrice.Clear();
            txtQty.Clear();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text == "")
            {
                LoadProducts();
                return;
            }

            string keyword = txtSearch.Text.Trim();

            MySqlDataAdapter da = new MySqlDataAdapter(
                "SELECT * FROM products WHERE product_name LIKE @name ", con);

            da.SelectCommand.Parameters.AddWithValue("@name", "%" + keyword + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            HighlightSearch(keyword);
        }
        private void HighlightSearch(string keyword)
        {
            if (keyword == "") return;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["product_name"].Value != null &&
                    row.Cells["product_name"].Value.ToString()
                    .ToLower()
                    .Contains(keyword.ToLower()))
                {
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                }
            }
        }

    }
}
