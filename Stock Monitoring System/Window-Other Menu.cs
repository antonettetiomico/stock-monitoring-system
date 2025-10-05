using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using MySql.Data.MySqlClient;
using MySql.Data;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using Stock_Monitoring_System.Properties;

namespace Stock_Monitoring_System
{
    public partial class Window_Other_Menu : Form
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string logs = "";

        public Window_Other_Menu()
        {
            InitializeComponent();
        }

        private void Window_Other_Menu_Load(object sender, EventArgs e)
        {
            lblName.Text = Window_Login.name + " (" + Window_Login.accountType + ")";

            conn.Open();

            string sqlQuery = "SELECT image FROM accounts WHERE username = '" + Window_Login.username + "' AND password = '" + Window_Login.password + "';";
            MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
            MySqlDataReader dr = cmd.ExecuteReader();

            string empty = "";
            while (dr.Read())
            {
                if (dr["image"] != DBNull.Value)
                    empty = "not empty";

                else
                    empty = "";
            }

            dr.Close();

            if (empty != "")
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                byte[] img = (byte[])table.Rows[0][0];
                MemoryStream ms = new MemoryStream(img);
                picProfile.Image = Image.FromStream(ms);
                adapter.Dispose();
            }

            else
            {
                if (Window_Login.gender == "Female")
                    picProfile.Image = Resources.Circled_User_Female__96px;

                if (Window_Login.gender == "Male")
                    picProfile.Image = Resources.Circled_User_Male_96px;
            }

            showGeneratedRequests();
            showAvailableItems();

            conn.Close();
        }

        private void btnUserProfile_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Edit your Profile";
            panelUserControl.Controls.Clear();
            panelUserControl.Width = 34;
            var myControl = new UserControl_Edit_Account();
            panelUserControl.Controls.Add(myControl);
            timerPanelShow.Enabled = true;
            picProfile.Enabled = true;
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Stock Monitoring System";
            btnUserProfile.BackColor = Color.Black;
            btnCreatePurchaseRequest.BackColor = Color.Black;
            timerPanelHide.Enabled = true;
            picProfile.Enabled = false;
        }

        private void picProfile_DoubleClick(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Choose Image(*.jpg; *.png) | *.jpg; *.png";
            if (ofd.ShowDialog() == DialogResult.OK)
                picProfile.Image = Image.FromFile(ofd.FileName);

            MemoryStream ms = new MemoryStream();
            picProfile.Image.Save(ms, picProfile.Image.RawFormat);
            byte[] img = ms.ToArray();

            conn.Open();
            string sqlStatement = "UPDATE accounts SET image = @img WHERE username = @username AND password = @password";
            MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
            comm.Parameters.AddWithValue("@img", img);
            comm.Parameters.AddWithValue("@username", Window_Login.username);
            comm.Parameters.AddWithValue("@password", Window_Login.password);
            comm.ExecuteNonQuery();

            conn.Close();
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            conn.Open();

            logs = "Logged out";
            addToLogs();

            Window_Login login = new Window_Login();
            login.Show();
            this.Hide();

            conn.Close();
        }

        private void btnCreatePurchaseRequest_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Create a Purchase Request";
            panelUserControl.Controls.Clear();
            panelUserControl.Width = 34;
            var myControl = new UserControl_Purchase_Request();
            panelUserControl.Controls.Add(myControl);
            timerPanelShow.Enabled = true;
        }

        private void timerPanelHide_Tick(object sender, EventArgs e)
        {
            if (panelUserControl.Width == 34)
                timerPanelHide.Enabled = false;

            else
                panelUserControl.Width -= 80;

            panelUserControl.Controls.Clear();
        }

        private void timerPanelShow_Tick(object sender, EventArgs e)
        {
            if (panelUserControl.Width == 834)
                timerPanelShow.Enabled = false;

            else
                panelUserControl.Width += 80;
        }

        private void timerDateTime_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = Convert.ToString(DateTime.Now);
        }

        private void timerUpdate_Tick(object sender, EventArgs e)
        {
            SqlHelper helper = new SqlHelper(Window_Login.connectionString);
            if (conn.State == ConnectionState.Open)
            {
                dgGeneratedRequests.DataSource = null;
                dgGeneratedRequests.Rows.Clear();
                dgGeneratedRequests.Columns.Clear();
                showGeneratedRequests();
                dgItems.DataSource = null;
                dgItems.Rows.Clear();
                dgItems.Columns.Clear();
                showAvailableItems();
            }

            else
            {
                conn.Open();
                dgGeneratedRequests.DataSource = null;
                dgGeneratedRequests.Rows.Clear();
                dgGeneratedRequests.Columns.Clear();
                showGeneratedRequests();
                dgItems.DataSource = null;
                dgItems.Rows.Clear();
                dgItems.Columns.Clear();
                showAvailableItems();
                conn.Close();
            }
        }

        private void txtBoxError(TextBox txtBox)
        {
            txtBox.Text = "";
            txtBox.BackColor = Color.LightSalmon;
            txtBox.Focus();
        }

        private void cboError(ComboBox cbo)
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

        private void showGeneratedRequests()
        {
            string sqlStatement = "SELECT prNo AS 'Purchase Request No.', totalNoOfItems AS 'No. of Items', department AS 'Department', requestedBy AS 'Requested By', municipalTreasurer AS 'Municipal Treasurer', approvedBy AS 'Approved By', status AS 'Status' FROM purchaseRequests WHERE department = '" + Window_Login.department + "';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "purchaseRequests");
            dgGeneratedRequests.DataSource = dataSet;
            dgGeneratedRequests.DataMember = "purchaseRequests";
        }

        private void showAvailableItems()
        {
            string sqlStatement = "SELECT itemDescription AS 'Item Description', COUNT(itemDescription) AS 'Quantity', unit AS 'Unit', department AS 'Department', dateSaved AS 'Date Received in Stock', status AS 'Status' FROM items WHERE department = 'Stock' AND status = 'Pending to claim for " + Window_Login.department + " Department' GROUP BY itemDescription;";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "items");
            dgItems.DataSource = dataSet;
            dgItems.DataMember = "items";
        }

        private void cboFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboFilter.SelectedItem.ToString() == "All")
                showGeneratedRequests();

            else
            {
                string sqlStatement = "SELECT prNo AS 'Purchase Request No.', totalNoOfItems AS 'No. of Items', department AS 'Department', requestedBy AS 'Requested By', municipalTreasurer AS 'Municipal Treasurer', approvedBy AS 'Approved By', status AS 'Status' FROM purchaseRequests WHERE department = '" + Window_Login.department + "' AND status = '" + cboFilter.Text + "';";
                MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
                DataSet dataSet = new DataSet();
                adapter.Fill(dataSet, "purchaseRequests");
                dgGeneratedRequests.DataSource = dataSet;
                dgGeneratedRequests.DataMember = "purchaseRequests";
            }
        }

        private void dgGeneratedRequests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgGeneratedRequests.Rows.Count > 0)
            {
                if ((dgGeneratedRequests.SelectedCells[6].Value.ToString() == "Rejected") || (dgGeneratedRequests.SelectedCells[6].Value.ToString() == "Rejected by Treasurer"))
                {
                    conn.Open();

                    string sqlStatement = "SELECT comment FROM purchaseRequests WHERE prNo = @prNo;";
                    MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                    cmd.Parameters.AddWithValue("@prNo", dgGeneratedRequests.SelectedCells[0].Value);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                        txtComments.Text = reader.GetString("comment");

                    reader.Close();

                    btnView.Enabled = true;

                    conn.Close();
                }
            }
        }
    }
}
