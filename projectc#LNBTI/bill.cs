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
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;


namespace projectc_LNBTI
{
    public partial class bill : Form
    {
        string cs = Program.DatabaseConnectionString;
        MySqlConnection con;
        public bill()
        {
            InitializeComponent();
            con = new MySqlConnection(cs);
            this.ClientSize = new Size(1100, 700);
            SetupDataGridView();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            this.Close();
        }

        private void bill_Load(object sender, EventArgs e)
        {
            
            txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            LoadProducts();
        }
        private void SetupDataGridView()
        {
            tblBill.Columns.Clear();
            tblBill.AutoGenerateColumns = false;

            tblBill.Columns.Add("pid", "Product ID");
            tblBill.Columns.Add("pname", "Product Name");
            tblBill.Columns.Add("price", "Price");
            tblBill.Columns.Add("qty", "Quantity");
            tblBill.Columns.Add("total", "Total");

            tblBill.ReadOnly = true;
            tblBill.AllowUserToAddRows = false;
        }
        private void LoadProducts()
        {
            cmbProduct.Items.Clear();

            con.Open();
            MySqlCommand cmd = new MySqlCommand(
                "SELECT product_id, product_name FROM products", con);

            MySqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                cmbProduct.Items.Add(
                    new ProductItem(
                        dr["product_name"].ToString(),
                        Convert.ToInt32(dr["product_id"])
                    )
                );
            }

            con.Close();
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem == null)
                return;

            ProductItem item = (ProductItem)cmbProduct.SelectedItem;

            con.Open();

            MySqlCommand cmd = new MySqlCommand(
                "SELECT price FROM products WHERE product_id = @id", con);

            cmd.Parameters.AddWithValue("@id", item.Id);

            object result = cmd.ExecuteScalar();

            if (result != null)
            {
                txtPrice.Text = result.ToString();
            }

            con.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem == null)
            {
                MessageBox.Show("Please select a product");
                return;
            }

            ProductItem item = (ProductItem)cmbProduct.SelectedItem;

            int productId = item.Id;               // ✅ product_id
            string productName = item.Name;        // ✅ product_name
            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("The selected product price is unavailable.");
                return;
            }
            if (!int.TryParse(txtQty.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Enter a whole quantity greater than zero.");
                return;
            }

            decimal total = price * qty;

            tblBill.Rows.Add(
                productId,      // product_id
                productName,    // product_name
                price,
                qty,
                total
            );

            CalculateGrandTotal();
            txtQty.Clear();
        }
        private void CalculateGrandTotal()
        {
            decimal sum = 0;

            foreach (DataGridViewRow row in tblBill.Rows)
            {
                if (row.Cells["total"].Value != null)
                {
                    sum += Convert.ToDecimal(row.Cells["total"].Value);
                }
            }

            lblGrandTotal.Text = sum.ToString("0.00");
        }


        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (tblBill.SelectedRows.Count > 0)
            {
                tblBill.Rows.RemoveAt(tblBill.SelectedRows[0].Index);
                CalculateGrandTotal(); 
            }
            else
            {
                MessageBox.Show("Please select a row to remove");
            }
        }

        private void btnGenerateBill_Click(object sender, EventArgs e)
        {
            if (tblBill.Rows.Count == 0)
            {
                MessageBox.Show("No items in bill");
                return;
            }

            con.Open();
            MySqlTransaction transaction = con.BeginTransaction();

            try
            {
                // 1️⃣ Insert bill
                MySqlCommand cmdBill = new MySqlCommand(
                    "INSERT INTO bill (bill_date, grand_total) VALUES (@date, @total)",
                    con, transaction);

                cmdBill.Parameters.AddWithValue("@date", DateTime.Now.Date);
                cmdBill.Parameters.AddWithValue("@total", decimal.Parse(lblGrandTotal.Text));

                cmdBill.ExecuteNonQuery();

                // 2️⃣ Get last bill_id
                int billId = (int)cmdBill.LastInsertedId;

                // 3️⃣ Insert bill items
                foreach (DataGridViewRow row in tblBill.Rows)
                {
                    if (row.IsNewRow) continue;

                    MySqlCommand cmdItem = new MySqlCommand(
                        @"INSERT INTO bill_item 
                (bill_id, product_id, product_name, quantity, total, sale_date)
                VALUES (@bill_id, @pid, @pname, @qty, @total, @date)",
                        con, transaction);

                    cmdItem.Parameters.AddWithValue("@bill_id", billId);
                    cmdItem.Parameters.AddWithValue("@pid", row.Cells["pid"].Value);
                    cmdItem.Parameters.AddWithValue("@pname", row.Cells["pname"].Value);
                    cmdItem.Parameters.AddWithValue("@qty", row.Cells["qty"].Value);
                    cmdItem.Parameters.AddWithValue("@total", row.Cells["total"].Value);
                    cmdItem.Parameters.AddWithValue("@date", DateTime.Now.Date);

                    cmdItem.ExecuteNonQuery();
                }

                transaction.Commit();
                ExportBillPDF();
                ClearAll();

                MessageBox.Show("✅ Bill generated successfully!");

                

            }
            catch (Exception ex)
            {
                transaction.Rollback();
                MessageBox.Show("❌ Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
        private void ClearAll()
        {
            tblBill.Rows.Clear();
            txtQty.Clear();
            txtPrice.Clear();
            cmbProduct.SelectedIndex = -1;
            lblGrandTotal.Text = "0.00";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }
        private void ExportBillPDF()
        {
            try
            {
                string folderPath = Application.StartupPath + "\\Bills";

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fileName = "Bill_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";
                string fullPath = Path.Combine(folderPath, fileName);

                Document doc = new Document(PageSize.A4);
                PdfWriter.GetInstance(doc, new FileStream(fullPath, FileMode.Create));

                doc.Open();

                Paragraph title = new Paragraph("Cafe Billing Receipt");
                title.Alignment = Element.ALIGN_CENTER;
                doc.Add(title);

                doc.Add(new Paragraph("Date: " + DateTime.Now.ToString()));
                doc.Add(new Paragraph(" "));

                PdfPTable table = new PdfPTable(tblBill.Columns.Count);

                foreach (DataGridViewColumn column in tblBill.Columns)
                {
                    table.AddCell(column.HeaderText);
                }

                foreach (DataGridViewRow row in tblBill.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            table.AddCell(cell.Value?.ToString());
                        }
                    }
                }

                doc.Add(table);

                doc.Add(new Paragraph(" "));
                doc.Add(new Paragraph("Grand Total : " + lblGrandTotal.Text));

                doc.Close();

                MessageBox.Show("PDF Bill Exported Successfully!");

                // ⭐ THIS LINE OPENS THE BILL
                System.Diagnostics.Process.Start(fullPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
    class ProductItem
    {
        public string Name { get; set; }
        public int Id { get; set; }

        public ProductItem(string name, int id)
        {
            Name = name;
            Id = id;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
