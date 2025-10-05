using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using MySql.Data;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using Stock_Monitoring_System.Properties;

namespace Stock_Monitoring_System
{
    public partial class Window_Board_Menu : Form
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string logs = "";

        public Window_Board_Menu()
        {
            InitializeComponent();
        }

        private void Window_Board_Menu_Load(object sender, EventArgs e)
        {
            if (Window_Login.designation == "Municipal Treasurer")
            {
                lblPurchaseOrder.Visible = false;
                dgPurchaseOrder.Visible = false;
                btnOK.Visible = false;
                btnViewPurchaseOrder.Visible = false;
                showPurchaseRequestTreasurer();
            }

            else
            {
                showPurchaseOrders();
                showPurchaseRequestsMayor();
            }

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

            conn.Close();
        }

        // PURCHASE REQUEST

        private void dgPurchaseRequest_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgPurchaseRequest.Rows.Count > 0)
            {
                btnApprovePurchaseRequest.Enabled = true;
                btnViewPurchaseRequest.Enabled = true;
                btnRejectPurchaseRequest.Enabled = true;
                txtPRComment.Enabled = true;
            }

            else
            {
                btnApprovePurchaseRequest.Enabled = false;
                btnViewPurchaseRequest.Enabled = false;
                btnRejectPurchaseRequest.Enabled = false;
                txtPRComment.Enabled = false;
            }
        }

        private void btnApprovePurchaseRequest_Click(object sender, EventArgs e)
        {
            conn.Open();

            if (Window_Login.designation == "Municipal Treasurer")
            {
                string sqlStatement = "UPDATE purchaseRequests SET treasurerApprovedDate = DATE_FORMAT(CURDATE(), '%M %d, %Y'), status = 'Pending for Approval' WHERE prNo = @prNo;";
                MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                cmd.Parameters.AddWithValue("@prNo", dgPurchaseRequest.SelectedCells[0].Value);
                cmd.ExecuteNonQuery();

                dgPurchaseRequest.DataSource = null;
                dgPurchaseRequest.Rows.Clear();
                dgPurchaseRequest.Columns.Clear();
                btnViewPurchaseRequest.Enabled = false;
                txtPRComment.Enabled = false;
                btnApprovePurchaseRequest.Enabled = false;
                btnRejectPurchaseRequest.Enabled = false;
                showPurchaseRequestTreasurer();
            }

            else
            {
                string sqlStatement = "UPDATE purchaseRequests SET approvedByDate = DATE_FORMAT(CURDATE(), '%M %d, %Y'), status = 'Processing' WHERE prNo = @prNo;";
                MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                cmd.Parameters.AddWithValue("@prNo", dgPurchaseRequest.SelectedCells[0].Value);
                cmd.ExecuteNonQuery();

                dgPurchaseRequest.DataSource = null;
                dgPurchaseRequest.Rows.Clear();
                dgPurchaseRequest.Columns.Clear();
                btnViewPurchaseRequest.Enabled = false;
                txtPRComment.Enabled = false;
                btnApprovePurchaseRequest.Enabled = false;
                btnRejectPurchaseRequest.Enabled = false;
                showPurchaseRequestTreasurer();
            }

            conn.Close();
        }

        private void btnViewPurchaseRequest_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            conn.Open();
            string sqlStatement = "SELECT * FROM purchaseRequests WHERE prNo = '" + dgPurchaseRequest.SelectedCells[0].Value.ToString() + "';";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader dr = cmd.ExecuteReader();

            string prNo = "", department = "", totalNoOfItems = "", totalCost = "", purpose = "", requestedBy = "", reqDes = "", cashAvName = "", cashAvDes = "", approvedByName = "", approvedByDes = "", dateSaved = "";
            while (dr.Read())
            {
                prNo = dr.GetString("prNo");
                department = dr.GetString("department");
                totalNoOfItems = dr.GetString("totalNoOfItems");
                totalCost = dr.GetString("totalCost");
                purpose = dr.GetString("purpose");
                requestedBy = dr.GetString("requestedBy");
                reqDes = dr.GetString("reqDes");
                cashAvName = dr.GetString("municipalTreasurerName");
                cashAvDes = dr.GetString("municipalTreasurer");
                approvedByName = dr.GetString("approvedBy");
                approvedByDes = dr.GetString("approvedByDesignation");
                dateSaved = dr.GetString("dateSaved");
            }

            dr.Close();

            string sqlQuery = "SELECT * FROM purchaseRequestItems WHERE prNo = '" + dgPurchaseRequest.SelectedCells[0].Value.ToString() + "';";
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
            crCashAvailability.Text = cashAvName;
            TextObject crCashAv = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtCashAvDesignation"];
            crCashAv.Text = cashAvDes;
            TextObject crPurpose = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtPurpose"];
            crPurpose.Text = purpose;
            TextObject crApprovedBy = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtApprovedBy"];
            crApprovedBy.Text = approvedByName;
            TextObject crApprovedByDesignation = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtApprovedByDesignation"];
            crApprovedByDesignation.Text = approvedByDes;

            rptDoc.SetDataSource(dt);
            printPO.crystalReportViewer.ReportSource = rptDoc;
            printPO.Show();
            Cursor.Current = Cursors.Default;
            conn.Close();
        }

        private void btnRejectPurchaseRequest_Click(object sender, EventArgs e)
        {
            conn.Open();

            if (Window_Login.designation == "Municipal Treasurer")
            {
                if (txtPRComment.Text != "")
                {
                    string sqlStatement = "UPDATE purchaseRequests SET status = 'Rejected by Treasurer', comment = @comment WHERE prNo = @prNo;";
                    MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                    cmd.Parameters.AddWithValue("@prNo", dgPurchaseRequest.SelectedCells[0].Value);
                    cmd.Parameters.AddWithValue("@comment", txtPRComment.Text);
                    cmd.ExecuteNonQuery();

                    txtPRComment.Text = "";
                    dgPurchaseRequest.DataSource = null;
                    dgPurchaseRequest.Rows.Clear();
                    dgPurchaseRequest.Columns.Clear();
                    btnViewPurchaseRequest.Enabled = false;
                    txtPRComment.Enabled = false;
                    btnApprovePurchaseRequest.Enabled = false;
                    btnRejectPurchaseRequest.Enabled = false;
                    showPurchaseRequestTreasurer();
                }

                else
                {
                    txtPRComment.BackColor = Color.LightSalmon;
                    txtPRComment.Focus();
                }
            }

            else
            {
                if (txtPRComment.Text != "")
                {
                    string sqlStatement = "UPDATE purchaseRequests SET status = 'Rejected', comment = @comment WHERE prNo = @prNo;";
                    MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                    cmd.Parameters.AddWithValue("@prNo", dgPurchaseRequest.SelectedCells[0].Value);
                    cmd.Parameters.AddWithValue("@comment", txtPRComment.Text);
                    cmd.ExecuteNonQuery();

                    txtPRComment.Text = "";
                    dgPurchaseRequest.DataSource = null;
                    dgPurchaseRequest.Rows.Clear();
                    dgPurchaseRequest.Columns.Clear();
                    btnViewPurchaseRequest.Enabled = false;
                    txtPRComment.Enabled = false;
                    btnApprovePurchaseRequest.Enabled = false;
                    btnRejectPurchaseRequest.Enabled = false;
                    showPurchaseRequestTreasurer();
                }

                else
                {
                    txtPRComment.BackColor = Color.LightSalmon;
                    txtPRComment.Focus();
                }
            }

            conn.Close();
        }

        private void txtPRComment_TextChanged(object sender, EventArgs e)
        {
            txtPRComment.BackColor = Color.White;
        }

        private void showPurchaseRequestsMayor()
        {
            string sqlStatement = "SELECT prNo AS 'Purchase Request No.', totalNoOfItems AS 'No. of Items', department AS 'Department', requestedBy AS 'Requested By', municipalTreasurer AS 'Municipal Treasurer', treasurerApprovedDate AS 'Approved by Treasurer', approvedBy AS 'Approved By' FROM purchaseRequests WHERE approvedByDesignation = '" + Window_Login.designation + "' AND status = 'Pending for Approval';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "purchaseRequests");
            dgPurchaseRequest.DataSource = dataSet;
            dgPurchaseRequest.DataMember = "purchaseRequests";
        }

        private void showPurchaseRequestTreasurer()
        {
            string sqlStatement = "SELECT prNo AS 'Purchase Request No.', totalNoOfItems AS 'No. of Items', department AS 'Department', requestedBy AS 'Requested By', municipalTreasurer AS 'Municipal Treasurer', approvedBy AS 'Approved By' FROM purchaseRequests WHERE status = 'Pending for Approval of Treasurer';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "purchaseRequests");
            dgPurchaseRequest.DataSource = dataSet;
            dgPurchaseRequest.DataMember = "purchaseRequests";
        }

        // PURCHASE ORDERS

        private void dgPurchaseOrder_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgPurchaseRequest.Rows.Count >= 0)
            {
                btnOK.Enabled = true;
                btnViewPurchaseOrder.Enabled = true;
            }

            else
            {
                btnOK.Enabled = false;
                btnViewPurchaseOrder.Enabled = false;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            conn.Open();

            string sqlStatement = "UPDATE purchaseOrders SET approvedByDate = DATE_FORMAT(CURDATE(), '%M %d, %Y'), status = 'Processing' WHERE poNo = '" + dgPurchaseOrder.SelectedCells[0].Value + "';";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            cmd.ExecuteNonQuery();

            dgPurchaseOrder.DataSource = null;
            dgPurchaseOrder.Rows.Clear();
            dgPurchaseOrder.Columns.Clear();
            showPurchaseOrders();

            btnOK.Enabled = false;
            btnViewPurchaseOrder.Enabled = false;

            conn.Close();
        }

        private void btnViewPurchaseOrder_Click(object sender, EventArgs e)
        {
            conn.Open();
            Cursor.Current = Cursors.WaitCursor;
            string sqlStatement = "SELECT * FROM purchaseOrders WHERE poNo = '" + dgPurchaseOrder.SelectedCells[0].Value.ToString() + "';";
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

            string sqlQuery = "SELECT * FROM purchaseOrderItems WHERE poNo = '" + dgPurchaseOrder.SelectedCells[0].Value.ToString() + "';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlQuery, conn);
            DataSet dataSet = new DataSet();
            DataTable dataTable = new DataTable();
            adapter.Fill(dataSet, "purchaseOrderItems");
            dataTable = dataSet.Tables["purchaseOrderItems"];

            DataTable dt = new DataTable();
            dt.Columns.Add("Item No");
            dt.Columns.Add("Unit");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Item Description");
            dt.Columns.Add("Unit Cost");
            dt.Columns.Add("Amount");

            foreach (DataRow row in dataTable.Rows)
            {
                dt.Rows.Add(row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString());
            }

            Window_Reports printPO = new Window_Reports();
            ReportDocument rptDoc = new Report_Purchase_Order();
            TextObject crSupplier = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtSupplier"];
            crSupplier.Text = supplier;
            TextObject crConforme = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtConforme"];
            crConforme.Text = supplier;
            TextObject crAddress = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtAddress"];
            crAddress.Text = supplierAddress;
            TextObject crPONo = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtPONo"];
            crPONo.Text = poNo;
            TextObject crDateToday = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtDate"];
            crDateToday.Text = dateSaved;
            TextObject crMOP = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtMOP"];
            crMOP.Text = MOP;
            TextObject crPRNo = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtPRNo"];
            crPRNo.Text = prNo;
            TextObject crPOD = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtPlaceOfDelivery"];
            crPOD.Text = placeOfDelivery;
            TextObject crDOD = (TextObject)rptDoc.ReportDefinition.Sections["Section1"].ReportObjects["txtDateOfDelivery"];
            crDOD.Text = dateOfDelivery;
            TextObject crApprovedBy = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["txtApprovedBy"];
            crApprovedBy.Text = approvedByName;
            TextObject crApprovedByDesignation = (TextObject)rptDoc.ReportDefinition.Sections["Section5"].ReportObjects["lblApprovedBy"];
            crApprovedByDesignation.Text = approvedByDes;

            rptDoc.SetDataSource(dt);
            printPO.crystalReportViewer.ReportSource = rptDoc;
            printPO.Show();
            Cursor.Current = Cursors.Default;
            conn.Close();
        }

        private void showPurchaseOrders()
        {
            string sqlStatement = "SELECT poNo AS 'Purchase Order No.', totalItems AS 'No. of Items', supplier AS 'Supplier', MOP AS 'Mode of Procurement', placeOfDelivery AS 'Place Of Delivery' FROM purchaseOrders WHERE approvedByDesignation = '" + Window_Login.designation + "' AND status = 'Pending for Approval';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "purchaseOrders");
            dgPurchaseOrder.DataSource = dataSet;
            dgPurchaseOrder.DataMember = "purchaseOrders";
        }

        // USER DEFINED METHODS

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

        private void timerDateTime_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = Convert.ToString(DateTime.Now);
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

        private void timerUpdate_Tick(object sender, EventArgs e)
        {
            SqlHelper helper = new SqlHelper(Window_Login.connectionString);
            if (conn.State == ConnectionState.Open)
            {
                if (Window_Login.designation == "Municipal Treasurer")
                {
                    dgPurchaseRequest.DataSource = null;
                    dgPurchaseRequest.Rows.Clear();
                    dgPurchaseRequest.Columns.Clear();
                    showPurchaseRequestTreasurer();
                }

                else
                {
                    dgPurchaseRequest.DataSource = null;
                    dgPurchaseRequest.Rows.Clear();
                    dgPurchaseRequest.Columns.Clear();
                    showPurchaseRequestsMayor();
                    dgPurchaseOrder.DataSource = null;
                    dgPurchaseOrder.Rows.Clear();
                    dgPurchaseOrder.Columns.Clear();
                    showPurchaseOrders();
                }
            }

            else
            {
                conn.Open();
                if (Window_Login.designation == "Municipal Treasurer")
                {
                    dgPurchaseRequest.DataSource = null;
                    dgPurchaseRequest.Rows.Clear();
                    dgPurchaseRequest.Columns.Clear();
                    showPurchaseRequestTreasurer();
                }

                else
                {
                    dgPurchaseRequest.DataSource = null;
                    dgPurchaseRequest.Rows.Clear();
                    dgPurchaseRequest.Columns.Clear();
                    showPurchaseRequestsMayor();
                    dgPurchaseOrder.DataSource = null;
                    dgPurchaseOrder.Rows.Clear();
                    dgPurchaseOrder.Columns.Clear();
                    showPurchaseOrders();
                }
                conn.Close();
            }
        }
    }
}
