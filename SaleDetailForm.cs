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
    public partial class SaleDetailForm : Form
    {
        readonly string connectionString =
            "Data Source=.;Initial Catalog=TheAwesomeStoreDB;Integrated Security=True;TrustServerCertificate=True";
        Form previousForm;
        public SaleDetailForm(Form prevForm)
        {
            InitializeComponent();
            previousForm = prevForm;
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        private void LoadInvoiceDetail()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT 
                            id.InvoiceID,
                            p.ProductName,
                            id.Quantity,
                            id.UnitPrice,
                            (id.Quantity * id.UnitPrice) AS SubTotal
                        FROM InvoiceDetail id
                        INNER JOIN Product p ON id.ProductID = p.ProductID
                    ";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Optional Validation: Check if there is actually data to display
                    if (dt.Rows.Count == 0)
                    {
                        // You can choose to show a message or just leave the grid empty
                        // MessageBox.Show("No sales details found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    dataGridView1.DataSource = dt;
                }
            }
            catch (SqlException sqlEx)
            {
                // Catches specific SQL errors (like server not found, login failed)
                MessageBox.Show("Database connection error. Please contact the administrator.\n\nDetails: " + sqlEx.Message,
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Catches any other unexpected errors
                MessageBox.Show("An unexpected error occurred while loading sales details.\n\nDetails: " + ex.Message,
                                "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaleDetailform_Load(object sender, EventArgs e)
        {
            LoadInvoiceDetail();
            if (previousForm == null)
            {
                btnReturn.Visible = false;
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
