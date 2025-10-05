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
using System.Globalization;
using CrystalDecisions.CrystalReports.Engine;

namespace Stock_Monitoring_System
{
    public partial class UserControl_Move_Stocks : UserControl
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string logs = "";

        public UserControl_Move_Stocks()
        {
            InitializeComponent();
        }

        private void UserControl_Stocks_Load(object sender, EventArgs e)
        {
            conn.Open();

            string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Department';";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                cboDepartment.Items.Add(reader.GetString("choiceName"));

            reader.Close();

            dgItemsToMove.Columns.Add("unit", "Unit");
            dgItemsToMove.Columns.Add("description", "Item Description");
            dgItemsToMove.Columns.Add("qty", "Quantity");

            conn.Close();
        }

        private void txtReceivedBy_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtReceivedBy);
        }

        private void timerMsg_Tick(object sender, EventArgs e)
        {
            progMsg.Increment(3);

            if (progMsg.Value == 100)
            {
                timerMsg.Enabled = false;
                progMsg.Value = 0;
                lblMsg.Text = "";
                lblMsg.Text = "";
            }
        }

        private void cboError(ComboBox cbo)
        {
            cbo.BackColor = Color.LightSalmon;
            cbo.Focus();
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

        private void firstLetterToUpper(TextBox txtBox)
        {
            if (txtBox.Text != "")
            {
                CultureInfo cultureInfo = System.Threading.Thread.CurrentThread.CurrentCulture;
                TextInfo textInfo = cultureInfo.TextInfo;
                txtBox.Text = textInfo.ToTitleCase(txtBox.Text);
            }
        }

        private void cboDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            conn.Open();

            if (cboDepartment.SelectedIndex >= 0)
            {
                string sqlStatement = "SELECT itemDescription AS 'Item Description', unit AS 'Unit', COUNT(itemDescription) AS 'Quantity', department AS 'Department', dateSaved AS 'Date Received in Stock', status AS 'Status' FROM items WHERE department = 'Stock' AND status = 'Pending to claim for " + cboDepartment.Text + " Department' GROUP BY itemDescription;";
                MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
                DataSet dataSet = new DataSet();
                adapter.Fill(dataSet, "items");
                dgPendingItems.DataSource = dataSet;
                dgPendingItems.DataMember = "items";

                if (dgPendingItems.Rows.Count > 0)
                {
                    txtSearch.Enabled = true;
                    dgPendingItems.Enabled = true;
                }

                else
                {
                    txtSearch.Enabled = false;
                    dgPendingItems.Enabled = false;
                }
            }

            else
            {
                dgPendingItems.DataSource = null;
                dgPendingItems.Rows.Clear();
                dgPendingItems.Columns.Clear();

                txtSearch.Enabled = false;
                dgPendingItems.Enabled = false;
            }

            conn.Close();
        }

        private void btnMoveStock_Click(object sender, EventArgs e)
        {
            if ((dgItemsToMove.Rows.Count > 0) && (txtReceivedBy.Text != ""))
            {
                Cursor.Current = Cursors.WaitCursor;
                conn.Open();

                foreach (DataGridViewRow row in dgItemsToMove.Rows)
                {
                    string sqlStatement = "SELECT itemID FROM items WHERE itemDescription LIKE '%" + row.Cells[1].Value + "%' AND department = 'Stock' AND status = 'Pending to claim for " + cboDepartment.Text + " Department' ORDER BY length(itemID), itemID ASC LIMIT " + numericQty.Value + ";";
                    MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        MySqlConnection connection = new MySqlConnection(Window_Login.connectionString);
                        connection.Open();
                        string sqlQuery = "UPDATE items SET department = @department, dateMoved = DATE_FORMAT(CURDATE(), '%M %d, %Y'), movedBy = @movedBy, receivedBy = @receivedBy WHERE itemID = @itemID;";
                        MySqlCommand command = new MySqlCommand(sqlQuery, connection);
                        command.Parameters.AddWithValue("@department", cboDepartment.Text);
                        command.Parameters.AddWithValue("@itemID", reader.GetString("itemID"));
                        command.Parameters.AddWithValue("@movedBy", Window_Login.name);
                        command.Parameters.AddWithValue("@receivedBy", txtReceivedBy.Text);
                        command.ExecuteNonQuery();
                        connection.Close();
                    }

                    reader.Close();

                    logs = "Items moved to " + cboDepartment.Text + ". \n\tItem Description: " + txtItemDescMove.Text + "\n\tQuantity: " + numericQty.Value;
                    addToLogs();
                }

                string sqlInsert = "INSERT INTO acceptanceReports VALUES (NULL, @totalItems, @requestedBy, @department, @movedBy, DATE_FORMAT(CURDATE(), '%M %d, %Y'));";
                MySqlCommand comm = new MySqlCommand(sqlInsert, conn);
                comm.Parameters.AddWithValue("@totalItems", dgItemsToMove.Rows.Count);
                comm.Parameters.AddWithValue("@requestedBy", txtReceivedBy.Text);
                comm.Parameters.AddWithValue("@department", cboDepartment.Text);
                comm.Parameters.AddWithValue("@movedBy", Window_Login.name);
                comm.ExecuteNonQuery();

                string sqlSelect = "SELECT arNo FROM acceptanceReports WHERE requestedBy = @requestedBy AND totalNoOfItems = @totalItems AND movedBy = @movedBy AND dateSaved = DATE_FORMAT(CURDATE(), '%M %d, %Y');";
                MySqlCommand cmdSelect = new MySqlCommand(sqlSelect, conn);
                cmdSelect.Parameters.AddWithValue("@totalItems", dgItemsToMove.Rows.Count);
                cmdSelect.Parameters.AddWithValue("@requestedBy", txtReceivedBy.Text);
                cmdSelect.Parameters.AddWithValue("@movedBy", Window_Login.name);
                MySqlDataReader dr = cmdSelect.ExecuteReader();

                string arNo = "";
                while (dr.Read())
                    arNo = dr.GetString("arNo");

                dr.Close();

                int itemNum = 1;
                foreach (DataGridViewRow row in dgItemsToMove.Rows)
                {
                    string sqlInsert2 = "INSERT INTO acceptanceItems VALUES (@arNo, @itemNo, @unit, @description, @qty);";
                    MySqlCommand cmdInsert2 = new MySqlCommand(sqlInsert2, conn);
                    cmdInsert2.Parameters.AddWithValue("@arNo", arNo);
                    cmdInsert2.Parameters.AddWithValue("@itemNo", itemNum);
                    cmdInsert2.Parameters.AddWithValue("@unit", row.Cells[0].Value);
                    cmdInsert2.Parameters.AddWithValue("@description", row.Cells[1].Value);
                    cmdInsert2.Parameters.AddWithValue("@qty", row.Cells[2].Value);
                    cmdInsert2.ExecuteNonQuery();

                    itemNum++;
                }

                lblMsg.ForeColor = Color.ForestGreen;
                lblMsg.Text = "Items successfully moved.";
                timerMsg.Enabled = true;

                Window_Reports printPO = new Window_Reports();
                ReportDocument rptDoc = new Report_Acceptance();

                TextObject crDate = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDate"];
                crDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");
                TextObject crReceivedBy = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtReceivedBy"];
                crReceivedBy.Text = txtReceivedBy.Text;
                TextObject crDepartment = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDepartment"];
                crDepartment.Text = cboDepartment.Text;
                TextObject crReceivedFrom = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtOfficer"];
                crReceivedFrom.Text = Window_Login.name;

                DataTable dataTable = new DataTable();
                dataTable.Columns.Add("Item No");
                dataTable.Columns.Add("Unit");
                dataTable.Columns.Add("Description");
                dataTable.Columns.Add("Quantity");

                int itemNo = 1;
                foreach (DataGridViewRow row in dgItemsToMove.Rows)
                {
                    dataTable.Rows.Add(itemNo, row.Cells[0].Value, row.Cells[1].Value, row.Cells[2].Value);
                    itemNo++;
                }

                rptDoc.SetDataSource(dataTable);
                printPO.crystalReportViewer.ReportSource = rptDoc;
                printPO.Show();
                conn.Close();

                cboDepartment.SelectedIndex = -1;
                dgPendingItems.DataSource = null;
                dgPendingItems.Rows.Clear();
                dgPendingItems.Columns.Clear();
                cboDepartment.Enabled = true;
                dgItemsToMove.DataSource = null;
                dgItemsToMove.Rows.Clear();
                dgItemsToMove.Columns.Clear();
                txtSearch.Enabled = false;
                dgPendingItems.Enabled = false;
                dgItemsToMove.Enabled = false;
                txtReceivedBy.Enabled = false;
                btnMoveStock.Enabled = false;
                btnPreview.Enabled = false;
                cboDepartment.Focus();
                Cursor.Current = Cursors.Default;
            }

            else
            {
                lblMsg.ForeColor = Color.LightSalmon;

                if (dgItemsToMove.Rows.Count < 0)
                    lblMsg.Text = "There are no items to move.";

                else if (txtReceivedBy.Text == "")
                {
                    txtBoxError(txtReceivedBy);
                    lblMsg.Text = "Empty field(s) not allowed!";
                }

                timerMsg.Enabled = true;
            }
        }

        private void dgPendingItems_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgPendingItems.Rows.Count > 0)
            {
                grpMoveStock.Visible = true;
                dgPendingItems.Enabled = false;
                txtSearch.Enabled = false;
                btnMoveStock.Enabled = false;
                btnPreview.Enabled = false;
                txtReceivedBy.Enabled = false;

                txtItemDescMove.Text = dgPendingItems.SelectedCells[0].Value.ToString();
                txtUnitMove.Text = dgPendingItems.SelectedCells[1].Value.ToString();
                numericQty.Maximum = Convert.ToDecimal(dgPendingItems.SelectedCells[2].Value);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            grpMoveStock.Visible = false;
            dgPendingItems.Enabled = true;
            txtSearch.Enabled = true;
            btnMoveStock.Enabled = true;
            btnPreview.Enabled = true;
            txtReceivedBy.Enabled = true;

            txtItemDescMove.Text = "";
            txtUnitMove.Text = "";
            numericQty.ResetText();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            cboDepartment.Enabled = false;
            grpMoveStock.Visible = false;
            dgPendingItems.Enabled = true;
            txtSearch.Enabled = true;
            btnMoveStock.Enabled = true;
            btnPreview.Enabled = true;
            txtReceivedBy.Enabled = true;

            dgItemsToMove.Rows.Add(txtUnitMove.Text, txtItemDescMove.Text, numericQty.Value);
            dgPendingItems.SelectedCells[2].Value = Convert.ToString(Convert.ToInt32(dgPendingItems.SelectedCells[2].Value) - numericQty.Value);

            if (Convert.ToInt32(dgPendingItems.SelectedCells[2].Value) == 0)
                dgPendingItems.Rows.RemoveAt(this.dgPendingItems.SelectedRows[0].Index);

            txtItemDescMove.Text = "";
            txtUnitMove.Text = "";
            numericQty.Text = "1";
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            if ((dgItemsToMove.Rows.Count > 0) && (txtReceivedBy.Text != ""))
            {
                Cursor.Current = Cursors.WaitCursor;

                Window_Reports printPO = new Window_Reports();
                ReportDocument rptDoc = new Report_Acceptance();

                TextObject crDate = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDate"];
                crDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");
                TextObject crReceivedBy = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtReceivedBy"];
                crReceivedBy.Text = txtReceivedBy.Text;
                TextObject crDepartment = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDepartment"];
                crDepartment.Text = cboDepartment.Text;
                TextObject crReceivedFrom = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtOfficer"];
                crReceivedFrom.Text = Window_Login.name;

                DataTable dataTable = new DataTable();
                dataTable.Columns.Add("Item No");
                dataTable.Columns.Add("Unit");
                dataTable.Columns.Add("Description");
                dataTable.Columns.Add("Quantity");

                int itemNo = 1;
                foreach (DataGridViewRow row in dgItemsToMove.Rows)
                {
                    dataTable.Rows.Add(itemNo, row.Cells[0].Value, row.Cells[1].Value, row.Cells[2].Value);
                    itemNo++;
                }

                rptDoc.SetDataSource(dataTable);
                printPO.crystalReportViewer.ReportSource = rptDoc;
                printPO.Show();
                Cursor.Current = Cursors.Default;
            }

            else
            {
                lblMsg.ForeColor = Color.LightSalmon;

                if (dgItemsToMove.Rows.Count < 0)
                    lblMsg.Text = "There are no items to preview.";

                else if (txtReceivedBy.Text == "")
                {
                    txtBoxError(txtReceivedBy);
                    lblMsg.Text = "Empty field(s) not allowed!";
                }

                timerMsg.Enabled = true;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            conn.Open();

            string sqlStatement = "SELECT itemDescription AS 'Item Description', unit AS 'Unit', COUNT(itemDescription) AS 'Quantity', department AS 'Department', dateSaved AS 'Date Received in Stock', status AS 'Status' FROM items WHERE department = 'Stock' AND status = 'Pending to claim for " + cboDepartment.Text + " Department' AND itemDescription LIKE '%" + txtSearch.Text + "%' GROUP BY itemDescription;";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "items");
            dgPendingItems.DataSource = dataSet;
            dgPendingItems.DataMember = "items";

            conn.Close();
        }

        private void dgGeneratedReports_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgGeneratedReports.Rows.Count > 0)
                btnView.Enabled = true;

            else
                btnView.Enabled = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            grpWindow.Visible = false;
        }

        private void btnViewGeneratedReports_Click(object sender, EventArgs e)
        {
            conn.Open();

            string sqlStatement = "SELECT arNo AS 'Report No.', totalNoOfItems AS 'Total no. of Items', requestedBy AS 'Requested By', department AS 'Department', movedBy AS 'Moved By' FROM acceptanceReports;";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "acceptanceReports");
            dgGeneratedReports.DataSource = dataSet;
            dgGeneratedReports.DataMember = "acceptanceReports";

            conn.Close();

            grpWindow.Visible = true;
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            conn.Open();

            Window_Reports printPO = new Window_Reports();
            ReportDocument rptDoc = new Report_Acceptance();

            string sqlStatement = "SELECT * FROM acceptanceReports WHERE arNo = @arNo;";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            cmd.Parameters.AddWithValue("@arNo", dgGeneratedReports.SelectedCells[0].Value);
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                TextObject crDate = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDate"];
                crDate.Text = reader.GetString("dateSaved");
                TextObject crReceivedBy = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtReceivedBy"];
                crReceivedBy.Text = reader.GetString("receivedBy");
                TextObject crDepartment = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDepartment"];
                crDepartment.Text = reader.GetString("department");
                TextObject crReceivedFrom = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtOfficer"];
                crReceivedFrom.Text = reader.GetString("movedBy");
            }

            reader.Close();

            string sqlQuery = "SELECT * FROM acceptanceItems WHERE arNo = '" + dgGeneratedReports.SelectedCells[0].Value + "';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlQuery, conn);
            DataSet dataSet = new DataSet();
            DataTable dt = new DataTable();
            adapter.Fill(dataSet, "acceptanceItems");
            dt = dataSet.Tables["acceptanceItems"];

            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Item No");
            dataTable.Columns.Add("Unit");
            dataTable.Columns.Add("Description");
            dataTable.Columns.Add("Quantity");

            foreach (DataRow row in dt.Rows)
            {
                dataTable.Rows.Add(row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString());
            }

            rptDoc.SetDataSource(dataTable);
            printPO.crystalReportViewer.ReportSource = rptDoc;
            printPO.Show();
            conn.Close();
            Cursor.Current = Cursors.Default;
        }
    }
}
