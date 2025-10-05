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
    public partial class UserControl_Disposal_Report : UserControl
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string logs = "";

        public UserControl_Disposal_Report()
        {
            InitializeComponent();
        }


        private void UserControl_Disposal_Report_Load(object sender, EventArgs e)
        {
            conn.Open();
            showDepartments();
            conn.Close();
        }

        private void showDepartments()
        {
            string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Department';";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                cboDeptDamage.Items.Add(reader.GetString("choiceName"));
                cboDeptEquipment.Items.Add(reader.GetString("choiceName"));
            }

            reader.Close();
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

        private void txtItemID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtItemID.Text != "")
                {
                    conn.Open();

                    string sqlStatement = "SELECT itemDescription, unitCost, dateSaved FROM items WHERE itemID = @itemID;";
                    MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                    cmd.Parameters.AddWithValue("@itemID", txtItemID.Text);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    int count = 0;
                    while (reader.Read())
                        count++;

                    if (count > 0)
                    {
                        txtItemDescription.Text = reader.GetString("itemDescription");
                        txtUnitCost.Text = reader.GetString("unitCost");
                        txtDateAcquired.Text = reader.GetString("dateSaved");
                    }

                    else
                    {
                        lblMsg.ForeColor = Color.LightSalmon;
                        lblMsg.Text = "Item does not exist.";
                        timerMsg.Enabled = true;
                    }

                    conn.Close();
                }

                else
                {
                    lblMsg.ForeColor = Color.LightSalmon;
                    lblMsg.Text = "Required field is empty.";
                    timerMsg.Enabled = true;
                }
            }
        }

        private void txtDateAcquired_TextChanged(object sender, EventArgs e)
        {
            if (txtDateAcquired.Text != "")
            {
                DateTime now = Convert.ToDateTime(DateTime.Now.ToString("MMMM dd, yyyy"));
                DateTime dateAcquired = Convert.ToDateTime(txtDateAcquired.Text);
                txtYearsInService.Text = Convert.ToString(now.Year - dateAcquired.Year);
            }

            else
                txtYearsInService.Text = "";
        }

        private void txtDesignation_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtDesignation);
        }

        private void txtItemID_TextChanged(object sender, EventArgs e)
        {
            txtItemID.BackColor = Color.White;
            txtItemDescription.Text = "";
            txtUnitCost.Text = "";
            txtDateAcquired.Text = "";
            txtYearsInService.Text = "";
        }

        private void cboDeptEquipment_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboDeptEquipment.BackColor = Color.White;
        }

        private void cboDeptDamage_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboDeptDamage.BackColor = Color.White;
        }

        private void txtReason_TextChanged(object sender, EventArgs e)
        {
            txtReason.BackColor = Color.White;
        }

        private void txtAccountableOfficer_TextChanged(object sender, EventArgs e)
        {
            txtAccountableOfficer.BackColor = Color.White;
        }

        private void txtDesignation_TextChanged(object sender, EventArgs e)
        {
            txtDesignation.BackColor = Color.White;
        }

        private void btnSaveAndPrint_Click(object sender, EventArgs e)
        {
            if ((cboDeptEquipment.Text != "") && (cboDeptDamage.Text != "") && (txtReason.Text != "") && (txtItemID.Text != "") && (txtItemDescription.Text != "") && (txtAccountableOfficer.Text != "") && (txtDesignation.Text != ""))
            {
                conn.Open();
                Cursor.Current = Cursors.WaitCursor;

                string sqlStatement = "INSERT INTO disposedItems VALUES (NULL, @deptEquipment, @deptDamage, @dateDamaged, @timeOfDamage, @reasonOfDisposal, @itemID, @itemDescription, @unitCost, @dateAcquired, @yearsInService, @accountableOfficer, @accountableOfficerDesignation, @officer, @officerDesignation, DATE_FORMAT(CURDATE(), '%M %d, %Y'));";
                MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                cmd.Parameters.AddWithValue("@deptEquipment", cboDeptEquipment.Text);
                cmd.Parameters.AddWithValue("@deptDamage", cboDeptDamage.Text);
                cmd.Parameters.AddWithValue("@timeOfDamage", timeDamaged.Text);
                cmd.Parameters.AddWithValue("@reasonOfDisposal", txtReason.Text);
                cmd.Parameters.AddWithValue("@itemID", txtItemID.Text);
                cmd.Parameters.AddWithValue("@itemDescription", txtItemDescription.Text);
                cmd.Parameters.AddWithValue("@unitCost", txtUnitCost.Text);
                cmd.Parameters.AddWithValue("@dateAcquired", txtDateAcquired.Text);
                cmd.Parameters.AddWithValue("@yearsInService", txtYearsInService.Text);
                cmd.Parameters.AddWithValue("@accountableOfficer", txtAccountableOfficer.Text);
                cmd.Parameters.AddWithValue("@accountableOfficerDesignation", txtDesignation.Text);
                cmd.Parameters.AddWithValue("@officer", Window_Login.name);
                cmd.Parameters.AddWithValue("@officerDesignation", Window_Login.designation);
                cmd.ExecuteNonQuery();

                Window_Reports printPO = new Window_Reports();
                ReportDocument rptDoc = new Report_Damaged_Items();
                TextObject crDeptEquipment = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDeptEquipment"];
                crDeptEquipment.Text = cboDeptEquipment.Text;
                TextObject crDeptDamage = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDeptDamage"];
                crDeptDamage.Text = cboDeptDamage.Text;
                TextObject crDateDamaged = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDateDamaged"];
                crDateDamaged.Text = dateDamaged.Text;
                TextObject crTimeDamaged = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtTimeOfDamage"];
                crTimeDamaged.Text = timeDamaged.Text;
                TextObject crReason = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtCauseOfDamage"];
                crReason.Text = txtReason.Text;
                TextObject crItemID = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtItemID"];
                crItemID.Text = txtItemID.Text;
                TextObject crItemDescription = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtItemDescription"];
                crItemDescription.Text = txtItemDescription.Text;
                TextObject crUnitCost = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtUnitCost"];
                crUnitCost.Text = txtUnitCost.Text;
                TextObject crDateAcquired = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDateAcquired"];
                crDateAcquired.Text = txtDateAcquired.Text;
                TextObject crYearsInService = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtYearsInService"];
                crYearsInService.Text = txtYearsInService.Text;
                TextObject crAccountableOfficer = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtAccountableOfficer"];
                crAccountableOfficer.Text = txtAccountableOfficer.Text;
                TextObject crAccountableOfficerDesignation = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtAccountableOfficerDesignation"];
                crAccountableOfficerDesignation.Text = txtDesignation.Text;
                TextObject crOfficer = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtOfficer"];
                crOfficer.Text = Window_Login.name.ToUpper();
                TextObject crDesignation = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtOfficerDesignation"];
                crDesignation.Text = Window_Login.designation;

                printPO.crystalReportViewer.ReportSource = rptDoc;
                printPO.Show();
                Cursor.Current = Cursors.Default;
                conn.Close();
            }

            else
            {
                if (txtDesignation.Text == "")
                    txtBoxError(txtDesignation);

                if (txtAccountableOfficer.Text == "")
                    txtBoxError(txtDesignation);

                if (txtItemDescription.Text == "")
                    txtBoxError(txtItemDescription);

                if (txtItemID.Text == "")
                    txtBoxError(txtItemID);

                if (txtReason.Text == "")
                    txtBoxError(txtReason);

                if (cboDeptDamage.Text == "")
                    cboError(cboDeptDamage);

                if (cboDeptEquipment.Text == "")
                    cboError(cboDeptEquipment);

                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "Empty field(s) not allowed!";
                timerMsg.Enabled = true;
            }
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            if ((cboDeptEquipment.Text != "") && (cboDeptDamage.Text != "") && (txtReason.Text != "") && (txtItemID.Text != "") && (txtItemDescription.Text != "") && (txtAccountableOfficer.Text != "") && (txtDesignation.Text != ""))
            {
                conn.Open();
                Cursor.Current = Cursors.WaitCursor;

                Window_Reports printPO = new Window_Reports();
                ReportDocument rptDoc = new Report_Damaged_Items();
                TextObject crDeptEquipment = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDeptEquipment"];
                crDeptEquipment.Text = cboDeptEquipment.Text;
                TextObject crDeptDamage = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDeptDamage"];
                crDeptDamage.Text = cboDeptDamage.Text;
                TextObject crDateDamaged = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDateDamaged"];
                crDateDamaged.Text = dateDamaged.Text;
                TextObject crTimeDamaged = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtTimeOfDamage"];
                crTimeDamaged.Text = timeDamaged.Text;
                TextObject crReason = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtCauseOfDamage"];
                crReason.Text = txtReason.Text;
                TextObject crItemID = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtItemID"];
                crItemID.Text = txtItemID.Text;
                TextObject crItemDescription = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtItemDescription"];
                crItemDescription.Text = txtItemDescription.Text;
                TextObject crUnitCost = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtUnitCost"];
                crUnitCost.Text = txtUnitCost.Text;
                TextObject crDateAcquired = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDateAcquired"];
                crDateAcquired.Text = txtDateAcquired.Text;
                TextObject crYearsInService = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtYearsInService"];
                crYearsInService.Text = txtYearsInService.Text;
                TextObject crAccountableOfficer = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtAccountableOfficer"];
                crAccountableOfficer.Text = txtAccountableOfficer.Text;
                TextObject crAccountableOfficerDesignation = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtAccountableOfficerDesignation"];
                crAccountableOfficerDesignation.Text = txtDesignation.Text;
                TextObject crOfficer = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtOfficer"];
                crOfficer.Text = Window_Login.name.ToUpper();
                TextObject crDesignation = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtOfficerDesignation"];
                crDesignation.Text = Window_Login.designation;

                printPO.crystalReportViewer.ReportSource = rptDoc;
                printPO.Show();
                Cursor.Current = Cursors.Default;
                conn.Close();
            }

            else
            {
                if (txtDesignation.Text == "")
                    txtBoxError(txtDesignation);

                if (txtAccountableOfficer.Text == "")
                    txtBoxError(txtDesignation);

                if (txtItemDescription.Text == "")
                    txtBoxError(txtItemDescription);

                if (txtItemID.Text == "")
                    txtBoxError(txtItemID);

                if (txtReason.Text == "")
                    txtBoxError(txtReason);

                if (cboDeptDamage.Text == "")
                    cboError(cboDeptDamage);

                if (cboDeptEquipment.Text == "")
                    cboError(cboDeptEquipment);

                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "Empty field(s) not allowed!";
                timerMsg.Enabled = true;
            }
        }

        private void dgGeneratedReports_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgGeneratedReports.Rows.Count > 0)
                btnView.Enabled = true;

            else
                btnView.Enabled = false;
        }

        private void btnViewGeneratedReports_Click(object sender, EventArgs e)
        {
            conn.Open();

            string sqlStatement = "SELECT lossNo AS 'Report No.', itemID  AS 'Item ID', itemDescription AS 'Item Description', deptDamage AS 'Department Responsible for Damage', reasonOfDisposal AS 'Cause of Disposal', dateSaved AS 'Date Created' FROM disposedItems;";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "disposedItems");
            dgGeneratedReports.DataSource = dataSet;
            dgGeneratedReports.DataMember = "disposedItems";

            conn.Close();

            grpGeneratedReports.Visible = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            grpGeneratedReports.Visible = false;
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            conn.Open();
            Cursor.Current = Cursors.WaitCursor;

            string sqlStatement = "SELECT * FROM disposedItems WHERE lossNo = @lossNo;";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            cmd.Parameters.AddWithValue("@lossNo", dgGeneratedReports.SelectedCells[0].Value);
            MySqlDataReader reader = cmd.ExecuteReader();

            Window_Reports printPO = new Window_Reports();
            ReportDocument rptDoc = new Report_Damaged_Items();

            while (reader.Read())
            {
                TextObject crDeptEquipment = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDeptEquipment"];
                crDeptEquipment.Text = reader.GetString("deptEquipment");
                TextObject crDeptDamage = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDeptDamage"];
                crDeptDamage.Text = reader.GetString("deptDamage");
                TextObject crDateDamaged = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDateDamaged"];
                crDateDamaged.Text = reader.GetString("dateDamaged");
                TextObject crTimeDamaged = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtTimeOfDamage"];
                crTimeDamaged.Text = reader.GetString("timeOfDamage");
                TextObject crReason = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtCauseOfDamage"];
                crReason.Text = reader.GetString("reasonOfDisposal");
                TextObject crItemID = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtItemID"];
                crItemID.Text = reader.GetString("itemID");
                TextObject crItemDescription = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtItemDescription"];
                crItemDescription.Text = reader.GetString("itemDescription");
                TextObject crUnitCost = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtUnitCost"];
                crUnitCost.Text = reader.GetString("unitCost");
                TextObject crDateAcquired = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDateAcquired"];
                crDateAcquired.Text = reader.GetString("dateAcquired");
                TextObject crYearsInService = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtYearsInService"];
                crYearsInService.Text = reader.GetString("yearsInService");
                TextObject crAccountableOfficer = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtAccountableOfficer"];
                crAccountableOfficer.Text = reader.GetString("accountableOfficer");
                TextObject crAccountableOfficerDesignation = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtAccountableOfficerDesignation"];
                crAccountableOfficerDesignation.Text = reader.GetString("accountableOfficerDesignation");
                TextObject crOfficer = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtOfficer"];
                crOfficer.Text = reader.GetString("officer");
                TextObject crDesignation = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtOfficerDesignation"];
                crDesignation.Text = reader.GetString("officerDesignation");
            }

            reader.Close();
            printPO.Show();
            Cursor.Current = Cursors.Default;
            conn.Close();
        }
    }
}
