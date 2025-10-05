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
using System.Globalization;

namespace Stock_Monitoring_System
{
    public partial class UserControl_Purchase_Request : UserControl
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string logs = "", cashAvailability = "", cashAvDesignation = "Municipal Treasurer", approvedBy = "";

        public UserControl_Purchase_Request()
        {
            InitializeComponent();
        }

        private void UserControl_Purchase_Request_Load(object sender, EventArgs e)
        {
            txtDepartment.Text = Window_Login.department;
            txtRequestedBy.Text = Window_Login.name;
            txtRqstdByDesignation.Text = Window_Login.designation;

            dgItems.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            dgItems.Columns.Add("qty", "Quantity");
            dgItems.Columns.Add("unit", "Unit");
            dgItems.Columns.Add("itemDescription", "Item Description");
            dgItems.Columns.Add("estimatedUnitCost", "Estimated Unit Cost");
            dgItems.Columns.Add("estimatedCost", "Estimated Cost");

            conn.Open();

            showItemCategory();

            string sqlCode = "SELECT choiceName FROM choices WHERE choiceCategory = 'Unit';";
            MySqlCommand com = new MySqlCommand(sqlCode, conn);
            MySqlDataReader rdr = com.ExecuteReader();

            while (rdr.Read())
                cboUnit.Items.Add(rdr.GetString("choiceName"));

            rdr.Close();

            string sql = "SELECT name FROM officerDetails WHERE title = 'Municipal Mayor' OR title = 'Municipal Vice Mayor';";
            MySqlCommand command = new MySqlCommand(sql, conn);
            MySqlDataReader dataReader = command.ExecuteReader();

            while (dataReader.Read())
                cboApprovedBy.Items.Add(dataReader.GetString("name"));

            dataReader.Close();

            string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Item Description';";
            MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = comm.ExecuteReader();

            while (reader.Read())
                cboDescription.Items.Add(reader.GetString("choiceName"));

            reader.Close();

            conn.Close();
        }

        private void txtPurpose_TextChanged(object sender, EventArgs e)
        {
            txtPurpose.BackColor = Color.White;
        }

        private void cboUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboUnit.BackColor = Color.White;
        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            txtQty.BackColor = Color.White;

            if ((txtQty.Text != "") && (txtUnitCost.Text != ""))
            {
                txtAmount.Text = Convert.ToString(Convert.ToDouble(txtQty.Text) * Convert.ToDouble(txtUnitCost.Text));
            }

            else
                txtAmount.Text = "";
        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void dgItems_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (dgItems.Rows.Count > 0)
            {
                dgItems.Enabled = true;
                btnSaveAndPrint.Enabled = true;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if ((cboUnit.SelectedIndex >= 0) && (txtQty.Text != "") && (cboDescription.Text != "") && (txtUnitCost.Text != ""))
            {
                //dgItems.Columns.Add("qty", "Quantity");
                //dgItems.Columns.Add("unit", "Unit");
                //dgItems.Columns.Add("itemDescription", "Item Description");
                //dgItems.Columns.Add("unitCost", "Estimated Unit Cost");
                //dgItems.Columns.Add("estimatedCost", "Estimated Cost");
                dgItems.Rows.Add(txtQty.Text, cboUnit.Text, cboDescription.Text, txtUnitCost.Text, txtAmount.Text);
                lblItemNo.Text = "Total no. of items: " + dgItems.Rows.Count;
                txtQty.Text = "";
                cboDescription.Text = "";
                cboUnit.SelectedIndex = -1;
                txtUnitCost.Text = "";
                cboDescription.Focus();
            }

            else
            {
                if (txtUnitCost.Text == "")
                    txtBoxError(txtUnitCost);

                if (cboDescription.Text == "")
                    cboError(cboDescription);

                if (txtQty.Text == "")
                    txtBoxError(txtQty);

                if (cboUnit.SelectedIndex < 0)
                    cboError(cboUnit);

                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "Empty field(s) not allowed!";
                timerMsg.Enabled = true;
            }
        }

        // INNER FORM

        //private void btnView_Click(object sender, EventArgs e)
        //{
        //    Cursor.Current = Cursors.WaitCursor;
        //    conn.Open();
        //    string sqlStatement = "SELECT * FROM purchaseRequests WHERE prNo = '" + dgGeneratedRequests.SelectedCells[0].Value.ToString() + "';";
        //    MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
        //    MySqlDataReader dr = cmd.ExecuteReader();

        //    string prNo = "", department = "", totalNoOfItems = "", totalCost = "", purpose = "", requestedBy = "", reqDes = "", cashAvailability = "", cashAv = "", approvedByName = "", approvedByDes = "", dateSaved = "";
        //    while (dr.Read())
        //    {
        //        prNo = dr.GetString("prNo");
        //        department = dr.GetString("department");
        //        totalNoOfItems = dr.GetString("totalNoOfItems");
        //        totalCost = dr.GetString("totalCost");
        //        purpose = dr.GetString("purpose");
        //        requestedBy = dr.GetString("requestedBy");
        //        reqDes = dr.GetString("reqDes");
        //        cashAvailability = dr.GetString("municipalTreasurerName");
        //        cashAv = dr.GetString("municipalTreasurer");
        //        approvedByName = dr.GetString("approvedBy");
        //        approvedByDes = dr.GetString("approvedByDesignation");
        //        dateSaved = dr.GetString("dateSaved");
        //    }

        //    dr.Close();

        //    string sqlQuery = "SELECT * FROM purchaseRequestItems WHERE prNo = '" + dgGeneratedRequests.SelectedCells[0].Value.ToString() + "';";
        //    MySqlDataAdapter adapter = new MySqlDataAdapter(sqlQuery, conn);
        //    DataSet dataSet = new DataSet();
        //    DataTable dataTable = new DataTable();
        //    adapter.Fill(dataSet, "purchaseRequestItems");
        //    dataTable = dataSet.Tables["purchaseRequestItems"];

        //    DataTable dt = new DataTable();
        //    Window_Reports printPO = new Window_Reports();
        //    ReportDocument rptDoc = new Report_Purchase_Request();
        //    dt.Columns.Add("Item No");
        //    dt.Columns.Add("Quantity");
        //    dt.Columns.Add("Unit");
        //    dt.Columns.Add("Item Description");
        //    dt.Columns.Add("Estimated Unit Cost");
        //    dt.Columns.Add("Estimated Cost");

        //    foreach (DataRow row in dataTable.Rows)
        //    {
        //        dt.Rows.Add(row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString());
        //    }

        //    TextObject crDepartment = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtDepartment"];
        //    crDepartment.Text = department;
        //    TextObject crPRNo = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtPRNo"];
        //    crPRNo.Text = prNo;
        //    TextObject crDateToday = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtDate"];
        //    crDateToday.Text = dateSaved;
        //    TextObject crRequestedBy = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtRequestedBy"];
        //    crRequestedBy.Text = requestedBy;
        //    TextObject crReqByDesignation = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtReqByDesignation"];
        //    crReqByDesignation.Text = reqDes;
        //    TextObject crCashAvailability = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtCashAvailability"];
        //    crCashAvailability.Text = cashAvailability;
        //    TextObject crCashAv = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtCashAvDesignation"];
        //    crCashAv.Text = cashAvDesignation;
        //    TextObject crPurpose = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtPurpose"];
        //    crPurpose.Text = txtPurpose.Text;
        //    TextObject crApprovedBy = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtApprovedBy"];
        //    crApprovedBy.Text = approvedByName;
        //    TextObject crApprovedByDesignation = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtApprovedByDesignation"];
        //    crApprovedByDesignation.Text = approvedByDes;

        //    rptDoc.SetDataSource(dt);
        //    printPO.crystalReportViewer.ReportSource = rptDoc;
        //    printPO.Show();
        //    conn.Close();
        //    Cursor.Current = Cursors.Default;
        //}

        private void txtRqstdByDesignation_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtRqstdByDesignation);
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

        private void firstLetterToUpper(TextBox txtBox)
        {
            if (txtBox.Text != "")
            {
                CultureInfo cultureInfo = System.Threading.Thread.CurrentThread.CurrentCulture;
                TextInfo textInfo = cultureInfo.TextInfo;
                txtBox.Text = textInfo.ToTitleCase(txtBox.Text);
            }
        }

        private void showItemCategory()
        {
            string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Item Category';";
            MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = comm.ExecuteReader();

            while (reader.Read())
                cboItemCategory.Items.Add(reader.GetString("choiceName"));

            reader.Close();
        }

        private void dgItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgItems.Rows.Count > 0)
            {
                btnDelete.Enabled = true;
                btnOK.Enabled = true;
                txtQty.Text = dgItems.SelectedCells[0].Value.ToString();
                cboDescription.Text = dgItems.SelectedCells[2].Value.ToString();
                cboUnit.Text = dgItems.SelectedCells[1].Value.ToString();
                txtUnitCost.Text = dgItems.SelectedCells[3].Value.ToString();
            }
        }

        private void txtUnitCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.'
                && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        private void txtUnitCost_TextChanged(object sender, EventArgs e)
        {
            txtUnitCost.BackColor = Color.White;

            if ((txtQty.Text != "") && (txtUnitCost.Text != ""))
            {
                int n = 0;
                if (int.TryParse(txtQty.Text, out n))
                {
                    if (txtUnitCost.Text != ".")
                        txtAmount.Text = Convert.ToString(Convert.ToDouble(txtQty.Text) * Convert.ToDouble(txtUnitCost.Text));

                    else
                        txtAmount.Text = "";
                }

                else
                    txtAmount.Text = "";
            }

            else
                txtAmount.Text = "";
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            if (dgItems.Rows.Count > 0)
            {
                if (lblPRNo.Text == "")
                {
                    if ((txtPurpose.Text != "") && (cboApprovedBy.SelectedIndex != -1))
                    {
                        Cursor.Current = Cursors.WaitCursor;
                        conn.Open();

                        string sqlQuery = "SELECT * FROM officerDetails;";
                        MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                        MySqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            if (dr.GetString("title") == "Municipal Treasurer")
                                cashAvailability = dr.GetString("name");

                            if (dr.GetString("name") == cboApprovedBy.SelectedItem.ToString())
                                approvedBy = dr.GetString("title");
                        }

                        dr.Close();

                        conn.Close();

                        Window_Reports printPO = new Window_Reports();
                        ReportDocument rptDoc = new Report_Purchase_Request();
                        TextObject crDepartment = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtDepartment"];
                        crDepartment.Text = txtDepartment.Text;
                        TextObject crDateToday = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtDate"];
                        crDateToday.Text = dateTimeToday.Text;
                        TextObject crRequestedBy = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtRequestedBy"];
                        crRequestedBy.Text = txtRequestedBy.Text;
                        TextObject crReqByDesignation = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtReqByDesignation"];
                        crReqByDesignation.Text = txtRqstdByDesignation.Text;
                        TextObject crCashAvailability = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtCashAvailability"];
                        crCashAvailability.Text = cashAvailability;
                        TextObject crCashAv = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtCashAvDesignation"];
                        crCashAv.Text = cashAvDesignation;
                        TextObject crPurpose = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtPurpose"];
                        crPurpose.Text = txtPurpose.Text;
                        TextObject crApprovedBy = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtApprovedBy"];
                        crApprovedBy.Text = cboApprovedBy.Text;
                        TextObject crApprovedByDesignation = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtApprovedByDesignation"];
                        crApprovedByDesignation.Text = approvedBy;

                        DataTable dataTable = new DataTable();
                        dataTable.Columns.Add("Item No");
                        dataTable.Columns.Add("Quantity");
                        dataTable.Columns.Add("Unit");
                        dataTable.Columns.Add("Item Description");
                        dataTable.Columns.Add("Estimated Unit Cost");
                        dataTable.Columns.Add("Estimated Cost");

                        CultureInfo filipino = new CultureInfo("ph-PH");

                        double unitCost = 0, cost = 0;
                        int itemNo = 1;
                        foreach (DataGridViewRow row in dgItems.Rows)
                        {
                            unitCost = Convert.ToDouble(row.Cells[3].Value);
                            cost = Convert.ToDouble(row.Cells[4].Value);
                            dataTable.Rows.Add(itemNo, row.Cells[0].Value, row.Cells[1].Value, row.Cells[2].Value, row.Cells[3].Value, row.Cells[4].Value);
                            itemNo++;
                        }

                        //TextObject crAmount = (TextObject)rptDoc.ReportDefinition.Sections["Section4"].ReportObjects["txtSubTotal"];
                        //crAmount.Text = sum.ToString("C", filipino);

                        rptDoc.SetDataSource(dataTable);
                        printPO.crystalReportViewer.ReportSource = rptDoc;
                        printPO.Show();
                        Cursor.Current = Cursors.Default;
                    }

                    else
                    {
                        if (cboApprovedBy.SelectedIndex == -1)
                            cboError(cboApprovedBy);

                        if (txtPurpose.Text == "")
                            txtBoxError(txtPurpose);

                        lblMsg.ForeColor = Color.LightSalmon;
                        lblMsg.Text = "Empty field(s) not allowed!";
                        timerMsg.Enabled = true;
                    }
                }

                else
                {
                    if ((txtPurpose.Text != "") && (cboApprovedBy.SelectedIndex != -1))
                    {
                        Cursor.Current = Cursors.WaitCursor;
                        conn.Open();

                        string sqlQuery = "SELECT * FROM officerDetails;";
                        MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                        MySqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            if (dr.GetString("title") == "Municipal Treasurer")
                                cashAvailability = dr.GetString("name");

                            if (dr.GetString("name") == cboApprovedBy.SelectedItem.ToString())
                                approvedBy = dr.GetString("title");
                        }

                        dr.Close();

                        conn.Close();

                        Window_Reports printPO = new Window_Reports();
                        ReportDocument rptDoc = new Report_Purchase_Request();
                        TextObject crPrNo = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtPRNo"];
                        crPrNo.Text = lblPRNo.Text;
                        TextObject crDepartment = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtDepartment"];
                        crDepartment.Text = txtDepartment.Text;
                        TextObject crDateToday = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtDate"];
                        crDateToday.Text = dateTimeToday.Text;
                        TextObject crRequestedBy = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtRequestedBy"];
                        crRequestedBy.Text = txtRequestedBy.Text;
                        TextObject crReqByDesignation = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtReqByDesignation"];
                        crReqByDesignation.Text = txtRqstdByDesignation.Text;
                        TextObject crCashAvailability = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtCashAvailability"];
                        crCashAvailability.Text = cashAvailability;
                        TextObject crCashAv = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtCashAvDesignation"];
                        crCashAv.Text = cashAvDesignation;
                        TextObject crPurpose = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtPurpose"];
                        crPurpose.Text = txtPurpose.Text;
                        TextObject crApprovedBy = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtApprovedBy"];
                        crApprovedBy.Text = cboApprovedBy.Text;
                        TextObject crApprovedByDesignation = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtApprovedByDesignation"];
                        crApprovedByDesignation.Text = approvedBy;

                        DataTable dataTable = new DataTable();
                        dataTable.Columns.Add("Item No");
                        dataTable.Columns.Add("Quantity");
                        dataTable.Columns.Add("Unit");
                        dataTable.Columns.Add("Item Description");
                        dataTable.Columns.Add("Estimated Unit Cost");
                        dataTable.Columns.Add("Estimated Cost");

                        CultureInfo filipino = new CultureInfo("ph-PH");

                        double unitCost = 0, cost = 0;
                        int itemNo = 1;
                        foreach (DataGridViewRow row in dgItems.Rows)
                        {
                            unitCost = Convert.ToDouble(row.Cells[3].Value);
                            cost = Convert.ToDouble(row.Cells[4].Value);
                            dataTable.Rows.Add(itemNo, row.Cells[0].Value, row.Cells[1].Value, row.Cells[2].Value, row.Cells[3].Value, row.Cells[4].Value);
                            itemNo++;
                        }

                        //TextObject crAmount = (TextObject)rptDoc.ReportDefinition.Sections["Section4"].ReportObjects["txtSubTotal"];
                        //crAmount.Text = sum.ToString("C", filipino);

                        rptDoc.SetDataSource(dataTable);
                        printPO.crystalReportViewer.ReportSource = rptDoc;
                        printPO.Show();
                        Cursor.Current = Cursors.Default;
                    }

                    else
                    {
                        if (cboApprovedBy.SelectedIndex == -1)
                            cboError(cboApprovedBy);

                        if (txtPurpose.Text == "")
                            txtBoxError(txtPurpose);

                        lblMsg.ForeColor = Color.LightSalmon;
                        lblMsg.Text = "Empty field(s) not allowed!";
                        timerMsg.Enabled = true;
                    }
                }
            }

            else
            {
                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "There are no items to request!";
                timerMsg.Enabled = true;
            }
        }

        private void btnSaveAndPrint_Click(object sender, EventArgs e)
        {
            if (dgItems.Rows.Count > 0)
            {
                if (lblPRNo.Text == "")
                {
                    if ((txtPurpose.Text != "") && (cboApprovedBy.SelectedIndex != -1) && (cboItemCategory.SelectedIndex != -1))
                    {
                        Cursor.Current = Cursors.WaitCursor;
                        conn.Open();

                        string sqlQuery = "SELECT * FROM officerDetails;";
                        MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                        MySqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            if (dr.GetString("title") == "Municipal Treasurer")
                                cashAvailability = dr.GetString("name");

                            if (dr.GetString("name") == cboApprovedBy.SelectedItem.ToString())
                                approvedBy = dr.GetString("title");
                        }

                        dr.Close();

                        double sum = 0;
                        foreach (DataGridViewRow row in dgItems.Rows)
                        {
                            sum += Convert.ToDouble(row.Cells[4].Value.ToString());
                        }

                        string sqlStatement = "INSERT INTO purchaseRequests VALUES (NULL, @department, @totalNoOfItems, @totalCost, @purpose, @reqBy, @reqDes, @municipalTreasurerName, @municipalTreasurer, 'Pending', @approvedBy, @approvedByDesignation, 'Pending', DATE_FORMAT(CURDATE(), '%M %d, %Y'), 'Pending for Approval of Treasurer', 'NULL');";
                        MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                        comm.Parameters.AddWithValue("@totalNoOfItems", dgItems.Rows.Count);
                        comm.Parameters.AddWithValue("@totalCost", sum);
                        comm.Parameters.AddWithValue("@department", txtDepartment.Text);
                        comm.Parameters.AddWithValue("@reqBy", txtRequestedBy.Text);
                        comm.Parameters.AddWithValue("@reqDes", txtRqstdByDesignation.Text);
                        comm.Parameters.AddWithValue("@municipalTreasurerName", cashAvailability);
                        comm.Parameters.AddWithValue("@municipalTreasurer", cashAvDesignation);
                        comm.Parameters.AddWithValue("@purpose", txtPurpose.Text);
                        comm.Parameters.AddWithValue("@approvedBy", cboApprovedBy.SelectedItem.ToString());
                        comm.Parameters.AddWithValue("@approvedByDesignation", approvedBy);
                        comm.ExecuteNonQuery();

                        string sqlSelect = "SELECT prNo FROM purchaseRequests WHERE department = @department AND purpose = @purpose AND requestedBy = @reqBy AND reqDes = @reqDes AND dateSaved = DATE_FORMAT(CURDATE(), '%M %d, %Y');";
                        MySqlCommand command = new MySqlCommand(sqlSelect, conn);
                        command.Parameters.AddWithValue("@department", txtDepartment.Text);
                        command.Parameters.AddWithValue("@reqBy", txtRequestedBy.Text);
                        command.Parameters.AddWithValue("@reqDes", txtRqstdByDesignation.Text);
                        command.Parameters.AddWithValue("@purpose", txtPurpose.Text);
                        command.Parameters.AddWithValue("@date", dateTimeToday.Text);
                        MySqlDataReader reader = command.ExecuteReader();

                        string prNo = "";

                        while (reader.Read())
                            prNo = reader.GetString("prNo");

                        reader.Close();

                        int itemNo = 1;
                        foreach (DataGridViewRow row in dgItems.Rows)
                        {
                            string sqlCode = "INSERT INTO purchaseRequestItems VALUES (@prNo, @itemNo, @qty, @unit, @description, @estimatedUnitCost, @estimatedCost, @itemCategory);";
                            MySqlCommand com = new MySqlCommand(sqlCode, conn);
                            com.Parameters.AddWithValue("@prNo", prNo);
                            com.Parameters.AddWithValue("@itemNo", itemNo);
                            com.Parameters.AddWithValue("@qty", row.Cells[0].Value.ToString());
                            com.Parameters.AddWithValue("@unit", row.Cells[1].Value.ToString());
                            com.Parameters.AddWithValue("@description", row.Cells[2].Value.ToString());
                            com.Parameters.AddWithValue("@estimatedUnitCost", row.Cells[3].Value.ToString());
                            com.Parameters.AddWithValue("@estimatedCost", row.Cells[4].Value.ToString());
                            com.Parameters.AddWithValue("@itemCategory", cboItemCategory.Text);
                            com.ExecuteNonQuery();

                            itemNo++;
                        }

                        logs = "Purchase request created.\n\tPurchase Request No.: " + prNo + "\n\tNo. of items: " + dgItems.Rows.Count;
                        addToLogs();

                        conn.Close();

                        Window_Reports printPO = new Window_Reports();
                        ReportDocument rptDoc = new Report_Purchase_Request();
                        TextObject crDepartment = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtDepartment"];
                        crDepartment.Text = txtDepartment.Text;
                        TextObject crPRNo = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtPRNo"];
                        crPRNo.Text = prNo;
                        TextObject crDateToday = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtDate"];
                        crDateToday.Text = dateTimeToday.Text;
                        TextObject crRequestedBy = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtRequestedBy"];
                        crRequestedBy.Text = txtRequestedBy.Text;
                        TextObject crReqByDesignation = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtReqByDesignation"];
                        crReqByDesignation.Text = txtRqstdByDesignation.Text;
                        TextObject crCashAvailability = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtCashAvailability"];
                        crCashAvailability.Text = cashAvailability;
                        TextObject crCashAv = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtCashAvDesignation"];
                        crCashAv.Text = cashAvDesignation;
                        TextObject crPurpose = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtPurpose"];
                        crPurpose.Text = txtPurpose.Text;
                        TextObject crApprovedBy = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtApprovedBy"];
                        crApprovedBy.Text = cboApprovedBy.Text;
                        TextObject crApprovedByDesignation = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtApprovedByDesignation"];
                        crApprovedByDesignation.Text = approvedBy;

                        DataTable dataTable = new DataTable();
                        dataTable.Columns.Add("Item No");
                        dataTable.Columns.Add("Quantity");
                        dataTable.Columns.Add("Unit");
                        dataTable.Columns.Add("Item Description");
                        dataTable.Columns.Add("Estimated Unit Cost");
                        dataTable.Columns.Add("Estimated Cost");

                        CultureInfo filipino = new CultureInfo("ph-PH");

                        double unitCost = 0, cost = 0;
                        int itemNum = 1;
                        foreach (DataGridViewRow row in dgItems.Rows)
                        {
                            unitCost = Convert.ToDouble(row.Cells[3].Value);
                            cost = Convert.ToDouble(row.Cells[4].Value);
                            dataTable.Rows.Add(itemNum, row.Cells[0].Value, row.Cells[1].Value, row.Cells[2].Value, row.Cells[3].Value, row.Cells[4].Value);
                            itemNum++;
                        }

                        //TextObject crAmount = (TextObject)rptDoc.ReportDefinition.Sections["Section4"].ReportObjects["txtSubTotal"];
                        //crAmount.Text = sum.ToString("C", filipino);

                        rptDoc.SetDataSource(dataTable);
                        printPO.crystalReportViewer.ReportSource = rptDoc;
                        printPO.Show();

                        txtPurpose.Text = "";
                        cboUnit.SelectedIndex = -1;
                        txtQty.Text = "";
                        cboApprovedBy.SelectedIndex = -1;
                        cboDescription.Text = "";
                        txtUnitCost.Text = "";
                        dgItems.Rows.Clear();
                        dgItems.Columns.Clear();
                        UserControl_Purchase_Request_Load(sender, e);
                        Cursor.Current = Cursors.Default;
                    }

                    else
                    {
                        if (cboItemCategory.SelectedIndex == -1)
                            cboError(cboItemCategory);

                        if (cboApprovedBy.SelectedIndex == -1)
                            cboError(cboApprovedBy);

                        if (txtPurpose.Text == "")
                            txtBoxError(txtPurpose);

                        lblMsg.ForeColor = Color.LightSalmon;
                        lblMsg.Text = "Empty field(s) not allowed!";
                        timerMsg.Enabled = true;
                    }
                }

                else
                {
                    if ((txtPurpose.Text != "") && (cboApprovedBy.SelectedIndex != -1) && (cboItemCategory.SelectedIndex != -1))
                    {
                        Cursor.Current = Cursors.WaitCursor;
                        conn.Open();

                        string sqlDelete1 = "DELETE FROM purchaseRequests WHERE prNo = @prNo;";
                        MySqlCommand cmd1 = new MySqlCommand(sqlDelete1, conn);
                        cmd1.Parameters.AddWithValue("@prNo", lblPRNo.Text);
                        cmd1.ExecuteNonQuery();

                        string sqlDelete2 = "DELETE FROM purchaseRequestItems WHERE prNo = @prNo;";
                        MySqlCommand cmd2 = new MySqlCommand(sqlDelete2, conn);
                        cmd2.Parameters.AddWithValue("@prNo", lblPRNo.Text);
                        cmd2.ExecuteNonQuery();

                        string sqlQuery = "SELECT * FROM officerDetails;";
                        MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                        MySqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            if (dr.GetString("title") == "Municipal Treasurer")
                                cashAvailability = dr.GetString("name");

                            if (dr.GetString("name") == cboApprovedBy.SelectedItem.ToString())
                                approvedBy = dr.GetString("title");
                        }

                        dr.Close();

                        double sum = 0;
                        foreach (DataGridViewRow row in dgItems.Rows)
                        {
                            sum += Convert.ToDouble(row.Cells[4].Value.ToString());
                        }

                        string sqlStatement = "INSERT INTO purchaseRequests VALUES (@prNo, @department, @totalNoOfItems, @totalCost, @purpose, @reqBy, @reqDes, @municipalTreasurerName, @municipalTreasurer, 'Pending', @approvedBy, @approvedByDesignation, 'Pending', DATE_FORMAT(CURDATE(), '%M %d, %Y'), 'Pending for Approval of Treasurer', 'NULL');";
                        MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                        comm.Parameters.AddWithValue("@prNo", lblPRNo.Text);
                        comm.Parameters.AddWithValue("@totalNoOfItems", dgItems.Rows.Count);
                        comm.Parameters.AddWithValue("@totalCost", sum);
                        comm.Parameters.AddWithValue("@department", txtDepartment.Text);
                        comm.Parameters.AddWithValue("@reqBy", txtRequestedBy.Text);
                        comm.Parameters.AddWithValue("@reqDes", txtRqstdByDesignation.Text);
                        comm.Parameters.AddWithValue("@municipalTreasurerName", cashAvailability);
                        comm.Parameters.AddWithValue("@municipalTreasurer", cashAvDesignation);
                        comm.Parameters.AddWithValue("@purpose", txtPurpose.Text);
                        comm.Parameters.AddWithValue("@approvedBy", cboApprovedBy.SelectedItem.ToString());
                        comm.Parameters.AddWithValue("@approvedByDesignation", approvedBy);
                        comm.ExecuteNonQuery();

                        int itemNo = 1;
                        foreach (DataGridViewRow row in dgItems.Rows)
                        {
                            string sqlCode = "INSERT INTO purchaseRequestItems VALUES (@prNo, @itemNo, @qty, @unit, @description, @estimatedUnitCost, @estimatedCost, @itemCategory);";
                            MySqlCommand com = new MySqlCommand(sqlCode, conn);
                            com.Parameters.AddWithValue("@prNo", lblPRNo.Text);
                            com.Parameters.AddWithValue("@itemNo", itemNo);
                            com.Parameters.AddWithValue("@qty", row.Cells[0].Value.ToString());
                            com.Parameters.AddWithValue("@unit", row.Cells[1].Value.ToString());
                            com.Parameters.AddWithValue("@description", row.Cells[2].Value.ToString());
                            com.Parameters.AddWithValue("@estimatedUnitCost", row.Cells[3].Value.ToString());
                            com.Parameters.AddWithValue("@estimatedCost", row.Cells[4].Value.ToString());
                            com.Parameters.AddWithValue("@itemCategory", cboItemCategory.Text);
                            com.ExecuteNonQuery();

                            itemNo++;
                        }

                        logs = "Purchase request created.\n\tPurchase Request No.: " + lblPRNo.Text + "\n\tNo. of items: " + dgItems.Rows.Count;
                        addToLogs();

                        conn.Close();

                        Window_Reports printPO = new Window_Reports();
                        ReportDocument rptDoc = new Report_Purchase_Request();
                        TextObject crDepartment = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtDepartment"];
                        crDepartment.Text = txtDepartment.Text;
                        TextObject crPRNo = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtPRNo"];
                        crPRNo.Text = lblPRNo.Text;
                        TextObject crDateToday = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtDate"];
                        crDateToday.Text = dateTimeToday.Text;
                        TextObject crRequestedBy = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtRequestedBy"];
                        crRequestedBy.Text = txtRequestedBy.Text;
                        TextObject crReqByDesignation = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtReqByDesignation"];
                        crReqByDesignation.Text = txtRqstdByDesignation.Text;
                        TextObject crCashAvailability = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtCashAvailability"];
                        crCashAvailability.Text = cashAvailability;
                        TextObject crCashAv = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtCashAvDesignation"];
                        crCashAv.Text = cashAvDesignation;
                        TextObject crPurpose = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtPurpose"];
                        crPurpose.Text = txtPurpose.Text;
                        TextObject crApprovedBy = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtApprovedBy"];
                        crApprovedBy.Text = cboApprovedBy.Text;
                        TextObject crApprovedByDesignation = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtApprovedByDesignation"];
                        crApprovedByDesignation.Text = approvedBy;

                        DataTable dataTable = new DataTable();
                        dataTable.Columns.Add("Item No");
                        dataTable.Columns.Add("Quantity");
                        dataTable.Columns.Add("Unit");
                        dataTable.Columns.Add("Item Description");
                        dataTable.Columns.Add("Estimated Unit Cost");
                        dataTable.Columns.Add("Estimated Cost");

                        CultureInfo filipino = new CultureInfo("ph-PH");

                        double unitCost = 0, cost = 0;
                        int itemNum = 1;
                        foreach (DataGridViewRow row in dgItems.Rows)
                        {
                            unitCost = Convert.ToDouble(row.Cells[3].Value);
                            cost = Convert.ToDouble(row.Cells[4].Value);
                            dataTable.Rows.Add(itemNum, row.Cells[0].Value, row.Cells[1].Value, row.Cells[2].Value, row.Cells[3].Value, row.Cells[4].Value);
                            itemNum++;
                        }

                        //TextObject crAmount = (TextObject)rptDoc.ReportDefinition.Sections["Section4"].ReportObjects["txtSubTotal"];
                        //crAmount.Text = sum.ToString("C", filipino);

                        rptDoc.SetDataSource(dataTable);
                        printPO.crystalReportViewer.ReportSource = rptDoc;
                        printPO.Show();

                        txtPurpose.Text = "";
                        cboUnit.SelectedIndex = -1;
                        txtQty.Text = "";
                        cboApprovedBy.SelectedIndex = -1;
                        cboDescription.Text = "";
                        txtUnitCost.Text = "";
                        lblPRNo.Text = "";
                        dgItems.DataSource = null;
                        dgItems.Rows.Clear();
                        dgItems.Columns.Clear();
                        UserControl_Purchase_Request_Load(sender, e);
                        Cursor.Current = Cursors.Default;
                    }

                    else
                    {
                        if (cboItemCategory.SelectedIndex == -1)
                            cboError(cboItemCategory);

                        if (cboApprovedBy.SelectedIndex == -1)
                            cboError(cboApprovedBy);

                        if (txtPurpose.Text == "")
                            txtBoxError(txtPurpose);

                        lblMsg.ForeColor = Color.LightSalmon;
                        lblMsg.Text = "Empty field(s) not allowed!";
                        timerMsg.Enabled = true;
                    }
                }
            }

            else
            {
                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "There are no items to request!";
                timerMsg.Enabled = true;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if ((cboUnit.SelectedIndex >= 0) && (txtQty.Text != "") && (cboDescription.Text != "") && (txtUnitCost.Text != ""))
            {
                dgItems.SelectedCells[0].Value = txtQty.Text;
                dgItems.SelectedCells[1].Value = cboUnit.Text;
                dgItems.SelectedCells[2].Value = cboDescription.Text;
                dgItems.SelectedCells[3].Value = txtUnitCost.Text;
                dgItems.SelectedCells[4].Value = txtAmount.Text;

                txtQty.Text = "";
                cboDescription.Text = "";
                cboUnit.SelectedIndex = -1;
                cboItemCategory.SelectedIndex = -1;
                txtUnitCost.Text = "";
                btnOK.Enabled = false;
                btnDelete.Enabled = false;
                cboUnit.Focus();

                lblMsg.ForeColor = Color.Green;
                lblMsg.Text = "Item information modified.";
                timerMsg.Enabled = true;
            }

            else
            {
                if (txtUnitCost.Text == "")
                    txtBoxError(txtUnitCost);

                if (cboDescription.Text == "")
                    cboError(cboDescription);

                if (txtQty.Text == "")
                    txtBoxError(txtQty);

                if (cboUnit.SelectedIndex < 0)
                    cboError(cboUnit);

                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "Empty field(s) not allowed!";
                timerMsg.Enabled = true;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            dgItems.Rows.RemoveAt(this.dgItems.SelectedRows[0].Index);
            lblItemNo.Text = "Total no. of items: " + dgItems.Rows.Count;
            cboDescription.SelectedIndex = -1;
            cboUnit.SelectedIndex = -1;
            cboItemCategory.SelectedIndex = -1;
            txtQty.Text = "";
            txtUnitCost.Text = "";
            cboDescription.Enabled = true;
            cboUnit.Enabled = true;
            cboItemCategory.Enabled = true;
            txtUnitCost.Enabled = true;
            txtQty.Enabled = true;
            cboDescription.Focus();
            btnDelete.Enabled = false;
        }

        private void btnViewProcessedPRs_Click(object sender, EventArgs e)
        {
            conn.Open();

            string sqlStatement = "SELECT prNo AS 'Purchase Request No.', totalNoOfItems AS 'Total no. of Items', department AS 'Department', approvedBy AS 'Approved By', approvedByDate AS 'Date Approved', status AS 'Status' FROM purchaseRequests WHERE (status = 'Processed' OR status = 'Rejected' OR status = 'Rejected by Treasurer') AND department = '" + Window_Login.department + "';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "purchaseRequests");
            dgProcessedPRs.DataSource = dataSet;
            dgProcessedPRs.DataMember = "purchaseRequests";

            grpProcessedPRs.Visible = true;
            dgProcessedPRs.DefaultCellStyle.ForeColor = Color.Black;

            conn.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            grpProcessedPRs.Visible = false;
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            conn.Open();
            string sqlStatement = "SELECT * FROM purchaseRequests WHERE prNo = '" + dgProcessedPRs.SelectedCells[0].Value.ToString() + "';";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader dr = cmd.ExecuteReader();

            string prNo = "", department = "", totalNoOfItems = "", totalCost = "", purpose = "", requestedBy = "", reqDes = "", cashAvailability = "", cashAv = "", approvedByName = "", approvedByDes = "", dateSaved = "";
            while (dr.Read())
            {
                prNo = dr.GetString("prNo");
                department = dr.GetString("department");
                totalNoOfItems = dr.GetString("totalNoOfItems");
                totalCost = dr.GetString("totalCost");
                purpose = dr.GetString("purpose");
                requestedBy = dr.GetString("requestedBy");
                reqDes = dr.GetString("reqDes");
                cashAvailability = dr.GetString("municipalTreasurerName");
                cashAv = dr.GetString("municipalTreasurer");
                approvedByName = dr.GetString("approvedBy");
                approvedByDes = dr.GetString("approvedByDesignation");
                dateSaved = dr.GetString("dateSaved");
            }

            dr.Close();

            string sqlQuery = "SELECT * FROM purchaseRequestItems WHERE prNo = '" + dgProcessedPRs.SelectedCells[0].Value.ToString() + "';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlQuery, conn);
            DataSet dataSet = new DataSet();
            DataTable dataTable = new DataTable();
            adapter.Fill(dataSet, "purchaseRequestItems");
            dataTable = dataSet.Tables["purchaseRequestItems"];

            DataTable dt = new DataTable();
            Window_Reports printPO = new Window_Reports();
            ReportDocument rptDoc = new Report_Purchase_Request();
            dt.Columns.Add("Item No");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Unit");
            dt.Columns.Add("Item Description");
            dt.Columns.Add("Estimated Unit Cost");
            dt.Columns.Add("Estimated Cost");

            foreach (DataRow row in dataTable.Rows)
            {
                dt.Rows.Add(row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString());
            }

            TextObject crDepartment = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtDepartment"];
            crDepartment.Text = department;
            TextObject crPRNo = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtPRNo"];
            crPRNo.Text = prNo;
            TextObject crDateToday = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtDate"];
            crDateToday.Text = dateSaved;
            TextObject crRequestedBy = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtRequestedBy"];
            crRequestedBy.Text = requestedBy;
            TextObject crReqByDesignation = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtReqByDesignation"];
            crReqByDesignation.Text = reqDes;
            TextObject crCashAvailability = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtCashAvailability"];
            crCashAvailability.Text = cashAvailability;
            TextObject crCashAv = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtCashAvDesignation"];
            crCashAv.Text = cashAvDesignation;
            TextObject crPurpose = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtPurpose"];
            crPurpose.Text = txtPurpose.Text;
            TextObject crApprovedBy = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtApprovedBy"];
            crApprovedBy.Text = approvedByName;
            TextObject crApprovedByDesignation = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtApprovedByDesignation"];
            crApprovedByDesignation.Text = approvedByDes;

            rptDoc.SetDataSource(dt);
            printPO.crystalReportViewer.ReportSource = rptDoc;
            printPO.Show();
            conn.Close();
            Cursor.Current = Cursors.Default;
        }

        private void dgProcessedPRs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgProcessedPRs.Rows.Count > 0)
            {
                if (dgProcessedPRs.SelectedCells[5].Value.ToString() == "Processed")
                {
                    btnView.Enabled = true;
                    btnView.Visible = true;
                    btnModify.Visible = false;
                    btnModify.Enabled = false;
                }

                else if ((dgProcessedPRs.SelectedCells[5].Value.ToString() == "Rejected") || (dgProcessedPRs.SelectedCells[5].Value.ToString() == "Rejected by Treasurer"))
                {
                    btnView.Enabled = false;
                    btnView.Visible = false;
                    btnModify.Visible = true;
                    btnModify.Enabled = true;
                }
            }

            else
            {
                btnView.Enabled = false;
                btnView.Visible = true;
                btnModify.Enabled = false;
                btnModify.Visible = false;
            }
        }

        private void cboDescription_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboDescription.BackColor = Color.White;
            conn.Open();

            if (cboDescription.SelectedIndex >= 0)
            {
                string sqlStatement = "SELECT barcode FROM choices WHERE choiceName = @choiceName;";
                MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                cmd.Parameters.AddWithValue("@choiceName", cboDescription.Text);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                    txtUnitCost.Text = reader.GetString("barcode");

                reader.Close();
            }

            else
                txtUnitCost.Text = "";

            conn.Close();
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            conn.Open();

            string sqlStatement = "SELECT * FROM purchaseRequests WHERE prNo = @prNo;";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            cmd.Parameters.AddWithValue("@prNo", dgProcessedPRs.SelectedCells[0].Value);
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                txtDepartment.Text = reader.GetString("department");
                txtRequestedBy.Text = reader.GetString("requestedBy");
                txtRqstdByDesignation.Text = reader.GetString("reqDes");
                txtPurpose.Text = reader.GetString("purpose");
                lblPRNo.Text = reader.GetString("prNo");
            }

            reader.Close();

            dgItems.DataSource = null;
            dgItems.Rows.Clear();
            dgItems.Columns.Clear();

            string sqlQuery = "SELECT quantity AS 'Quantity', unit AS 'Unit', itemDescription AS 'Item Description', estimatedUnitCost AS 'Estimated Unit Cost', estimatedCost AS 'Estimated Cost' FROM purchaseRequestItems WHERE prNo = '" + dgProcessedPRs.SelectedCells[0].Value + "';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlQuery, conn);
            DataSet dataSet = new DataSet();
            DataTable dataTable = new DataTable();
            adapter.Fill(dataSet, "purchaseRequestItems");
            dataTable = dataSet.Tables["purchaseRequestItems"];

            dgItems.DataSource = null;
            dgItems.Columns.Add("qty", "Quantity");
            dgItems.Columns.Add("unit", "Unit");
            dgItems.Columns.Add("itemDescription", "Item Description");
            dgItems.Columns.Add("unitCost", "Estimated Unit Cost");
            dgItems.Columns.Add("estimatedCost", "Estimated Cost");

            foreach (DataRow row in dataTable.Rows)
            {
                dgItems.Rows.Add(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString());
            }

            conn.Close();

            grpProcessedPRs.Visible = false;
            Cursor.Current = Cursors.Default;
        }
    }
}
