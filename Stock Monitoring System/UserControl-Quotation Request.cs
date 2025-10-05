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
using System.Globalization;
using CrystalDecisions.CrystalReports.Engine;

namespace Stock_Monitoring_System
{
    public partial class UserControl_Quotation_Request : UserControl
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string logs = "";

        public UserControl_Quotation_Request()
        {
            InitializeComponent();
        }

        private void UserControl_Quotation_Request_Load(object sender, EventArgs e)
        {
            conn.Open();

            string sqlStatement = "SELECT prNo AS 'Purchase Request No.', COUNT(prNo) AS 'No. of Items', department AS 'Department', requestedBy AS 'Requested By', cashAvailability AS 'Cash Availability', approvedBy AS 'Approved By' FROM purchaseRequests WHERE status = 'Pending' GROUP BY prNo;";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "purchaseRequests");
            dgGeneratedPRs.DataSource = dataSet;
            dgGeneratedPRs.DataMember = "purchaseRequests";

            string sqlCode = "SELECT supplierName FROM supplierDetails;";
            MySqlCommand comm = new MySqlCommand(sqlCode, conn);
            MySqlDataReader dr = comm.ExecuteReader();

            while (dr.Read())
                cboSupplier.Items.Add(dr.GetString("supplierName"));

            dr.Close();

            conn.Close();

            if (dgGeneratedPRs.Rows.Count > 0)
            {
                if (dgGeneratedPRs.CurrentCell.Selected == true)
                    dgGeneratedPRs.CurrentCell.Selected = false;
            }
        }

        private void dgGeneratedPRs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgGeneratedPRs.Rows.Count > 0)
                btnCreate.Enabled = true;

            else
                btnCreate.Enabled = false;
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

        private void txtPreparedBy_TextChanged(object sender, EventArgs e)
        {
            txtPreparedBy.BackColor = Color.White;
        }

        private void txtRequestedBy_TextChanged(object sender, EventArgs e)
        {
            txtRequestedBy.BackColor = Color.White;
        }

        private void txtApprovedBy_TextChanged(object sender, EventArgs e)
        {
            txtApprovedBy.BackColor = Color.White;
        }

        private void txtPreparedByDes_TextChanged(object sender, EventArgs e)
        {
            txtPreparedByDes.BackColor = Color.White;
        }

        private void txtRequestedByDes_TextChanged(object sender, EventArgs e)
        {
            txtRequestedByDes.BackColor = Color.White;
        }

        private void txtApprovedByDes_TextChanged(object sender, EventArgs e)
        {
            txtApprovedByDes.BackColor = Color.White;
        }

        private void txtPreparedByDes_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtPreparedByDes);
        }

        private void txtRequestedByDes_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtRequestedByDes);
        }

        private void txtApprovedByDes_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtApprovedByDes);
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            conn.Open();

            string sqlQuery = "SELECT * FROM purchaseRequestItems WHERE prNo = '" + dgGeneratedPRs.SelectedCells[0].Value.ToString() + "';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlQuery, conn);
            DataSet dataSet = new DataSet();
            DataTable dataTable = new DataTable();
            adapter.Fill(dataSet, "purchaseRequestItems");
            dataTable = dataSet.Tables["purchaseRequestItems"];

            dgItems.Columns.Add("itemNo", "Item No");
            dgItems.Columns.Add("unit", "Unit");
            dgItems.Columns.Add("qty", "Quantity");
            dgItems.Columns.Add("itemDesc", "Articles and Description");

            foreach (DataRow row in dataTable.Rows)
            {
                dgItems.Rows.Add(row[1].ToString(), row[3].ToString(), row[2].ToString(), row[4].ToString());
            }

            cboSupplier.Enabled = true;
            dateTimeToday.Enabled = true;
            txtApprovedBy.Enabled = true;
            txtApprovedByDes.Enabled = true;
            txtRequestedBy.Enabled = true;
            txtRequestedByDes.Enabled = true;
            txtPreparedBy.Enabled = true;
            txtPreparedByDes.Enabled = true;
            btnCreateQR.Enabled = true;
            cboSupplier.Focus();
            grpWindow.Visible = false;

            conn.Close();
            Cursor.Current = Cursors.Default;
        }

        private void btnCreateQR_Click(object sender, EventArgs e)
        {
            if ((cboSupplier.SelectedIndex >= 0) && (txtPreparedBy.Text != "") && (txtPreparedByDes.Text != "") && (txtRequestedBy.Text != "") && (txtRequestedByDes.Text != "") && (txtApprovedBy.Text != "") && (txtApprovedByDes.Text != ""))
            {
                Cursor.Current = Cursors.WaitCursor;

                Window_Reports printPO = new Window_Reports();
                ReportDocument rptDoc = new Report_Quotation_Request();
                TextObject crDateToday = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDate"];
                crDateToday.Text = dateTimeToday.Text;
                TextObject crSupplier = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtSupplier"];
                crSupplier.Text = cboSupplier.SelectedItem.ToString();
                TextObject crAddress = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtAddress"];
                crAddress.Text = txtSupplierAddress.Text;
                TextObject crSuppSignature = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtSuppSignature"];
                crSuppSignature.Text = cboSupplier.SelectedItem.ToString();
                TextObject crPreparedBy = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtPreparedBy"];
                crPreparedBy.Text = txtPreparedBy.Text;
                TextObject crPreparedByDesignation = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtPBDesignation"];
                crPreparedByDesignation.Text = txtPreparedByDes.Text;
                TextObject crRequestedBy = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtRequestedBy"];
                crRequestedBy.Text = txtRequestedBy.Text;
                TextObject crRequestedByDesignation = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtRBDesignation"];
                crRequestedByDesignation.Text = txtRequestedByDes.Text;
                TextObject crApprovedBy = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtApprovedBy"];
                crApprovedBy.Text = txtApprovedBy.Text;
                TextObject crApprovedByDesignation = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtABDesignation"];
                crApprovedByDesignation.Text = txtApprovedByDes.Text;

                DataTable dataTable = new DataTable();
                dataTable.Columns.Add("Item No");
                dataTable.Columns.Add("Unit");
                dataTable.Columns.Add("Quantity");
                dataTable.Columns.Add("Articles and Description");
                dataTable.Columns.Add("Unit Cost");
                dataTable.Columns.Add("Total");

                foreach (DataGridViewRow row in dgItems.Rows)
                {
                    dataTable.Rows.Add(row.Cells[0].Value, row.Cells[1].Value, row.Cells[2].Value, row.Cells[3].Value, "________", "________");
                }

                rptDoc.SetDataSource(dataTable);
                printPO.crystalReportViewer.ReportSource = rptDoc;
                printPO.Show();

                conn.Open();

                logs = "Quotation request created.\n\tNo. of items: " + dgItems.Rows.Count;
                addToLogs();

                conn.Close();

                cboSupplier.Text = "";
                txtApprovedBy.Text = "";
                txtApprovedByDes.Text = "";
                txtRequestedBy.Text = "";
                txtRequestedByDes.Text = "";
                txtPreparedBy.Text = "";
                txtPreparedByDes.Text = "";
                UserControl_Quotation_Request_Load(sender, e);
                Cursor.Current = Cursors.Default;
            }

            else
            {
                if (txtApprovedByDes.Text == "")
                    txtBoxError(txtApprovedByDes);

                if (txtApprovedBy.Text == "")
                    txtBoxError(txtApprovedBy);

                if (txtRequestedByDes.Text == "")
                    txtBoxError(txtRequestedByDes);

                if (txtRequestedBy.Text == "")
                    txtBoxError(txtRequestedBy);

                if (txtPreparedByDes.Text == "")
                    txtBoxError(txtPreparedByDes);

                if (txtPreparedBy.Text == "")
                    txtBoxError(txtPreparedBy);

                if (cboSupplier.SelectedIndex < 0)
                    cboError(cboSupplier);

                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "Empty field(s) not allowed!";
                timerMsg.Enabled = true;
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
    }
}
