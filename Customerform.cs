using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Runtime.CompilerServices.RuntimeHelpers;



namespace lecture_10._2
{
    public partial class Customerform : Form
    {
        string connectionString = "Data Source=HIEUTM\\SQLEXPRESS;Initial Catalog=TheAwesomeStoreDB;Integrated Security=True;TrustServerCertificate=True;";
        Form previousForm;

        public Customerform(Form previousForm)
        {
            InitializeComponent();
            this.Load += Customerform_Load;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.previousForm = previousForm;
        }

        public void LoadData()
        {
            try
            {
                using (SqlConnection conn = Connection.GetConnection())
                {
                    string query = "SELECT * FROM Customer";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load customer data.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Customerform_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                    txtID.Text = row.Cells[0].Value.ToString();
                    txtCode.Text = row.Cells[1].Value.ToString();
                    txtName.Text = row.Cells[2].Value.ToString();
                    txtPhone.Text = row.Cells[3].Value.ToString();
                    txtAddress.Text = row.Cells[4].Value.ToString();
                }
                catch
                {
                  
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Customer Code cannot be blank.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCode.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Customer Name cannot be blank.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Phone number cannot be blank.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Address cannot be blank.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAddress.Focus();
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                using (SqlConnection conn = Connection.GetConnection())
                {
                    conn.Open();

                    string check = "SELECT COUNT(*) FROM Customer WHERE CustomerCode = @Code";
                    SqlCommand checkCmd = new SqlCommand(check, conn);
                    checkCmd.Parameters.AddWithValue("@Code", txtCode.Text);

                    int exists = (int)checkCmd.ExecuteScalar();
                    if (exists > 0)
                    {
                        MessageBox.Show("Customer Code already exists!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string query = @"INSERT INTO Customer
                                    (CustomerCode, CustomerName, Phone, Address)
                                    VALUES (@Code, @Name, @Phone, @Address)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Code", txtCode.Text);
                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Customer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    btnClear.PerformClick(); // Clears form after successful add
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while adding the customer.\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Please select a customer from the table to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput()) return;

            try
            {
                using (SqlConnection conn = Connection.GetConnection())
                {
                    string query = @"UPDATE Customer SET
                                    CustomerName=@Name,
                                    Phone=@Phone,
                                    Address=@Address
                                    WHERE CustomerCode=@Code";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Code", txtCode.Text);
                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Customer updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while updating the customer.\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Please select a customer from the table to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this customer? This will also delete all of their invoices.", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = Connection.GetConnection())
                    {
                        conn.Open();

                        int customerId = int.Parse(txtID.Text);

                        string deleteDetail = @"
                                DELETE FROM InvoiceDetail
                                WHERE InvoiceID IN
                                (SELECT InvoiceID FROM Invoice WHERE CustomerID = @ID)";
                        SqlCommand cmd1 = new SqlCommand(deleteDetail, conn);
                        cmd1.Parameters.AddWithValue("@ID", customerId);
                        cmd1.ExecuteNonQuery();

                        string deleteInvoice = "DELETE FROM Invoice WHERE CustomerID = @ID";
                        SqlCommand cmd2 = new SqlCommand(deleteInvoice, conn);
                        cmd2.Parameters.AddWithValue("@ID", customerId);
                        cmd2.ExecuteNonQuery();

                        string deleteCustomer = "DELETE FROM Customer WHERE CustomerID = @ID";
                        SqlCommand cmd3 = new SqlCommand(deleteCustomer, conn);
                        cmd3.Parameters.AddWithValue("@ID", customerId);
                        cmd3.ExecuteNonQuery();

                        MessageBox.Show("Customer deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        btnClear.PerformClick();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while deleting the customer.\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = Connection.GetConnection())
                {
                    string query = @"SELECT * FROM Customer
                                     WHERE CustomerName LIKE @keyword
                                     OR Phone LIKE @keyword
                                     OR CustomerCode LIKE @keyword";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    // Assuming your search text box is named txtSearch
                    cmd.Parameters.AddWithValue("@keyword", "%" + txtSearch.Text + "%");

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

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

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtID.Text = "";
            txtCode.Text = "";
            txtName.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
            if (txtSearch != null) txtSearch.Text = "";
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (previousForm != null)
            {
                previousForm.Show();
                this.Close();
            }
        }
    }
}