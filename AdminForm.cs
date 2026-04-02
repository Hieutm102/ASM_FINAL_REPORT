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

    public partial class AdminForm : Form
    {
        
        string connectionString = "Data Source=HIEUTM\\SQLEXPRESS;Initial Catalog=TheAwesomeStoreDB;Integrated Security=True;TrustServerCertificate=True;";
        Form previousForm;
        public AdminForm(Form previousForm)
        {
         InitializeComponent();
            cbAuthority.Items.Add("Admin");
            cbAuthority.Items.Add("Sales");
            cbAuthority.Items.Add("Warehouse");
            this.StartPosition = FormStartPosition.CenterScreen;
            this.previousForm = previousForm;
        }
        
        private void AdminForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtID.Text = row.Cells[0].Value.ToString();
                txtCode.Text = row.Cells[1].Value.ToString();
                txtName.Text = row.Cells[2].Value.ToString();
                txtPosition.Text = row.Cells[3].Value.ToString();
                cbAuthority.Text = row.Cells[4].Value.ToString();
                txtUsername.Text = row.Cells[5].Value.ToString();
                txtPassword.Text = row.Cells[6].Value.ToString();
                cbFirstLogin.Text = row.Cells[7].Value.ToString();
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
        public void LoadData()
        {
            using (SqlConnection conn = Connection.GetConnection())
            {
                string query = "SELECT * FROM Employee";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Connection.GetConnection())
            {
                conn.Open();
                string checkQuery = "SELECT COUNT(*) FROM Employee WHERE Username = @Username";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@Username", txtUsername.Text);

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Username already exists!", "Warning");
                    return;
                }
                string checkCode = "SELECT COUNT(*) FROM Employee WHERE EmployeeCode = @Code";
                SqlCommand cmdCode = new SqlCommand(checkCode, conn);
                cmdCode.Parameters.AddWithValue("@Code", txtCode.Text);

                int codeExists = (int)cmdCode.ExecuteScalar();
                if (codeExists > 0)
                {
                    MessageBox.Show("Employee Code already exists!");
                    return;
                }
                string query = @"INSERT INTO Employee 
        (EmployeeCode, FullName, Position, Authority, Username, Password, IsFirstLogin)
        VALUES (@Code, @Name, @Position, @Authority, @Username, @Password, @FirstLogin)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Code", txtCode.Text);
                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Position", txtPosition.Text);
                cmd.Parameters.AddWithValue("@Authority", cbAuthority.Text);
                cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
                cmd.Parameters.AddWithValue("@FirstLogin", cbFirstLogin.Checked);

                if (string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    MessageBox.Show("Username cannot be empty");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCode.Text))
                {
                    MessageBox.Show("Employee Code cannot be empty");
                    return;
                }
                cmd.ExecuteNonQuery();
                MessageBox.Show("Add successful!");
                LoadData();
                btnClear.PerformClick();
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Connection.GetConnection())
            {
                conn.Open();

                int employeeId = int.Parse(txtID.Text);

                string deleteInvoiceDetail = @"
            DELETE FROM InvoiceDetail 
            WHERE InvoiceID IN 
            (SELECT InvoiceID FROM Invoice WHERE EmployeeID = @ID)";
                SqlCommand cmd1 = new SqlCommand(deleteInvoiceDetail, conn);
                cmd1.Parameters.AddWithValue("@ID", employeeId);
                cmd1.ExecuteNonQuery();

                string deleteInvoice = "DELETE FROM Invoice WHERE EmployeeID = @ID";
                SqlCommand cmd2 = new SqlCommand(deleteInvoice, conn);
                cmd2.Parameters.AddWithValue("@ID", employeeId);
                cmd2.ExecuteNonQuery();

                string deleteStock = "DELETE FROM StockTransaction WHERE EmployeeID = @ID";
                SqlCommand cmd3 = new SqlCommand(deleteStock, conn);
                cmd3.Parameters.AddWithValue("@ID", employeeId);
                cmd3.ExecuteNonQuery();

                string deleteEmp = "DELETE FROM Employee WHERE EmployeeID = @ID";
                SqlCommand cmd4 = new SqlCommand(deleteEmp, conn);
                cmd4.Parameters.AddWithValue("@ID", employeeId);
                cmd4.ExecuteNonQuery();

                MessageBox.Show("Delete successful!");
                LoadData();
            }
        }

        private void btUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Connection.GetConnection())
            {
                string query = @"UPDATE Employee SET 
        FullName=@Name,
        Position=@Position,
        Authority=@Authority,
        Username=@Username,
        Password=@Password,
        IsFirstLogin=@FirstLogin
        WHERE EmployeeCode=@Code";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Code", txtCode.Text);
                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Position", txtPosition.Text);
                cmd.Parameters.AddWithValue("@Authority", cbAuthority.Text);
                cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
                cmd.Parameters.AddWithValue("@FirstLogin", cbFirstLogin.Checked);

                conn.Open();
                cmd.ExecuteNonQuery();

                LoadData();

            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = Connection.GetConnection())
                {
                    // Improved the query so it searches by Name, Username, AND Employee Code
                    string query = @"SELECT * FROM Employee 
                             WHERE FullName LIKE @keyword 
                             OR Username LIKE @keyword
                             OR EmployeeCode LIKE @keyword";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    // FIX: Changed txtName.Text to your search box (e.g., txtSearch.Text)
                    // If your search box has a different name, change 'txtSearch' below to match it!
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

        private void btnClose_Click(object sender, EventArgs e)
        {
             Application.Exit();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtID.Text = "";
            txtCode.Text = "";
            txtName.Text = "";
            txtPosition.Text = "";
            cbAuthority.SelectedIndex = 0;
            txtUsername.Text = "";
            txtPassword.Text = "";
            cbFirstLogin.Text = "";
            lbId.Focus();
        }

        private void cbAuthority_SelectedIndexChanged(object sender, EventArgs e)
        {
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
