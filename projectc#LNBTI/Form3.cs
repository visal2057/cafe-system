using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projectc_LNBTI
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            this.ClientSize = new Size(1100, 700);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bill bill1 = new bill();
            bill1.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}
