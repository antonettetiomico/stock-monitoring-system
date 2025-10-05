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
    public partial class UserControl_Manage_User_Profiles : UserControl
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string logs = "", searchCategory = "";

        public UserControl_Manage_User_Profiles()
        {
            InitializeComponent();
        }

        private void UserControl_Manage_User_Profiles_Load(object sender, EventArgs e)
        {
            conn.Open();
            showConfirmed();
            showPending();
            cboSearchCategory.SelectedIndex = 0;
            dgProfiles_Click(sender, e);
            conn.Close();
        }

        private void dgPendingAccounts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgPendingAccounts.Rows.Count > 0)
            {
                if (dgPendingAccounts.CurrentCell.Selected == true)
                {
                    conn.Open();
                    string sqlStatement = "UPDATE accounts SET status = 'Confirmed' WHERE userID = @userID;";
                    MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                    cmd.Parameters.AddWithValue("@userID", dgPendingAccounts.SelectedCells[0].Value);
                    cmd.ExecuteNonQuery();

                    dgPendingAccounts.DataSource = null;
                    dgPendingAccounts.Rows.Clear();
                    dgPendingAccounts.Columns.Clear();
                    dgProfiles.DataSource = null;
                    dgProfiles.Rows.Clear();
                    dgProfiles.Columns.Clear();
                    showConfirmed();
                    showPending();
                    conn.Close();
                }
            }
        }

        private void cboSearchCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSearchCategory.SelectedIndex >= 0)
            {
                if (cboSearchCategory.SelectedItem.ToString() == "First Name")
                    searchCategory = "firstName";

                if (cboSearchCategory.SelectedItem.ToString() == "Last Name")
                    searchCategory = "lastName";

                if (cboSearchCategory.SelectedItem.ToString() == "User Type")
                    searchCategory = "accountType";

                if (cboSearchCategory.SelectedItem.ToString() == "Deoartment")
                    searchCategory = "department";
            }
        }

        private void btnChangeUserType_Click(object sender, EventArgs e)
        {
            cboUserType.Enabled = true;
            cboUserType.Focus();
            btnOK.Visible = true;
            btnCancel.Visible = true;
            btnChangeUserType.Enabled = false;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            cboUserType.Enabled = false;
            btnOK.Visible = false;
            btnCancel.Visible = false;
            btnChangeUserType.Enabled = true;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            conn.Open();

            string sqlStatement = "UPDATE accounts SET accountType = @accType WHERE username = @username AND password = @password;";
            MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
            comm.Parameters.AddWithValue("@accType", cboUserType.SelectedItem);
            comm.Parameters.AddWithValue("@username", txtUsername.Text);
            comm.Parameters.AddWithValue("@password", txtPassword.Text);
            comm.ExecuteNonQuery();

            cboUserType.Enabled = false;
            btnOK.Visible = false;
            btnCancel.Visible = false;
            btnChangeUserType.Enabled = true;
            txtSearch.Focus();

            showConfirmed();

            conn.Close();
        }

        private void showConfirmed()
        {
            string sqlStatement = "SELECT userID AS 'User ID', firstName AS 'First Name', lastName AS 'Last Name', username AS 'Username', password AS 'Password', accountType AS 'Account Type', designation AS 'Designation', department AS 'Department', gender AS 'Gender', dateCreated AS 'Date Registered' FROM accounts WHERE status = 'Confirmed';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "accounts");
            dgProfiles.DataSource = dataSet;
            dgProfiles.DataMember = "accounts";
        }

        private void showPending()
        {
            string sqlStatement = "SELECT userID AS 'User ID', firstName AS 'First Name', lastName AS 'Last Name', designation AS 'Designation', department AS 'Department', gender AS 'Gender', dateCreated AS 'Date Registered' FROM accounts WHERE status = 'Pending';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "accounts");
            dgPendingAccounts.DataSource = dataSet;
            dgPendingAccounts.DataMember = "accounts";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            conn.Open();

            if (txtSearch.Text != "")
            {
                string sqlStatement = "SELECT userID AS 'User ID', firstName AS 'First Name', lastName AS 'Last Name', username AS 'Username', password AS 'Password', accountType AS 'Account Type', designation AS 'Designation', department AS 'Department', gender AS 'Gender', dateCreated AS 'Date Registered', status AS 'Status' FROM accounts WHERE " + searchCategory + " LIKE '%" + txtSearch.Text + "%' AND status = 'Confirmed';";
                MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
                DataSet dataSet = new DataSet();
                adapter.Fill(dataSet, "accounts");
                dgProfiles.DataSource = dataSet;
                dgProfiles.DataMember = "accounts";
            }

            else
                showConfirmed();

            conn.Close();
        }

        private void dgProfiles_Click(object sender, EventArgs e)
        {
            btnChangeUserType.Enabled = true;
            txtFirstName.Text = dgProfiles.SelectedCells[1].Value.ToString();
            txtLastName.Text = dgProfiles.SelectedCells[2].Value.ToString();
            txtGender.Text = dgProfiles.SelectedCells[8].Value.ToString();
            cboUserType.SelectedItem = dgProfiles.SelectedCells[5].Value.ToString();
            txtUsername.Text = dgProfiles.SelectedCells[3].Value.ToString();
            txtPassword.Text = dgProfiles.SelectedCells[4].Value.ToString();
            txtDepartment.Text = dgProfiles.SelectedCells[7].Value.ToString();
            txtDateRegistered.Text = dgProfiles.SelectedCells[9].Value.ToString();
        }
    }
}
