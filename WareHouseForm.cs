using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lecture_10._2
{
    public partial class WareHouseForm : Form
    {
        Form previousForm;
        readonly string connectionString =
            "Data Source=.;Initial Catalog=TheAwesomeStoreDB;Integrated Security=True;TrustServerCertificate=True";
        

        public WareHouseForm(Form previousForm)
        {
            InitializeComponent();
            this.previousForm = previousForm;
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Warehouse Code cannot be blank.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCode.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Warehouse Name cannot be blank.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Address cannot be blank.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAddress.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Phone cannot be blank.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return false;
            }
            return true;
        }
        private void LoadWarehouse()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                
                string query = "SELECT * FROM Warehouse";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
        private void WareHouseForm_Load(object sender, EventArgs e)
        {
            LoadWarehouse();

            if (previousForm == null)
                btnReturn.Visible = false;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO Warehouse
                (WarehouseCode, WarehouseName, Address, Phone, IsActive)
                VALUES (@Code, @Name, @Address, @Phone, @IsActive)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Code", txtCode.Text);
                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@IsActive", cbIsActive.Checked);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Add success!");
                    LoadWarehouse();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }   
            
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Please select a warehouse from the table to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInput()) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Warehouse SET
                WarehouseCode=@Code,
                WarehouseName=@Name,
                Address=@Address,
                Phone=@Phone,
                IsActive=@IsActive
                WHERE WarehouseID=@ID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", txtID.Text);
                cmd.Parameters.AddWithValue("@Code", txtCode.Text);
                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                cmd.Parameters.AddWithValue("@IsActive", cbIsActive.Checked);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Update success!");
                LoadWarehouse();
            }
        }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtID.Clear();
            txtCode.Clear();
            txtName.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
            cbIsActive.Checked = true;
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Please select a warehouse from the table to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Delete this warehouse?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "DELETE FROM Warehouse WHERE WarehouseID=@ID";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@ID", txtID.Text);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();

                        MessageBox.Show("Delete success!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadWarehouse();
                        ClearForm();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cannot delete this warehouse because it is linked to other records (e.g., Stock Transactions).\n\nDetails: " + ex.Message,
                        "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (previousForm != null)
            {
                previousForm.Show();
                this.Close();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int row = e.RowIndex;
            if (row >= 0)
            {
                txtID.Text = dataGridView1.Rows[row].Cells["WarehouseID"].Value.ToString();
                txtCode.Text = dataGridView1.Rows[row].Cells["WarehouseCode"].Value.ToString();
                txtName.Text = dataGridView1.Rows[row].Cells["WarehouseName"].Value.ToString();
                txtAddress.Text = dataGridView1.Rows[row].Cells["Address"].Value.ToString();
                txtPhone.Text = dataGridView1.Rows[row].Cells["Phone"].Value.ToString();
                cbIsActive.Checked = Convert.ToBoolean(dataGridView1.Rows[row].Cells["IsActive"].Value);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT * FROM Warehouse 
                             WHERE WarehouseCode LIKE @keyword 
                             OR WarehouseName LIKE @keyword 
                             OR Address LIKE @keyword 
                             OR Phone LIKE @keyword";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@keyword", "%" + txtSearch.Text + "%");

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
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            btnSearch.PerformClick();
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            StockTransactionForm stockTransactionForm = new StockTransactionForm(this);
            this.Hide();
            stockTransactionForm.Show();
        }
    }
}
