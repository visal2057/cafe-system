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
    public partial class sales : Form
    {
        string cs = Program.DatabaseConnectionString;
        MySqlConnection con;

        public sales()
        {
            InitializeComponent();
            this.ClientSize = new Size(1100, 700);
            con = new MySqlConnection(cs);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void sales_Load(object sender, EventArgs e)
        {
            LoadSalesReport();
        }
        private void LoadSalesReport()
        {
            tblSalesReport.Rows.Clear();

            con.Open();

            // Get only sales up to today (ignore time)
            string query = @"
        SELECT product_id, product_name,
               SUM(quantity) AS total_qty,
               SUM(total) AS revenue
        FROM bill_item
        WHERE DATE(sale_date) <= @today
        GROUP BY product_id, product_name
        ORDER BY product_id";

            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@today", DateTime.Now.Date);

            MySqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                tblSalesReport.Rows.Add(
                    dr["product_id"],
                    dr["product_name"],
                    dr["total_qty"],
                    dr["revenue"]
                );
            }

            con.Close();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dtFrom.Value.Date > dtTo.Value.Date)
            {
                MessageBox.Show("The start date must be on or before the end date.");
                return;
            }

           
            bool filterProduct = !string.IsNullOrWhiteSpace(txtProductId.Text);
            int pid = 0;
            if (filterProduct && !int.TryParse(txtProductId.Text, out pid))
            {
                MessageBox.Show("Please enter a valid Product ID");
                return;
            }

            tblSalesReport.Rows.Clear();
            con.Open();

            MySqlCommand cmd = new MySqlCommand(
                @"SELECT product_id, product_name,
          SUM(quantity) AS total_qty,
          SUM(total) AS revenue
          FROM bill_item
          WHERE sale_date >= @from AND sale_date < @end
          AND (@pid IS NULL OR product_id = @pid)
          GROUP BY product_id, product_name", con);

            cmd.Parameters.AddWithValue("@from", dtFrom.Value.Date);
            cmd.Parameters.AddWithValue("@end", dtTo.Value.Date.AddDays(1));
            cmd.Parameters.AddWithValue("@pid", filterProduct ? (object)pid : DBNull.Value);

            MySqlDataReader dr = cmd.ExecuteReader();

            bool found = false;   // ⭐ track result

            while (dr.Read())
            {
                found = true;

                tblSalesReport.Rows.Add(
                    dr["product_id"],
                    dr["product_name"],
                    dr["total_qty"],
                    dr["revenue"]
                );
            }

            con.Close();

           
            if (!found)
            {
                MessageBox.Show("No sales found for the selected filters.");
            }

        }
    }
}
