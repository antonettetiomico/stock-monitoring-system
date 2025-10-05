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
    public partial class UserControl_Abstract_of_Canvass : UserControl
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string logs = "";

        public UserControl_Abstract_of_Canvass()
        {
            InitializeComponent();
        }

        private void UserControl_Abstract_of_Canvass_Load(object sender, EventArgs e)
        {
            conn.Open();

            showSupplier(cboSupplier1);
            showSupplier(cboSupplier2);
            showSupplier(cboSupplier3);

            conn.Close();
        }

        private void txtRequestingOfficerDes_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtRequestingOfficerDes);
        }

        private void cboSupplier1_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboSupplier1.BackColor = Color.White;

            conn.Open();

            string sqlStatement = "SELECT supplierAddress FROM supplierDetails WHERE supplierName = @suppName;";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            cmd.Parameters.AddWithValue("@suppName", cboSupplier1.SelectedItem.ToString());
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                txtSupplier1Address.Text = reader.GetString("supplierAddress");

            reader.Close();

            conn.Close();

            cboSupplier2.Items.Remove(cboSupplier1.Text);
            cboSupplier3.Items.Remove(cboSupplier1.Text);
            cboWinner.Items.Clear();
            cboWinner.Items.Add(cboSupplier1.Text);

            if (cboSupplier2.SelectedIndex >= 0)
                cboWinner.Items.Add(cboSupplier2.Text);

            if (cboSupplier3.SelectedIndex >= 0)
                cboWinner.Items.Add(cboSupplier3.Text);

            if ((cboSupplier1.SelectedIndex >= 0) && (cboSupplier2.SelectedIndex >= 0) && (cboSupplier3.SelectedIndex >= 0))
                cboWinner.Enabled = true;

            else
                cboWinner.Enabled = false;
        }

        private void cboSupplier2_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboSupplier2.BackColor = Color.White;

            conn.Open();

            string sqlStatement = "SELECT supplierAddress FROM supplierDetails WHERE supplierName = @suppName;";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            cmd.Parameters.AddWithValue("@suppName", cboSupplier2.SelectedItem.ToString());
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                txtSupplier2Address.Text = reader.GetString("supplierAddress");

            reader.Close();

            conn.Close();

            cboSupplier1.Items.Remove(cboSupplier2.Text);
            cboSupplier3.Items.Remove(cboSupplier2.Text);
            cboWinner.Items.Clear();
            cboWinner.Items.Add(cboSupplier2.Text);

            if (cboSupplier1.SelectedIndex >= 0)
                cboWinner.Items.Add(cboSupplier1.Text);

            if (cboSupplier3.SelectedIndex >= 0)
                cboWinner.Items.Add(cboSupplier3.Text);

            if ((cboSupplier1.SelectedIndex >= 0) && (cboSupplier2.SelectedIndex >= 0) && (cboSupplier3.SelectedIndex >= 0))
                cboWinner.Enabled = true;

            else
                cboWinner.Enabled = false;
        }

        private void cboSupplier3_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboSupplier3.BackColor = Color.White;

            conn.Open();

            string sqlStatement = "SELECT supplierAddress FROM supplierDetails WHERE supplierName = @suppName;";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            cmd.Parameters.AddWithValue("@suppName", cboSupplier3.SelectedItem.ToString());
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                txtSupplier3Address.Text = reader.GetString("supplierAddress");

            reader.Close();

            conn.Close();

            cboSupplier1.Items.Remove(cboSupplier3.Text);
            cboSupplier2.Items.Remove(cboSupplier3.Text);
            cboWinner.Items.Clear();
            cboWinner.Items.Add(cboSupplier3.Text);

            if (cboSupplier2.SelectedIndex >= 0)
                cboWinner.Items.Add(cboSupplier2.Text);

            if (cboSupplier1.SelectedIndex >= 0)
                cboWinner.Items.Add(cboSupplier1.Text);

            if ((cboSupplier1.SelectedIndex >= 0) && (cboSupplier2.SelectedIndex >= 0) && (cboSupplier3.SelectedIndex >= 0))
                cboWinner.Enabled = true;

            else
                cboWinner.Enabled = false;
        }

        private void cboSupplier1_Click(object sender, EventArgs e)
        {
            conn.Open();
            cboSupplier1.Items.Clear();
            showSupplier(cboSupplier1);

            if (cboSupplier2.SelectedIndex >= 0)
                cboSupplier1.Items.Remove(cboSupplier2.Text);

            if (cboSupplier3.SelectedIndex >= 0)
                cboSupplier1.Items.Remove(cboSupplier3.Text);

            conn.Close();
        }

        private void cboSupplier2_Click(object sender, EventArgs e)
        {
            conn.Open();
            cboSupplier2.Items.Clear();
            showSupplier(cboSupplier2);

            if (cboSupplier1.SelectedIndex >= 0)
                cboSupplier2.Items.Remove(cboSupplier1.Text);

            if (cboSupplier3.SelectedIndex >= 0)
                cboSupplier2.Items.Remove(cboSupplier3.Text);

            conn.Close();
        }

        private void cboSupplier3_Click(object sender, EventArgs e)
        {
            conn.Open();
            cboSupplier3.Items.Clear();
            showSupplier(cboSupplier3);

            if (cboSupplier1.SelectedIndex >= 0)
                cboSupplier3.Items.Remove(cboSupplier1.Text);

            if (cboSupplier2.SelectedIndex >= 0)
                cboSupplier3.Items.Remove(cboSupplier2.Text);

            conn.Close();
        }

        private void txtAmount1_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtAmount2_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtAmount3_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtAmount_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtAmount.Text != "")
                {
                    listValues.Items.Add(txtAmount.Text);
                    txtTotalAmount.Text = Convert.ToString(Convert.ToDouble(txtTotalAmount.Text) + Convert.ToDouble(txtAmount.Text));
                    txtAmount.Text = "";
                    txtAmount.Focus();
                }

                else
                {
                    txtBoxError(txtAmount);
                    lblMsg.ForeColor = Color.LightSalmon;
                    lblMsg.Text = "Please input amount.";
                    timerMsg.Enabled = true;
                }
            }
        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtAmount1_TextChanged(object sender, EventArgs e)
        {
            txtAmount1.BackColor = Color.White;
        }

        private void txtAmount2_TextChanged(object sender, EventArgs e)
        {
            txtAmount2.BackColor = Color.White;
        }

        private void txtAmount3_TextChanged(object sender, EventArgs e)
        {
            txtAmount3.BackColor = Color.White;
        }

        private void txtRequestingOfficer_TextChanged(object sender, EventArgs e)
        {
            txtRequestingOfficer.BackColor = Color.White;
        }

        private void txtRequestingOfficerDes_TextChanged(object sender, EventArgs e)
        {
            txtRequestingOfficerDes.BackColor = Color.White;
        }

        private void listValues_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                txtTotalAmount.Text = Convert.ToString(Convert.ToDouble(txtTotalAmount.Text) - Convert.ToDouble(listValues.SelectedItem.ToString()));
                listValues.Items.Remove(listValues.SelectedItem);
                txtAmount.Text = "";
                txtAmount.Focus();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            listValues.Items.Clear();
            txtTotalAmount.Text = "0";
            txtAmount.Text = "";
            txtAmount.Focus();
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(txtTotalAmount.Text);
        }

        private void cboWinner_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboWinner.BackColor = Color.White;

            if (cboWinner.SelectedItem.ToString() == cboSupplier1.SelectedItem.ToString())
                txtWinnerAmount.Text = txtAmount1.Text;

            else if (cboWinner.SelectedItem.ToString() == cboSupplier2.SelectedItem.ToString())
                txtWinnerAmount.Text = txtAmount2.Text;

            else if (cboWinner.SelectedItem.ToString() == cboSupplier3.SelectedItem.ToString())
                txtWinnerAmount.Text = txtAmount3.Text;
        }

        private void btnPaste1_Click(object sender, EventArgs e)
        {
            txtAmount1.Text = Clipboard.GetText();
        }

        private void btnPaste2_Click(object sender, EventArgs e)
        {
            txtAmount2.Text = Clipboard.GetText();
        }

        private void btnPaste3_Click(object sender, EventArgs e)
        {
            txtAmount3.Text = Clipboard.GetText();
        }

        private void btnCreateAOC_Click(object sender, EventArgs e)
        {
            if ((cboSupplier1.SelectedIndex >= 0) && (cboSupplier2.SelectedIndex >= 0) && (cboSupplier3.SelectedIndex >= 0) && (txtAmount1.Text != "") && (txtAmount2.Text != "") && (txtAmount3.Text != "") && (txtRequestingOfficer.Text != "") && (txtRequestingOfficerDes.Text != "") && (cboWinner.SelectedIndex >= 0))
            {
                Cursor.Current = Cursors.WaitCursor;
                CultureInfo filipino = new CultureInfo("ph-PH");
                Window_Reports printPO = new Window_Reports();
                ReportDocument rptDoc = new Report_Abstract_of_Canvass();

                conn.Open();

                string sqlStatement = "SELECT * FROM officerDetails;";
                MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    if (reader.GetString("designation") == "BAC Chairman")
                    {
                        TextObject crChairmanName = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtBACChairman"];
                        crChairmanName.Text = reader.GetString("name");
                        TextObject crChairmanDes = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtBACChairmanDes"];
                        crChairmanDes.Text = reader.GetString("title") + " - " + reader.GetString("designation");
                    }

                    if (reader.GetString("designation") == "BAC Vice Chairman")
                    {
                        TextObject crViceName = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtBACVice"];
                        crViceName.Text = reader.GetString("name");
                        TextObject crViceNameDes = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtBACViceDes"];
                        crViceNameDes.Text = reader.GetString("title") + " - " + reader.GetString("designation");
                    }

                    if (reader.GetString("designation") == "BAC Member1")
                    {
                        TextObject crMember1 = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtBACMember1"];
                        crMember1.Text = reader.GetString("name");
                        TextObject crMember1Des = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtBACMember1Des"];
                        crMember1Des.Text = reader.GetString("title") + " - BAC Member";
                    }

                    if (reader.GetString("designation") == "BAC Member2")
                    {
                        TextObject crMember2 = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtBACMember2"];
                        crMember2.Text = reader.GetString("name");
                        TextObject crMember2Des = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtBACMember2Des"];
                        crMember2Des.Text = reader.GetString("title") + " - BAC Member";
                    }

                    if (reader.GetString("designation") == "BAC Member3")
                    {
                        TextObject crMember3 = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtBACMember3"];
                        crMember3.Text = reader.GetString("name");
                        TextObject crMember3Des = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtBACMember3Des"];
                        crMember3Des.Text = reader.GetString("title") + " - BAC Member";
                    }
                }

                reader.Close();

                TextObject crDateToday = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDate"];
                crDateToday.Text = dateTimeToday.Text;

                TextObject crSupplier1 = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtSupplier1"];
                crSupplier1.Text = cboSupplier1.SelectedItem.ToString();
                TextObject crSupplier1Address = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtSupplier1Address"];
                crSupplier1Address.Text = txtSupplier1Address.Text;
                TextObject crAmount1 = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtAmount1"];
                crAmount1.Text = Convert.ToDouble(txtAmount1.Text).ToString("C", filipino);

                TextObject crSupplier2 = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtSupplier2"];
                crSupplier2.Text = cboSupplier2.SelectedItem.ToString();
                TextObject crSupplier2Address = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtSupplier2Address"];
                crSupplier2Address.Text = txtSupplier2Address.Text;
                TextObject crAmount2 = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtAmount2"];
                crAmount2.Text = Convert.ToDouble(txtAmount2.Text).ToString("C", filipino);

                TextObject crSupplier3 = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtSupplier3"];
                crSupplier3.Text = cboSupplier1.SelectedItem.ToString();
                TextObject crSupplier3Address = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtSupplier3Address"];
                crSupplier3Address.Text = txtSupplier3Address.Text;
                TextObject crAmount3 = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtAmount3"];
                crAmount3.Text = Convert.ToDouble(txtAmount3.Text).ToString("C", filipino);

                TextObject crWinner = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtWinner"];
                crWinner.Text = cboWinner.SelectedItem.ToString();
                TextObject crWinnerPrice = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtWinnerPrice"];
                crWinnerPrice.Text = Convert.ToDouble(txtWinnerAmount.Text).ToString("C", filipino);

                TextObject crReqOfficer = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtRequestingOfficer"];
                crReqOfficer.Text = txtRequestingOfficer.Text;
                TextObject crReqOfficerDes = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtOfficerDesignation"];
                crReqOfficerDes.Text = txtRequestingOfficerDes.Text;

                printPO.crystalReportViewer.ReportSource = rptDoc;
                printPO.Show();

                logs = "Abstract of Canvass created.";
                addToLogs();

                conn.Close();

                cboSupplier1.Text = "";
                cboSupplier2.Text = "";
                cboSupplier3.Text = "";
                txtSupplier1Address.Text = "";
                txtSupplier2Address.Text = "";
                txtSupplier3Address.Text = "";
                txtAmount1.Text = "";
                txtAmount2.Text = "";
                txtAmount3.Text = "";
                txtRequestingOfficer.Text = "";
                txtRequestingOfficerDes.Text = "";
                txtAmount.Text = "";
                txtTotalAmount.Text = "0";
                listValues.Items.Clear();
                cboSupplier1.Items.Clear();
                cboSupplier2.Items.Clear();
                cboSupplier3.Items.Clear();
                cboWinner.Items.Clear();
                txtWinnerAmount.Text = "";

                conn.Open();

                showSupplier(cboSupplier1);
                showSupplier(cboSupplier2);
                showSupplier(cboSupplier3);

                conn.Close();

                Cursor.Current = Cursors.Default;
            }

            else
            {
                if (cboWinner.SelectedIndex == -1)
                    cboError(cboWinner);

                if (txtRequestingOfficerDes.Text == "")
                    txtBoxError(txtRequestingOfficerDes);

                if (txtRequestingOfficer.Text == "")
                    txtBoxError(txtRequestingOfficer);

                if (txtAmount3.Text == "")
                    txtBoxError(txtAmount3);

                if (cboSupplier3.SelectedIndex == -1)
                    cboError(cboSupplier3);

                if (txtAmount2.Text == "")
                    txtBoxError(txtAmount2);

                if (cboSupplier2.SelectedIndex == -1)
                    cboError(cboSupplier2);

                if (txtAmount1.Text == "")
                    txtBoxError(txtAmount1);

                if (cboSupplier1.SelectedIndex == -1)
                    cboError(cboSupplier1);

                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "Empty field(s) not allowed!";
                timerMsg.Enabled = true;
            }
        }

        private void btnInformation_MouseHover(object sender, EventArgs e)
        {
            picInstructions.Visible = true;
        }

        private void btnInformation_MouseLeave(object sender, EventArgs e)
        {
            picInstructions.Visible = false;
        }

        private void showSupplier(ComboBox cbo)
        {
            string sqlCode = "SELECT supplierName FROM supplierDetails;";
            MySqlCommand comm = new MySqlCommand(sqlCode, conn);
            MySqlDataReader dr = comm.ExecuteReader();

            while (dr.Read())
                cbo.Items.Add(dr.GetString("supplierName"));

            dr.Close();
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
