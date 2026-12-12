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

namespace projectc_LNBTI
{
    
    public partial class members : Form
    {
        MySqlConnection con = new MySqlConnection(Program.DatabaseConnectionString);
        public members()
        {
            InitializeComponent();
            this.ClientSize = new Size(1100, 700);
           
        }

        private void button5_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void members_Load(object sender, EventArgs e)
        {
            LoadCashiers();

        }
        private void LoadCashiers()
        {
            tblCashier.Rows.Clear();

            con.Open();

            MySqlCommand cmd = new MySqlCommand(
                "SELECT cashier_id, cashier_name , join_date FROM cashier", con);

            MySqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                tblCashier.Rows.Add(
                    dr["cashier_id"],
                    dr["cashier_name"],
                    dr["join_date"]
                );
            }

            con.Close();
        }

        private void btnAddCashier_Click(object sender, EventArgs e)
        {
            if (txtCashierName.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            con.Open();

            MySqlCommand cmd = new MySqlCommand(
                "INSERT INTO cashier (cashier_name, password) VALUES (@name, @pwd)", con);

            cmd.Parameters.AddWithValue("@name", txtCashierName.Text);
            cmd.Parameters.AddWithValue("@pwd", txtPassword.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Cashier added successfully");

            // Clear inputs
            txtCashierName.Clear();
            txtPassword.Clear();

            // Refresh table
            LoadCashiers();

        }

        private void btnDeleteCashier_Click(object sender, EventArgs e)
        {
            if (tblCashier.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a cashier to delete");
                return;
            }

            // Get selected cashier ID
            int cashierID = Convert.ToInt32(
                tblCashier.SelectedRows[0].Cells[0].Value);

            // Confirmation message
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this cashier?",
                "Confirm Delete",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                con.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "DELETE FROM cashier WHERE cashier_id=@id", con);

                cmd.Parameters.AddWithValue("@id", cashierID);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Cashier deleted successfully");

                LoadCashiers(); // Refresh table
            }
        }

        private void btnSearchCashier_Click(object sender, EventArgs e)
        {
            if (txtCashierName.Text == "")
            {
                LoadCashiers();
                return;
            }

            tblCashier.Rows.Clear();

            con.Open();

            MySqlCommand cmd = new MySqlCommand(
                "SELECT cashier_id, cashier_name, join_date FROM cashier WHERE cashier_name LIKE @name", con);

            cmd.Parameters.AddWithValue("@name", "%" + txtCashierName.Text + "%");

            MySqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                tblCashier.Rows.Add(
                    dr["cashier_id"],
                    dr["cashier_name"],
                    dr["join_date"]
                );
            }

            con.Close();

            foreach (DataGridViewRow row in tblCashier.Rows)
            {
                if (row.Cells["cashier_name"].Value != null)
                {
                    string name = row.Cells["cashier_name"].Value.ToString().ToLower();
                    string search = txtCashierName.Text.ToLower();

                    if (name.Contains(search))
                    {
                        row.DefaultCellStyle.BackColor = Color.Yellow;
                    }
                }
            }
        }
    }
}
