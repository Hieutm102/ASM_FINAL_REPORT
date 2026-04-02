using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Azure.Core.Pipeline;

namespace lecture_10._2
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            cbbRole.Items.Clear();
            cbbRole.Items.Add("");
            cbbRole.Items.Add("Admin");
            cbbRole.Items.Add("Sales");
            cbbRole.Items.Add("Warehouse");
            cbbRole.SelectedIndex = 0;
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        private bool ValiDateData(string username, string password, string role)
        {
            bool isValid = true;
            if (username == null || username == string.Empty)
            {
                MessageBox.Show(
                    "Username cannot be blank",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                    );
                isValid = false;
                lbUsername.Focus();

            }
            else if (password == null || password == string.Empty)
            {
                MessageBox.Show(
                    "Password cannot be blank",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                    );
                isValid = false;
                lbPassword.Focus();
            }
            else if (role == null || role == string.Empty)
            {
                MessageBox.Show(
                    "No role is selected",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                    );
                isValid = false;
                txtRole.Focus();
            }
            return isValid;
        }

        private void ReirectPage(string selectedRole, int employeeId)
        {
                if (selectedRole != null)
                {
                    if (selectedRole == "Admin")
                    {
                        AdminControlCentral adminControlCentral = new AdminControlCentral(this);
                        this.Hide();
                    adminControlCentral.Show();
                    }
                else if (selectedRole == "Warehouse")
                {
                        WareHouseForm Wareform = new WareHouseForm(this);
                        this.Hide();
                        Wareform.Show();
                    }
                    else if (selectedRole == "Sales")
                    {
                    Saleform saleform = new Saleform(this);
                        this.Hide();
                        saleform.Show();
                    }
                }
            }
            
  
        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string role = cbbRole.SelectedItem.ToString();
            bool isValid = ValiDateData(username, password, role);
            if (isValid) { 
            SqlConnection conn = Connection.GetConnection();
                if (conn != null) 
                {
                    string query = "SELECT EmployeeID, Authority FROM Employee WHERE Username = @username " +
                                    "AND Password = @password AND Authority = @role";
                    conn.Open();
                    SqlCommand command = new SqlCommand(query, conn);
                    command.Parameters.AddWithValue("username", username);
                    command.Parameters.AddWithValue("password", password);
                    command.Parameters.AddWithValue("role", role);
                    SqlDataReader reader = command.ExecuteReader();
                    int employeeId = 0;
                     //bool passwordChange = false;
                    while (reader.Read()) {
                        employeeId = reader.GetInt32(reader.GetOrdinal("EmployeeID"));
                    }

                    if (employeeId > 0)
                    {
                        MessageBox.Show(
                            "Login success",
                            "Information",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                            );
                        ReirectPage(role, employeeId);
                    }
                    else
                    {
                        MessageBox.Show(
                            "Invalid login credential",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                            );
                        conn.Close();
                    }
                }
            }

        }

        private void cbbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            cbbRole .SelectedIndex = 0;
            lbUsername.Focus ();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            AdminControlCentral adminControlCentral = new AdminControlCentral(this);
            this.Hide();
            adminControlCentral.Show();
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
