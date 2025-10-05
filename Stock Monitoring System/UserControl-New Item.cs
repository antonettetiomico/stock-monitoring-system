using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Stock_Monitoring_System
{
    public partial class UserControl_New_Item : UserControl
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string logs = "";

        public UserControl_New_Item()
        {
            InitializeComponent();
        }

        private void UserControl_New_Item_Load(object sender, EventArgs e)
        {
            cboStatus.SelectedIndex = 0;

            conn.Open();

            loadUnits();
            loadItemCategory();
            showData();

            conn.Close();

            if (dgItems.Rows.Count > 0)
                dgItems_Click(sender, e);
        }

        private void txtItemName_TextChanged(object sender, EventArgs e)
        {
            txtItemName.BackColor = Color.White;
        }

        private void txtUnitCost_TextChanged(object sender, EventArgs e)
        {
            txtUnitCost.BackColor = Color.White;
        }

        private void txtSupplier_TextChanged(object sender, EventArgs e)
        {
            txtSupplier.BackColor = Color.White;
        }

        private void txtSupplierAddress_TextChanged(object sender, EventArgs e)
        {
            txtSupplierAddress.BackColor = Color.White;
        }

        private void cboStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboStatus.BackColor = Color.White;
        }

        private void cboItemCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            conn.Open();
            string sqlStatement = "SELECT barcode FROM choices WHERE choiceName = @choiceName;";
            MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
            comm.Parameters.AddWithValue("@choiceName", cboItemCategory.SelectedItem);
            MySqlDataReader reader = comm.ExecuteReader();

            string barcodeInitial = "";
            while (reader.Read())
                barcodeInitial = reader.GetString("barcode");

            reader.Close();

            string sqlQuery = "SELECT itemCategory FROM itemInformation WHERE itemCategory = @itemCategory;";
            MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
            cmd.Parameters.AddWithValue("@itemCategory", cboItemCategory.SelectedItem);
            MySqlDataReader dr = cmd.ExecuteReader();

            int count = 0;
            while (dr.Read())
                count++;

            txtBarcode.Text = barcodeInitial + (count + 1).ToString();
            conn.Close();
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            if ((txtItemName.Text != "") && (cboItemCategory.SelectedIndex != -1) && (cboUnit.SelectedIndex != -1) && (txtUnitCost.Text != "") && (txtSupplier.Text != "") && (txtSupplierAddress.Text != ""))
            {
                conn.Open();

                string sqlStatement = "SELECT itemName FROM itemInformation WHERE itemName = @itemName;";
                MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                comm.Parameters.AddWithValue("@itemName", txtItemName.Text);
                MySqlDataReader reader = comm.ExecuteReader();

                int count = 0;
                while (reader.Read())
                    count++;

                reader.Close();

                if (count == 0)
                {
                    string sqlQuery = "INSERT INTO itemInformation VALUES (@itemName, @itemCategory, @barcode, @unit, @unitCost, @supplier, @supplierAddress, @dateSaved, @dateModified, @status);";
                    MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                    cmd.Parameters.AddWithValue("@itemName", txtItemName.Text);
                    cmd.Parameters.AddWithValue("@itemCategory", cboItemCategory.SelectedItem);
                    cmd.Parameters.AddWithValue("@barcode", txtBarcode.Text);
                    cmd.Parameters.AddWithValue("@unit", cboUnit.SelectedItem);
                    cmd.Parameters.AddWithValue("@unitCost", txtUnitCost.Text);
                    cmd.Parameters.AddWithValue("@supplier", txtSupplier.Text);
                    cmd.Parameters.AddWithValue("@supplierAddress", txtSupplierAddress.Text);
                    cmd.Parameters.AddWithValue("@dateSaved", DateTime.Now);
                    cmd.Parameters.AddWithValue("@dateModified", DateTime.Now);
                    cmd.Parameters.AddWithValue("@status", cboStatus.SelectedItem);
                    cmd.ExecuteNonQuery();

                    logs = "Added a new item\n\tItem Name: " + txtItemName.Text + "\n\tItem Category: " + cboItemCategory.SelectedItem + "\n\tItem ID: " + txtBarcode.Text;
                    addToLogs();
                    showData();
                    lblMsg.ForeColor = Color.ForestGreen;
                    lblMsg.Text = "Item added.";
                    timerMsg.Enabled = true;

                    conn.Close();

                    txtItemName.Text = "";
                    cboItemCategory.SelectedIndex = -1;
                    txtBarcode.Text = "";
                    cboUnit.SelectedIndex = -1;
                    txtUnitCost.Text = "";
                    txtSupplier.Text = "";
                    txtSupplierAddress.Text = "";
                    cboStatus.SelectedIndex = -1;
                    btnSave.Visible = false;
                    btnModify.Enabled = true;
                    dgItems.Enabled = true;
                    txtItemName.Enabled = false;
                    cboItemCategory.Enabled = false;
                    cboUnit.Enabled = false;
                    txtUnitCost.Enabled = false;
                    txtSupplier.Enabled = false;
                    txtSupplierAddress.Enabled = false;
                    cboStatus.Enabled = false;
                }

                else
                {
                    txtBoxError(txtItemName);
                    lblMsg.ForeColor = Color.LightSalmon;
                    lblMsg.Text = "Item name already exists.";
                    timerMsg.Enabled = true;

                    conn.Close();
                }
            }

            else
            {
                if (txtSupplierAddress.Text == "")
                    txtBoxError(txtSupplierAddress);

                if (txtSupplier.Text == "")
                    txtBoxError(txtSupplier);

                if (txtUnitCost.Text == "")
                    txtBoxError(txtUnitCost);

                if (cboUnit.SelectedIndex == -1)
                    cboError(cboUnit);

                if (cboItemCategory.SelectedIndex == -1)
                    cboError(cboItemCategory);

                if (txtItemName.Text == "")
                    txtBoxError(txtItemName);

                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "Empty field(s) not allowed!";
                timerMsg.Enabled = true;
            }
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            btnUpdate.Visible = true;
            btnAdd.Enabled = false;
            dgItems.Enabled = false;
            cboItemCategory.Enabled = false;
            txtItemName.Enabled = true;
            cboUnit.Enabled = true;
            txtUnitCost.Enabled = true;
            txtSupplier.Enabled = true;
            txtSupplierAddress.Enabled = true;
            cboStatus.Enabled = true;
            txtItemName.Focus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "";
            cboItemCategory.Text = "";
            txtBarcode.Text = "";
            cboUnit.Text = "";
            txtUnitCost.Text = "";
            txtSupplier.Text = "";
            txtSupplierAddress.Text = "";
            cboStatus.SelectedIndex = -1;
            btnSave.Visible = true;
            btnModify.Enabled = false;
            dgItems.Enabled = false;
            txtItemName.Enabled = true;
            cboItemCategory.Enabled = true;
            cboUnit.Enabled = true;
            txtUnitCost.Enabled = true;
            txtSupplier.Enabled = true;
            txtSupplierAddress.Enabled = true;
            cboStatus.Enabled = true;
            txtItemName.Focus();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if ((txtItemName.Text != "") && (cboItemCategory.SelectedIndex != -1) && (cboUnit.SelectedIndex != -1) && (txtUnitCost.Text != "") && (txtSupplier.Text != "") && (txtSupplierAddress.Text != ""))
            {
                conn.Open();

                string sqlStatement = "SELECT itemName FROM itemInformation WHERE itemName = @itemName;";
                MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                comm.Parameters.AddWithValue("@itemName", txtItemName.Text);
                MySqlDataReader reader = comm.ExecuteReader();

                int count = 0;
                while (reader.Read())
                    count++;

                reader.Close();

                if (count == 0)
                {
                    string sqlQuery = "UPDATE itemInformation SET itemName = @itemName, unit = @unit, unitCost = @unitCost, supplier = @supplier, supplierAddress = @supplierAddress, dateModified = @dateModified, status = @status WHERE barcode = @barcode;";
                    MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                    cmd.Parameters.AddWithValue("@itemName", txtItemName.Text);
                    cmd.Parameters.AddWithValue("@barcode", dgItems.SelectedCells[0].Value.ToString());
                    cmd.Parameters.AddWithValue("@unit", cboUnit.SelectedItem);
                    cmd.Parameters.AddWithValue("@unitCost", txtUnitCost.Text);
                    cmd.Parameters.AddWithValue("@supplier", txtSupplier.Text);
                    cmd.Parameters.AddWithValue("@supplierAddress", txtSupplierAddress.Text);
                    cmd.Parameters.AddWithValue("@dateModified", DateTime.Now);
                    cmd.Parameters.AddWithValue("@status", cboStatus.SelectedItem);
                    cmd.ExecuteNonQuery();
                    showData();

                    logs = "Updated an item\n\tItem Name: " + txtItemName.Text + "\n\tItem Category: " + cboItemCategory.SelectedItem + "\n\tItem ID: " + txtBarcode.Text;
                    addToLogs();
                    showData();
                    lblMsg.ForeColor = Color.ForestGreen;
                    lblMsg.Text = "Item updated.";
                    timerMsg.Enabled = true;

                    conn.Close();

                    txtItemName.Text = "";
                    cboItemCategory.SelectedIndex = -1;
                    txtBarcode.Text = "";
                    cboUnit.SelectedIndex = -1;
                    txtUnitCost.Text = "";
                    txtSupplier.Text = "";
                    txtSupplierAddress.Text = "";
                    cboStatus.SelectedIndex = -1;
                    btnUpdate.Visible = false;
                    btnAdd.Enabled = true;
                    dgItems.Enabled = true;
                    txtItemName.Enabled = false;
                    cboItemCategory.Enabled = false;
                    cboUnit.Enabled = false;
                    txtUnitCost.Enabled = false;
                    txtSupplier.Enabled = false;
                    txtSupplierAddress.Enabled = false;
                    cboStatus.Enabled = false;
                }

                else
                {
                    txtBoxError(txtItemName);
                    lblMsg.ForeColor = Color.LightSalmon;
                    lblMsg.Text = "Item name already exists.";
                    timerMsg.Enabled = true;

                    conn.Close();
                }
            }

            else
            {
                if (txtSupplierAddress.Text == "")
                    txtBoxError(txtSupplierAddress);

                if (txtSupplier.Text == "")
                    txtBoxError(txtSupplier);

                if (txtUnitCost.Text == "")
                    txtBoxError(txtUnitCost);

                if (cboUnit.SelectedIndex == -1)
                    cboError(cboUnit);

                if (cboItemCategory.SelectedIndex == -1)
                    cboError(cboItemCategory);

                if (txtItemName.Text == "")
                    txtBoxError(txtItemName);

                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "Empty field(s) not allowed!";
                timerMsg.Enabled = true;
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

        private void showData()
        {
            string sqlStatement = "SELECT barcode AS 'Item ID', itemName AS 'Item Name', itemCategory AS 'Item Category', unit AS 'Unit', unitCost AS 'Unit Cost', supplier AS 'Supplier', supplierAddress AS 'Supplier Address', dateSaved AS 'Date Saved', dateModified AS 'Date Modified', status AS 'Status' FROM itemInformation;";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlStatement, conn);
            DataSet ds = new DataSet();
            adapter.Fill(ds, "itemInformation");
            dgItems.DataSource = ds;
            dgItems.DataMember = "itemInformation";
        }

        private void loadUnits()
        {
            string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Unit';";
            MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = comm.ExecuteReader();

            while (reader.Read())
                cboUnit.Items.Add(reader.GetString("choiceName"));

            reader.Close();
        }

        private void loadItemCategory()
        {
            string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Item Category';";
            MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = comm.ExecuteReader();

            while (reader.Read())
                cboItemCategory.Items.Add(reader.GetString("choiceName"));

            reader.Close();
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

        private void dgItems_Click(object sender, EventArgs e)
        {
            btnModify.Enabled = true;
            txtItemName.Text = dgItems.SelectedCells[1].Value.ToString();
            cboItemCategory.Text = dgItems.SelectedCells[2].Value.ToString();
            cboUnit.Text = dgItems.SelectedCells[3].Value.ToString();
            txtUnitCost.Text = dgItems.SelectedCells[4].Value.ToString();
            txtSupplier.Text = dgItems.SelectedCells[5].Value.ToString();
            txtSupplierAddress.Text = dgItems.SelectedCells[6].Value.ToString();
            cboStatus.Text = dgItems.SelectedCells[9].Value.ToString();
            txtBarcode.Text = "";
        }
    }
}
