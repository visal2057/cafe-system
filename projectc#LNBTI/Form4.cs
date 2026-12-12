using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace projectc_LNBTI
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            this.ClientSize = new Size(1100, 700);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            sales sales1 = new sales();
            sales1.Show();
        }

        private void btnViewLogs_Click(object sender, EventArgs e)
        {
            try
            {
                string path = Program.LoginLogPath;

                if (File.Exists(path))
                {
                    txtLogs.Text = File.ReadAllText(path);
                }
                else
                {
                    MessageBox.Show("Log file not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
