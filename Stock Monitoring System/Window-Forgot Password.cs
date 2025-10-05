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
    public partial class Window_Forgot_Password : Form
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        static string question = "", answer = "";

        public Window_Forgot_Password()
        {
            InitializeComponent();
        }

        private void txtNewPassword_TextChanged(object sender, EventArgs e)
        {
            txtNewPassword.BackColor = Color.White;
        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            txtConfirmPassword.BackColor = Color.White;
        }

        private void txtAnswer_TextChanged(object sender, EventArgs e)
        {
            txtAnswer.BackColor = Color.White;
        }

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                conn.Open();

                string sqlQuery = "SELECT username, securityQuestion, answer FROM accounts WHERE username = @username;";
                MySqlCommand comm = new MySqlCommand(sqlQuery, conn);
                comm.Parameters.AddWithValue("@username", txtUsername.Text);
                MySqlDataReader reader = comm.ExecuteReader();

                int count = 0;
                while (reader.Read())
                {
                    count++;
                    question = reader.GetString("securityQuestion");
                    answer = reader.GetString("answer");
                }

                reader.Close();

                if (count == 1)
                {
                    this.Size = new Size(300, 310);
                    txtUsername.Enabled = false;
                    lblQuestion.Text = question;
                    txtNewPassword.Focus();
                }

                else
                {
                    lblErrorMsg1.Text = "Username does not exist.";
                    timerErrorMsg.Enabled = true;
                }

                conn.Close();
            }
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            if ((txtNewPassword.Text != "") && (txtConfirmPassword.Text != "") && (txtAnswer.Text != ""))
            {
                if (txtNewPassword.Text == txtConfirmPassword.Text)
                {
                    if (txtAnswer.Text == answer)
                    {
                        conn.Open();

                        string sqlQuery = "UPDATE accounts SET password = @password WHERE username = @username;";
                        MySqlCommand comm = new MySqlCommand(sqlQuery, conn);
                        comm.Parameters.AddWithValue("@password", txtNewPassword.Text);
                        comm.Parameters.AddWithValue("@username", txtUsername.Text);
                        comm.ExecuteNonQuery();

                        Window_Login login = new Window_Login();
                        login.Show();
                        this.Hide();

                        conn.Close();
                    }

                    else
                    {
                        lblErrorMsg2.Text = "Wrong answer.";
                        timerErrorMsg.Enabled = true;

                        txtAnswer.Text = "";
                        txtBoxError(txtAnswer);
                    }
                }

                else
                {
                    lblErrorMsg2.Text = "Passwords do not match!";
                    timerErrorMsg.Enabled = true;

                    txtConfirmPassword.Text = "";
                    txtBoxError(txtConfirmPassword);
                    txtBoxError(txtNewPassword);
                }
            }

            else
            {
                lblErrorMsg2.Text = "Empty fields are not allowed!";
                timerErrorMsg.Enabled = true;

                if (txtAnswer.Text == "")
                    txtBoxError(txtAnswer);

                if (txtConfirmPassword.Text == "")
                    txtBoxError(txtConfirmPassword);

                if (txtNewPassword.Text == "")
                    txtBoxError(txtNewPassword);
            }
        }

        private void timerErrorMsg_Tick(object sender, EventArgs e)
        {
            progErrorMsg.Increment(3);

            if (progErrorMsg.Value == 100)
            {
                timerErrorMsg.Enabled = false;
                lblErrorMsg1.Text = "";
                lblErrorMsg2.Text = "";
                progErrorMsg.Value = 0;
            }
        }

        public void txtBoxError(TextBox txtBox)
        {
            txtBox.BackColor = Color.LightSalmon;
            txtBox.Focus();
        }

        private void Window_Forgot_Password_FormClosing(object sender, FormClosingEventArgs e)
        {
            Window_Login login = new Window_Login();
            this.Hide();
            login.Show();
        }
    }
}
