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
    public partial class UserControl_Add_Item : UserControl
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string logs = "";
        public static bool hasItem = false;

        public UserControl_Add_Item()
        {
            InitializeComponent();
        }

        private void UserControl_Add_Item_Load(object sender, EventArgs e)
        {
            dgItems.Columns.Add("itemID", "Item ID");
            dgItems.Columns.Add("itemName", "Item Name");
            dgItems.Columns.Add("dept", "Department");
            dgItems.Columns.Add("unit", "Unit");
            dgItems.Columns.Add("qty", "Quantity");
            dgItems.Columns.Add("unitCost", "Unit Cost");
            dgItems.Columns.Add("totalAmount", "Total Amount");
            dgItems.Columns.Add("supplier", "Supplier");
            dgItems.Columns.Add("supplierAddress", "Supplier's Address");
            dgItems.Columns.Add("deliveryDate", "Delivery Place");
            dgItems.Columns.Add("transactionDate", "Transaction Date");
            dgItems.Columns.Add("deliveryDate", "Delivery Date");
            dgItems.Columns.Add("dateSaved", "Date Saved");

            conn.Open();

            string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Department';";
            MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = comm.ExecuteReader();

            while (reader.Read())
            {
                cboDepartment.Items.Add(reader.GetString("choiceName"));
            }

            reader.Close();

            cboDepartment.Items.Add("Stock");
            cboDepartment.SelectedItem = "Stock";

            string sqlQuery = "SELECT * FROM transactions GROUP BY trnNo;";
            MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
            MySqlDataReader dr = cmd.ExecuteReader();

            int count = 0;
            while (dr.Read())
                count++;

            dr.Close();

            txtTransactionNo.Text = Convert.ToString(count + 1).PadLeft(5, '0');
            conn.Close();

            txtBarcode.Focus();
        }

        private void dgItems_Click(object sender, EventArgs e)
        {
            btnModify.Enabled = true;
            btnDelete.Enabled = true;

            txtItemID.Text = dgItems.SelectedCells[0].Value.ToString();
            txtItemName.Text = dgItems.SelectedCells[1].Value.ToString();
            cboDepartment.Text = dgItems.SelectedCells[2].Value.ToString();
            txtUnit.Text = dgItems.SelectedCells[3].Value.ToString();
            txtUnitCost.Text = dgItems.SelectedCells[5].Value.ToString();
            txtQty.Text = dgItems.SelectedCells[4].Value.ToString();
            txtSupplier.Text = dgItems.SelectedCells[7].Value.ToString();
            txtSupplierAddress.Text = dgItems.SelectedCells[8].Value.ToString();
            txtPlaceOfDelivery.Text = dgItems.SelectedCells[9].Value.ToString();
            dateTimeTransaction.Text = dgItems.SelectedCells[10].Value.ToString();
            dateTimeDelivery.Text = dgItems.SelectedCells[11].Value.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if ((txtQty.Text != "") && (txtSupplier.Text != "") && (txtSupplierAddress.Text != "") && (txtPlaceOfDelivery.Text != "") && (cboDepartment.SelectedIndex != -1))
            {
                dgItems.Rows.Add(txtItemID.Text, txtItemName.Text, cboDepartment.SelectedItem, txtUnit.Text, txtQty.Text, txtUnitCost.Text, txtAmount.Text, txtSupplier.Text, txtSupplierAddress.Text, txtPlaceOfDelivery.Text, dateTimeTransaction.Text, dateTimeDelivery.Text, DateTime.Now);
                txtBarcode.Text = "";
                txtItemID.Text = "";
                txtItemName.Text = "";
                txtQty.Text = "";
                txtUnit.Text = "";
                txtUnitCost.Text = "";
                txtAmount.Text = "";
                txtSupplier.Text = "";
                txtSupplierAddress.Text = "";
                txtPlaceOfDelivery.Text = "";
                cboDepartment.SelectedItem = "Stock";
                dateTimeDelivery.ResetText();
                dateTimeTransaction.ResetText();
                dateTimeDelivery.Enabled = false;
                dateTimeTransaction.Enabled = false;
                btnAdd.Enabled = false;
                txtItemID.Enabled = false;
                txtItemName.Enabled = false;
                txtQty.Enabled = false;
                txtUnit.Enabled = false;
                txtUnitCost.Enabled = false;
                txtAmount.Enabled = false;
                txtSupplier.Enabled = false;
                txtSupplierAddress.Enabled = false;
                txtPlaceOfDelivery.Enabled = false;
                cboDepartment.Enabled = false;
                hasItem = false;
                txtBarcode.Focus();
            }

            else
            {
                if (txtPlaceOfDelivery.Text == "")
                    txtBoxError(txtPlaceOfDelivery);

                if (txtSupplierAddress.Text == "")
                    txtBoxError(txtSupplierAddress);

                if (txtSupplier.Text == "")
                    txtBoxError(txtSupplier);

                if (txtQty.Text == "")
                    txtBoxError(txtQty);

                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "Empty field(s) not allowed!";
                timerMsg.Enabled = true;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtQty.Text != "")
            {
                dgItems.SelectedCells[2].Value = cboDepartment.Text;
                dgItems.SelectedCells[4].Value = txtQty.Text;
                dgItems.SelectedCells[6].Value = txtAmount.Text;
                dgItems.SelectedCells[7].Value = txtSupplier.Text;
                dgItems.SelectedCells[8].Value = txtSupplierAddress.Text;
                dgItems.SelectedCells[9].Value = txtPlaceOfDelivery.Text;
                dgItems.SelectedCells[10].Value = dateTimeTransaction.Text;
                dgItems.SelectedCells[11].Value = dateTimeDelivery.Text;
                btnUpdate.Visible = false;
                dgItems.Enabled = true;
                txtBarcode.Text = "";
                txtItemID.Text = "";
                txtItemName.Text = "";
                txtQty.Text = "";
                txtUnit.Text = "";
                txtUnitCost.Text = "";
                txtAmount.Text = "";
                txtSupplier.Text = "";
                txtSupplierAddress.Text = "";
                txtPlaceOfDelivery.Text = "";
                cboDepartment.SelectedItem = "Stock";
                dateTimeDelivery.ResetText();
                dateTimeTransaction.ResetText();
                btnAdd.Enabled = false;
                txtItemID.Enabled = false;
                txtItemName.Enabled = false;
                txtQty.Enabled = false;
                txtUnit.Enabled = false;
                txtUnitCost.Enabled = false;
                txtAmount.Enabled = false;
                txtSupplier.Enabled = false;
                txtSupplierAddress.Enabled = false;
                txtPlaceOfDelivery.Enabled = false;
                cboDepartment.Enabled = false;
                btnSave.Enabled = true;
                txtBarcode.Focus();
            }
        }

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bool found = false;

                if (dgItems.Rows.Count > 0)
                {
                    foreach (DataGridViewRow row in dgItems.Rows)
                    {
                        if (Convert.ToString(row.Cells[0].Value) == txtBarcode.Text)
                        {
                            btnDelete.Enabled = false;
                            btnSave.Enabled = false;
                            btnUpdate.Visible = true;
                            dgItems.Enabled = false;
                            found = true;

                            txtItemID.Text = dgItems.SelectedCells[0].Value.ToString();
                            txtItemName.Text = dgItems.SelectedCells[1].Value.ToString();
                            cboDepartment.Text = dgItems.SelectedCells[2].Value.ToString();
                            txtUnit.Text = dgItems.SelectedCells[3].Value.ToString();
                            txtUnitCost.Text = dgItems.SelectedCells[5].Value.ToString();
                            txtQty.Text = dgItems.SelectedCells[4].Value.ToString();
                            txtSupplier.Text = dgItems.SelectedCells[7].Value.ToString();
                            txtSupplierAddress.Text = dgItems.SelectedCells[8].Value.ToString();
                            txtPlaceOfDelivery.Text = dgItems.SelectedCells[9].Value.ToString();
                            dateTimeTransaction.Text = dgItems.SelectedCells[10].Value.ToString();
                            dateTimeDelivery.Text = dgItems.SelectedCells[11].Value.ToString();

                            lblMsg.ForeColor = Color.ForestGreen;
                            lblMsg.Text = "Item found on list, please edit the quantity.";
                            timerMsg.Enabled = true;

                            txtQty.Enabled = true;
                            txtQty.Focus();
                        }
                    }

                    if (!found)
                    {
                        conn.Open();

                        hasItem = true;

                        string sqlStatement = "SELECT * FROM itemInformation WHERE barcode = @barcode;";
                        MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                        comm.Parameters.AddWithValue("@barcode", txtBarcode.Text);
                        MySqlDataReader reader = comm.ExecuteReader();

                        int count = 0;
                        while (reader.Read())
                            count++;

                        reader.Close();

                        if (count > 0)
                        {
                            reader = comm.ExecuteReader();

                            while (reader.Read())
                            {
                                txtItemID.Text = reader.GetString("barcode");
                                txtItemName.Text = reader.GetString("itemName");
                                txtUnit.Text = reader.GetString("unit");
                                txtUnitCost.Text = reader.GetString("unitCost");
                                txtSupplier.Text = reader.GetString("supplier");
                                txtSupplierAddress.Text = reader.GetString("supplierAddress");
                            }

                            btnAdd.Enabled = true;
                            txtQty.Enabled = true;
                            txtSupplier.Enabled = true;
                            txtSupplierAddress.Enabled = true;
                            dateTimeDelivery.Enabled = true;
                            txtPlaceOfDelivery.Enabled = true;
                            dateTimeTransaction.Enabled = true;
                            cboDepartment.Enabled = true;
                            txtQty.Focus();

                            reader.Close();
                        }

                        else
                        {
                            lblMsg.ForeColor = Color.LightSalmon;
                            lblMsg.Text = "Item does not exist.";
                            timerMsg.Enabled = true;
                        }

                        conn.Close();
                    }
                }

                else
                {
                    conn.Open();

                    string sqlStatement = "SELECT * FROM itemInformation WHERE barcode = @barcode;";
                    MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                    comm.Parameters.AddWithValue("@barcode", txtBarcode.Text);
                    MySqlDataReader reader = comm.ExecuteReader();

                    int count = 0;
                    while (reader.Read())
                        count++;

                    reader.Close();

                    if (count > 0)
                    {
                        reader = comm.ExecuteReader();

                        while (reader.Read())
                        {
                            txtItemID.Text = reader.GetString("barcode");
                            txtItemName.Text = reader.GetString("itemName");
                            txtUnit.Text = reader.GetString("unit");
                            txtUnitCost.Text = reader.GetString("unitCost");
                            txtSupplier.Text = reader.GetString("supplier");
                            txtSupplierAddress.Text = reader.GetString("supplierAddress");
                        }

                        btnAdd.Enabled = true;
                        txtQty.Enabled = true;
                        txtSupplier.Enabled = true;
                        txtSupplierAddress.Enabled = true;
                        dateTimeDelivery.Enabled = true;
                        txtPlaceOfDelivery.Enabled = true;
                        dateTimeTransaction.Enabled = true;
                        cboDepartment.Enabled = true;
                        txtQty.Focus();

                        reader.Close();
                    }

                    else
                    {
                        lblMsg.ForeColor = Color.LightSalmon;
                        lblMsg.Text = "Item does not exist.";
                        timerMsg.Enabled = true;
                    }

                    conn.Close();
                }
            }
        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void dgItems_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            btnSave.Enabled = true;
            dgItems.Enabled = true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgItems.SelectedRows.Count > 0)
            {
                dgItems.Rows.RemoveAt(dgItems.SelectedRows[0].Index);
                txtBarcode.Text = "";
                txtItemID.Text = "";
                txtItemName.Text = "";
                txtQty.Text = "";
                txtUnit.Text = "";
                txtUnitCost.Text = "";
                txtAmount.Text = "";
                txtSupplier.Text = "";
                txtSupplierAddress.Text = "";
                txtPlaceOfDelivery.Text = "";
                cboDepartment.SelectedItem = "Stock";
                dateTimeDelivery.ResetText();
                dateTimeTransaction.ResetText();
                btnAdd.Enabled = false;
                txtItemID.Enabled = false;
                txtItemName.Enabled = false;
                txtQty.Enabled = false;
                txtUnit.Enabled = false;
                txtUnitCost.Enabled = false;
                txtAmount.Enabled = false;
                txtSupplier.Enabled = false;
                txtSupplierAddress.Enabled = false;
                txtPlaceOfDelivery.Enabled = false;
                cboDepartment.Enabled = false;
                txtBarcode.Focus();
            }
        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            txtQty.BackColor = Color.White;

            if (txtQty.Text != "")
            {
                int n = 0;
                if (int.TryParse(txtQty.Text, out n))
                    txtAmount.Text = Convert.ToString(Convert.ToDouble(txtQty.Text) * Convert.ToDouble(txtUnitCost.Text));

                else
                    txtAmount.Text = "";
            }

            else
                txtAmount.Text = "";
        }

        private void txtSupplier_TextChanged(object sender, EventArgs e)
        {
            txtSupplier.BackColor = Color.White;
        }

        private void txtSupplierAddress_TextChanged(object sender, EventArgs e)
        {
            txtSupplierAddress.BackColor = Color.White;
        }

        private void txtPlaceOfDelivery_TextChanged(object sender, EventArgs e)
        {
            txtPlaceOfDelivery.BackColor = Color.White;
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            cboDepartment.Enabled = true;
            txtSupplier.Enabled = true;
            txtSupplierAddress.Enabled = true;
            txtQty.Enabled = true;
            txtPlaceOfDelivery.Enabled = true;
            dateTimeDelivery.Enabled = true;
            dateTimeTransaction.Enabled = true;
            btnAdd.Enabled = false;
            txtBarcode.Enabled = false;
            btnUpdate.Visible = true;
            dgItems.Enabled = false;
            btnDelete.Enabled = false;
            btnSave.Enabled = false;
            cboDepartment.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgItems.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dgItems.Rows)
                {
                    conn.Open();

                    string sqlStatement = "SELECT * FROM items WHERE itemID LIKE '%" + row.Cells[0].Value + "%';";
                    MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                    MySqlDataReader reader = comm.ExecuteReader();

                    int count = 0;
                    while (reader.Read())
                        count++;

                    reader.Close();

                    int value = count + 1;

                    logs = "Increased stocks\n\tItem ID: " + row.Cells[0].Value + "\n\tQuantity: " + row.Cells[4].Value;
                    addToLogs();

                    for (int n = 1; n <= Convert.ToInt32(row.Cells[4].Value); n++, value++)
                    {
                        string itemID = Convert.ToString(row.Cells[0].Value) + "-" + Convert.ToString(value);
                        string sqlQuery = "INSERT INTO items VALUES (@itemID, @itemName, @department, @unit, @qty, @unitCost, @totalAmount, @supplier, @supplierAddress, @deliveryPlace, @transDate, @deliveryDate, @dateSaved, 'Available');";
                        MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                        cmd.Parameters.AddWithValue("@itemID", itemID);
                        cmd.Parameters.AddWithValue("@itemName", row.Cells[1].Value);
                        cmd.Parameters.AddWithValue("@department", row.Cells[2].Value);
                        cmd.Parameters.AddWithValue("@unit", row.Cells[3].Value);
                        cmd.Parameters.AddWithValue("@qty", "1");
                        cmd.Parameters.AddWithValue("@unitCost", row.Cells[5].Value);
                        cmd.Parameters.AddWithValue("@totalAmount", row.Cells[6].Value);
                        cmd.Parameters.AddWithValue("@supplier", row.Cells[7].Value);
                        cmd.Parameters.AddWithValue("@supplierAddress", row.Cells[8].Value);
                        cmd.Parameters.AddWithValue("@deliveryPlace", row.Cells[9].Value);
                        cmd.Parameters.AddWithValue("@transDate", row.Cells[10].Value);
                        cmd.Parameters.AddWithValue("@deliveryDate", row.Cells[11].Value);
                        cmd.Parameters.AddWithValue("@dateSaved", row.Cells[12].Value);
                        cmd.ExecuteNonQuery();
                    }

                    logs = "Transaction made: \n\tTransaction No: " + txtTransactionNo.Text;

                    string sqlCode = "INSERT INTO transactions VALUES (@trnNo, @itemID, @itemName, @department, @unit, @qty, @unitCost, @totalAmount, @supplier, @supplierAddress, @deliveryPlace, @transDate, @deliveryDate, @dateSaved);";
                    MySqlCommand com = new MySqlCommand(sqlCode, conn);
                    com.Parameters.AddWithValue("@trnNo", txtTransactionNo.Text);
                    com.Parameters.AddWithValue("@itemID", row.Cells[0].Value);
                    com.Parameters.AddWithValue("@itemName", row.Cells[1].Value);
                    com.Parameters.AddWithValue("@department", row.Cells[2].Value);
                    com.Parameters.AddWithValue("@unit", row.Cells[3].Value);
                    com.Parameters.AddWithValue("@qty", row.Cells[4].Value);
                    com.Parameters.AddWithValue("@unitCost", row.Cells[5].Value);
                    com.Parameters.AddWithValue("@totalAmount", row.Cells[6].Value);
                    com.Parameters.AddWithValue("@supplier", row.Cells[7].Value);
                    com.Parameters.AddWithValue("@supplierAddress", row.Cells[8].Value);
                    com.Parameters.AddWithValue("@deliveryPlace", row.Cells[9].Value);
                    com.Parameters.AddWithValue("@transDate", row.Cells[10].Value);
                    com.Parameters.AddWithValue("@deliveryDate", row.Cells[11].Value);
                    com.Parameters.AddWithValue("@dateSaved", row.Cells[12].Value);
                    com.ExecuteNonQuery();

                    string sqlWord = "SELECT * FROM transactions GROUP BY trnNo;";
                    MySqlCommand command = new MySqlCommand(sqlWord, conn);
                    MySqlDataReader dr = command.ExecuteReader();

                    int num = 0;
                    while (dr.Read())
                        num++;

                    dr.Close();

                    txtTransactionNo.Text = Convert.ToString(num + 1);

                    conn.Close();
                }

                btnAdd.Enabled = false;
                txtQty.Enabled = false;
                txtSupplier.Enabled = false;
                txtSupplierAddress.Enabled = false;
                dateTimeDelivery.Enabled = false;
                txtPlaceOfDelivery.Enabled = false;
                dateTimeTransaction.Enabled = false;
                cboDepartment.Enabled = false;
                lblMsg.ForeColor = Color.ForestGreen;
                lblMsg.Text = "Items successfully saved.";
                dgItems.Rows.Clear();
                btnSave.Enabled = false;
                txtBarcode.Focus();
                timerMsg.Enabled = true;
            }

            else
            {
                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "No valid items to save!";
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

        private void txtDepartment_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
                base.OnKeyPress(e);
            }
        }
    }
}
