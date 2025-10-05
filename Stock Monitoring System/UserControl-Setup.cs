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

namespace Stock_Monitoring_System
{
    public partial class UserControl_Setup : UserControl
    {
        MySqlConnection conn = new MySqlConnection(Window_Login.connectionString);
        public static string logs = "";

        public UserControl_Setup()
        {
            InitializeComponent();
        }

        private void UserControl_Setup_Load(object sender, EventArgs e)
        {
            conn.Open();
            showUnits();
            showItemCategories();
            showMOP();
            showSuppliers();
            showDepartments();
            showOfficers();
            showItemDescriptions();

            string sqlStatement = "SELECT * FROM officerDetails;";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = cmd.ExecuteReader();

            int count = 0;
            while (reader.Read())
                count++;

            reader.Close();

            if (count == 0)
            {
                btnEdit.Enabled = false;
                txtMayor.Enabled = true;
                txtViceMayor.Enabled = true;
                txtTreasurer.Enabled = true;
                txtMayor.Focus();

                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "Please input required information.";
                timerMsg.Enabled = true;
            }

            else
            {
                btnEdit.Enabled = true;
                btnSave.Enabled = false;

                sqlStatement = "SELECT * FROM officerDetails;";
                cmd = new MySqlCommand(sqlStatement, conn);
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    if (reader.GetString("title") == "Municipal Mayor")
                        txtMayor.Text = reader.GetString("name");

                    if (reader.GetString("title") == "Municipal Vice Mayor")
                        txtViceMayor.Text = reader.GetString("name");

                    if (reader.GetString("title") == "Municipal Treasurer")
                        txtTreasurer.Text = reader.GetString("name");
                }

                txtUnit.Focus();
            }

            reader.Close();

            conn.Close();
        }

        private void listUnit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                ListBox.SelectedObjectCollection selectedItems = new ListBox.SelectedObjectCollection(listUnit);
                selectedItems = listUnit.SelectedItems;

                if (listUnit.SelectedIndex != -1)
                {
                    if (MessageBox.Show("Are you sure you want to delete the selected item?", "Notice", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        conn.Open();

                        string sqlStatement = "DELETE FROM choices WHERE choiceName = @choiceName AND choiceCategory = 'Unit';";
                        MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                        comm.Parameters.AddWithValue("@choiceName", listUnit.SelectedItem);
                        comm.ExecuteNonQuery();

                        conn.Close();

                        for (int i = selectedItems.Count - 1; i >= 0; i--)
                            listUnit.Items.Remove(selectedItems[i]);

                        lblMsg.ForeColor = Color.ForestGreen;
                        lblMsg.Text = "Unit removed.";
                        timerMsg.Enabled = true;
                    }
                }
            }
        }

        private void listItemCategory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                ListBox.SelectedObjectCollection selectedItems = new ListBox.SelectedObjectCollection(listItemCategory);
                selectedItems = listItemCategory.SelectedItems;

                if (listItemCategory.SelectedIndex != -1)
                {
                    if (MessageBox.Show("Are you sure you want to delete the selected item?", "Notice", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        conn.Open();

                        string sqlStatement = "DELETE FROM choices WHERE choiceName LIKE '%" + listItemCategory.SelectedItem + "%' AND choiceCategory = 'Item Category';";
                        MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                        comm.ExecuteNonQuery();

                        conn.Close();

                        for (int i = selectedItems.Count - 1; i >= 0; i--)
                            listItemCategory.Items.Remove(selectedItems[i]);

                        lblMsg.ForeColor = Color.ForestGreen;
                        lblMsg.Text = "Item Category removed.";
                        timerMsg.Enabled = true;
                    }
                }
            }
        }

        private void listDepartment_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                ListBox.SelectedObjectCollection selectedItems = new ListBox.SelectedObjectCollection(listDepartment);
                selectedItems = listDepartment.SelectedItems;

                if (listDepartment.SelectedIndex != -1)
                {
                    if (MessageBox.Show("Are you sure you want to delete the selected item?", "Notice", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        conn.Open();

                        string sqlStatement = "DELETE FROM choices WHERE choiceName = @choiceName AND choiceCategory = 'Department';";
                        MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                        comm.Parameters.AddWithValue("@choiceName", listDepartment.SelectedItem);
                        comm.ExecuteNonQuery();

                        conn.Close();

                        for (int i = selectedItems.Count - 1; i >= 0; i--)
                            listDepartment.Items.Remove(selectedItems[i]);

                        lblMsg.ForeColor = Color.ForestGreen;
                        lblMsg.Text = "Department removed.";
                        timerMsg.Enabled = true;
                    }
                }
            }
        }

        private void listMOP_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                ListBox.SelectedObjectCollection selectedItems = new ListBox.SelectedObjectCollection(listMOP);
                selectedItems = listMOP.SelectedItems;

                if (listMOP.SelectedIndex != -1)
                {
                    if (MessageBox.Show("Are you sure you want to delete the selected item?", "Notice", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        conn.Open();

                        string sqlStatement = "DELETE FROM choices WHERE choiceName = @choiceName AND choiceCategory = 'Mode of Procurement';";
                        MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                        comm.Parameters.AddWithValue("@choiceName", listMOP.SelectedItem);
                        comm.ExecuteNonQuery();

                        conn.Close();

                        for (int i = selectedItems.Count - 1; i >= 0; i--)
                            listMOP.Items.Remove(selectedItems[i]);

                        lblMsg.ForeColor = Color.ForestGreen;
                        lblMsg.Text = "Mode of Procurement removed.";
                        timerMsg.Enabled = true;
                    }
                }
            }
        }

        private void listSupplier_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                ListBox.SelectedObjectCollection selectedItems = new ListBox.SelectedObjectCollection(listSupplier);
                selectedItems = listSupplier.SelectedItems;

                if (listSupplier.SelectedIndex != -1)
                {
                    if (MessageBox.Show("Are you sure you want to delete the selected item?", "Notice", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        conn.Open();

                        string sqlStatement = "DELETE FROM supplierDetails WHERE supplierName = @suppName;";
                        MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                        comm.Parameters.AddWithValue("@suppName", listSupplier.SelectedItem);
                        comm.ExecuteNonQuery();

                        conn.Close();

                        for (int i = selectedItems.Count - 1; i >= 0; i--)
                            listSupplier.Items.Remove(selectedItems[i]);

                        lblMsg.ForeColor = Color.ForestGreen;
                        lblMsg.Text = "Supplier removed.";
                        timerMsg.Enabled = true;
                    }
                }
            }
        }

        private void listOfficer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                ListBox.SelectedObjectCollection selectedItems = new ListBox.SelectedObjectCollection(listOfficer);
                selectedItems = listOfficer.SelectedItems;

                if (listOfficer.SelectedIndex != -1)
                {
                    if (MessageBox.Show("Are you sure you want to delete the selected item?", "Notice", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        conn.Open();

                        string sqlStatement = "DELETE FROM choices WHERE choiceName = @choiceName AND choiceCategory = 'Officer';";
                        MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                        comm.Parameters.AddWithValue("@choiceName", listOfficer.SelectedItem);
                        comm.ExecuteNonQuery();

                        conn.Close();

                        for (int i = selectedItems.Count - 1; i >= 0; i--)
                            listOfficer.Items.Remove(selectedItems[i]);

                        lblMsg.ForeColor = Color.ForestGreen;
                        lblMsg.Text = "Officer name removed.";
                        timerMsg.Enabled = true;
                    }
                }
            }
        }

        private void listItemDescription_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                ListBox.SelectedObjectCollection selectedItems = new ListBox.SelectedObjectCollection(listItemDescription);
                selectedItems = listItemDescription.SelectedItems;

                if (listItemDescription.SelectedIndex != -1)
                {
                    if (MessageBox.Show("Are you sure you want to delete the selected item?", "Notice", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        conn.Open();

                        string sqlStatement = "DELETE FROM choices WHERE choiceName = @choiceName AND choiceCategory = 'Officer';";
                        MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                        comm.Parameters.AddWithValue("@choiceName", listItemDescription.SelectedItem);
                        comm.ExecuteNonQuery();

                        conn.Close();

                        for (int i = selectedItems.Count - 1; i >= 0; i--)
                            listItemDescription.Items.Remove(selectedItems[i]);

                        lblMsg.ForeColor = Color.ForestGreen;
                        lblMsg.Text = "Item description removed.";
                        timerMsg.Enabled = true;
                    }
                }
            }
        }

        private void listUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMsg.ForeColor = Color.LightGreen;
            lblMsg.Text = "Press DELETE if you want to delete the selected item.";
            timerMsg.Enabled = true;
        }

        private void listItemCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMsg.ForeColor = Color.LightGreen;
            lblMsg.Text = "Press DELETE if you want to delete the selected item.";
            timerMsg.Enabled = true;

            txtItemCategory.Enabled = false;
            txtInitial.Enabled = false;
            conn.Open();

            string sqlStatement = "SELECT barcode FROM choices WHERE choiceName = @itemCategory;";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            cmd.Parameters.AddWithValue("@itemCategory", listItemCategory.SelectedItem.ToString());
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                txtInitial.Text = reader.GetString("barcode");

            reader.Close();

            conn.Close();
        }

        private void listSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMsg.ForeColor = Color.LightGreen;
            lblMsg.Text = "Press DELETE if you want to delete the selected item.";
            timerMsg.Enabled = true;

            if (listSupplier.SelectedIndex >= 0)
            {
                btnUpdateSupplier.Enabled = true;
                txtSupplier.Text = listSupplier.SelectedItem.ToString();
                txtSupplier.Enabled = false;
                txtSupplierAddress.Enabled = false;
                txtContactPerson.Enabled = false;
                txtContactNumber1.Enabled = false;
                txtContactNumber2.Enabled = false;

                conn.Open();

                string sqlStatement = "SELECT supplierAddress, contactPerson, contactNum1, contactNum2 FROM supplierDetails WHERE supplierName = @suppName;";
                MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                cmd.Parameters.AddWithValue("@suppName", txtSupplier.Text);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    txtSupplierAddress.Text = reader.GetString("supplierAddress");
                    txtContactPerson.Text = reader.GetString("contactPerson");
                    txtContactNumber1.Text = reader.GetString("contactNum1");
                    txtContactNumber2.Text = reader.GetString("contactNum2");
                }

                reader.Close();
                conn.Close();
            }
        }

        private void listDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMsg.ForeColor = Color.LightGreen;
            lblMsg.Text = "Press DELETE if you want to delete the selected item.";
            timerMsg.Enabled = true;
        }

        private void listMOP_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMsg.ForeColor = Color.LightGreen;
            lblMsg.Text = "Press DELETE if you want to delete the selected item.";
            timerMsg.Enabled = true;
        }

        private void listOfficer_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMsg.ForeColor = Color.LightGreen;
            lblMsg.Text = "Press DELETE if you want to delete the selected item.";
            timerMsg.Enabled = true;
        }

        private void listItemDescription_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMsg.ForeColor = Color.LightGreen;
            lblMsg.Text = "Press DELETE if you want to delete the selected item.";
            timerMsg.Enabled = true;

            if (listItemDescription.SelectedIndex >= 0)
            {
                txtItemDescription.Text = listItemDescription.SelectedItem.ToString();
                btnUpdateDescription.Enabled = true;
                txtItemDescription.Enabled = false;
                txtUnitCost.Enabled = false;

                conn.Open();

                string sqlStatement = "SELECT barcode FROM choices WHERE choiceName = @choiceName;";
                MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                cmd.Parameters.AddWithValue("@choiceName", listItemDescription.SelectedItem.ToString());
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                    txtUnitCost.Text = reader.GetString("barcode");

                reader.Close();
                conn.Close();
            }
        }

        private void txtUnit_TextChanged(object sender, EventArgs e)
        {
            txtUnit.BackColor = Color.White;
        }

        private void txtItemCategory_TextChanged(object sender, EventArgs e)
        {
            txtItemCategory.BackColor = Color.White;
        }

        private void txtDepartment_TextChanged(object sender, EventArgs e)
        {
            txtDepartment.BackColor = Color.White;
        }

        private void txtInitial_TextChanged(object sender, EventArgs e)
        {
            txtInitial.BackColor = Color.White;
        }

        private void txtMOP_TextChanged(object sender, EventArgs e)
        {
            txtMOP.BackColor = Color.White;
        }

        private void txtOfficer_TextChanged(object sender, EventArgs e)
        {
            txtOfficer.BackColor = Color.White;
        }

        private void txtSupplier_TextChanged(object sender, EventArgs e)
        {
            txtSupplier.BackColor = Color.White;
        }

        private void txtSupplierAddress_TextChanged(object sender, EventArgs e)
        {
            txtSupplierAddress.BackColor = Color.White;
        }

        private void txtContactPerson_TextChanged(object sender, EventArgs e)
        {
            txtContactPerson.BackColor = Color.White;
        }

        private void txtContactNumber1_TextChanged(object sender, EventArgs e)
        {
            txtContactNumber1.BackColor = Color.White;
        }

        private void txtContactNumber2_TextChanged(object sender, EventArgs e)
        {
            txtContactNumber2.BackColor = Color.White;
        }

        private void txtItemDescription_TextChanged(object sender, EventArgs e)
        {
            txtItemDescription.BackColor = Color.White;
        }

        private void txtUnitCost_TextChanged(object sender, EventArgs e)
        {
            txtUnit.BackColor = Color.White;
        }

        private void txtInitial_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
                base.OnKeyPress(e);
            }
        }

        private void txtItemCategory_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
                base.OnKeyPress(e);
            }
        }

        private void txtDepartment_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
                base.OnKeyPress(e);
            }
        }

        private void txtUnit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
                base.OnKeyPress(e);
            }
        }

        private void txtItemCategory_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtItemCategory);
        }

        private void txtDepartment_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtDepartment);
        }

        private void txtMOP_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtMOP);
        }

        private void txtSupplierAddress_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtSupplierAddress);
        }

        private void txtOfficer_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtOfficer);
        }

        private void txtContactPerson_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtContactPerson);
        }

        private void txtItemDescription_Leave(object sender, EventArgs e)
        {
            firstLetterToUpper(txtItemDescription);
        }

        private void txtContactNumber1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtContactNumber2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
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

        private void txtMayor_TextChanged(object sender, EventArgs e)
        {
            txtMayor.BackColor = Color.White;
        }

        private void txtViceMayor_TextChanged(object sender, EventArgs e)
        {
            txtViceMayor.BackColor = Color.White;
        }

        private void txtTreasurer_TextChanged(object sender, EventArgs e)
        {
            txtTreasurer.BackColor = Color.White;
        }

        private void btnAddUnit_Click(object sender, EventArgs e)
        {
            if (txtUnit.Text != "")
            {
                conn.Open();

                string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Unit' AND choiceName = @unit;";
                MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                comm.Parameters.AddWithValue("@unit", txtUnit.Text);
                MySqlDataReader reader = comm.ExecuteReader();

                int count = 0;
                while (reader.Read())
                    count++;

                reader.Close();

                if (count == 0)
                {
                    string sqlQuery = "INSERT INTO choices VALUES (@unit, 'Unit', NULL);";
                    MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                    cmd.Parameters.AddWithValue("@unit", txtUnit.Text);
                    cmd.ExecuteNonQuery();

                    listUnit.Items.Clear();
                    txtUnit.Text = "";
                    txtUnit.Focus();
                    showUnits();

                    logs = "Added a unit\n\tUnit Name: " + txtUnit.Text;
                    addToLogs();
                }

                else
                {
                    txtBoxError(txtUnit);
                    lblMsg.ForeColor = Color.LightSalmon;
                    lblMsg.Text = "Unit already exists.";
                    timerMsg.Enabled = true;
                }

                conn.Close();
            }

            else
            {
                txtBoxError(txtUnit);
                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "You must input a unit name.";
                timerMsg.Enabled = true;
            }
        }

        private void btnAddItemCategory_Click(object sender, EventArgs e)
        {
            if ((txtItemCategory.Text != "") && (txtInitial.Text != ""))
            {
                conn.Open();

                string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Item Category' AND choiceName = @itemCategory;";
                MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                comm.Parameters.AddWithValue("@itemCategory", txtItemCategory.Text);
                MySqlDataReader reader = comm.ExecuteReader();

                int count = 0;
                while (reader.Read())
                    count++;

                reader.Close();

                if (count == 0)
                {
                    string sqlCode = "SELECT barcode FROM choices WHERE choiceCategory = 'Item Category' AND barcode = @barcode";
                    MySqlCommand com = new MySqlCommand(sqlCode, conn);
                    com.Parameters.AddWithValue("@barcode", txtInitial.Text);
                    MySqlDataReader dr = com.ExecuteReader();

                    int n = 0;
                    while (dr.Read())
                        n++;

                    dr.Close();

                    if (n == 0)
                    {
                        string sqlQuery = "INSERT INTO choices VALUES (@itemCategory, 'Item Category', @barcode);";
                        MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                        cmd.Parameters.AddWithValue("@itemCategory", txtItemCategory.Text);
                        cmd.Parameters.AddWithValue("@barcode", txtInitial.Text);
                        cmd.ExecuteNonQuery();

                        listItemCategory.Items.Clear();
                        txtItemCategory.Text = "";
                        txtInitial.Text = "";
                        txtItemCategory.Focus();
                        showItemCategories();

                        logs = "Added an item category\n\tItem Category Name: " + txtItemCategory.Text + "\n\tBarcode Initial: " + txtInitial.Text;
                        addToLogs();
                    }

                    else
                    {
                        txtBoxError(txtInitial);
                        lblMsg.ForeColor = Color.LightSalmon;
                        lblMsg.Text = "Barcode initial already exists.";
                        timerMsg.Enabled = true;
                    }
                }

                else
                {
                    txtBoxError(txtItemCategory);
                    lblMsg.ForeColor = Color.LightSalmon;
                    lblMsg.Text = "Item category already exists.";
                    timerMsg.Enabled = true;
                }

                conn.Close();
            }

            else
            {
                txtBoxError(txtItemCategory);
                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "You must input a item category name.";
                timerMsg.Enabled = true;
            }
        }

        private void btnAddItemDescription_Click(object sender, EventArgs e)
        {
            if ((txtItemDescription.Text != "") && (txtUnitCost.Text != ""))
            {
                conn.Open();

                string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Item Description' AND choiceName = @description;";
                MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                comm.Parameters.AddWithValue("@description", txtItemDescription.Text);
                MySqlDataReader reader = comm.ExecuteReader();

                int count = 0;
                while (reader.Read())
                    count++;

                reader.Close();

                if (count == 0)
                {
                    string sqlQuery = "INSERT INTO choices VALUES (@description, 'Item Description', @unitCost);";
                    MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                    cmd.Parameters.AddWithValue("@description", txtItemDescription.Text);
                    cmd.Parameters.AddWithValue("@unitCost", txtUnitCost.Text);
                    cmd.ExecuteNonQuery();

                    listItemDescription.Items.Clear();
                    txtItemDescription.Text = "";
                    txtUnitCost.Text = "";
                    txtItemDescription.Focus();
                    showItemDescriptions();

                    logs = "Added an Item Description:\n\tItem Description: " + txtItemDescription.Text;
                    addToLogs();
                }

                else
                {
                    txtBoxError(txtItemDescription);
                    lblMsg.ForeColor = Color.LightSalmon;
                    lblMsg.Text = "Item description already exists.";
                    timerMsg.Enabled = true;
                }

                conn.Close();
            }

            else
            {

                if (txtUnitCost.Text == "")
                    txtBoxError(txtUnitCost);

                if (txtItemDescription.Text == "")
                    txtBoxError(txtItemDescription);

                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "Empty field(s) not allowed!";
                timerMsg.Enabled = true;
            }
        }

        private void btnAddDepartment_Click(object sender, EventArgs e)
        {
            if (txtDepartment.Text != "")
            {
                conn.Open();

                string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Department' AND choiceName = @department;";
                MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                comm.Parameters.AddWithValue("@department", txtDepartment.Text);
                MySqlDataReader reader = comm.ExecuteReader();

                int count = 0;
                while (reader.Read())
                    count++;

                reader.Close();

                if (count == 0)
                {
                    string sqlQuery = "INSERT INTO choices VALUES (@department, 'Department', 'NULL');";
                    MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                    cmd.Parameters.AddWithValue("@department", txtDepartment.Text);
                    cmd.ExecuteNonQuery();

                    logs = "Added a department\n\tDepartment Name: " + txtDepartment.Text;
                    addToLogs();

                    listDepartment.Items.Clear();
                    txtDepartment.Text = "";
                    txtDepartment.Focus();
                    showDepartments();
                }

                else
                {
                    txtBoxError(txtDepartment);
                    lblMsg.ForeColor = Color.LightSalmon;
                    lblMsg.Text = "Department exists.";
                    timerMsg.Enabled = true;
                }

                conn.Close();
            }

            else
            {
                txtBoxError(txtDepartment);
                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "You must input a department name.";
                timerMsg.Enabled = true;
            }
        }


        private void btnAddMOP_Click(object sender, EventArgs e)
        {
            if (txtMOP.Text != "")
            {
                conn.Open();

                string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Mode Of Procurement' AND choiceName = @MOP;";
                MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                comm.Parameters.AddWithValue("@MOP", txtMOP.Text);
                MySqlDataReader reader = comm.ExecuteReader();

                int count = 0;
                while (reader.Read())
                    count++;

                reader.Close();

                if (count == 0)
                {
                    string sqlQuery = "INSERT INTO choices VALUES (@MOP, 'Mode Of Procurement', 'NULL');";
                    MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                    cmd.Parameters.AddWithValue("@MOP", txtMOP.Text);
                    cmd.ExecuteNonQuery();

                    logs = "Added a Mode of Procurement\n\tMode Name: " + txtMOP.Text;
                    addToLogs();

                    listMOP.Items.Clear();
                    txtMOP.Text = "";
                    txtMOP.Focus();
                    showMOP();
                }

                else
                {
                    txtBoxError(txtMOP);
                    lblMsg.ForeColor = Color.LightSalmon;
                    lblMsg.Text = "Mode of Procurement exists.";
                    timerMsg.Enabled = true;
                }

                conn.Close();
            }

            else
            {
                txtBoxError(txtMOP);
                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "You must input a mode name.";
                timerMsg.Enabled = true;
            }
        }

        private void btnAddOfficer_Click(object sender, EventArgs e)
        {
            if (txtOfficer.Text != "")
            {
                conn.Open();

                string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Officer' AND choiceName = @officer;";
                MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                comm.Parameters.AddWithValue("@officer", txtOfficer.Text);
                MySqlDataReader reader = comm.ExecuteReader();

                int count = 0;
                while (reader.Read())
                    count++;

                reader.Close();

                if (count == 0)
                {
                    string sqlQuery = "INSERT INTO choices VALUES (@officer, 'Officer', 'NULL');";
                    MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                    cmd.Parameters.AddWithValue("@officer", txtOfficer.Text);
                    cmd.ExecuteNonQuery();

                    logs = "Added an officer name\n\tOfficer Name: " + txtOfficer.Text;
                    addToLogs();

                    listOfficer.Items.Clear();
                    txtOfficer.Text = "";
                    txtOfficer.Focus();
                    showOfficers();
                }

                else
                {
                    txtBoxError(txtOfficer);
                    lblMsg.ForeColor = Color.LightSalmon;
                    lblMsg.Text = "Officer name exists.";
                    timerMsg.Enabled = true;
                }

                conn.Close();
            }

            else
            {
                txtBoxError(txtOfficer);
                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "You must input an officer name.";
                timerMsg.Enabled = true;
            }
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            if ((txtSupplier.Text != "") && (txtSupplierAddress.Text != "") && (txtContactPerson.Text != ""))
            {
                if ((txtContactNumber1.Text != "") || (txtContactNumber2.Text != ""))
                {
                    conn.Open();

                    string sqlStatement = "SELECT supplierName FROM supplierDetails WHERE supplierName = @suppName;";
                    MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
                    comm.Parameters.AddWithValue("@suppName", txtSupplier.Text);
                    MySqlDataReader reader = comm.ExecuteReader();

                    int count = 0;
                    while (reader.Read())
                        count++;

                    reader.Close();

                    string contactNum1 = "", contactNum2 = "";

                    if (txtContactNumber1.Text == "")
                        contactNum1 = "Not available";

                    else
                        contactNum1 = txtContactNumber1.Text;

                    if (txtContactNumber2.Text == "")
                        contactNum2 = "Not available";

                    else
                        contactNum2 = txtContactNumber2.Text;

                    if (count == 0)
                    {
                        string sqlQuery = "INSERT INTO supplierDetails VALUES (@suppName, @suppAddress, @contactPerson, @contactNum1, @contactNum2);";
                        MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                        cmd.Parameters.AddWithValue("@suppName", txtSupplier.Text);
                        cmd.Parameters.AddWithValue("@suppAddress", txtSupplierAddress.Text);
                        cmd.Parameters.AddWithValue("@contactPerson", txtContactPerson.Text);
                        cmd.Parameters.AddWithValue("@contactNum1", contactNum1);
                        cmd.Parameters.AddWithValue("@contactNum2", contactNum2);
                        cmd.ExecuteNonQuery();

                        listSupplier.Items.Clear();
                        txtSupplier.Text = "";
                        txtSupplierAddress.Text = "";
                        txtContactPerson.Text = "";
                        txtContactNumber1.Text = "";
                        txtContactNumber2.Text = "";
                        txtSupplier.Focus();
                        showSuppliers();

                        logs = "Added a Supplier:\n\tSupplier Name: " + txtSupplier.Text;
                        addToLogs();
                    }

                    else
                    {
                        txtBoxError(txtSupplier);
                        lblMsg.ForeColor = Color.LightSalmon;
                        lblMsg.Text = "Supplier name already exists.";
                        timerMsg.Enabled = true;
                    }

                    conn.Close();
                }

                else
                {
                    txtBoxError(txtContactNumber1);
                    lblMsg.ForeColor = Color.LightSalmon;
                    lblMsg.Text = "You must input atleast one(1) contact number.";
                    timerMsg.Enabled = true;
                }
            }

            else
            {
                if (txtContactPerson.Text == "")
                    txtBoxError(txtContactPerson);

                if (txtSupplierAddress.Text == "")
                    txtBoxError(txtSupplierAddress);

                if (txtSupplier.Text == "")
                    txtBoxError(txtSupplier);

                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "Empty field(s) not allowed!";
                timerMsg.Enabled = true;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            btnUpdateSupplier.Enabled = false;
            btnAddSupplier.Enabled = false;
            btnSaveSupplier.Enabled = true;
            txtSupplierAddress.Enabled = true;
            txtContactPerson.Enabled = true;
            txtContactNumber1.Enabled = true;
            txtContactNumber2.Enabled = true;
            listSupplier.Enabled = false;
            txtSupplierAddress.Focus();
        }

        private void btnUpdateDescription_Click(object sender, EventArgs e)
        {
            btnSaveDescription.Enabled = true;
            btnUpdateDescription.Enabled = false;
            btnAddItemDescription.Enabled = false;
            txtUnitCost.Enabled = true;
            listItemDescription.Enabled = false;
            txtUnitCost.Focus();
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if ((txtSupplier.Text != "") && (txtSupplierAddress.Text != "") && (txtContactPerson.Text != ""))
            {
                if ((txtContactNumber1.Text != "") || (txtContactNumber2.Text != ""))
                {
                    string contactNum1 = "", contactNum2 = "";

                    if (txtContactNumber1.Text == "")
                        contactNum1 = "Not available";

                    else
                        contactNum1 = txtContactNumber1.Text;

                    if (txtContactNumber2.Text == "")
                        contactNum2 = "Not available";

                    else
                        contactNum2 = txtContactNumber2.Text;

                    conn.Open();

                    string sqlStatement = "UPDATE supplierDetails SET supplierAddress = @suppAddress, contactPerson = @contactPerson, contactNum1 = @contactNum1, contactNum2 = @contactNum2 WHERE supplierName = @suppName;";
                    MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                    cmd.Parameters.AddWithValue("@suppName", txtSupplier.Text);
                    cmd.Parameters.AddWithValue("@suppAddress", txtSupplierAddress.Text);
                    cmd.Parameters.AddWithValue("@contactPerson", txtContactPerson.Text);
                    cmd.Parameters.AddWithValue("@contactNum1", contactNum1);
                    cmd.Parameters.AddWithValue("@contactNum2", contactNum2);
                    cmd.ExecuteNonQuery();

                    listSupplier.Items.Clear();
                    txtSupplier.Text = "";
                    txtSupplierAddress.Text = "";
                    txtContactPerson.Text = "";
                    txtContactNumber1.Text = "";
                    txtContactNumber2.Text = "";
                    txtSupplier.Focus();
                    btnSaveSupplier.Enabled = false;
                    btnAddSupplier.Enabled = true;
                    showSuppliers();

                    lblMsg.ForeColor = Color.Green;
                    lblMsg.Text = "Supplier information updated.";
                    timerMsg.Enabled = true;

                    conn.Close();
                }

                else
                {
                    txtBoxError(txtContactNumber1);
                    lblMsg.ForeColor = Color.LightSalmon;
                    lblMsg.Text = "You must input atleast one(1) contact number.";
                    timerMsg.Enabled = true;
                }
            }

            else
            {
                if (txtContactPerson.Text == "")
                    txtBoxError(txtContactPerson);

                if (txtSupplierAddress.Text == "")
                    txtBoxError(txtSupplierAddress);

                if (txtSupplier.Text == "")
                    txtBoxError(txtSupplier);

                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "Empty field(s) not allowed!";
                timerMsg.Enabled = true;
            }
        }

        private void btnSaveDescription_Click(object sender, EventArgs e)
        {
            if (txtUnitCost.Text != "")
            {
                conn.Open();
                string sqlStatement = "UPDATE choices SET barcode = @unitCost WHERE choiceName = @choiceName;";
                MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                cmd.Parameters.AddWithValue("@unitCost", txtUnitCost.Text);
                cmd.Parameters.AddWithValue("@choiceName", txtItemDescription.Text);
                cmd.ExecuteNonQuery();

                lblMsg.ForeColor = Color.LightGreen;
                lblMsg.Text = "Item information updated.";
                timerMsg.Enabled = true;

                listItemDescription.Items.Clear();
                txtItemDescription.Text = "";
                txtUnitCost.Text = "";
                txtItemDescription.Enabled = true;
                txtUnitCost.Enabled = true;
                btnUpdateDescription.Enabled = false;
                btnSaveDescription.Enabled = false;
                btnAddItemDescription.Enabled = true;
                listItemDescription.Enabled = true;
                showItemDescriptions();
                txtItemDescription.Focus();

                conn.Close();
            }

            else
            {
                lblMsg.ForeColor = Color.LightSalmon;
                lblMsg.Text = "Empty field(s) not allowed!";
                timerMsg.Enabled = true;
            }
        }

        private void btnEdit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            btnSave.Enabled = true;
            txtMayor.Enabled = true;
            txtViceMayor.Enabled = true;
            txtTreasurer.Enabled = true;
            txtMayor.Focus();
        }

        private void txtUnit_Enter(object sender, EventArgs e)
        {
            listMOP.SelectedIndex = -1;
            listSupplier.SelectedIndex = -1;
            listUnit.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void txtDepartment_Enter(object sender, EventArgs e)
        {
            listMOP.SelectedIndex = -1;
            listSupplier.SelectedIndex = -1;
            listUnit.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void txtOfficer_Enter(object sender, EventArgs e)
        {
            listMOP.SelectedIndex = -1;
            listSupplier.SelectedIndex = -1;
            listUnit.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void txtItemDescription_Enter(object sender, EventArgs e)
        {
            listMOP.SelectedIndex = -1;
            listSupplier.SelectedIndex = -1;
            listUnit.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void txtItemCategory_Enter(object sender, EventArgs e)
        {
            listMOP.SelectedIndex = -1;
            listSupplier.SelectedIndex = -1;
            listUnit.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void txtInitial_Enter(object sender, EventArgs e)
        {
            listMOP.SelectedIndex = -1;
            listSupplier.SelectedIndex = -1;
            listUnit.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void txtMOP_Enter(object sender, EventArgs e)
        {
            listMOP.SelectedIndex = -1;
            listSupplier.SelectedIndex = -1;
            listUnit.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void txtSupplier_Enter(object sender, EventArgs e)
        {
            listMOP.SelectedIndex = -1;
            listSupplier.SelectedIndex = -1;
            listUnit.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void txtSupplierAddress_Enter(object sender, EventArgs e)
        {
            listMOP.SelectedIndex = -1;
            listSupplier.SelectedIndex = -1;
            listUnit.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void txtContactPerson_Enter(object sender, EventArgs e)
        {
            listMOP.SelectedIndex = -1;
            listSupplier.SelectedIndex = -1;
            listUnit.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void txtContactNumber1_Enter(object sender, EventArgs e)
        {
            listMOP.SelectedIndex = -1;
            listSupplier.SelectedIndex = -1;
            listUnit.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void txtContactNumber2_Enter(object sender, EventArgs e)
        {
            listMOP.SelectedIndex = -1;
            listSupplier.SelectedIndex = -1;
            listUnit.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void txtContactNumber3_Enter(object sender, EventArgs e)
        {
            listMOP.SelectedIndex = -1;
            listSupplier.SelectedIndex = -1;
            listUnit.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void listUnit_Enter(object sender, EventArgs e)
        {
            listMOP.SelectedIndex = -1;
            listSupplier.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void listDepartment_Enter(object sender, EventArgs e)
        {
            listMOP.SelectedIndex = -1;
            listSupplier.SelectedIndex = -1;
            listUnit.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void listItemCategory_Enter(object sender, EventArgs e)
        {
            listMOP.SelectedIndex = -1;
            listSupplier.SelectedIndex = -1;
            listUnit.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void listMOP_Enter(object sender, EventArgs e)
        {
            listSupplier.SelectedIndex = -1;
            listUnit.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void listSupplier_Enter(object sender, EventArgs e)
        {
            listMOP.SelectedIndex = -1;
            listUnit.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void listOfficer_Enter(object sender, EventArgs e)
        {
            listUnit.SelectedIndex = -1;
            listMOP.SelectedIndex = -1;
            listSupplier.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listItemDescription.SelectedIndex = -1;
        }

        private void listItemDescription_Enter(object sender, EventArgs e)
        {
            listUnit.SelectedIndex = -1;
            listMOP.SelectedIndex = -1;
            listSupplier.SelectedIndex = -1;
            listItemCategory.SelectedIndex = -1;
            listDepartment.SelectedIndex = -1;
            listOfficer.SelectedIndex = -1;
        }

        private void btnSave_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if ((txtMayor.Text != "") && (txtViceMayor.Text != "") && (txtTreasurer.Text != ""))
            {
                conn.Open();

                string sqlStatement = "SELECT * FROM officerDetails;";
                MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                int count = 0;
                while (reader.Read())
                    count++;

                reader.Close();

                if (count == 0)
                {
                    string sqlQuery6 = "INSERT INTO officerDetails VALUES (@name, @title);";
                    MySqlCommand comm6 = new MySqlCommand(sqlQuery6, conn);
                    comm6.Parameters.AddWithValue("@name", txtMayor.Text);
                    comm6.Parameters.AddWithValue("@title", lblMayor.Text);
                    comm6.ExecuteNonQuery();

                    string sqlQuery7 = "INSERT INTO officerDetails VALUES (@name, @title);";
                    MySqlCommand comm7 = new MySqlCommand(sqlQuery7, conn);
                    comm7.Parameters.AddWithValue("@name", txtViceMayor.Text);
                    comm7.Parameters.AddWithValue("@title", lblViceMayor.Text);
                    comm7.ExecuteNonQuery();

                    string sqlQuery8 = "INSERT INTO officerDetails VALUES (@name, @title);";
                    MySqlCommand comm8 = new MySqlCommand(sqlQuery8, conn);
                    comm8.Parameters.AddWithValue("@name", txtTreasurer.Text);
                    comm8.Parameters.AddWithValue("@title", lblTreasurer.Text);
                    comm8.ExecuteNonQuery();

                    btnSave.Enabled = false;
                    btnEdit.Enabled = true;
                    txtMayor.Enabled = false;
                    txtViceMayor.Enabled = false;
                    txtTreasurer.Enabled = false;
                    txtUnit.Focus();

                    lblMsg.ForeColor = Color.ForestGreen;
                    lblMsg.Text = "Information saved.";
                    timerMsg.Enabled = true;
                }

                else
                {
                    string sqlQuery6 = "UPDATE officerDetails SET name = @name WHERE title = @title;";
                    MySqlCommand comm6 = new MySqlCommand(sqlQuery6, conn);
                    comm6.Parameters.AddWithValue("@name", txtMayor.Text);
                    comm6.Parameters.AddWithValue("@title", lblMayor.Text);
                    comm6.ExecuteNonQuery();

                    string sqlQuery7 = "UPDATE officerDetails SET name = @name WHERE title = @title;";
                    MySqlCommand comm7 = new MySqlCommand(sqlQuery7, conn);
                    comm7.Parameters.AddWithValue("@name", txtViceMayor.Text);
                    comm7.Parameters.AddWithValue("@title", lblViceMayor.Text);
                    comm7.ExecuteNonQuery();

                    string sqlQuery8 = "UPDATE officerDetails SET name = @name WHERE title = @title;";
                    MySqlCommand comm8 = new MySqlCommand(sqlQuery8, conn);
                    comm8.Parameters.AddWithValue("@name", txtTreasurer.Text);
                    comm8.Parameters.AddWithValue("@title", lblTreasurer.Text);
                    comm8.ExecuteNonQuery();

                    btnSave.Enabled = false;
                    btnEdit.Enabled = true;
                    txtMayor.Enabled = false;
                    txtViceMayor.Enabled = false;
                    txtTreasurer.Enabled = false;
                    txtUnit.Focus();

                    lblMsg.ForeColor = Color.ForestGreen;
                    lblMsg.Text = "Information saved.";
                    timerMsg.Enabled = true;
                }

                conn.Close();
            }

            else
            {
                if (txtTreasurer.Text == "")
                    txtBoxError(txtTreasurer);

                if (txtViceMayor.Text == "")
                    txtBoxError(txtViceMayor);

                if (txtMayor.Text == "")
                    txtBoxError(txtMayor);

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

        private void firstLetterToUpper(TextBox txtBox)
        {
            if (txtBox.Text != "")
            {
                CultureInfo cultureInfo = System.Threading.Thread.CurrentThread.CurrentCulture;
                TextInfo textInfo = cultureInfo.TextInfo;
                txtBox.Text = textInfo.ToTitleCase(txtBox.Text);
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
            cbo.Text = "";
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

        private void showUnits()
        {
            string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Unit';";
            MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = comm.ExecuteReader();

            while (reader.Read())
                listUnit.Items.Add(reader.GetString("choiceName"));

            reader.Close();
        }

        private void showItemCategories()
        {
            string sqlStatement = "SELECT choiceName, barcode FROM choices WHERE choiceCategory = 'Item Category';";
            MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = comm.ExecuteReader();

            while (reader.Read())
                listItemCategory.Items.Add(reader.GetString("choiceName"));

            reader.Close();
        }

        private void showDepartments()
        {
            string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Department';";
            MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = comm.ExecuteReader();

            while (reader.Read())
                listDepartment.Items.Add(reader.GetString("choiceName"));

            reader.Close();
        }

        private void showOfficers()
        {
            string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Officer';";
            MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = comm.ExecuteReader();

            while (reader.Read())
                listOfficer.Items.Add(reader.GetString("choiceName"));

            reader.Close();
        }

        private void showMOP()
        {
            string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Mode of Procurement';";
            MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = comm.ExecuteReader();

            while (reader.Read())
                listMOP.Items.Add(reader.GetString("choiceName"));

            reader.Close();
        }

        private void showSuppliers()
        {
            string sqlStatement = "SELECT supplierName FROM supplierDetails;";
            MySqlCommand comm = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = comm.ExecuteReader();

            while (reader.Read())
                listSupplier.Items.Add(reader.GetString("supplierName"));

            reader.Close();
        }

        private void showItemDescriptions()
        {
            string sqlStatement = "SELECT choiceName FROM choices WHERE choiceCategory = 'Item Description';";
            MySqlCommand cmd = new MySqlCommand(sqlStatement, conn);
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                listItemDescription.Items.Add(reader.GetString("choiceName"));

            reader.Close();
        }
    }
}
