using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Xml;
using System.Configuration;
using System.Data.SqlClient;

namespace Stock_Monitoring_System
{
    public partial class Window_Test_Connection : Form
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);

        public Window_Test_Connection()
        {
            InitializeComponent();
        }

        private void Window_Test_Connection_Load(object sender, EventArgs e)
        {
            cboServer.Items.Add(".");
            cboServer.Items.Add("localhost");
            cboServer.Items.Add(@".\SQLEXPRESS");
            cboServer.Items.Add(string.Format(@"{0}\SQLEXPRESS", Environment.MachineName));
            cboServer.SelectedIndex = 3;
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            string connectionString = string.Format("DataSource={0};Initial Catalog={1};User ID={2};Password={3};", cboServer.Text, txtDatabase.Text, txtUsername.Text, txtPassword.Text);
            try
            {
                SqlHelper helper = new SqlHelper(connectionString);
                if (helper.IsConnection)
                    MessageBox.Show("Test connection succeeded.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //string errorMsg = "Authentication to host '" + cboServer.Text + "' for user '" + txtUsername.Text + "' using method 'mysql_native_password' failed with message: Unknown database 'stockmdb'";

                //if (ex.Message == errorMsg)
                //{
                //    string conString = string.Format("DataSource={0};Initial Catalog=;User ID={2};Password={3};", cboServer.Text, txtUsername.Text, txtPassword.Text);
                //    AppSetting setting = new AppSetting();
                //    setting.SaveConnectionString("conn", connectionString);

                //    conn.Open();

                //    string sqlCreateDB = "CREATE DATABASE `stockmdb` /*!40100 DEFAULT CHARACTER SET latin1 */;";
                //    MySqlCommand cmdCreateDB = new MySqlCommand(sqlCreateDB, conn);
                //    cmdCreateDB.ExecuteNonQuery();

                //    string sqlCreateTable1 = "DROP TABLE IF EXISTS `stockmdb`.`accounts`; CREATE TABLE  `stockmdb`.`accounts` (`userID` int(10) unsigned NOT NULL AUTO_INCREMENT, `firstName` varchar(45) NOT NULL DEFAULT '', `lastName` varchar(45) NOT NULL DEFAULT '', `username` varchar(45) NOT NULL DEFAULT '', `password` varchar(45) NOT NULL DEFAULT '', `accountType` varchar(45) NOT NULL DEFAULT '', `gender` varchar(10) NOT NULL DEFAULT '', `image` longblob, `dateModified` varchar(45) NOT NULL DEFAULT '', `dateCreated` varchar(45) NOT NULL DEFAULT '', `securityQuestion` varchar(100) NOT NULL DEFAULT '', `answer` varchar(45) NOT NULL DEFAULT '', `status` varchar(10) NOT NULL DEFAULT '', PRIMARY KEY (`userID`)) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=latin1;";
                //    MySqlCommand cmdCreateTable1 = new MySqlCommand(sqlCreateTable1, conn);
                //    cmdCreateTable1.ExecuteNonQuery();

                //    string sqlCreateTable2 = "DROP TABLE IF EXISTS `stockmdb`.`choices`; CREATE TABLE  `stockmdb`.`choices` (`choiceName` varchar(45) NOT NULL DEFAULT '', `choiceCategory` varchar(45) NOT NULL DEFAULT '', `barcode` varchar(45) DEFAULT NULL, PRIMARY KEY (`choiceName`)) ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                //    MySqlCommand cmdCreateTable2 = new MySqlCommand(sqlCreateTable2, conn);
                //    cmdCreateTable2.ExecuteNonQuery();

                //    string sqlCreateTable3 = "DROP TABLE IF EXISTS `stockmdb`.`inspectionandacceptanceitems`; CREATE TABLE  `stockmdb`.`inspectionandacceptanceitems` (`iarNo` int(10) unsigned NOT NULL DEFAULT '0', `itemNo` int(10) unsigned NOT NULL DEFAULT '0', `unit` varchar(50) NOT NULL DEFAULT '', `itemDescription` varchar(100) NOT NULL DEFAULT '', `qty` int(10) unsigned NOT NULL DEFAULT '0', `itemCategory` varchar(50) NOT NULL DEFAULT '') ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                //    MySqlCommand cmdCreateTable3 = new MySqlCommand(sqlCreateTable3, conn);
                //    cmdCreateTable3.ExecuteNonQuery();

                //    string sqlCreateTable4 = "DROP TABLE IF EXISTS `stockmdb`.`inspectionandacceptancereports`; CREATE TABLE  `stockmdb`.`inspectionandacceptancereports` (`iarNo` int(10) unsigned NOT NULL AUTO_INCREMENT, `totalNoOfItems` int(10) unsigned NOT NULL DEFAULT '0', `poNo` int(10) unsigned NOT NULL DEFAULT '0', `poDate` varchar(50) NOT NULL DEFAULT '', `invoiceNo` int(10) unsigned NOT NULL DEFAULT '0', `invoiceDate` varchar(50) NOT NULL DEFAULT '', `supplier` varchar(100) NOT NULL DEFAULT '', `requisitioningOffice` varchar(50) NOT NULL DEFAULT '', `inspectionOfficer` varchar(50) NOT NULL DEFAULT '', `propertyOfficer` varchar(50) NOT NULL DEFAULT '', PRIMARY KEY (`iarNo`)) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=latin1;";
                //    MySqlCommand cmdCreateTable4 = new MySqlCommand(sqlCreateTable4, conn);
                //    cmdCreateTable4.ExecuteNonQuery();

                //    string sqlCreateTable5 = "DROP TABLE IF EXISTS `stockmdb`.`items`; CREATE TABLE  `stockmdb`.`items` (`itemID` varchar(45) NOT NULL DEFAULT '', `itemDescription` varchar(45) NOT NULL DEFAULT '', `department` varchar(45) NOT NULL DEFAULT '', `unit` varchar(45) NOT NULL DEFAULT '', `unitCost` double NOT NULL DEFAULT '0', `poNo` int(10) unsigned NOT NULL DEFAULT '0', `supplier` varchar(45) NOT NULL DEFAULT '', `supplierAddress` varchar(60) NOT NULL DEFAULT '', `dateSaved` varchar(45) NOT NULL DEFAULT '', `status` varchar(45) NOT NULL DEFAULT '', `printStatus` varchar(45) NOT NULL DEFAULT '', `dateMoved` varchar(45) NOT NULL DEFAULT '', `movedBy` varchar(45) NOT NULL DEFAULT '', PRIMARY KEY (`itemID`)) ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                //    MySqlCommand cmdCreateTable5 = new MySqlCommand(sqlCreateTable5, conn);
                //    cmdCreateTable5.ExecuteNonQuery();

                //    string sqlCreateTable6 = "DROP TABLE IF EXISTS `stockmdb`.`logs`; CREATE TABLE  `stockmdb`.`logs` (`description` varchar(100) NOT NULL DEFAULT '', `accountType` varchar(45) NOT NULL DEFAULT '', `userID` varchar(45) NOT NULL DEFAULT '', `name` varchar(45) NOT NULL DEFAULT '', `date` varchar(45) NOT NULL DEFAULT '')ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                //    MySqlCommand cmdCreateTable6 = new MySqlCommand(sqlCreateTable6, conn);
                //    cmdCreateTable6.ExecuteNonQuery();

                //    string sqlCreateTable7 = "DROP TABLE IF EXISTS `stockmdb`.`officerdetails`; CREATE TABLE  `stockmdb`.`officerdetails` (`name` varchar(100) NOT NULL DEFAULT '', `title` varchar(100) DEFAULT NULL, `designation` varchar(100) NOT NULL DEFAULT '') ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                //    MySqlCommand cmdCreateTable7 = new MySqlCommand(sqlCreateTable7, conn);
                //    cmdCreateTable7.ExecuteNonQuery();

                //    string sqlCreateTable8 = "DROP TABLE IF EXISTS `stockmdb`.`purchaseorderitems`; CREATE TABLE  `stockmdb`.`purchaseorderitems` (`PONo` int(10) unsigned NOT NULL DEFAULT '0', `itemNo` int(10) unsigned NOT NULL DEFAULT '0', `unit` varchar(45) NOT NULL DEFAULT '', `qty` int(10) unsigned NOT NULL DEFAULT '0', `itemDesc` varchar(100) NOT NULL DEFAULT '', `unitCost` double NOT NULL DEFAULT '0', `totalCost` double NOT NULL DEFAULT '0', `itemCategory` varchar(50) NOT NULL DEFAULT '') ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                //    MySqlCommand cmdCreateTable8 = new MySqlCommand(sqlCreateTable8, conn);
                //    cmdCreateTable8.ExecuteNonQuery();

                //    string sqlCreateTable9 = "DROP TABLE IF EXISTS `stockmdb`.`purchaseorders`; CREATE TABLE  `stockmdb`.`purchaseorders` (`PONo` varchar(50) NOT NULL DEFAULT '', `totalItems` int(10) unsigned NOT NULL DEFAULT '0', `totalCost` double NOT NULL DEFAULT '0', `supplier` varchar(45) NOT NULL DEFAULT '', `supplierAddress` varchar(100) NOT NULL DEFAULT '', `MOP` varchar(45) NOT NULL DEFAULT '', `PRNo` varchar(45) NOT NULL DEFAULT '', `placeOfDelivery` varchar(50) NOT NULL DEFAULT '', `dateOfDelivery` varchar(45) NOT NULL DEFAULT '', `approvedBy` varchar(45) NOT NULL DEFAULT '', `approvedByDesignation` varchar(45) NOT NULL DEFAULT '', `dateSaved` varchar(45) NOT NULL DEFAULT '', `status` varchar(45) NOT NULL DEFAULT '') ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                //    MySqlCommand cmdCreateTable9 = new MySqlCommand(sqlCreateTable9, conn);
                //    cmdCreateTable9.ExecuteNonQuery();

                //    string sqlCreateTable10 = "DROP TABLE IF EXISTS `stockmdb`.`purchaserequestitems`; CREATE TABLE  `stockmdb`.`purchaserequestitems` (`prNo` int(10) unsigned DEFAULT NULL, `itemNo` int(10) unsigned NOT NULL DEFAULT '0', `quantity` int(10) unsigned NOT NULL DEFAULT '0', `unit` varchar(50) NOT NULL DEFAULT '', `itemDescription` varchar(100) NOT NULL DEFAULT '', `estimatedUnitCost` double NOT NULL DEFAULT '0', `estimatedCost` double NOT NULL DEFAULT '0', `itemCategory` varchar(50) NOT NULL DEFAULT '') ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                //    MySqlCommand cmdCreateTable10 = new MySqlCommand(sqlCreateTable10, conn);
                //    cmdCreateTable10.ExecuteNonQuery();

                //    string sqlCreateTable11 = "DROP TABLE IF EXISTS `stockmdb`.`purchaserequests`; CREATE TABLE  `stockmdb`.`purchaserequests` (`prNo` int(10) unsigned NOT NULL AUTO_INCREMENT, `department` varchar(45) NOT NULL DEFAULT '', `totalNoOfItems` int(10) unsigned NOT NULL DEFAULT '0', `totalCost` double NOT NULL DEFAULT '0', `purpose` varchar(500) NOT NULL DEFAULT '', `requestedBy` varchar(100) NOT NULL DEFAULT '', `reqDes` varchar(45) NOT NULL DEFAULT '', `cashAvailability` varchar(100) NOT NULL DEFAULT '', `cashAv` varchar(45) NOT NULL DEFAULT '', `approvedBy` varchar(100) NOT NULL DEFAULT '', `approvedByDesignation` varchar(100) NOT NULL DEFAULT '', `dateSaved` varchar(45) NOT NULL DEFAULT '', `status` varchar(45) NOT NULL DEFAULT '', PRIMARY KEY (`prNo`)) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=latin1;";
                //    MySqlCommand cmdCreateTable11 = new MySqlCommand(sqlCreateTable11, conn);
                //    cmdCreateTable11.ExecuteNonQuery();

                //    string sqlCreateTable12 = "DROP TABLE IF EXISTS `stockmdb`.`supplierdetails`; CREATE TABLE  `stockmdb`.`supplierdetails` (`supplierName` varchar(50) NOT NULL DEFAULT '', `supplierAddress` varchar(100) NOT NULL DEFAULT '', PRIMARY KEY (`supplierName`)) ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                //    MySqlCommand cmdCreateTable12 = new MySqlCommand(sqlCreateTable12, conn);
                //    cmdCreateTable12.ExecuteNonQuery();

                //    string sqlCreateTable13 = "DROP TABLE IF EXISTS `stockmdb`.`systemlock`; CREATE TABLE  `stockmdb`.`systemlock` (`status` varchar(45) NOT NULL DEFAULT '') ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                //    MySqlCommand cmdCreateTable13 = new MySqlCommand(sqlCreateTable13, conn);
                //    cmdCreateTable13.ExecuteNonQuery();

                //    conn.Close();

                //    MessageBox.Show("Database created.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //}
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string connectionString = string.Format("DataSource={0};Initial Catalog={1};User ID={2};Password={3};", cboServer.Text, txtDatabase.Text, txtUsername.Text, txtPassword.Text);
            try
            {
                SqlHelper helper = new SqlHelper(connectionString);
                if (helper.IsConnection)
                {
                    AppSetting setting = new AppSetting();
                    setting.SaveConnectionString("conn", connectionString);
                    MessageBox.Show("Your connection has been successfully saved. Please restart application.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
