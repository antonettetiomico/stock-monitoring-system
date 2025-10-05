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
using System.IO;

namespace Stock_Monitoring_System
{
    public partial class UserControl_Backup_and_Restore : UserControl
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string logs = "";

        public UserControl_Backup_and_Restore()
        {
            InitializeComponent();
        }

        private void txtBackupLocation_TextChanged(object sender, EventArgs e)
        {
            if (txtBackupLocation.Text != "")
                btnBackup.Enabled = true;

            else
                btnBackup.Enabled = false;
        }

        private void btnBrowseBackup_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog browser = new FolderBrowserDialog();
            if (browser.ShowDialog() == DialogResult.OK)
                txtBackupLocation.Text = browser.SelectedPath;
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            string backupFile = txtBackupLocation.Text + "/databaseBackup.sql";

            if (File.Exists(backupFile) == false)
            {
                using (conn)
                {
                    using (MySqlCommand cmd = new MySqlCommand())
                    {
                        using (MySqlBackup mb = new MySqlBackup(cmd))
                        {
                            cmd.Connection = conn;
                            conn.Open();
                            mb.ExportToFile(backupFile);
                            logs = "Database backed up.";
                            addToLogs();
                            conn.Close();

                            MessageBox.Show("Database backup successful.", "Backup Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtBackupLocation.Text = "";
                        }
                    }
                }
            }

            else
            {
                MessageBox.Show("Backup file exists.", "Backup Failed", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void txtRestoreLocation_TextChanged(object sender, EventArgs e)
        {
            if (txtRestoreLocation.Text != "")
                btnRestore.Enabled = true;

            else
                btnRestore.Enabled = false;
        }

        private void btnBrowseRestore_Click(object sender, EventArgs e)
        {
            OpenFileDialog browser = new OpenFileDialog();
            browser.Filter = "SQL Files(*.sql)|*.sql|All Files(*.*)|*.*";
            browser.FilterIndex = 0;

            if (browser.ShowDialog() == DialogResult.OK)
            {
                txtRestoreLocation.Text = browser.FileName;
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            string restoreFile = txtRestoreLocation.Text;

            using (conn)
            {
                using (MySqlCommand cmd = new MySqlCommand())
                {
                    using (MySqlBackup mb = new MySqlBackup(cmd))
                    {
                        cmd.Connection = conn;
                        conn.Open();
                        logs = "Database restored.";
                        addToLogs();
                        mb.ImportFromFile(restoreFile);
                        conn.Close();

                        MessageBox.Show("Database restore successful.", "Restore Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtRestoreLocation.Text = "";
                    }
                }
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
    }
}
