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
using System.Globalization;
using Stock_Monitoring_System.Properties;
using System.IO;

namespace Stock_Monitoring_System
{
    public partial class Window_Register : Form
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string logs = "";

        public Window_Register()
        {
            InitializeComponent();
        }

        private void Window_Register_Load(object sender, EventArgs e)
        {
            conn.Open();
            showDepartments();
            conn.Close();
        }

        private void txtFirstName_TextChanged(object sender, EventArgs e)
        {
            txtFirstName.BackColor = Color.White;
        }

        private void txtLastName_TextChanged(object sender, EventArgs e)
        {
            txtLastName.BackColor = Color.White;
        }

        private void cboGender_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboGender.BackColor = Color.White;

            if (cboGender.SelectedItem.ToString() == "Female")
                picProfile.Image = Resources.Circled_User_Female__96px;

            if (cboGender.SelectedItem.ToString() == "Male")
                picProfile.Image = Resources.Circled_User_Male_96px;
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            txtUsername.BackColor = Color.White;
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            txtPassword.BackColor = Color.White;
        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            txtConfirmPassword.BackColor = Color.White;
        }

        private void cboAccountType_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboAccountType.BackColor = Color.White;
        }

        private void txtQuestion_TextChanged(object sender, EventArgs e)
        {
            txtQuestion.BackColor = Color.White;
        }

        private void txtAnswer_TextChanged(object sender, EventArgs e)
        {
            txtAnswer.BackColor = Color.White;
        }

        private void txtFirstName_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtFirstName);
        }

        private void txtLastName_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtLastName);
        }

        private void txtQuestion_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtQuestion);
        }

        private void txtAnswer_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtAnswer);
        }

        private void txtDesignation_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtDesignation);
        }

        private void cboDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboAccountType.Items.Clear();
            cboDepartment.BackColor = Color.White;

            if (cboDepartment.SelectedIndex >= 0)
            {
                if (cboDepartment.SelectedItem.ToString() == "Procurement Unit")
                    cboAccountType.Items.Add("User");

                else
                    cboAccountType.Items.Add("Other");
            }
        }

        private void cboQuestion_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboQuestion.BackColor = Color.White;

            if (cboQuestion.SelectedIndex == 5)
            {
                txtQuestion.Visible = true;
                txtQuestion.Focus();
            }

            else
                txtQuestion.Visible = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ifNotEmpty() == true)
            {
                if (txtQuestion.Visible == true)
                {
                    if (txtQuestion.Text != "")
                    {
                        if (txtUsername.Text != txtPassword.Text)
                        {
                            if (txtPassword.Text == txtConfirmPassword.Text)
                            {
                                conn.Open();

                                MemoryStream ms = new MemoryStream();
                                picProfile.Image.Save(ms, picProfile.Image.RawFormat);
                                byte[] img = ms.ToArray();

                                string sqlStatement = "SELECT * FROM accounts WHERE username = @username AND password = @password;";
                                MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                                cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                                cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                                MySqlDataReader reader = cmd.ExecuteReader();

                                int count = 0;
                                while (reader.Read())
                                    count++;

                                reader.Close();

                                if (count == 0)
                                {
                                    string sqlQuery = "INSERT INTO accounts VALUES (NULL, @firstName, @lastName, @username, @password, @accType, @designation, @department, @gender, @image, DATE_FORMAT(CURDATE(), '%M %d, %Y'), DATE_FORMAT(CURDATE(), '%M %d, %Y'), @question, @answer, 'Pending');";
                                    MySqlCommand comm = new MySqlCommand(sqlQuery, conn);
                                    comm.Parameters.AddWithValue("@firstName", txtFirstName.Text);
                                    comm.Parameters.AddWithValue("@lastName", txtLastName.Text);
                                    comm.Parameters.AddWithValue("@username", txtUsername.Text);
                                    comm.Parameters.AddWithValue("@password", txtPassword.Text);
                                    comm.Parameters.AddWithValue("@accType", cboAccountType.SelectedItem.ToString());
                                    comm.Parameters.AddWithValue("@designation", txtDesignation.Text);
                                    comm.Parameters.AddWithValue("@department", cboDepartment.SelectedItem.ToString());
                                    comm.Parameters.AddWithValue("@gender", cboGender.SelectedItem.ToString());
                                    comm.Parameters.AddWithValue("@image", img);
                                    comm.Parameters.AddWithValue("@dateModified", DateTime.Now);
                                    comm.Parameters.AddWithValue("@dateCreated", DateTime.Now);
                                    comm.Parameters.AddWithValue("@question", txtQuestion.Text);
                                    comm.Parameters.AddWithValue("@answer", txtAnswer.Text);
                                    comm.ExecuteNonQuery();

                                    logs = "Account registered:\n\tUsername: " + txtUsername.Text + "\n\tFirst Name: " + txtFirstName.Text + "\n\tLast Name: " + txtLastName.Text + "\n\tDepartment: " + cboDepartment.SelectedItem.ToString();
                                    addToLogs();

                                    Window_Login login = new Window_Login();
                                    login.Show();
                                    this.Hide();
                                }

                                else
                                {
                                    txtUsername.Text = "";
                                    txtPassword.Text = "";
                                    txtConfirmPassword.Text = "";
                                    txtBoxError(txtConfirmPassword);
                                    txtBoxError(txtPassword);
                                    txtBoxError(txtUsername);

                                    lblErrorMsg.Text = "Account exists.";
                                    timerErrorMsg.Enabled = true;
                                }

                                conn.Close();
                            }

                            else
                            {
                                txtConfirmPassword.Text = "";
                                txtBoxError(txtConfirmPassword);
                                txtBoxError(txtPassword);

                                lblErrorMsg.Text = "Passwords do not match!";
                                timerErrorMsg.Enabled = true;
                            }
                        }

                        else
                        {
                            txtPassword.Text = "";
                            txtBoxError(txtPassword);
                            txtBoxError(txtUsername);

                            lblErrorMsg.Text = "Username and password must not match!";
                            timerErrorMsg.Enabled = true;
                        }
                    }

                    else
                    {
                        txtBoxError(txtQuestion);
                        lblErrorMsg.Text = "Empty fields are not required!";
                        timerErrorMsg.Enabled = true;
                    }
                }

                else
                {
                    if (txtUsername.Text != txtPassword.Text)
                    {
                        if (txtPassword.Text == txtConfirmPassword.Text)
                        {
                            conn.Open();

                            MemoryStream ms = new MemoryStream();
                            picProfile.Image.Save(ms, picProfile.Image.RawFormat);
                            byte[] img = ms.ToArray();

                            string sqlStatement = "SELECT * FROM accounts WHERE username = @username AND password = @password;";
                            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                            cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                            cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                            MySqlDataReader reader = cmd.ExecuteReader();

                            int count = 0;
                            while (reader.Read())
                                count++;

                            reader.Close();

                            if (count == 0)
                            {
                                string sqlQuery = "INSERT INTO accounts VALUES (NULL, @firstName, @lastName, @username, @password, @accType, @designation, @department, @gender, @image, DATE_FORMAT(CURDATE(), '%M %d, %Y'), DATE_FORMAT(CURDATE(), '%M %d, %Y'), @question, @answer, 'Pending');";
                                MySqlCommand comm = new MySqlCommand(sqlQuery, conn);
                                comm.Parameters.AddWithValue("@firstName", txtFirstName.Text);
                                comm.Parameters.AddWithValue("@lastName", txtLastName.Text);
                                comm.Parameters.AddWithValue("@username", txtUsername.Text);
                                comm.Parameters.AddWithValue("@password", txtPassword.Text);
                                comm.Parameters.AddWithValue("@accType", cboAccountType.SelectedItem.ToString());
                                comm.Parameters.AddWithValue("@designation", txtDesignation.Text);
                                comm.Parameters.AddWithValue("@department", cboDepartment.SelectedItem.ToString());
                                comm.Parameters.AddWithValue("@gender", cboGender.SelectedItem.ToString());
                                comm.Parameters.AddWithValue("@image", img);
                                comm.Parameters.AddWithValue("@dateModified", DateTime.Now);
                                comm.Parameters.AddWithValue("@dateCreated", DateTime.Now);
                                comm.Parameters.AddWithValue("@question", cboQuestion.Text);
                                comm.Parameters.AddWithValue("@answer", txtAnswer.Text);
                                comm.ExecuteNonQuery();

                                logs = "Account registered:\n\tUsername: " + txtUsername.Text + "\n\tFirst Name: " + txtFirstName.Text + "\n\tLast Name: " + txtLastName.Text + "\n\tDepartment: " + cboDepartment.SelectedItem.ToString();
                                addToLogs();
                            }

                            Window_Login login = new Window_Login();
                            login.Show();
                            this.Hide();

                            conn.Close();
                        }

                        else
                        {
                            txtConfirmPassword.Text = "";
                            txtBoxError(txtConfirmPassword);
                            txtBoxError(txtPassword);

                            lblErrorMsg.Text = "Passwords do not match!";
                            timerErrorMsg.Enabled = true;
                        }
                    }

                    else
                    {
                        txtPassword.Text = "";
                        txtBoxError(txtPassword);
                        txtBoxError(txtUsername);

                        lblErrorMsg.Text = "Username and password must not match!";
                        timerErrorMsg.Enabled = true;
                    }
                }
            }

            else
            {
                if (txtAnswer.Text == "")
                    txtBoxError(txtAnswer);

                if (cboQuestion.SelectedIndex == -1)
                    cboError(cboQuestion);

                if (txtDesignation.Text == "")
                    txtBoxError(txtDesignation);

                if (cboDepartment.SelectedIndex < 0)
                    cboError(cboDepartment);

                if (cboAccountType.SelectedIndex == -1)
                    cboError(cboAccountType);

                if (txtConfirmPassword.Text == "")
                    txtBoxError(txtConfirmPassword);

                if (txtPassword.Text == "")
                    txtBoxError(txtPassword);

                if (txtUsername.Text == "")
                    txtBoxError(txtUsername);

                if (cboGender.SelectedIndex == -1)
                    cboError(cboGender);

                if (txtLastName.Text == "")
                    txtBoxError(txtLastName);

                if (txtFirstName.Text == "")
                    txtBoxError(txtFirstName);

                lblErrorMsg.Text = "Empty fields are not required!";
                timerErrorMsg.Enabled = true;
            }
        }

        public bool ifNotEmpty()
        {
            bool validation = false;
            if ((txtFirstName.Text != "") && (txtLastName.Text != "") && (cboGender.SelectedIndex != -1) && (txtUsername.Text != "") && (txtPassword.Text != "") && (txtConfirmPassword.Text != "") && (cboAccountType.SelectedIndex != -1) && (cboQuestion.SelectedIndex != -1) && (txtAnswer.Text != "") && (txtDesignation.Text != "") && (cboDepartment.SelectedIndex >= 0))
                validation = true;

            else
                validation = false;

            return validation;
        }

        public void txtBoxError(TextBox txtBox)
        {
            txtBox.BackColor = Color.LightSalmon;
            txtBox.Focus();
        }

        public void cboError(ComboBox cbo)
        {
            cbo.BackColor = Color.LightSalmon;
            cbo.Focus();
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

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void timerErrorMsg_Tick(object sender, EventArgs e)
        {
            progError.Increment(3);

            if (progError.Value == 100)
            {
                timerErrorMsg.Enabled = false;
                lblErrorMsg.Text = "";
                progError.Value = 0;
            }
        }

        private void firstLetterToUpper(TextBox txtBox)
        {
            if (txtBox.Text != "")
            {
                CultureInfo cultureInfo = System.Threading.Thread.CurrentThread.CurrentCulture;
                TextInfo textInfo = cultureInfo.TextInfo;
                txtBox.Text = textInfo.ToTitleCase(txtBox.Text);
            }
        }

        private void showDepartments()
        {
            string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Department';";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                cboDepartment.Items.Add(reader.GetString("choiceName"));

            reader.Read();
        }
    }
}
