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

namespace Stock_Monitoring_System
{
    public partial class Window_System_Lock : Form
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);

        public Window_System_Lock()
        {
            InitializeComponent();
        }

        private void btnUnlock_Click(object sender, EventArgs e)
        {
            if ((txtUsername.Text != "") && (txtPassword.Text != ""))
            {
                conn.Open();

                string sqlQuery = "SELECT username, password FROM accounts WHERE username = @username AND password = @password AND accountType = 'admin';";
                MySqlCommand comm = new MySqlCommand(sqlQuery, conn);
                comm.Parameters.AddWithValue("@username", txtUsername.Text);
                comm.Parameters.AddWithValue("@password", txtPassword.Text);
                MySqlDataReader reader = comm.ExecuteReader();

                int count = 0;
                while (reader.Read())
                    count++;

                reader.Close();

                if (count == 1)
                {
                    string sqlStatement = "UPDATE systemlock SET status = 'unlocked' WHERE status = 'locked';";
                    MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);

                    cmd.ExecuteNonQuery();

                    Window_Login login = new Window_Login();
                    login.Show();
                    this.Hide();
                }

                else
                {
                    lblErrorMsg.Text = "Account does not exist!";
                    timerErrorMsg.Enabled = true;

                    txtPassword.Text = "";
                    txtBoxError(txtPassword);
                    txtUsername.SelectionStart = 0;
                    txtUsername.SelectionLength = txtUsername.TextLength;
                    txtBoxError(txtUsername);
                }

                conn.Close();
            }

            else
            {
                lblErrorMsg.Text = "Empty fields are not allowed!";
                timerErrorMsg.Enabled = false;

                if (txtPassword.Text == "")
                    txtBoxError(txtPassword);

                if (txtUsername.Text == "")
                    txtBoxError(txtUsername);
            }
        }

        private void timerErrorMsg_Tick(object sender, EventArgs e)
        {
            progErrorMsg.Increment(3);

            if (progErrorMsg.Value == 100)
            {
                timerErrorMsg.Enabled = false;
                lblErrorMsg.Text = "";
                progErrorMsg.Value = 0;
            }
        }

        public void txtBoxError(TextBox txtBox)
        {
            txtBox.BackColor = Color.LightSalmon;
            txtBox.Focus();
        }
    }
}
