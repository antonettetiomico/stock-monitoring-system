using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Stock_Monitoring_System
{
    public partial class UserControl_Edit_Account : UserControl
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string logs = "";

        public UserControl_Edit_Account()
        {
            InitializeComponent();
        }

        private void UserControl_Edit_Account_Load(object sender, EventArgs e)
        {
            conn.Open();

            string sqlStatement = "SELECT * FROM accounts WHERE username = @username AND password = @password;";
            MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
            comm.Parameters.AddWithValue("@username", Window_Login.username);
            comm.Parameters.AddWithValue("@password", Window_Login.password);
            MySqlDataReader reader = comm.ExecuteReader();

            while (reader.Read())
            {
                txtFirstName.Text = reader.GetString("firstName");
                txtLastName.Text = reader.GetString("lastName");
                cboGender.SelectedItem = reader.GetString("gender");
                txtUserType.Text = reader.GetString("accountType");
                txtUsername.Text = reader.GetString("username");
                txtPassword.Text = reader.GetString("password");
                txtSecurityQuestion.Text = reader.GetString("securityQuestion");
                txtAnswer.Text = reader.GetString("answer");
            }

            reader.Close();

            conn.Close();
        }

        private void btnEditAccount_Click(object sender, EventArgs e)
        {
            if ((Window_Login.designation == "Municipal Mayor") || (Window_Login.designation == "Municipal Vice Mayor") || (Window_Login.designation == "Municipal Treasurer"))
            {
                btnEditAccount.Visible = false;
                btnSave.Visible = true;
                btnCancel.Visible = true;
                txtFirstName.Enabled = true;
                txtLastName.Enabled = true;
                txtSecurityQuestion.Enabled = true;
                txtAnswer.Enabled = true;
                cboGender.Enabled = true;
                txtPassword.Enabled = true;
                txtConfirmPassword.Visible = true;
                lblConfirmPassword.Visible = true;
                txtFirstName.Focus();
            }

            else
            {
                btnEditAccount.Visible = false;
                btnSave.Visible = true;
                btnCancel.Visible = true;
                txtFirstName.Enabled = true;
                txtLastName.Enabled = true;
                cboGender.Enabled = true;
                txtUsername.Enabled = true;
                txtPassword.Enabled = true;
                txtConfirmPassword.Visible = true;
                lblConfirmPassword.Visible = true;
                txtFirstName.Focus();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if ((txtFirstName.Text != "") && (txtLastName.Text != "") && (txtUsername.Text != "") && (txtPassword.Text != "") && (txtConfirmPassword.Text != ""))
            {
                if (txtConfirmPassword.Text == Window_Login.password)
                {
                    conn.Open();

                    //string sqlQuery = "SELECT * FROM accounts WHERE username = @username AND password = @password;";
                    //MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                    //cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                    //cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                    //MySqlDataReader dr = cmd.ExecuteReader();

                    //int count = 0;
                    //while (dr.Read())
                    //    count++;

                    //dr.Close();

                    //if (count == 0)
                    //{
                    string sqlStatement = "UPDATE accounts SET firstName = @firstName, lastName = @lastName, username = @username, password = @password, gender = @gender, securityQuestion = @question, answer = @answer WHERE username = @oldUser AND password = @oldPass;";
                    MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                    comm.Parameters.AddWithValue("@firstName", txtFirstName.Text);
                    comm.Parameters.AddWithValue("@lastName", txtLastName.Text);
                    comm.Parameters.AddWithValue("@username", txtUsername.Text);
                    comm.Parameters.AddWithValue("@password", txtPassword.Text);
                    comm.Parameters.AddWithValue("@gender", cboGender.SelectedItem);
                    comm.Parameters.AddWithValue("@question", txtSecurityQuestion.Text);
                    comm.Parameters.AddWithValue("@answer", txtAnswer.Text);
                    comm.Parameters.AddWithValue("@oldUser", Window_Login.username);
                    comm.Parameters.AddWithValue("@oldPass", Window_Login.password);
                    comm.ExecuteNonQuery();

                    logs = "Updated account:\n\tUser ID: " + Window_Login.userID + "\n\tName: " + Window_Login.name;
                    addToLogs();

                    btnEditAccount.Visible = true;
                    btnSave.Visible = false;
                    btnCancel.Visible = false;
                    txtFirstName.Enabled = false;
                    txtLastName.Enabled = false;
                    cboGender.Enabled = false;
                    txtUsername.Enabled = false;
                    txtPassword.Enabled = false;
                    txtSecurityQuestion.Enabled = false;
                    txtAnswer.Enabled = false;
                    txtConfirmPassword.Visible = false;
                    lblConfirmPassword.Visible = false;
                    //}

                    //else
                    //{
                    //    txtBoxError(txtPassword);
                    //    txtBoxError(txtUsername);
                    //    lblMsg.ForeColor = Color.LightSalmon;
                    //    lblMsg.Text = "Username and password exists.";
                    //}

                    conn.Close();
                }

                else
                {
                    txtBoxError(txtConfirmPassword);

                    lblMsg.ForeColor = Color.LightSalmon;
                    lblMsg.Text = "Incorrect password.";
                }
            }

            else
            {
                if (txtConfirmPassword.Text == "")
                    txtBoxError(txtConfirmPassword);

                if (txtPassword.Text == "")
                    txtBoxError(txtPassword);

                if (txtUsername.Text == "")
                    txtBoxError(txtUsername);

                if (txtLastName.Text == "")
                    txtBoxError(txtLastName);

                if (txtFirstName.Text == "")
                    txtBoxError(txtFirstName);

                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "Empty field(s) not allowed!";
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            btnEditAccount.Visible = true;
            btnSave.Visible = false;
            btnCancel.Visible = false;
            txtFirstName.Enabled = false;
            txtLastName.Enabled = false;
            cboGender.Enabled = false;
            txtUsername.Enabled = false;
            txtPassword.Enabled = false;
            txtConfirmPassword.Visible = false;
            lblConfirmPassword.Visible = false;
        }

        private void timerMsg_Tick(object sender, EventArgs e)
        {
            progMsg.Increment(3);

            if (progMsg.Value == 100)
            {
                timerMsg.Enabled = false;
                progMsg.Value = 0;
                lblMsg.Text = "";
            }
        }

        private void txtBoxError(TextBox txtBox)
        {
            txtBox.Text = "";
            txtBox.BackColor = Color.LightSalmon;
            txtBox.Focus();
        }

        private void addToLogs()
        {
            string sqlStatement = "INSERT INTO logs VALUES (@description, @accountType, @userID, @name, @date);";
            MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
            comm.Parameters.AddWithValue("@description", logs);
            comm.Parameters.AddWithValue("@accountType", Window_Login.accountType);
            comm.Parameters.AddWithValue("@userID", Window_Login.userID);
            comm.Parameters.AddWithValue("@name", Window_Login.name);
            comm.Parameters.AddWithValue("@date", DateTime.Now);
            comm.ExecuteNonQuery();
        }
    }
}
