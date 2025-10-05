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
    public partial class UserControl_Logs : UserControl
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string searchCategory = "";

        public UserControl_Logs()
        {
            InitializeComponent();
        }

        private void UserControl_Logs_Load(object sender, EventArgs e)
        {
            conn.Open();

            showData();

            conn.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            conn.Open();

            if (txtSearch.Text != "")
            {
                string sqlStatement = "SELECT date AS 'Date', userID AS 'User ID', name AS 'Name', accountType AS 'Account Type', description AS 'Activity' FROM logs WHERE " + searchCategory + " LIKE '%" + txtSearch.Text + "%' ORDER BY date DESC;";
                MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
                DataSet ds = new DataSet();
                adapter.Fill(ds, "logs");
                dgLogs.DataSource = ds;
                dgLogs.DataMember = "logs";
            }

            else
                showData();

            conn.Close();
        }

        private void cboSearchCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSearchCategory.SelectedItem.ToString() == "Account Type")
            {
                searchCategory = "accountType";
                lblSearchInstructions.Text = "Enter account type to search..";
            }

            if (cboSearchCategory.SelectedItem.ToString() == "Date")
            {
                searchCategory = "date";
                lblSearchInstructions.Text = "Enter date to search..";
            }

            if (cboSearchCategory.SelectedItem.ToString() == "Description")
            {
                searchCategory = "description";
                lblSearchInstructions.Text = "Enter description to search..";
            }

            if (cboSearchCategory.SelectedItem.ToString() == "Name")
            {
                searchCategory = "name";
                lblSearchInstructions.Text = "Enter name to search..";
            }
        }

        public void showData()
        {
            string sqlStatement = "SELECT date AS 'Date', userID AS 'User ID', name AS 'Name', accountType AS 'Account Type', description AS 'Activity' FROM logs ORDER BY date DESC;";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet ds = new DataSet();
            adapter.Fill(ds, "logs");
            dgLogs.DataSource = ds;
            dgLogs.DataMember = "logs";
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (cboSearchCategory.SelectedIndex < 0)
                cboSearchCategory.Focus();
        }
    }
}
