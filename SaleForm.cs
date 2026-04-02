using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace lecture_10._2
{
    public partial class Saleform : Form
    {
        string connectionString = "Data Source=.;Initial Catalog=TheAwesomeStoreDB;Integrated Security=True;TrustServerCertificate=True";
        Form previousForm;
        public Saleform(Form prevForm)
        {
            InitializeComponent();
            previousForm = prevForm;
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        private void LoadInvoice()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT 
                            i.InvoiceID,
                            c.CustomerName,
                            e.FullName AS EmployeeName,
                            i.InvoiceDate,
                            i.TotalAmount
                        FROM Invoice i
                        INNER JOIN Customer c ON i.CustomerID = c.CustomerID
                        INNER JOIN Employee e ON i.EmployeeID = e.EmployeeID
                    ";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Optional: Check if there are any invoices
                    if (dt.Rows.Count == 0)
                    {
                        // MessageBox.Show("No invoices found in the system.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    dataGridView1.DataSource = dt;
                }
            }
            catch (SqlException sqlEx)
            {
                // Catches specific SQL errors (like server not found)
                MessageBox.Show("Database connection error. Please ensure SQL Server is running.\n\nDetails: " + sqlEx.Message,
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Catches any other unexpected errors
                MessageBox.Show("An unexpected error occurred while loading invoices.\n\nDetails: " + ex.Message,
                                "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Saleform_Load(object sender, EventArgs e)
        {
            LoadInvoice();
            if (previousForm == null)
            {
                btnReturn.Visible = false;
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

        private void btnDetail_Click(object sender, EventArgs e)
        {
            SaleDetailForm saleDetailForm = new SaleDetailForm(this);
            this.Hide();
            saleDetailForm.Show();
        }
    }
}
