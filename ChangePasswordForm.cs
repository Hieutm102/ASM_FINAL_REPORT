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
    public partial class ChangePasswordForm : Form
    {
        string role;
        int employeeId;
        Form previousForm;
        public ChangePasswordForm(Form previousForm)
        {
            this.previousForm = previousForm;
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            lbNewPassword.Text = string.Empty;
            lbConfirmPassword.Text = string.Empty;
            lbNewPassword.Focus();
        }
        private void RedirectPage(int employeeId, string athorityLevel) {
            if (athorityLevel == "Admin")
            {
                AdminForm adminform = new AdminForm(this);
                this.Hide();
                adminform.Show();
            }
            else if (athorityLevel == "WareHouse Manager")
            {
                WareHouseForm Wareform = new WareHouseForm(this);
                this.Hide();
                Wareform.Show();
            }
            else if (athorityLevel == "sale")
            {
                Saleform saleform = new Saleform(this);
                this.Hide();
                saleform.Show();
            }
        }
        private void UpdateEmployee(int employeeId, string newPassword)
        {
            SqlConnection connection = Connection.GetConnection();
            if (connection != null)
            {
                connection.Open();
                string sql = "UPDATE Employee SET Password = @newPassword, " +
                             "PasswordChanged = 1 " +
                             "WHERE EmployeeID = @employeeId";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("newPassword", newPassword);
                command.Parameters.AddWithValue("employeeId", employeeId);
                int isChanged = command.ExecuteNonQuery();
                if (isChanged > 0)
                {
                    MessageBox.Show(
                        "Successfully change password",
                        "Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    RedirectPage(employeeId, role);
                }
                else
                {
                    MessageBox.Show(
                        "An error occur while change password",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    clearData();
                }
                connection.Close();
            }

        }
        private bool ValidateData(string newPassword, string confirmPassword)
        {
            bool isValid = true;
            if (string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show(
                    "New password cannot be blank",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtNewPassword.Focus();
                isValid = false;
            }
            else if (string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show(
                    "Confirm password cannot be blank",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtConfirmPassword.Focus();
                isValid = false;
            }
            else if (newPassword != confirmPassword)
            {
                MessageBox.Show(
                    "New & confirm passwords are not similar",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                clearData();
                isValid = false;
            }
            return isValid;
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
        private void clearData()
        {
            txtConfirmPassword.Text = string.Empty;
            txtNewPassword.Text = string.Empty;
            txtNewPassword.Focus();
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            bool isValid = ValidateData(newPassword, confirmPassword);
            if (isValid)
            {
                UpdateEmployee(employeeId, newPassword);
            }
        }

        private void txtNewPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
