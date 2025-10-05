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
    public partial class UserControl_Procurement_Request : UserControl
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);

        public UserControl_Procurement_Request()
        {
            InitializeComponent();
        }

        private void UserControl_Procurement_Request_Load(object sender, EventArgs e)
        {
            conn.Open();
            showPendingRequests();
            showProcessedRequests();
            conn.Close();
        }

        private void dgPendingRequests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgPendingRequests.Rows.Count > 0)
            {
                btnProcess.Enabled = true;
                btnViewPendingRequests.Enabled = true;
            }

            else
            {
                btnProcess.Enabled = false;
                btnViewPendingRequests.Enabled = false;
            }
        }

        private void dgProcessedRequests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgProcessedRequests.Rows.Count > 0)
                btnViewProcessedRequests.Enabled = true;

            else
                btnViewProcessedRequests.Enabled = false;
        }

        private void showPendingRequests()
        {
            string sqlStatement = "SELECT prNo AS 'Procurement Request No.', totalNoOfItems AS 'Total No. of Items', requestedByOfficer AS 'Requested By', dateSaved AS 'Date Created' FROM procurementRequests WHERE status = 'Pending';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "procurementRequests");
            dgPendingRequests.DataSource = dataSet;
            dgPendingRequests.DataMember = "procurementRequests";
        }

        private void showProcessedRequests()
        {
            string sqlStatement = "SELECT prNo AS 'Procurement Request No.', totalNoOfItems AS 'Total No. of Items', requestedByOfficer AS 'Requested By', dateSaved AS 'Date Created' FROM procurementRequests WHERE status = 'Processing' OR status = 'Processed';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "procurementRequests");
            dgProcessedRequests.DataSource = dataSet;
            dgProcessedRequests.DataMember = "procurementRequests";
        }

        private void btnViewPendingRequests_Click(object sender, EventArgs e)
        {
            conn.Open();
            Cursor.Current = Cursors.WaitCursor;
            string sqlStatement = "SELECT * FROM procurementRequests WHERE prNo = '" + dgPendingRequests.SelectedCells[0].Value.ToString() + "';";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader dr = cmd.ExecuteReader();

            string prNo = "", department = "", designation = "", name = "", date = "";
            while (dr.Read())
            {
                prNo = dr.GetString("prNo");
                department = dr.GetString("department");
                designation = dr.GetString("requestedByDesignation");
                name = dr.GetString("requestedByOfficer");
                date = dr.GetString("dateSaved");
            }

            dr.Close();

            Window_Reports printPO = new Window_Reports();
            ReportDocument rptDoc = new Report_Procurement();
            TextObject crDepartment = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDepartment"];
            crDepartment.Text = department;
            TextObject crDesignation = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDesignation"];
            crDesignation.Text = designation;
            TextObject crName = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtName"];
            crName.Text = name;
            TextObject crDate = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDate"];
            crDate.Text = date;

            string sqlQuery = "SELECT * FROM procurementRequestItems WHERE prNo = '" + dgPendingRequests.SelectedCells[0].Value.ToString() + "';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlQuery, conn);
            DataSet dataSet = new DataSet();
            DataTable dataTable = new DataTable();
            adapter.Fill(dataSet, "procurementRequestItems");
            dataTable = dataSet.Tables["procurementRequestItems"];

            DataTable dt = new DataTable();
            dt.Columns.Add("Item No");
            dt.Columns.Add("Unit");
            dt.Columns.Add("Description");
            dt.Columns.Add("Quantity");

            foreach (DataRow row in dataTable.Rows)
            {
                dt.Rows.Add(row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString());
            }

            rptDoc.SetDataSource(dt);
            printPO.crystalReportViewer.ReportSource = rptDoc;
            printPO.Show();
            conn.Close();
            Cursor.Current = Cursors.Default;
        }

        private void btnViewProcessedRequests_Click(object sender, EventArgs e)
        {
            conn.Open();
            Cursor.Current = Cursors.WaitCursor;
            string sqlStatement = "SELECT * FROM procurementRequests WHERE prNo = '" + dgProcessedRequests.SelectedCells[0].Value.ToString() + "';";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader dr = cmd.ExecuteReader();

            string prNo = "", department = "", designation = "", name = "", date = "";
            while (dr.Read())
            {
                prNo = dr.GetString("prNo");
                department = dr.GetString("department");
                designation = dr.GetString("requestedByDesignation");
                name = dr.GetString("requestedByOfficer");
                date = dr.GetString("dateSaved");
            }

            dr.Close();

            Window_Reports printPO = new Window_Reports();
            ReportDocument rptDoc = new Report_Procurement();
            TextObject crDepartment = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDepartment"];
            crDepartment.Text = department;
            TextObject crDesignation = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDesignation"];
            crDesignation.Text = designation;
            TextObject crName = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtName"];
            crName.Text = name;
            TextObject crDate = (TextObject)rptDoc.ReportDefinition.ReportObjects["txtDate"];
            crDate.Text = date;

            string sqlQuery = "SELECT * FROM procurementRequestItems WHERE prNo = '" + dgProcessedRequests.SelectedCells[0].Value.ToString() + "';";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlQuery, conn);
            DataSet dataSet = new DataSet();
            DataTable dataTable = new DataTable();
            adapter.Fill(dataSet, "procurementRequestItems");
            dataTable = dataSet.Tables["procurementRequestItems"];

            DataTable dt = new DataTable();
            dt.Columns.Add("Item No");
            dt.Columns.Add("Unit");
            dt.Columns.Add("Description");
            dt.Columns.Add("Quantity");

            foreach (DataRow row in dataTable.Rows)
            {
                dt.Rows.Add(row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString());
            }

            rptDoc.SetDataSource(dt);
            printPO.crystalReportViewer.ReportSource = rptDoc;
            printPO.Show();
            conn.Close();
            Cursor.Current = Cursors.Default;
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            conn.Open();

            string sqlStatement = "UPDATE procurementRequests SET status = 'Processing' WHERE prNo = @prNo;";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            cmd.Parameters.AddWithValue("@prNo", dgPendingRequests.SelectedCells[0].Value);
            cmd.ExecuteNonQuery();

            dgPendingRequests.DataSource = null;
            dgPendingRequests.Rows.Clear();
            dgPendingRequests.Columns.Clear();
            showPendingRequests();
            dgProcessedRequests.DataSource = null;
            dgProcessedRequests.Rows.Clear();
            dgProcessedRequests.Columns.Clear();
            showProcessedRequests();

            conn.Close();
        }
    }
}
