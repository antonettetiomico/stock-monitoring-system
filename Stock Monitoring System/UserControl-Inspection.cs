using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using MySql.Data.MySqlClient;
using MySql.Data;
using CrystalDecisions.CrystalReports.Engine;

namespace Stock_Monitoring_System
{
    public partial class UserControl_Inspection : UserControl
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string logs = "";

        public UserControl_Inspection()
        {
            InitializeComponent();
        }

        private void UserControl_Inspection_and_Acceptance_Load(object sender, EventArgs e)
        {
            dgGeneratedReports.DefaultCellStyle.ForeColor = Color.Black;
            conn.Open();

            string sqlStatement = "SELECT poNo AS 'Purchase Order No.', totalItems AS 'No. of Items', supplier AS 'Supplier', MOP AS 'Mode of Procurement', placeOfDelivery AS 'Place Of Delivery' FROM purchaseOrders WHERE status = 'Processing';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "purchaseOrders");
            dgGeneratedReports.DataSource = dataSet;
            dgGeneratedReports.DataMember = "purchaseOrders";

            showOfficers();

            conn.Close();

            if (dgGeneratedReports.Rows.Count > 0)
            {
                if (dgGeneratedReports.CurrentCell.Selected == true)
                    dgGeneratedReports.CurrentCell.Selected = false;
            }
        }

        private void showOfficers()
        {
            string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Officer';";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                cboInspectionOfficer.Items.Add(reader.GetString("choiceName"));

            reader.Close();
        }

        private void dgGeneratedReports_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgGeneratedReports.Rows.Count > 0)
            {
                if (btnCreate.Visible == true)
                    btnCreate.Enabled = true;

                else
                    btnCreate.Enabled = false;

                if (btnView.Visible == true)
                    btnView.Enabled = true;

                else
                    btnView.Enabled = false;
            }

            else
            {
                btnCreate.Enabled = false;
                btnView.Enabled = false;
            }
        }

        private void cboInspectionOfficer_TextChanged(object sender, EventArgs e)
        {
            cboInspectionOfficer.BackColor = Color.White;
        }

        private void txtInvoiceNo_TextChanged(object sender, EventArgs e)
        {
            txtInvoiceNo.BackColor = Color.White;
        }

        private void txtInvoiceNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtInvoiceNo_Leave(object sender, EventArgs e)
        {
            string invoiceNo = txtInvoiceNo.Text;
            txtInvoiceNo.Text = invoiceNo.PadLeft(5, '0');
        }

        private void btnView_VisibleChanged(object sender, EventArgs e)
        {
            if (btnView.Visible == true)
                btnCreate.Enabled = false;
        }

        private void btnCreate_VisibleChanged(object sender, EventArgs e)
        {
            if (btnCreate.Visible == true)
                btnView.Enabled = false;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            conn.Open();

            string sqlStatement = "SELECT * FROM purchaseOrders WHERE poNo = '" + dgGeneratedReports.SelectedCells[0].Value.ToString() + "';";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                txtSupplierName.Text = dr.GetString("supplier");
                txtPONo.Text = dr.GetString("poNo");
                txtPODate.Text = dr.GetString("dateSaved");
            }

            dr.Close();

            string sqlCode = "SELECT * FROM purchaseRequests WHERE prNo = '" + dgGeneratedReports.SelectedCells[0].Value.ToString() + "';";
            MySqlCommand com = new MySqlCommand(sqlCode, conn);
            MySqlDataReader reader = com.ExecuteReader();

            while (reader.Read())
                txtDepartment.Text = reader.GetString("department");

            reader.Close();

            string sqlQuery = "SELECT * FROM purchaseOrderItems WHERE poNo = '" + dgGeneratedReports.SelectedCells[0].Value.ToString() + "';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlQuery, conn);
            DataSet dataSet = new DataSet();
            DataTable dataTable = new DataTable();
            adapter.Fill(dataSet, "purchaseOrderItems");
            dataTable = dataSet.Tables["purchaseOrderItems"];

            dgItems.Columns.Add("itemNo", "Item No");
            dgItems.Columns.Add("unit", "Unit");
            dgItems.Columns.Add("itemDesc", "Description");
            dgItems.Columns.Add("qty", "Quantity");
            dgItems.Columns.Add("itemCategory", "Item Category");
            dgItems.Columns.Add("unitCost", "Unit Cost");

            foreach (DataRow row in dataTable.Rows)
            {
                dgItems.Rows.Add(row[1].ToString(), row[2].ToString(), row[4].ToString(), row[3].ToString(), row[7].ToString(), row[5].ToString());
            }

            string poNo = txtPONo.Text;
            txtPONo.Text = poNo.PadLeft(5, '0');
            cboInspectionOfficer.Enabled = true;
            txtInvoiceNo.Enabled = true;
            dateTimeInvoice.Enabled = true;
            dgItems.Enabled = true;
            grpWindow.Visible = false;
            btnCreateIR.Enabled = true;
            btnGeneratedIARs.Enabled = true;
            cboInspectionOfficer.Focus();

            conn.Close();
            Cursor.Current = Cursors.Default;
        }

        private void btnCreateIAR_Click(object sender, EventArgs e)
        {
            if ((cboInspectionOfficer.Text != "") && (txtInvoiceNo.Text != ""))
            {
                Cursor.Current = Cursors.WaitCursor;
                conn.Open();

                string sqlUpdate = "UPDATE purchaseOrders SET status = 'Processed' WHERE poNo = @poNo;";
                MySqlCommand cmdUpdate = new MySqlCommand(sqlUpdate, conn);
                cmdUpdate.Parameters.AddWithValue("@poNo", txtPONo.Text);
                cmdUpdate.ExecuteNonQuery();

                string sqlUpdate2 = "UPDATE purchaseRequests SET status = 'Processed' WHERE prNo = @prNo;";
                MySqlCommand cmdUpdate2 = new MySqlCommand(sqlUpdate2, conn);
                cmdUpdate2.Parameters.AddWithValue("@prNo", txtPONo.Text);
                cmdUpdate2.ExecuteNonQuery();

                string sqlStatement = "INSERT INTO inspectionReports VALUES (@iarNo, @totalItems, @poNo, @poDate, @invoiceNo, @invoiceDate, @supplier, @requisitioningOffice, @inspectionOfficer);";
                MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                cmd.Parameters.AddWithValue("@iarNo", txtPONo.Text);
                cmd.Parameters.AddWithValue("@totalItems", dgItems.Rows.Count);
                cmd.Parameters.AddWithValue("@poNo", txtPONo.Text);
                cmd.Parameters.AddWithValue("@poDate", txtPODate.Text);
                cmd.Parameters.AddWithValue("@invoiceNo", txtInvoiceNo.Text);
                cmd.Parameters.AddWithValue("@invoiceDate", dateTimeInvoice.Text);
                cmd.Parameters.AddWithValue("@supplier", txtSupplierName.Text);
                cmd.Parameters.AddWithValue("@requisitioningOffice", txtDepartment.Text);
                cmd.Parameters.AddWithValue("@inspectionOfficer", cboInspectionOfficer.Text);
                cmd.ExecuteNonQuery();

                foreach (DataGridViewRow row in dgItems.Rows)
                {
                    string sqlQuery = "INSERT INTO inspectionItems VALUES (@iarNo, @itemNo, @unit, @itemDesc, @qty, @itemCategory);";
                    MySqlCommand comm = new MySqlCommand(sqlQuery, conn);
                    comm.Parameters.AddWithValue("@iarNo", txtPONo.Text);
                    comm.Parameters.AddWithValue("@itemNo", row.Cells[0].Value);
                    comm.Parameters.AddWithValue("@unit", row.Cells[1].Value);
                    comm.Parameters.AddWithValue("@itemDesc", row.Cells[2].Value);
                    comm.Parameters.AddWithValue("@qty", row.Cells[3].Value);
                    comm.Parameters.AddWithValue("@itemCategory", row.Cells[4].Value);
                    comm.ExecuteNonQuery();
                }

                saveToStocks();

                Window_Reports printPO = new Window_Reports();
                ReportDocument rptDoc = new Report_Inspection();
                TextObject crPODate = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtPODate"];
                crPODate.Text = txtPODate.Text;
                TextObject crPONo = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtPONo"];
                crPONo.Text = txtPONo.Text;

                TextObject crInvoiceDate = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtInvoiceDate"];
                crInvoiceDate.Text = dateTimeInvoice.Text;
                TextObject crInvoice = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtInvoice"];
                crInvoice.Text = txtInvoiceNo.Text;

                TextObject crDepartment = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDepartment"];
                crDepartment.Text = txtDepartment.Text;

                TextObject crSupplier = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtSupplier"];
                crSupplier.Text = txtSupplierName.Text;

                TextObject crInspectionOfficer = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtInspectionOfficer"];
                crInspectionOfficer.Text = cboInspectionOfficer.Text;

                DataTable dataTable = new DataTable();
                dataTable.Columns.Add("Item No");
                dataTable.Columns.Add("Unit");
                dataTable.Columns.Add("Description");
                dataTable.Columns.Add("Quantity");

                foreach (DataGridViewRow row in dgItems.Rows)
                {
                    dataTable.Rows.Add(row.Cells[0].Value, row.Cells[1].Value, row.Cells[2].Value, row.Cells[3].Value);
                }

                rptDoc.SetDataSource(dataTable);
                printPO.crystalReportViewer.ReportSource = rptDoc;
                printPO.Show();

                logs = "Inspection Report created.\n\tIAR No.: " + txtPONo.Text + "\n\tNo. of items: " + dgItems.Rows.Count;
                addToLogs();

                conn.Close();

                txtSupplierName.Text = "";
                txtDepartment.Text = "";
                txtPONo.Text = "";
                txtPODate.Text = "";
                cboInspectionOfficer.Text = "";
                txtInvoiceNo.Text = "";
                dateTimeInvoice.Text = "";
                txtSupplierName.Enabled = false;
                txtDepartment.Enabled = false;
                txtPONo.Enabled = false;
                txtPODate.Enabled = false;
                txtPONo.Enabled = false;
                cboInspectionOfficer.Enabled = false;
                txtInvoiceNo.Enabled = false;
                dateTimeInvoice.Enabled = false;
                dgItems.Rows.Clear();
                grpWindow.Visible = true;
                btnCreate.Enabled = false;
                btnCreateIR.Enabled = false;
                UserControl_Inspection_and_Acceptance_Load(sender, e);
                Cursor.Current = Cursors.Default;
            }

            else
            {
                if (txtInvoiceNo.Text == "")
                    txtBoxError(txtInvoiceNo);

                if (cboInspectionOfficer.Text == "")
                    cboError(cboInspectionOfficer);

                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "Empty field(s) not allowed!";
                timerMsg.Enabled = true;
            }
        }

        private void btnGeneratedIARs_Click(object sender, EventArgs e)
        {
            grpWindow.Text = "Generated Inspection and Acceptance Reports";
            cboInspectionOfficer.Enabled = false;
            txtInvoiceNo.Enabled = false;
            dateTimeInvoice.Enabled = false;
            btnGeneratedIARs.Enabled = false;
            btnCreateIR.Enabled = false;
            btnView.Visible = true;
            btnClose.Visible = true;
            grpWindow.Visible = true;
            dgGeneratedReports.DefaultCellStyle.ForeColor = Color.Black;

            conn.Open();

            string sqlStatement = "SELECT iarNo AS 'AR No.', poNo AS 'PO No.', invoiceNo AS 'Invoice No.', totalNoOfItems AS 'No. of Items', supplier AS 'Supplier', requisitioningOffice AS 'Requisitioning Office' FROM inspectionReports;";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "inspectionReports");
            dgGeneratedReports.DataSource = dataSet;
            dgGeneratedReports.DataMember = "inspectionReports";

            conn.Close();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            conn.Open();

            string sqlStatement = "SELECT * FROM inspectionReports WHERE poNo = '" + dgGeneratedReports.SelectedCells[1].Value + "';";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = cmd.ExecuteReader();

            string poNo = "", poDate = "", invoiceNo = "", invoiceDate = "", supplier = "", requisitioningOffice = "", inspectionOfficer = "";
            while (reader.Read())
            {
                poNo = reader.GetString("poNo");
                poDate = reader.GetString("poDate");
                invoiceNo = reader.GetString("invoiceNo");
                invoiceDate = reader.GetString("invoiceDate");
                supplier = reader.GetString("supplier");
                requisitioningOffice = reader.GetString("requisitioningOffice");
                inspectionOfficer = reader.GetString("inspectionOfficer");
            }

            reader.Close();

            string sqlQuery = "SELECT * FROM inspectionItems WHERE iarNo = '" + dgGeneratedReports.SelectedCells[0].Value + "';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlQuery, conn);
            DataSet dataSet = new DataSet();
            DataTable dataTable = new DataTable();
            adapter.Fill(dataSet, "inspectionItems");
            dataTable = dataSet.Tables["inspectionItems"];

            DataTable dt = new DataTable();
            dt.Columns.Add("Item No");
            dt.Columns.Add("Unit");
            dt.Columns.Add("Description");
            dt.Columns.Add("Quantity");

            foreach (DataRow row in dataTable.Rows)
            {
                dt.Rows.Add(row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString());
            }

            Window_Reports printPO = new Window_Reports();
            ReportDocument rptDoc = new Report_Inspection();
            TextObject crPODate = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtPODate"];
            crPODate.Text = poDate;
            TextObject crPONo = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtPONo"];
            crPONo.Text = poNo;

            TextObject crInvoiceDate = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtInvoiceDate"];
            crInvoiceDate.Text = invoiceDate;
            TextObject crInvoice = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtInvoice"];
            crInvoice.Text = invoiceNo;

            TextObject crDepartment = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDepartment"];
            crDepartment.Text = requisitioningOffice;

            TextObject crSupplier = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtSupplier"];
            crSupplier.Text = supplier;

            TextObject crInspectionOfficer = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtInspectionOfficer"];
            crInspectionOfficer.Text = inspectionOfficer;

            rptDoc.SetDataSource(dt);
            printPO.crystalReportViewer.ReportSource = rptDoc;
            printPO.Show();

            conn.Close();
            Cursor.Current = Cursors.Default;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            grpWindow.Text = "Generated Purchase Orders";
            btnClose.Visible = false;
            btnView.Visible = false;
            btnGeneratedIARs.Enabled = true;
            btnCreate.Enabled = false;
            btnView.Enabled = false;

            conn.Open();

            string sqlStatement = "SELECT poNo AS 'Purchase Order No.', totalItems AS 'No. of Items', supplier AS 'Supplier', MOP AS 'Mode of Procurement', placeOfDelivery AS 'Place Of Delivery' FROM purchaseOrders WHERE status = 'Processing';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "purchaseOrders");
            dgGeneratedReports.DataSource = dataSet;
            dgGeneratedReports.DataMember = "purchaseOrders";

            conn.Close();

            txtSupplierName.Text = "";
            txtDepartment.Text = "";
            txtPONo.Text = "";
            txtPODate.Text = "";
            cboInspectionOfficer.Text = "";
            txtInvoiceNo.Text = "";
            dateTimeInvoice.Text = "";
            txtSupplierName.Enabled = false;
            txtDepartment.Enabled = false;
            txtPONo.Enabled = false;
            txtPODate.Enabled = false;
            txtPONo.Enabled = false;
            cboInspectionOfficer.Enabled = false;
            txtInvoiceNo.Enabled = false;
            dateTimeInvoice.Enabled = false;
            dgItems.Rows.Clear();
            dgItems.Columns.Clear();
            grpWindow.Visible = true;
            btnCreate.Enabled = false;
            btnCreateIR.Enabled = false;
            btnGeneratedIARs.Enabled = false;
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
            txtBox.BackColor = Color.LightSalmon;
            txtBox.Focus();
        }

        private void cboError(ComboBox cbo)
        {
            cbo.BackColor = Color.LightSalmon;
            cbo.Focus();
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

        private void saveToStocks()
        {
            foreach (DataGridViewRow row in dgItems.Rows)
            {
                string sqlFind = "SELECT choiceName FROM choices WHERE choiceCategory = 'Item Description' AND choiceName = @choiceName;";
                MySqlCommand cmdRead = new MySqlCommand(sqlFind, conn);
                cmdRead.Parameters.AddWithValue("@choiceName", row.Cells[2].Value);
                MySqlDataReader read = cmdRead.ExecuteReader();

                int exists = 0;
                while (read.Read())
                    exists++;

                read.Close();

                if (exists == 0)
                {
                    string sqlInsert = "INSERT INTO choices VALUES (@choiceName, 'Item Description', @barcode);";
                    MySqlCommand cmdInsert = new MySqlCommand(sqlInsert, conn);
                    cmdInsert.Parameters.AddWithValue("@choiceName", row.Cells[2].Value);
                    cmdInsert.Parameters.AddWithValue("@barcode", row.Cells[5].Value);
                    cmdInsert.ExecuteNonQuery();
                }

                string sqlSelect = "SELECT barcode FROM choices WHERE choiceName = '" + row.Cells[4].Value + "';";
                MySqlCommand command = new MySqlCommand(sqlSelect, conn);
                MySqlDataReader reader = command.ExecuteReader();

                string barcode = "";
                while (reader.Read())
                    barcode = reader.GetString("barcode");

                reader.Close();

                string sqlStatement = "SELECT * FROM items WHERE itemID LIKE '%" + barcode + "%';";
                MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                MySqlDataReader dr = comm.ExecuteReader();

                int count = 0;
                while (dr.Read())
                    count++;

                dr.Close();

                string sqlRead = "SELECT supplierAddress FROM supplierDetails WHERE supplierName = @supplierName;";
                MySqlCommand cmmnd = new MySqlCommand(sqlRead, conn);
                cmmnd.Parameters.AddWithValue("@supplierName", txtSupplierName.Text);
                MySqlDataReader dRdr = cmmnd.ExecuteReader();

                string supplierAddress = "";
                while (dRdr.Read())
                    supplierAddress = dRdr.GetString("supplierAddress");

                dRdr.Close();

                int value = count + 1;

                for (int n = 1; n <= Convert.ToInt32(row.Cells[3].Value); n++, value++)
                {
                    string itemID = barcode + "-" + Convert.ToString(value);
                    string sqlQuery = "INSERT INTO items VALUES (@itemID, @itemDescription, 'Stock', @unit, @unitCost, @poNo, @supplier, @supplierAddress, DATE_FORMAT(CURDATE(), '%M %d, %Y'), @status, 'Pending', 'Still in stock', 'n/a', 'n/a');";
                    MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                    cmd.Parameters.AddWithValue("@itemID", itemID);
                    cmd.Parameters.AddWithValue("@itemDescription", row.Cells[2].Value);
                    cmd.Parameters.AddWithValue("@unit", row.Cells[1].Value);
                    cmd.Parameters.AddWithValue("@unitCost", row.Cells[5].Value);
                    cmd.Parameters.AddWithValue("@poNo", txtPONo.Text);
                    cmd.Parameters.AddWithValue("@supplier", txtSupplierName.Text);
                    cmd.Parameters.AddWithValue("@supplierAddress", supplierAddress);
                    cmd.Parameters.AddWithValue("@status", "Pending to claim for " + txtDepartment.Text + " Department");
                    cmd.Parameters.AddWithValue("@dateSaved", DateTime.Now);
                    cmd.ExecuteNonQuery();
                }


                logs = "Increased stocks\n\tItem ID: " + row.Cells[0].Value + "\n\tQuantity: " + row.Cells[4].Value;
                addToLogs();
            }
        }

        private void grpWindow_Enter(object sender, EventArgs e)
        {

        }
    }
}
