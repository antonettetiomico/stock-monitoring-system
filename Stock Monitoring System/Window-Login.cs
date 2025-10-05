using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Stock_Monitoring_System.Properties;
using MySql.Data.MySqlClient;
using System.Configuration;

namespace Stock_Monitoring_System
{
    public partial class Window_Login : Form
    {
        public static string connectionString = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;
        MySqlConnection conn = new MySqlConnection(connectionString);
        public static string systemLockStatus = "unlocked", userID = "", name = "", accountType = "", username = "", password = "", gender = "", department = "", designation = "", logs = "";
        static int systemLock = 0;

        public Window_Login()
        {
            InitializeComponent();
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            txtUsername.BackColor = Color.White;
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            txtPassword.BackColor = Color.White;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if ((txtUsername.Text != "") && (txtPassword.Text != ""))
            {
                conn.Open();

                string sqlQuery = "SELECT username, password, status FROM accounts WHERE username = @username AND password = @password;";
                MySqlCommand comm = new MySqlCommand(sqlQuery, conn);
                comm.Parameters.AddWithValue("@username", txtUsername.Text);
                comm.Parameters.AddWithValue("@password", txtPassword.Text);
                MySqlDataReader reader = comm.ExecuteReader();

                int count = 0;
                string status = "";
                while (reader.Read())
                {
                    count++;
                    status = reader.GetString("status");
                }

                reader.Close();

                if (count == 1)
                {
                    if (status == "Confirmed")
                    {
                        string sqlWord = "SELECT userID, firstName, lastName, gender, accountType, department, designation FROM accounts WHERE username = @username AND password = @password;";
                        MySqlCommand command = new MySqlCommand(sqlWord, conn);
                        command.Parameters.AddWithValue("@username", txtUsername.Text);
                        command.Parameters.AddWithValue("@password", txtPassword.Text);
                        MySqlDataReader dr = command.ExecuteReader();

                        while (dr.Read())
                        {
                            name = dr.GetString("firstName") + " " + dr.GetString("lastName");
                            gender = dr.GetString("gender");
                            username = txtUsername.Text;
                            password = txtPassword.Text;
                            userID = dr.GetString("userID");
                            accountType = dr.GetString("accountType");
                            department = dr.GetString("department");
                            designation = dr.GetString("designation");
                        }

                        dr.Close();

                        if (department == "Procurement Unit")
                        {
                            Window_Main_Menu mainMenu = new Window_Main_Menu();
                            mainMenu.Show();
                            this.Hide();
                        }

                        else if ((designation == "Municipal Mayor") || (designation == "Municipal Vice Mayor") || (designation == "Municipal Treasurer"))
                        {
                            Window_Board_Menu boardMenu = new Window_Board_Menu();
                            boardMenu.Show();
                            this.Hide();
                        }

                        else
                        {
                            Window_Other_Menu otherMenu = new Window_Other_Menu();
                            otherMenu.Show();
                            this.Hide();
                        }

                        logs = "Logged in";
                        addToLogs();
                    }

                    else
                    {
                        lblErrorMsg.Text = "Sorry, your account is not yet confirmed. Try again later.";
                        timerErrorMsg.Enabled = true;
                        txtPassword.Text = "";
                        txtUsername.Text = "";
                        txtBoxError(txtPassword);
                        txtBoxError(txtUsername);
                    }
                }

                else
                {
                    logs = "Attempted log in:\n\tUsername: " + txtUsername.Text + "\n\tPassword: " + txtPassword.Text;
                    addToLogs();

                    systemLock++;

                    if (systemLock == 2)
                        MessageBox.Show("Warning! 2 failed login attempts! System will be locked after 3 failed attempts.", "Notice!", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    if (systemLock == 3)
                    {
                        string sqlStatement = "UPDATE systemlock SET status = 'locked' WHERE status = 'unlocked'";
                        MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                        cmd.ExecuteNonQuery();

                        Window_System_Lock wSysLock = new Window_System_Lock();
                        wSysLock.Show();
                        this.Hide();
                    }

                    lblErrorMsg.Text = "Account does not exist!";
                    timerErrorMsg.Enabled = true;
                    txtPassword.Text = "";
                    txtUsername.Text = "";
                    txtBoxError(txtPassword);
                    txtBoxError(txtUsername);
                }

                conn.Close();
            }

            else
            {
                lblErrorMsg.Text = "Empty fields are not allowed!";
                timerErrorMsg.Enabled = true;

                if (txtPassword.Text == "")
                    txtBoxError(txtPassword);

                if (txtUsername.Text == "")
                    txtBoxError(txtUsername);
            }
        }

        private void btnForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Window_Forgot_Password forgotPass = new Window_Forgot_Password();
            forgotPass.Show();
            this.Hide();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnLogin_Click(sender, e);
        }

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                e.SuppressKeyPress = true;
        }

        private void btnNoAccount_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Window_Register register = new Window_Register();
            register.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnConfiguration_Click(object sender, EventArgs e)
        {
            Window_Test_Connection test = new Window_Test_Connection();
            test.Show();
            this.Hide();
        }

        private void btnExit_MouseHover(object sender, EventArgs e)
        {
            btnExit.Image = Resources.Cancel_Light_96px;
        }

        private void btnExit_MouseLeave(object sender, EventArgs e)
        {
            btnExit.Image = Resources.Cancel_96px;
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

        private void txtBoxError(TextBox txtBox)
        {
            txtBox.BackColor = Color.LightSalmon;
            txtBox.Focus();
        }

        private void addToLogs()
        {
            string sqlStatement = "INSERT INTO logs VALUES (@description, @accountType, @userID, @name, @date);";
            MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
            comm.Parameters.AddWithValue("@description", logs);
            comm.Parameters.AddWithValue("@accountType", accountType);
            comm.Parameters.AddWithValue("@userID", userID);
            comm.Parameters.AddWithValue("@name", name);
            comm.Parameters.AddWithValue("@date", DateTime.Now);
            comm.ExecuteNonQuery();
        }
    }
}
