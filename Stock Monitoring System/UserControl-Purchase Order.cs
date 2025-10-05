using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using MySql.Data.MySqlClient;
using System.Globalization;

namespace Stock_Monitoring_System
{
    public partial class UserControl_Purchase_Order : UserControl
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string logs = "", approvedBy = "", approvedByDesignation = "";

        public UserControl_Purchase_Order()
        {
            InitializeComponent();
        }

        private void UserControl_Purchase_Order_Load(object sender, EventArgs e)
        {
            dgGeneratedReports.DefaultCellStyle.ForeColor = Color.Black;
            conn.Open();

            string sqlStatement = "SELECT prNo AS 'Purchase Request No.', totalNoOfItems AS 'No. of Items', department AS 'Department', requestedBy AS 'Requested By', municipalTreasurerName AS 'Cash Availability', approvedBy AS 'Approved By' FROM purchaseRequests WHERE status = 'Processing';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "purchaseRequests");
            dgGeneratedReports.DataSource = dataSet;
            dgGeneratedReports.DataMember = "purchaseRequests";

            string sqlQuery = "SELECT choiceName FROM choices WHERE choiceCategory = 'Mode of Procurement';";
            MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                cboMOP.Items.Add(reader.GetString("choiceName"));

            reader.Close();

            string sqlCode = "SELECT supplierName FROM supplierDetails;";
            MySqlCommand comm = new MySqlCommand(sqlCode, conn);
            MySqlDataReader dr = comm.ExecuteReader();

            while (dr.Read())
                cboSupplier.Items.Add(dr.GetString("supplierName"));

            dr.Close();

            conn.Close();

            if (dgGeneratedReports.Rows.Count > 0)
                if (dgGeneratedReports.CurrentCell.Selected == true)
                     dgGeneratedReports.CurrentCell.Selected = false;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            conn.Open();

            string sqlStatement = "SELECT * FROM purchaseRequests WHERE prNo = '" + dgGeneratedReports.SelectedCells[0].Value.ToString() + "';";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader dr = cmd.ExecuteReader();

            string prNo = "";
            while (dr.Read())
            {
                prNo = dr.GetString("prNo");
                approvedBy = dr.GetString("approvedBy");
                approvedByDesignation = dr.GetString("approvedByDesignation");
            }

            dr.Close();

            string sqlQuery = "SELECT * FROM purchaseRequestItems WHERE prNo = '" + dgGeneratedReports.SelectedCells[0].Value.ToString() + "';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlQuery, conn);
            DataSet dataSet = new DataSet();
            DataTable dataTable = new DataTable();
            adapter.Fill(dataSet, "purchaseRequestItems");
            dataTable = dataSet.Tables["purchaseRequestItems"];

            dgItems.Columns.Add("itemNo", "Item No");
            dgItems.Columns.Add("unit", "Unit");
            dgItems.Columns.Add("qty", "Quantity");
            dgItems.Columns.Add("itemDesc", "Description");
            dgItems.Columns.Add("unitCost", "Unit Cost");
            dgItems.Columns.Add("amount", "Amount");
            dgItems.Columns.Add("itemCategory", "Item Category");

            double sum = 0;
            foreach (DataRow row in dataTable.Rows)
            {
                dgItems.Rows.Add(row[1].ToString(), row[3].ToString(), row[2].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString(), row[7].ToString());
                sum += Convert.ToDouble(row[6].ToString());
            }

            txtAmount.Text = "₱ " + Convert.ToString(sum);
            txtPRNo.Text = prNo.PadLeft(5, '0');
            txtPONo.Text = prNo.PadLeft(5, '0');
            cboSupplier.Enabled = true;
            cboMOP.Enabled = true;
            txtPOD.Enabled = true;
            dateTimeDOD.Enabled = true;
            dateTimeToday.Enabled = true;
            dgItems.Enabled = true;
            grpWindow.Visible = false;
            btnSaveAndPrint.Enabled = true;
            cboSupplier.Focus();

            conn.Close();
            Cursor.Current = Cursors.Default;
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

        private void cboSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboSupplier.BackColor = Color.White;

            conn.Open();

            string sqlStatement = "SELECT supplierAddress FROM supplierDetails WHERE supplierName = @suppName;";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            cmd.Parameters.AddWithValue("@suppName", cboSupplier.SelectedItem.ToString());
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                txtSupplierAddress.Text = reader.GetString("supplierAddress");

            reader.Close();

            conn.Close();
        }

        private void txtSupplierAddress_TextChanged(object sender, EventArgs e)
        {
            txtSupplierAddress.BackColor = Color.White;
        }

        private void cboMOP_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboMOP.BackColor = Color.White;
        }

        private void txtPOD_TextChanged(object sender, EventArgs e)
        {
            txtPOD.BackColor = Color.White;
        }

        private void btnSaveAndPrint_Click(object sender, EventArgs e)
        {
            if ((cboSupplier.SelectedIndex >= 0) && (cboMOP.SelectedIndex > -1) && (txtPOD.Text != ""))
            {
                Cursor.Current = Cursors.WaitCursor;
                conn.Open();

                string sqlUpdate = "UPDATE purchaseRequests SET status = 'Waiting for Delivery' WHERE prNo = @prNo;";
                MySqlCommand cmd = new MySqlCommand(sqlUpdate, conn);
                cmd.Parameters.AddWithValue("@prNo", txtPONo.Text);
                cmd.ExecuteNonQuery();

                double sum = 0;

                foreach (DataGridViewRow row in dgItems.Rows)
                {
                    string sqlCode = "INSERT INTO purchaseOrderItems VALUES (@PONo, @itemNo, @unit, @qty, @desc, @unitCost, @amount, @itemCategory);";
                    MySqlCommand com = new MySqlCommand(sqlCode, conn);
                    com.Parameters.AddWithValue("@PONo", txtPONo.Text);
                    com.Parameters.AddWithValue("@itemNo", row.Cells[0].Value);
                    com.Parameters.AddWithValue("@unit", row.Cells[1].Value);
                    com.Parameters.AddWithValue("@qty", row.Cells[2].Value);
                    com.Parameters.AddWithValue("@desc", row.Cells[3].Value);
                    com.Parameters.AddWithValue("@unitCost", row.Cells[4].Value);
                    com.Parameters.AddWithValue("@amount", row.Cells[5].Value);
                    com.Parameters.AddWithValue("@itemCategory", row.Cells[6].Value);
                    com.ExecuteNonQuery();

                    sum += Convert.ToDouble(row.Cells[5].Value);
                }

                string sqlStatement = "INSERT INTO purchaseOrders VALUES (@PONo, @totalItems, @totalCost, @supplier, @supplierAddress, @MOP, @PRNo, @POD, @DOD, @approvedBy, @approvedByDesignation, 'Pending', DATE_FORMAT(CURDATE(), '%M %d, %Y'), 'Pending for Approval');";
                MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                comm.Parameters.AddWithValue("@PONo", txtPONo.Text);
                comm.Parameters.AddWithValue("@totalItems", dgItems.Rows.Count);
                comm.Parameters.AddWithValue("@totalCost", sum);
                comm.Parameters.AddWithValue("@supplier", cboSupplier.SelectedItem.ToString());
                comm.Parameters.AddWithValue("@supplierAddress", txtSupplierAddress.Text);
                comm.Parameters.AddWithValue("@MOP", cboMOP.SelectedItem.ToString());
                comm.Parameters.AddWithValue("@PRNo", txtPRNo.Text);
                comm.Parameters.AddWithValue("@POD", txtPOD.Text);
                comm.Parameters.AddWithValue("@DOD", dateTimeDOD.Text);
                comm.Parameters.AddWithValue("@approvedBy", approvedBy);
                comm.Parameters.AddWithValue("@approvedByDesignation", approvedByDesignation);
                comm.ExecuteNonQuery();

                logs = "Purchase order created.\n\tPurchase Order No.: " + txtPONo.Text + "\n\tNo. of items: " + dgItems.Rows.Count;
                addToLogs();

                conn.Close();

                Window_Reports printPO = new Window_Reports();
                ReportDocument rptDoc = new Report_Purchase_Order();
                TextObject crSupplier = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtSupplier"];
                crSupplier.Text = cboSupplier.SelectedItem.ToString();
                TextObject crConforme = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtConforme"];
                crConforme.Text = cboSupplier.SelectedItem.ToString();
                TextObject crAddress = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtAddress"];
                crAddress.Text = txtSupplierAddress.Text;
                TextObject crPONo = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtPONo"];
                crPONo.Text = txtPONo.Text;
                TextObject crDateToday = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtDate"];
                crDateToday.Text = dateTimeToday.Text;
                TextObject crMOP = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtMOP"];
                crMOP.Text = cboMOP.SelectedItem.ToString();
                TextObject crPRNo = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtPRNo"];
                crPRNo.Text = txtPRNo.Text;
                TextObject crPOD = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtPlaceOfDelivery"];
                crPOD.Text = txtPOD.Text;
                TextObject crDOD = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtDateOfDelivery"];
                crDOD.Text = dateTimeDOD.Text;
                TextObject crApprovedBy = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtApprovedBy"];
                crApprovedBy.Text = approvedBy;
                TextObject crApprovedByDesignation = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["lblApprovedBy"];
                crApprovedByDesignation.Text = approvedByDesignation;

                DataTable dataTable = new DataTable();
                dataTable.Columns.Add("Item No");
                dataTable.Columns.Add("Unit");
                dataTable.Columns.Add("Quantity");
                dataTable.Columns.Add("Description");
                dataTable.Columns.Add("Unit Cost");
                dataTable.Columns.Add("Amount");

                foreach (DataGridViewRow row in dgItems.Rows)
                {
                    dataTable.Rows.Add(row.Cells[0].Value, row.Cells[1].Value, row.Cells[2].Value, row.Cells[3].Value, row.Cells[4].Value, row.Cells[5].Value);
                }

                //TextObject crAmount = (TextObject)rptDoc.ReportDefinition.Sections["Section3"].ReportObjects["txtTotalAmount"];
                //CultureInfo filipino = new CultureInfo("ph-PH");
                //crAmount.Text = sum.ToString("C", filipino);

                rptDoc.SetDataSource(dataTable);
                printPO.crystalReportViewer.ReportSource = rptDoc;
                printPO.Show();

                txtPRNo.Text = "";
                txtPONo.Text = "";
                txtAmount.Text = "";
                cboSupplier.Enabled = false;
                cboMOP.Enabled = false;
                txtPOD.Enabled = false;
                dateTimeDOD.Enabled = false;
                dgItems.Enabled = false;
                grpWindow.Visible = true;
                btnCreate.Enabled = false;
                UserControl_Purchase_Order_Load(sender, e);
                Cursor.Current = Cursors.Default;
            }

            else
            {
                if (txtPOD.Text == "")
                    txtBoxError(txtPOD);

                if (cboMOP.SelectedIndex < 0)
                    cboError(cboMOP);

                if (txtSupplierAddress.Text == "")
                    txtBoxError(txtSupplierAddress);

                if (cboSupplier.SelectedIndex < 0)
                    cboError(cboSupplier);

                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "Empty field(s) not allowed!";
                timerMsg.Enabled = true;
            }
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            if ((cboSupplier.SelectedIndex >= 0) && (cboMOP.SelectedIndex > -1) && (txtPOD.Text != ""))
            {
                Cursor.Current = Cursors.WaitCursor;

                Window_Reports printPO = new Window_Reports();
                ReportDocument rptDoc = new Report_Purchase_Order();
                TextObject crSupplier = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtSupplier"];
                crSupplier.Text = cboSupplier.SelectedItem.ToString();
                TextObject crConforme = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtConforme"];
                crConforme.Text = cboSupplier.SelectedItem.ToString();
                TextObject crAddress = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtAddress"];
                crAddress.Text = txtSupplierAddress.Text;
                TextObject crPONo = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtPONo"];
                crPONo.Text = txtPONo.Text;
                TextObject crDateToday = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtDate"];
                crDateToday.Text = dateTimeToday.Text;
                TextObject crMOP = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtMOP"];
                crMOP.Text = cboMOP.SelectedItem.ToString();
                TextObject crPRNo = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtPRNo"];
                crPRNo.Text = txtPRNo.Text;
                TextObject crPOD = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtPlaceOfDelivery"];
                crPOD.Text = txtPOD.Text;
                TextObject crDOD = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtDateOfDelivery"];
                crDOD.Text = dateTimeDOD.Text;
                TextObject crApprovedBy = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtApprovedBy"];
                crApprovedBy.Text = approvedBy;
                TextObject crApprovedByDesignation = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["lblApprovedBy"];
                crApprovedByDesignation.Text = approvedByDesignation;

                DataTable dataTable = new DataTable();
                dataTable.Columns.Add("Item No");
                dataTable.Columns.Add("Unit");
                dataTable.Columns.Add("Quantity");
                dataTable.Columns.Add("Description");
                dataTable.Columns.Add("Unit Cost");
                dataTable.Columns.Add("Amount");

                foreach (DataGridViewRow row in dgItems.Rows)
                {
                    dataTable.Rows.Add(row.Cells[0].Value, row.Cells[1].Value, row.Cells[2].Value, row.Cells[3].Value, row.Cells[4].Value, row.Cells[5].Value);
                }

                //TextObject crAmount = (TextObject)rptDoc.ReportDefinition.Sections["Section3"].ReportObjects["txtTotalAmount"];
                //CultureInfo filipino = new CultureInfo("ph-PH");
                //crAmount.Text = sum.ToString("C", filipino);

                rptDoc.SetDataSource(dataTable);
                printPO.crystalReportViewer.ReportSource = rptDoc;
                printPO.Show();
                Cursor.Current = Cursors.Default;
            }

            else
            {
                if (txtPOD.Text == "")
                    txtBoxError(txtPOD);

                if (cboMOP.SelectedIndex < 0)
                    cboError(cboMOP);

                if (txtSupplierAddress.Text == "")
                    txtBoxError(txtSupplierAddress);

                if (cboSupplier.SelectedIndex < 0)
                    cboError(cboSupplier);

                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "Empty field(s) not allowed!";
                timerMsg.Enabled = true;
            }
        }

        // PROCESSED POs

        private void btnViewProcessedPOs_Click(object sender, EventArgs e)
        {
            conn.Open();

            string sqlStatement = "SELECT poNo AS 'Purchase Order No.', totalItems AS 'Total no. of Items', supplier AS 'Supplier', approvedBy AS 'Approved By', approvedByDate AS 'Date Approved' FROM purchaseOrders WHERE status = 'Processed';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "purchaseOrders");
            dgProcessedPOs.DataSource = dataSet;
            dgProcessedPOs.DataMember = "purchaseOrders";

            grpProcessedPOs.Visible = true;
            dgProcessedPOs.DefaultCellStyle.ForeColor = Color.Black;

            conn.Close();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            conn.Open();
            Cursor.Current = Cursors.WaitCursor;
            string sqlStatement = "SELECT * FROM purchaseOrders WHERE poNo = '" + dgProcessedPOs.SelectedCells[0].Value.ToString() + "';";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader dr = cmd.ExecuteReader();

            string poNo = "", totalItems = "", totalCost = "", supplier = "", supplierAddress = "", MOP = "", prNo = "", placeOfDelivery = "", dateOfDelivery = "", approvedByName = "", approvedByDes = "", dateSaved = "";
            while (dr.Read())
            {
                poNo = dr.GetString("poNo");
                totalItems = dr.GetString("totalItems");
                totalCost = dr.GetString("totalCost");
                supplier = dr.GetString("supplier");
                supplierAddress = dr.GetString("supplierAddress");
                MOP = dr.GetString("MOP");
                prNo = dr.GetString("prNo");
                placeOfDelivery = dr.GetString("placeOfDelivery");
                dateOfDelivery = dr.GetString("dateOfDelivery");
                approvedByName = dr.GetString("approvedBy");
                approvedByDes = dr.GetString("approvedByDesignation");
                dateSaved = dr.GetString("dateSaved");
            }

            dr.Close();

            string sqlQuery = "SELECT * FROM purchaseOrderItems WHERE poNo = '" + dgProcessedPOs.SelectedCells[0].Value.ToString() + "';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlQuery, conn);
            DataSet dataSet = new DataSet();
            DataTable dataTable = new DataTable();
            adapter.Fill(dataSet, "purchaseOrderItems");
            dataTable = dataSet.Tables["purchaseOrderItems"];

            DataTable dt = new DataTable();
            dt.Columns.Add("Item No");
            dt.Columns.Add("Unit");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Description");
            dt.Columns.Add("Unit Cost");
            dt.Columns.Add("Amount");

            foreach (DataRow row in dataTable.Rows)
            {
                dt.Rows.Add(row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString());
            }

            Window_Reports printPO = new Window_Reports();
            ReportDocument rptDoc = new Report_Purchase_Order();
            TextObject crSupplier = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtSupplier"];
            crSupplier.Text = supplier;
            TextObject crConforme = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtConforme"];
            crConforme.Text = supplier;
            TextObject crAddress = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtAddress"];
            crAddress.Text = supplierAddress;
            TextObject crPONo = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtPONo"];
            crPONo.Text = poNo;
            TextObject crDateToday = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDate"];
            crDateToday.Text = dateSaved;
            TextObject crMOP = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtMOP"];
            crMOP.Text = MOP;
            TextObject crPRNo = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtPRNo"];
            crPRNo.Text = prNo;
            TextObject crPOD = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtPlaceOfDelivery"];
            crPOD.Text = placeOfDelivery;
            TextObject crDOD = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDateOfDelivery"];
            crDOD.Text = dateOfDelivery;
            TextObject crApprovedBy = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtApprovedBy"];
            crApprovedBy.Text = approvedByName;
            TextObject crApprovedByDesignation = (TextObject)rptDoc.ReportDefinition.ReportObjects["lblApprovedBy"];
            crApprovedByDesignation.Text = approvedByDes;

            rptDoc.SetDataSource(dt);
            printPO.crystalReportViewer.ReportSource = rptDoc;
            printPO.Show();
            conn.Close();
            Cursor.Current = Cursors.Default;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            grpProcessedPOs.Visible = false;
        }

        private void dgProcessedPOs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgProcessedPOs.Rows.Count > 0)
                btnView.Enabled = true;

            else
                btnView.Enabled = false;
        }

        private void dgGeneratedReports_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgGeneratedReports.Rows.Count > 0)
                btnCreate.Enabled = true;

            else
                btnCreate.Enabled = false;
        }
    }
}
