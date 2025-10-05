using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Stock_Monitoring_System.Properties;
using CrystalDecisions.CrystalReports.Engine;

namespace Stock_Monitoring_System
{
    public partial class Window_Main_Menu : Form
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string logs = "";

        public Window_Main_Menu()
        {
            InitializeComponent();
        }

        private void Window_Main_Menu_Load(object sender, EventArgs e)
        {
            lblName.Text =  Window_Login.name + " (" + Window_Login.accountType + ")";

            if (Window_Login.accountType == "User")
            {
                btnOtherUsers.Visible = false;
                btnSettings.Visible = false;
                btnLogs.Visible = false;
            }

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

            if (Window_Login.accountType == "Admin")
            {
                string sqlStatement = "SELECT * FROM choices;";
                MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                MySqlDataReader reader = comm.ExecuteReader();

                int count = 0;
                while (reader.Read())
                    count++;

                reader.Close();

                if (count == 0)
                {
                    lblTitle.Text = "Settings";
                    MessageBox.Show("Please insert the necessary information to optimize the system.", "Notice!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnUserProfile.Enabled = false;
                    btnDisposal.Enabled = false;
                    btnInspection.Enabled = false;
                    btnOtherUsers.Enabled = false;
                    btnBackupAndRestore.Enabled = false;
                    btnLogs.Enabled = false;
                    btnSettings_Click(sender, e);
                }

                checkPendingUsers();
            }

            else
                btnSettings.Visible = false;

            showPendingOrders();
            showPendingRequests();
            showProcurementPRs();

            conn.Close();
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

        private void timerDateTime_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = Convert.ToString(DateTime.Now);
        }

        private void btnStocks_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Move Stocks";
            panelUserControl.Controls.Clear();
            panelUserControl.Width = 34;
            var myControl = new UserControl_Move_Stocks();
            panelUserControl.Controls.Add(myControl);
            timerPanelShow.Enabled = true;
        }

        private void btnViewItems_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "View Items";
            panelUserControl.Controls.Clear();
            panelUserControl.Width = 34;
            var myControl = new UserControl_View_Items();
            panelUserControl.Controls.Add(myControl);
            timerPanelShow.Enabled = true;
        }

        private void btnPurchaseRequest_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Create a Purchase Request";
            panelUserControl.Controls.Clear();
            panelUserControl.Width = 34;
            var myControl = new UserControl_Purchase_Request();
            panelUserControl.Controls.Add(myControl);
            timerPanelShow.Enabled = true;
        }

        private void btnPurchaseOrder_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Create a Purchase Order";
            panelUserControl.Controls.Clear();
            panelUserControl.Width = 34;
            var myControl = new UserControl_Purchase_Order();
            panelUserControl.Controls.Add(myControl);
            timerPanelShow.Enabled = true;
        }

        private void btnPrintBarcode_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            conn.Open();
            string sqlStatement = "SELECT itemID FROM items WHERE printStatus = 'Pending' ORDER BY length(itemID), itemID ASC;";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = cmd.ExecuteReader();

            int count = 0;
            while (reader.Read())
                count++;
            reader.Close();

            if (count > 0)
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
                DataSet dataSet = new DataSet();
                DataTable dataTable = new DataTable();
                adapter.Fill(dataSet, "items");
                dataTable = dataSet.Tables["items"];

                foreach (DataRow row in dataTable.Rows)
                {
                    string sqlQuery = "UPDATE items SET printStatus = 'Generated' WHERE itemID = @itemID;";
                    MySqlCommand command = new MySqlCommand(sqlQuery, conn);
                    command.Parameters.AddWithValue("@itemID", row[0].ToString());
                    command.ExecuteNonQuery();
                }

                DataTable dt = new DataTable();
                Window_Reports reports = new Window_Reports();
                ReportDocument rptDoc = new Report_Barcodes();
                dt.Columns.Add("Item ID");
                dt.Columns.Add("Item Name");

                foreach (DataRow row in dataTable.Rows)
                {
                    string barcode = "*" + row[0].ToString() + "*";
                    dt.Rows.Add(barcode, row[0].ToString());
                }

                logs = "Printed barcodes.";
                addToLogs();

                rptDoc.SetDataSource(dt);
                reports.crystalReportViewer.ReportSource = rptDoc;
                reports.Show();
            }

            else
            {
                MessageBox.Show("There are no pending barcodes to print.", "Print Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            conn.Close();
            Cursor.Current = Cursors.Default;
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

        private void btnInspection_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Create Inspection Report";
            panelUserControl.Controls.Clear();
            panelUserControl.Width = 34;
            var myControl = new UserControl_Inspection();
            panelUserControl.Controls.Add(myControl);
            timerPanelShow.Enabled = true;
        }

        private void btnDisposal_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Create Disposal Report";
            panelUserControl.Controls.Clear();
            panelUserControl.Width = 34;
            var myControl = new UserControl_Disposal_Report();
            panelUserControl.Controls.Add(myControl);
            timerPanelShow.Enabled = true;
        }

        private void btnOtherUsers_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Manage Other User Accounts";
            picConfirmationWarning.BackColor = Color.FromArgb(67, 68, 63);
            panelUserControl.Controls.Clear();
            panelUserControl.Width = 34;
            var myControl = new UserControl_Manage_User_Profiles();
            panelUserControl.Controls.Add(myControl);
            timerPanelShow.Enabled = true;
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Settings";
            panelUserControl.Controls.Clear();
            panelUserControl.Width = 34;
            var myControl = new UserControl_Setup();
            panelUserControl.Controls.Add(myControl);
            timerPanelShow.Enabled = true;
        }

        private void btnBackupAndRestore_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Backup and Restore";
            panelUserControl.Controls.Clear();
            panelUserControl.Width = 34;
            var myControl = new UserControl_Backup_and_Restore();
            panelUserControl.Controls.Add(myControl);
            timerPanelShow.Enabled = true;
        }

        private void btnLogs_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Activity Logs";
            panelUserControl.Controls.Clear();
            panelUserControl.Width = 34;
            var myControl = new UserControl_Logs();
            panelUserControl.Controls.Add(myControl);
            timerPanelShow.Enabled = true;
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            conn.Open();

            string sqlStatement = "SELECT * FROM choices;";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = cmd.ExecuteReader();

            int count = 0;
            while (reader.Read())
                count++;

            reader.Close();

            if (count >= 18)
            {
                string sqlQuery = "SELECT * FROM officerDetails;";
                MySqlCommand comm = new MySqlCommand(sqlQuery, conn);
                MySqlDataReader dr = comm.ExecuteReader();

                int num = 0;
                while (dr.Read())
                    num++;

                dr.Close();

                if (num == 3)
                {
                    lblTitle.Text = "Stock Monitoring System";
                    btnUserProfile.BackColor = Color.Black;
                    btnDisposal.BackColor = Color.Black;
                    btnInspection.BackColor = Color.Black;
                    btnBackupAndRestore.BackColor = Color.Black;
                    btnLogs.BackColor = Color.Black;
                    btnOtherUsers.BackColor = Color.Black;
                    btnSettings.BackColor = Color.Black;
                    picConfirmationWarning.BackColor = Color.Black;
                    timerPanelHide.Enabled = true;
                    picProfile.Enabled = false;

                    btnUserProfile.Enabled = true;
                    btnDisposal.Enabled = true;
                    btnInspection.Enabled = true;
                    btnOtherUsers.Enabled = true;
                    btnBackupAndRestore.Enabled = true;
                    btnLogs.Enabled = true;
                }

                else
                    MessageBox.Show("Please insert the necessary information to optimize the system.", "Notice!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            else
                MessageBox.Show("Must contain atleast three(3) items per list.", "Notice!", MessageBoxButtons.OK, MessageBoxIcon.Warning);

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

        private void timerPanelShow_Tick(object sender, EventArgs e)
        {
            if (panelUserControl.Width == 834)
                timerPanelShow.Enabled = false;

            else
                panelUserControl.Width += 80;
        }

        private void timerPanelHide_Tick(object sender, EventArgs e)
        {
            if (panelUserControl.Width == 34)
                timerPanelHide.Enabled = false;

            else
                panelUserControl.Width -= 80;

            panelUserControl.Controls.Clear();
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

        private void checkPendingUsers()
        {
            string sqlStatement = "SELECT * FROM accounts WHERE status = 'Pending';";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = cmd.ExecuteReader();

            int count = 0;
            while (reader.Read())
                count++;

            if (count > 0)
                picConfirmationWarning.Visible = true;

            else
                picConfirmationWarning.Visible = false;

            reader.Close();
        }

        private void timerUpdate_Tick(object sender, EventArgs e)
        {
            SqlHelper helper = new SqlHelper(Window_Login.connectionString);
            if (conn.State == ConnectionState.Open)
            {
                checkPendingUsers();
                dgApprovedPRs.DataSource = null;
                dgApprovedPRs.Rows.Clear();
                dgApprovedPRs.Columns.Clear();
                showPendingRequests();
                dgApprovedPOs.DataSource = null;
                dgApprovedPOs.Rows.Clear();
                dgApprovedPOs.Columns.Clear();
                showPendingOrders();
                dgProcurementPRs.DataSource = null;
                dgProcurementPRs.Rows.Clear();
                dgProcurementPRs.Columns.Clear();
                showProcurementPRs();
            }

            else
            {
                conn.Open();
                checkPendingUsers();
                checkPendingUsers();
                dgApprovedPRs.DataSource = null;
                dgApprovedPRs.Rows.Clear();
                dgApprovedPRs.Columns.Clear();
                showPendingRequests();
                dgApprovedPOs.DataSource = null;
                dgApprovedPOs.Rows.Clear();
                dgApprovedPOs.Columns.Clear();
                showPendingOrders();
                dgProcurementPRs.DataSource = null;
                dgProcurementPRs.Rows.Clear();
                dgProcurementPRs.Columns.Clear();
                showProcurementPRs();
                conn.Close();
            }
        }

        private void showPendingRequests()
        {
            string sqlStatement = "SELECT prNo AS 'Purchase Request No.', department AS 'Department', totalNoOfItems AS 'Total no. of Items', purpose AS 'Purpose', requestedBy AS 'Requested By', approvedBy AS 'Approved By', approvedByDate AS 'Date Approved' FROM purchaseRequests WHERE status = 'Processing';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "purchaseRequests");
            dgApprovedPRs.DataSource = dataSet;
            dgApprovedPRs.DataMember = "purchaseRequests";
        }

        private void showPendingOrders()
        {
            string sqlStatement = "SELECT poNo AS 'Purchase Order No.', totalItems AS 'Total no. of Items', supplier AS 'Supplier', approvedBy AS 'Approved By', approvedByDate AS 'Date Approved' FROM purchaseOrders WHERE status = 'Processing';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "purchaseOrders");
            dgApprovedPOs.DataSource = dataSet;
            dgApprovedPOs.DataMember = "purchaseOrders";
        }

        private void showProcurementPRs()
        {
            string sqlStatement = "SELECT prNo AS 'Purchase Request No.', department AS 'Department', totalNoOfItems AS 'Total no. of Items', purpose AS 'Purpose', requestedBy AS 'Requested By', approvedBy AS 'Approved By', approvedByDate AS 'Date Approved', status AS 'Status' FROM purchaseRequests WHERE department = 'Procurement Unit';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "purchaseRequests");
            dgProcurementPRs.DataSource = dataSet;
            dgProcurementPRs.DataMember = "purchaseRequests";
        }

        private void dgProcurementPRs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgProcurementPRs.Rows.Count > 0)
            {
                if (dgProcurementPRs.SelectedCells[7].Value.ToString() == "Rejected")
                {
                    conn.Open();

                    string sqlStatement = "SELECT comment FROM purchaseRequests WHERE prNo = @prNo;";
                    MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                    cmd.Parameters.AddWithValue("@prNo", dgProcurementPRs.SelectedCells[0].Value);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                        txtComments.Text = reader.GetString("comment");

                    reader.Close();

                    conn.Close();
                }
            }
        }
    }
}
