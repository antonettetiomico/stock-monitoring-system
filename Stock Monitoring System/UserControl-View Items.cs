using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using MySql.Data;
using CrystalDecisions.CrystalReports.Engine;

namespace Stock_Monitoring_System
{
    public partial class UserControl_View_Items : UserControl
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string logs = "", searchCategory = "";

        public UserControl_View_Items()
        {
            InitializeComponent();
        }

        private void UserControl_View_Items_Load(object sender, EventArgs e)
        {
            conn.Open();

            showData();
            showDepartments();

            conn.Close();
        }

        private void showDepartments()
        {
            string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Department';";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                cboDepartment.Items.Add(reader.GetString("choiceName"));

            reader.Close();
        }

        private void cboSearchCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSearchCategory.SelectedIndex >= 0)
            {
                if (cboSearchCategory.SelectedItem.ToString() == "Department")
                {
                    searchCategory = "department";
                    lblSearchInstructions.Text = "Enter Department name to search..";
                }

                if (cboSearchCategory.SelectedItem.ToString() == "Item ID")
                {
                    searchCategory = "itemID";
                    lblSearchInstructions.Text = "Enter Item ID or scan barcode to search..";
                }

                if (cboSearchCategory.SelectedItem.ToString() == "Item Description")
                {
                    searchCategory = "itemDescription";
                    lblSearchInstructions.Text = "Enter Item Description to search..";
                }

                if (cboSearchCategory.SelectedItem.ToString() == "Status")
                {
                    searchCategory = "status";
                    lblSearchInstructions.Text = "Enter Status to search..";
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            conn.Open();

            if (txtSearch.Text != "")
            {
                string sqlStatement = "SELECT itemID AS 'Item ID', itemDescription AS 'Item Description', department AS 'Department', status AS 'Status' FROM items WHERE " + searchCategory + " LIKE '%" + txtSearch.Text + "%';";
                MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
                DataSet dataSet = new DataSet();
                adapter.Fill(dataSet, "items");
                dgItems.DataSource = dataSet;
                dgItems.DataMember = "items";
            }

            else
                showData();

            conn.Close();
        }

        private void showData()
        {
            string sqlStatement = "SELECT itemID AS 'Item ID', itemDescription AS 'Item Description', department AS 'Department', status AS 'Status' FROM items ORDER BY length(itemID), itemID ASC;";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "items");
            dgItems.DataSource = dataSet;
            dgItems.DataMember = "items";
        }

        private void dgItems_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            conn.Open();

            if (dgItems.Rows.Count > 0)
            {
                string sqlStatement = "SELECT * FROM items WHERE itemID = @itemID;";
                MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                cmd.Parameters.AddWithValue("@itemID", dgItems.SelectedCells[0].Value);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    txtItemID.Text = reader.GetString("itemID");
                    txtDepartment.Text = reader.GetString("department");
                    txtItemDescription.Text = reader.GetString("itemDescription");
                    txtUnit.Text = reader.GetString("unit");
                    txtUnitCost.Text = reader.GetString("unitCost");
                    txtStatus.Text = reader.GetString("status");
                    txtPrintStatus.Text = reader.GetString("printStatus");
                    txtItemID.Text = reader.GetString("itemID");
                    txtPONo.Text = reader.GetString("poNo");
                    txtSupplier.Text = reader.GetString("supplier");
                    txtSupplierAddress.Text = reader.GetString("supplierAddress");
                    txtDateReceived.Text = reader.GetString("dateSaved");
                    txtDateMoved.Text = reader.GetString("dateMoved");
                    txtMovedBy.Text = reader.GetString("movedBy");
                    txtReceivedBy.Text = reader.GetString("receivedBy");
                }

                reader.Close();

                if (txtPrintStatus.Text == "Generated")
                    btnReprint.Enabled = true;

                else
                    btnReprint.Enabled = false;

                txtSearch.Enabled = false;
                cboSearchCategory.Enabled = false;
                dgItems.Enabled = false;
                grpItemInformation.Visible = true;
            }

            conn.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            txtItemID.Text = "";
            txtDepartment.Text = "";
            txtItemDescription.Text = "";
            txtUnit.Text = "";
            txtUnitCost.Text = "";
            txtStatus.Text = "";
            txtPrintStatus.Text = "";
            txtItemID.Text = "";
            txtPONo.Text = "";
            txtSupplier.Text = "";
            txtSupplierAddress.Text = "";
            txtDateReceived.Text = "";
            txtDateMoved.Text = "";
            txtMovedBy.Text = "";
            txtSearch.Enabled = true;
            cboSearchCategory.Enabled = true;
            dgItems.Enabled = true;
            grpItemInformation.Visible = false;
            txtSearch.Focus();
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

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (cboSearchCategory.SelectedIndex < 0)
                cboSearchCategory.Focus();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (cboDepartment.SelectedIndex >= 0)
            {
                if (cboDepartment.SelectedItem.ToString() == "All")
                {
                    Cursor.Current = Cursors.WaitCursor;
                    conn.Open();

                    string sqlStatement = "SELECT a.prNo, b.* FROM purchaserequests a, purchaserequestitems b WHERE a.dateSaved BETWEEN '" + dateTimeFrom.Text + "' AND '" + dateTimeTo.Text + "';";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
                    DataSet dataSet = new DataSet();
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataSet, "purchaseRequests");
                    dataTable = dataSet.Tables["purchaseRequests"];

                    DataTable dt = new DataTable();
                    dt.Columns.Add("Item No");
                    dt.Columns.Add("Quantity");
                    dt.Columns.Add("Unit");
                    dt.Columns.Add("Item Description");
                    dt.Columns.Add("Estimated Unit Cost");
                    dt.Columns.Add("Estimated Cost");

                    int itemNo = 1;
                    foreach (DataRow row in dataTable.Rows)
                    {
                        dt.Rows.Add(itemNo, row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString(), row[7].ToString());
                        itemNo++;
                    }

                    Window_Reports printPO = new Window_Reports();
                    ReportDocument rptDoc = new Report_Items_Received();
                    TextObject crDate = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDate"];
                    crDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");
                    TextObject crDepartment = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDepartment"];
                    crDepartment.Text = cboDepartment.Text;
                    TextObject crFrom = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtFrom"];
                    crFrom.Text = dateTimeFrom.Text;
                    TextObject crTo = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtTo"];
                    crTo.Text = dateTimeTo.Text;

                    rptDoc.SetDataSource(dt);
                    printPO.crystalReportViewer.ReportSource = rptDoc;
                    printPO.Show();
                    conn.Close();
                    Cursor.Current = Cursors.Default;
                }

                else
                {
                    Cursor.Current = Cursors.WaitCursor;
                    conn.Open();

                    string sqlStatement = "SELECT a.prNo, b.* FROM purchaserequests a, purchaserequestitems b WHERE a.department = '" + cboDepartment.Text + "' AND a.dateSaved BETWEEN '" + dateTimeFrom.Text + "' AND '" + dateTimeTo.Text + "';";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
                    DataSet dataSet = new DataSet();
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataSet, "purchaseRequests");
                    dataTable = dataSet.Tables["purchaseRequests"];

                    DataTable dt = new DataTable();
                    dt.Columns.Add("Item No");
                    dt.Columns.Add("Quantity");
                    dt.Columns.Add("Unit");
                    dt.Columns.Add("Item Description");
                    dt.Columns.Add("Estimated Unit Cost");
                    dt.Columns.Add("Estimated Cost");

                    int itemNo = 0;
                    foreach (DataRow row in dataTable.Rows)
                    {
                        dt.Rows.Add(itemNo, row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString(), row[7].ToString());
                        itemNo++;
                    }

                    Window_Reports printPO = new Window_Reports();
                    ReportDocument rptDoc = new Report_Items_Received();
                    TextObject crDate = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDate"];
                    crDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");
                    TextObject crDepartment = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDepartment"];
                    crDepartment.Text = cboDepartment.Text;
                    TextObject crFrom = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtFrom"];
                    crFrom.Text = dateTimeFrom.Text;
                    TextObject crTo = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtTo"];
                    crTo.Text = dateTimeTo.Text;

                    rptDoc.SetDataSource(dt);
                    printPO.crystalReportViewer.ReportSource = rptDoc;
                    printPO.Show();
                    conn.Close();
                    Cursor.Current = Cursors.Default;
                }
            }

            else
                cboDepartment.Focus();
        }

        private void btnReprint_Click(object sender, EventArgs e)
        {
            conn.Open();

            string sqlStatement = "UPDATE items SET printStatus = 'Pending' WHERE itemID = @itemID;";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            cmd.Parameters.AddWithValue("@itemID", txtItemID.Text);
            cmd.ExecuteNonQuery();

            conn.Close();

            btnReprint.Enabled = false;
        }
    }
}
