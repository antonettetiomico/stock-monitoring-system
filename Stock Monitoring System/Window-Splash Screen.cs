using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Stock_Monitoring_System
{
    public partial class Window_Splash_Screen : Form
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);

        public Window_Splash_Screen()
        {
            InitializeComponent();
        }

        private void timerLoading_Tick(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            progLoading.Increment(5);

            if (progLoading.Value == 50)
            {
                string connectionString = Window_Login.connectionString;
                try
                {
                    SqlHelper helper = new SqlHelper(connectionString);
                    if (helper.IsConnection)
                    {
                        lblLoadingMsg.Text = "Test connection succeeded..";

                        conn.Open();

                        string sqlStatement = "SELECT COUNT(*) FROM information_schema.schemata WHERE SCHEMA_NAME='stockmdb';";
                        MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                        MySqlDataReader reader = cmd.ExecuteReader();

                        bool existing = false;
                        while (reader.Read())
                        {
                            if (reader.GetString("COUNT(*)") == "1")
                                existing = true;
                        }

                        reader.Close();

                        if (existing == true)
                        {
                            lblLoadingMsg.Text = "Database found..";

                            string sqlQuery = "SELECT * FROM accounts";
                            MySqlCommand comm = new MySqlCommand(sqlQuery, conn);
                            MySqlDataReader dr = comm.ExecuteReader();

                            int count = 0;
                            while (dr.Read())
                                count++;

                            dr.Close();

                            if (count >= 1)
                            {
                                string sqlAccount = "SELECT status FROM systemlock WHERE status = 'unlocked'";
                                MySqlCommand command = new MySqlCommand(sqlAccount, conn);
                                MySqlDataReader dataReader = command.ExecuteReader();

                                int number = 0;
                                while (dataReader.Read())
                                    number++;

                                if (number >= 1)
                                {
                                    timerLoading.Enabled = false;
                                    progLoading.Value = 0;
                                    Window_Login login = new Window_Login();
                                    login.Show();
                                    this.Hide();
                                }

                                else
                                {
                                    Window_System_Lock systemLock = new Window_System_Lock();
                                    systemLock.Show();
                                    this.Hide();
                                }

                                dataReader.Close();
                            }

                            else
                            {
                                Window_Error_Msg errorMsg = new Window_Error_Msg();
                                errorMsg.Show();
                                this.Hide();
                            }

                        }

                        else
                        {
                            lblLoadingMsg.Text = "No database found! Creating database..";

                            string sqlCreateDB = "CREATE DATABASE `stockmdb` /*!40100 DEFAULT CHARACTER SET latin1 */;";
                            MySqlCommand cmdCreateDB = new MySqlCommand(sqlCreateDB, conn);
                            cmdCreateDB.ExecuteNonQuery();

                            lblLoadingMsg.Text = "Database created. Creating tables..";

                            string sqlCreateTable1 = "DROP TABLE IF EXISTS `stockmdb`.`accounts`; CREATE TABLE  `stockmdb`.`accounts` (`userID` int(10) unsigned NOT NULL AUTO_INCREMENT, `firstName` varchar(45) NOT NULL DEFAULT '', `lastName` varchar(45) NOT NULL DEFAULT '', `username` varchar(45) NOT NULL DEFAULT '', `password` varchar(45) NOT NULL DEFAULT '', `accountType` varchar(45) NOT NULL DEFAULT '', `designation` varchar(50) NOT NULL DEFAULT '', `department` varchar(50) NOT NULL DEFAULT '', `gender` varchar(10) NOT NULL DEFAULT '', `image` longblob, `dateModified` varchar(45) NOT NULL DEFAULT '', `dateCreated` varchar(45) NOT NULL DEFAULT '', `securityQuestion` varchar(100) DEFAULT NULL, `answer` varchar(45) DEFAULT NULL, `status` varchar(10) NOT NULL DEFAULT '', PRIMARY KEY (`userID`)) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=latin1;";
                            MySqlCommand cmdCreateTable1 = new MySqlCommand(sqlCreateTable1, conn);
                            cmdCreateTable1.ExecuteNonQuery();

                            string sqlCreateTable2 = "DROP TABLE IF EXISTS `stockmdb`.`choices`; CREATE TABLE  `stockmdb`.`choices` (`choiceName` varchar(45) NOT NULL DEFAULT '', `choiceCategory` varchar(45) NOT NULL DEFAULT '', `barcode` varchar(45) DEFAULT NULL, PRIMARY KEY (`choiceName`)) ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                            MySqlCommand cmdCreateTable2 = new MySqlCommand(sqlCreateTable2, conn);
                            cmdCreateTable2.ExecuteNonQuery();

                            string sqlCreateTable3 = "DROP TABLE IF EXISTS `stockmdb`.`inspectionitems`; CREATE TABLE  `stockmdb`.`inspectionandacceptanceitems` (`iarNo` int(10) unsigned NOT NULL DEFAULT '0', `itemNo` int(10) unsigned NOT NULL DEFAULT '0', `unit` varchar(50) NOT NULL DEFAULT '', `itemDescription` varchar(100) NOT NULL DEFAULT '', `qty` int(10) unsigned NOT NULL DEFAULT '0', `itemCategory` varchar(50) NOT NULL DEFAULT '') ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                            MySqlCommand cmdCreateTable3 = new MySqlCommand(sqlCreateTable3, conn);
                            cmdCreateTable3.ExecuteNonQuery();

                            string sqlCreateTable4 = "DROP TABLE IF EXISTS `stockmdb`.`inspectionreports`; CREATE TABLE  `stockmdb`.`inspectionandacceptancereports` (`iarNo` int(10) unsigned NOT NULL AUTO_INCREMENT, `totalNoOfItems` int(10) unsigned NOT NULL DEFAULT '0', `poNo` int(10) unsigned NOT NULL DEFAULT '0', `poDate` varchar(50) NOT NULL DEFAULT '', `invoiceNo` int(10) unsigned NOT NULL DEFAULT '0', `invoiceDate` varchar(50) NOT NULL DEFAULT '', `supplier` varchar(100) NOT NULL DEFAULT '', `requisitioningOffice` varchar(50) NOT NULL DEFAULT '', `inspectionOfficer` varchar(50) NOT NULL DEFAULT '', PRIMARY KEY (`iarNo`)) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=latin1;";
                            MySqlCommand cmdCreateTable4 = new MySqlCommand(sqlCreateTable4, conn);
                            cmdCreateTable4.ExecuteNonQuery();

                            string sqlCreateTable5 = "DROP TABLE IF EXISTS `stockmdb`.`items`; CREATE TABLE  `stockmdb`.`items` (`itemID` varchar(45) NOT NULL DEFAULT '', `itemDescription` varchar(45) NOT NULL DEFAULT '', `department` varchar(45) NOT NULL DEFAULT '', `unit` varchar(45) NOT NULL DEFAULT '', `unitCost` double NOT NULL DEFAULT '0', `poNo` int(10) unsigned NOT NULL DEFAULT '0', `supplier` varchar(45) NOT NULL DEFAULT '', `supplierAddress` varchar(60) NOT NULL DEFAULT '', `dateSaved` varchar(45) NOT NULL DEFAULT '', `status` varchar(45) NOT NULL DEFAULT '', `printStatus` varchar(45) NOT NULL DEFAULT '', `dateMoved` varchar(45) NOT NULL DEFAULT '', `movedBy` varchar(45) NOT NULL DEFAULT '', `receivedBy` varchar(45) NOT NULL DEFAULT '', PRIMARY KEY (`itemID`)) ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                            MySqlCommand cmdCreateTable5 = new MySqlCommand(sqlCreateTable5, conn);
                            cmdCreateTable5.ExecuteNonQuery();

                            string sqlCreateTable6 = "DROP TABLE IF EXISTS `stockmdb`.`logs`; CREATE TABLE  `stockmdb`.`logs` (`description` varchar(500) NOT NULL DEFAULT '', `accountType` varchar(45) NOT NULL DEFAULT '', `userID` varchar(45) NOT NULL DEFAULT '', `name` varchar(45) NOT NULL DEFAULT '', `date` varchar(45) NOT NULL DEFAULT '')ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                            MySqlCommand cmdCreateTable6 = new MySqlCommand(sqlCreateTable6, conn);
                            cmdCreateTable6.ExecuteNonQuery();

                            string sqlCreateTable7 = "DROP TABLE IF EXISTS `stockmdb`.`officerdetails`; CREATE TABLE  `stockmdb`.`officerdetails` (`name` varchar(100) NOT NULL DEFAULT '', `title` varchar(100) DEFAULT NULL, ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                            MySqlCommand cmdCreateTable7 = new MySqlCommand(sqlCreateTable7, conn);
                            cmdCreateTable7.ExecuteNonQuery();

                            string sqlCreateTable8 = "DROP TABLE IF EXISTS `stockmdb`.`purchaseorderitems`; CREATE TABLE  `stockmdb`.`purchaseorderitems` (`PONo` int(10) unsigned NOT NULL DEFAULT '0', `itemNo` int(10) unsigned NOT NULL DEFAULT '0', `unit` varchar(45) NOT NULL DEFAULT '', `qty` int(10) unsigned NOT NULL DEFAULT '0', `itemDesc` varchar(100) NOT NULL DEFAULT '', `unitCost` double NOT NULL DEFAULT '0', `totalCost` double NOT NULL DEFAULT '0', `itemCategory` varchar(50) NOT NULL DEFAULT '') ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                            MySqlCommand cmdCreateTable8 = new MySqlCommand(sqlCreateTable8, conn);
                            cmdCreateTable8.ExecuteNonQuery();

                            string sqlCreateTable9 = "DROP TABLE IF EXISTS `stockmdb`.`purchaseorders`; CREATE TABLE  `stockmdb`.`purchaseorders` (`PONo` varchar(50) NOT NULL DEFAULT '', `totalItems` int(10) unsigned NOT NULL DEFAULT '0', `totalCost` double NOT NULL DEFAULT '0', `supplier` varchar(45) NOT NULL DEFAULT '', `supplierAddress` varchar(100) NOT NULL DEFAULT '', `MOP` varchar(45) NOT NULL DEFAULT '', `PRNo` varchar(45) NOT NULL DEFAULT '', `placeOfDelivery` varchar(50) NOT NULL DEFAULT '', `dateOfDelivery` varchar(45) NOT NULL DEFAULT '', `approvedBy` varchar(45) NOT NULL DEFAULT '', `approvedByDesignation` varchar(45) NOT NULL DEFAULT '', `approvedByDate` varchar(45) NOT NULL DEFAULT '', `dateSaved` varchar(45) NOT NULL DEFAULT '', `status` varchar(45) NOT NULL DEFAULT '') ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                            MySqlCommand cmdCreateTable9 = new MySqlCommand(sqlCreateTable9, conn);
                            cmdCreateTable9.ExecuteNonQuery();

                            string sqlCreateTable10 = "DROP TABLE IF EXISTS `stockmdb`.`purchaserequestitems`; CREATE TABLE  `stockmdb`.`purchaserequestitems` (`prNo` int(10) unsigned DEFAULT NULL, `itemNo` int(10) unsigned NOT NULL DEFAULT '0', `quantity` int(10) unsigned NOT NULL DEFAULT '0', `unit` varchar(50) NOT NULL DEFAULT '', `itemDescription` varchar(100) NOT NULL DEFAULT '', `estimatedUnitCost` double NOT NULL DEFAULT '0', `estimatedCost` double NOT NULL DEFAULT '0', `itemCategory` varchar(50) NOT NULL DEFAULT '') ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                            MySqlCommand cmdCreateTable10 = new MySqlCommand(sqlCreateTable10, conn);
                            cmdCreateTable10.ExecuteNonQuery();

                            string sqlCreateTable11 = "DROP TABLE IF EXISTS `stockmdb`.`purchaserequests`; CREATE TABLE  `stockmdb`.`purchaserequests` (`prNo` int(10) unsigned NOT NULL AUTO_INCREMENT, `department` varchar(45) NOT NULL DEFAULT '', `totalNoOfItems` int(10) unsigned NOT NULL DEFAULT '0', `totalCost` double NOT NULL DEFAULT '0', `purpose` varchar(500) NOT NULL DEFAULT '', `requestedBy` varchar(100) NOT NULL DEFAULT '', `reqDes` varchar(45) NOT NULL DEFAULT '', `municipalTreasurerName` varchar(100) NOT NULL DEFAULT '', `municipalTreasurer` varchar(45) NOT NULL DEFAULT '', `treasurerApprovedDate` varchar(45) NOT NULL DEFAULT '', `approvedBy` varchar(100) NOT NULL DEFAULT '', `approvedByDesignation` varchar(100) NOT NULL DEFAULT '', `approvedByDate` varchar(45) NOT NULL DEFAULT '', `dateSaved` varchar(45) NOT NULL DEFAULT '', `status` varchar(45) NOT NULL DEFAULT '', `comment` varchar(500) NOT NULL DEFAULT '', PRIMARY KEY (`prNo`)) ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                            MySqlCommand cmdCreateTable11 = new MySqlCommand(sqlCreateTable11, conn);
                            cmdCreateTable11.ExecuteNonQuery();

                            string sqlCreateTable12 = "DROP TABLE IF EXISTS `stockmdb`.`supplierdetails`; CREATE TABLE  `stockmdb`.`supplierdetails` (`supplierName` varchar(50) NOT NULL DEFAULT '', `supplierAddress` varchar(100) NOT NULL DEFAULT '', `contactPerson` varchar(50) NOT NULL DEFAULT '', `contactNum1` varchar(50) DEFAULT NULL, `contactNum2` varchar(50) DEFAULT NULL, PRIMARY KEY (`supplierName`)) ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                            MySqlCommand cmdCreateTable12 = new MySqlCommand(sqlCreateTable12, conn);
                            cmdCreateTable12.ExecuteNonQuery();

                            string sqlCreateTable13 = "DROP TABLE IF EXISTS `stockmdb`.`systemlock`; CREATE TABLE  `stockmdb`.`systemlock` (`status` varchar(45) NOT NULL DEFAULT '') ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                            MySqlCommand cmdCreateTable13 = new MySqlCommand(sqlCreateTable13, conn);
                            cmdCreateTable13.ExecuteNonQuery();

                            string sqlCreateTable14 = "DROP TABLE IF EXISTS `stockmdb`.`acceptanceitems`; CREATE TABLE  `stockmdb`.`acceptanceitems` ( `arNo` int(10) unsigned NOT NULL DEFAULT '0', `itemNo` int(10) unsigned NOT NULL DEFAULT '0', `unit` varchar(45) NOT NULL DEFAULT '', `description` varchar(500) NOT NULL DEFAULT '', `qty` int(10) unsigned NOT NULL DEFAULT '0') ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                            MySqlCommand cmdCreateTable14 = new MySqlCommand(sqlCreateTable14, conn);
                            cmdCreateTable14.ExecuteNonQuery();

                            string sqlCreateTable15 = "DROP TABLE IF EXISTS `stockmdb`.`acceptancereports`; CREATE TABLE  `stockmdb`.`acceptancereports` ( `arNo` int(10) unsigned NOT NULL AUTO_INCREMENT, `totalNoOfItems` int(10) unsigned NOT NULL DEFAULT '0', `requestedBy` varchar(50) NOT NULL DEFAULT '', `department` varchar(50) NOT NULL DEFAULT '', `movedBy` varchar(50) NOT NULL DEFAULT '', `dateSaved` varchar(50) NOT NULL DEFAULT '', PRIMARY KEY (`arNo`)) ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                            MySqlCommand cmdCreateTable15 = new MySqlCommand(sqlCreateTable15, conn);
                            cmdCreateTable15.ExecuteNonQuery();

                            string sqlCreateTable16 = "DROP TABLE IF EXISTS `stockmdb`.`disposeditems`; CREATE TABLE  `stockmdb`.`disposeditems` ( `lossNo` int(10) unsigned NOT NULL AUTO_INCREMENT, `deptEquipment` varchar(50) NOT NULL DEFAULT '', `deptDamage` varchar(50) NOT NULL DEFAULT '', `dateDamaged` varchar(50) NOT NULL DEFAULT '', `timeOfDamage` varchar(50) NOT NULL DEFAULT '', `reasonOfDisposal` varchar(500) NOT NULL DEFAULT '', `itemID` varchar(50) NOT NULL DEFAULT '', `itemDescription` varchar(100) NOT NULL DEFAULT '', `unitCost` double NOT NULL DEFAULT '0', `dateAcquired` varchar(50) NOT NULL DEFAULT '', `yearsInService` varchar(50) NOT NULL DEFAULT '', `accountableOfficer` varchar(50) NOT NULL DEFAULT '', `accountableOfficerDesignation` varchar(50) NOT NULL DEFAULT '', `officer` varchar(50) NOT NULL DEFAULT '', `officerDesignation` varchar(50) NOT NULL DEFAULT '', `dateSaved` varchar(50) NOT NULL DEFAULT '', PRIMARY KEY (`lossNo`)) ENGINE=InnoDB DEFAULT CHARSET=latin1;";
                            MySqlCommand cmdCreateTable16 = new MySqlCommand(sqlCreateTable16, conn);
                            cmdCreateTable16.ExecuteNonQuery();

                            string sqlInsert = "INSERT INTO `stockmdb`.`systemlock` VALUES (@status);";
                            MySqlCommand cmdInsert = new MySqlCommand(sqlInsert, conn);
                            cmdInsert.Parameters.AddWithValue("@status", "unlocked");
                            cmdInsert.ExecuteNonQuery();

                            string dataTooLong = "SET @@global.sql_mode= 'NO_AUTO_CREATE_USER,NO_ENGINE_SUBSTITUTION';";
                            MySqlCommand cmddataTooLong = new MySqlCommand(dataTooLong, conn);
                            cmddataTooLong.ExecuteNonQuery();

                            string packetTooLong = "SET GLOBAL max_allowed_packet = 16777216";
                            MySqlCommand cmdPacketTooLong = new MySqlCommand(packetTooLong, conn);
                            cmdPacketTooLong.ExecuteNonQuery();

                            if (MessageBox.Show("Database information changed. Please restart application.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning) == DialogResult.OK)
                                Application.Exit();
                        }

                        reader.Close();
                        conn.Close();
                    }
                }

                catch (Exception ex)
                {
                    lblLoadingMsg.Text = "Test connection failed! Configure connection!" + ex.Message;
                    Window_Test_Connection test = new Window_Test_Connection();
                    test.Show();
                    this.Hide();
                }
            }

            Cursor.Current = Cursors.Default;
        }
    }
}
