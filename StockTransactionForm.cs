using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace lecture_10._2
{
    public partial class StockTransactionForm : Form
    {
        readonly string connectionString =
            "Data Source=.;Initial Catalog=TheAwesomeStoreDB;Integrated Security=True;TrustServerCertificate=True";

        Form previousForm;

        public StockTransactionForm(Form prev)
        {
            InitializeComponent();
            previousForm = prev;
            this.StartPosition = FormStartPosition.CenterScreen;

        }
        private void StockTransactionForm_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadComboBox();
            ClearForm();
            if (previousForm == null)
                btnReturn.Visible = false;
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT 
                            st.TransactionID,
                            p.ProductName,
                            e.FullName AS EmployeeName,
                            w.WarehouseName,
                            st.TransactionType,
                            st.Quantity,
                            st.TransactionDate,
                            st.Note
                        FROM StockTransaction st
                        JOIN Product p ON st.ProductID = p.ProductID
                        JOIN Employee e ON st.EmployeeID = e.EmployeeID
                        JOIN Warehouse w ON st.WarehouseID = w.WarehouseID
                    ";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load transactions.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboBox()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Product
                    SqlDataAdapter daProduct = new SqlDataAdapter("SELECT ProductID, ProductName FROM Product", conn);
                    DataTable dtProduct = new DataTable();
                    daProduct.Fill(dtProduct);
                    cbProduct.DataSource = dtProduct;
                    cbProduct.DisplayMember = "ProductName";
                    cbProduct.ValueMember = "ProductID";

                    // Warehouse
                    SqlDataAdapter daWH = new SqlDataAdapter("SELECT WarehouseID, WarehouseName FROM Warehouse", conn);
                    DataTable dtWH = new DataTable();
                    daWH.Fill(dtWH);
                    cbWareHouse.DataSource = dtWH;
                    cbWareHouse.DisplayMember = "WarehouseName";
                    cbWareHouse.ValueMember = "WarehouseID";

                    // Employee
                    SqlDataAdapter daEmp = new SqlDataAdapter("SELECT EmployeeID, FullName FROM Employee", conn);
                    DataTable dtEmp = new DataTable();
                    daEmp.Fill(dtEmp);
                    cbEmployee.DataSource = dtEmp;
                    cbEmployee.DisplayMember = "FullName";
                    cbEmployee.ValueMember = "EmployeeID";

                    conn.Close();
                }

                // Type
                cbType.Items.Clear(); // Prevent duplicates on reload
                cbType.Items.Add("Import");
                cbType.Items.Add("Export");
                cbType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load dropdown data.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool ValidateInput(out int quantity)
        {
            quantity = 0;

            // 1. Check if quantity is empty or not a number
            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a valid positive number for Quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return false;
            }

            // 2. Check if dropdowns have selected values
            if (cbProduct.SelectedValue == null || cbEmployee.SelectedValue == null || cbWareHouse.SelectedValue == null)
            {
                MessageBox.Show("Please ensure a Product, Employee, and Warehouse are selected.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out int quantity)) return;

            int productId = Convert.ToInt32(cbProduct.SelectedValue);
            string type = cbType.Text;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    if (type == "Export")
                    {
                        SqlCommand checkCmd = new SqlCommand(
                            "SELECT InventoryQuantity FROM Product WHERE ProductID=@id", conn);
                        checkCmd.Parameters.AddWithValue("@id", productId);

                        object result = checkCmd.ExecuteScalar();
                        int currentStock = result != DBNull.Value ? Convert.ToInt32(result) : 0;

                        if (quantity > currentStock)
                        {
                            MessageBox.Show($"Not enough stock! Current stock is {currentStock}.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string insertQuery = @"
                        INSERT INTO StockTransaction
                        (ProductID, EmployeeID, WarehouseID, TransactionType, Quantity, Note)
                        VALUES (@p, @e, @w, @type, @q, @note)
                    ";

                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@p", productId);
                    insertCmd.Parameters.AddWithValue("@e", cbEmployee.SelectedValue);
                    insertCmd.Parameters.AddWithValue("@w", cbWareHouse.SelectedValue);
                    insertCmd.Parameters.AddWithValue("@type", type);
                    insertCmd.Parameters.AddWithValue("@q", quantity);
                    insertCmd.Parameters.AddWithValue("@note", txtNote.Text);

                    insertCmd.ExecuteNonQuery();

                    string updateQuery = type == "Import"
                        ? "UPDATE Product SET InventoryQuantity += @q WHERE ProductID=@id"
                        : "UPDATE Product SET InventoryQuantity -= @q WHERE ProductID=@id";

                    SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                    updateCmd.Parameters.AddWithValue("@q", quantity);
                    updateCmd.Parameters.AddWithValue("@id", productId);
                    updateCmd.ExecuteNonQuery();

                    conn.Close();

                    MessageBox.Show("Transaction saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while saving the transaction.\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            cbEmployee.SelectedIndex = -1;
            cbProduct.SelectedIndex = -1;
            cbWareHouse.SelectedIndex = -1;
            cbType.SelectedIndex = -1;
            txtSearch.Text = "";
            txtQuantity.Text = "1";
            txtNote.Text = "";
            
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT 
                            st.TransactionID,
                            p.ProductName,
                            e.FullName AS EmployeeName,
                            w.WarehouseName,
                            st.TransactionType,
                            st.Quantity,
                            st.TransactionDate,
                            st.Note
                        FROM StockTransaction st
                        JOIN Product p ON st.ProductID = p.ProductID
                        JOIN Employee e ON st.EmployeeID = e.EmployeeID
                        JOIN Warehouse w ON st.WarehouseID = w.WarehouseID
                        WHERE p.ProductName LIKE @key
                           OR w.WarehouseName LIKE @key
                           OR st.TransactionType LIKE @key
                    ";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@key", "%" + txtSearch.Text + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (previousForm != null)
            {
                previousForm.Show();
                this.Close();
            }
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                    txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                    txtNote.Text = row.Cells["Note"].Value.ToString();

                    cbType.Text = row.Cells["TransactionType"].Value.ToString();
                    cbProduct.Text = row.Cells["ProductName"].Value.ToString();
                    cbEmployee.Text = row.Cells["EmployeeName"].Value.ToString();
                    cbWareHouse.Text = row.Cells["WarehouseName"].Value.ToString();
                }
                catch
                {
                    
                }
            }
        }
    }
    }
