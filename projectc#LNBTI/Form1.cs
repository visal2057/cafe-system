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
using System.IO;


namespace projectc_LNBTI
{
    public partial class Form1 : Form
    {
        MySqlConnection con = new MySqlConnection(Program.DatabaseConnectionString);

        public Form1()
        {
            InitializeComponent();
            this.ClientSize = new Size(1100, 700);

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textUser_TextChanged(object sender, EventArgs e)
        {

        }

        private void textPass_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            String username = textUser.Text;
            String password = textPass.Text;
            bool loginSuccess = false;

            // ADMIN LOGIN
            if (username == "admin" && MatchesConfiguredPassword(password, "CAFE_FOUR_ADMIN_PASSWORD"))
            {
                MessageBox.Show("                           Login Success                           ");
                Form2 form2 = new Form2();
                form2.Show();
                loginSuccess = true;
            }

            // MANAGER LOGIN
            else if (username == "manager" && MatchesConfiguredPassword(password, "CAFE_FOUR_MANAGER_PASSWORD"))
            {
                MessageBox.Show("                           Login Success                           ");
                Form4 form4 = new Form4();
                form4.Show();
                loginSuccess = true;
            }

            // CASHIER LOGIN FROM DATABASE
            else
            {
                try
                {
                    con.Open();

                    MySqlCommand cmd = new MySqlCommand(
                        "SELECT * FROM cashier WHERE cashier_name=@user AND password=@pass",
                        con);

                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);

                    MySqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        MessageBox.Show("                           Login Success                           ");

                        Form3 form3 = new Form3();
                        form3.Show();
                        loginSuccess = true;
                    }
                    else
                    {
                        MessageBox.Show("                           Login Error                             ");
                    }

                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            WriteLoginLog(username, loginSuccess);
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
        private static bool MatchesConfiguredPassword(string suppliedPassword, string variableName)
        {
            string configuredPassword = Environment.GetEnvironmentVariable(variableName);
            return !string.IsNullOrEmpty(configuredPassword) && suppliedPassword == configuredPassword;
        }

        private void WriteLoginLog(string username, bool success)
        {
            // Full path to log file
            string logFilePath = Program.LoginLogPath;

            // Ensure the folder exists
            Directory.CreateDirectory(Path.GetDirectoryName(logFilePath));

            // Build log line
            string status = success ? "SUCCESS" : "FAILED";
            string logLine = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {username} login {status}";

            // Append log line to file
            File.AppendAllText(logFilePath, logLine + Environment.NewLine);
        }

    }
}
