using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lecture_10._2
{
    public partial class AdminControlCentral : Form
    {
        Form previousForm;
        public AdminControlCentral(Form previousForm)
        {
            InitializeComponent();
            this.previousForm = previousForm;
            this.StartPosition = FormStartPosition.CenterScreen;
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

        private void btnAdmin_Click(object sender, EventArgs e)
        {

            AdminForm adminform = new AdminForm(this);
            this.Hide();
            adminform.Show();
        }

        private void btnWareHouse_Click(object sender, EventArgs e)
        {
            WareHouseForm Wareform = new WareHouseForm(this);
            this.Hide();
            Wareform.Show();            
    }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            Customerform customerform = new Customerform(this);
            this.Hide();
            customerform.Show();
    }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            ChangePasswordForm changeform = new ChangePasswordForm(this);
            this.Hide();
            changeform.Show();
        }

        private void btnSale_Click(object sender, EventArgs e)
        {
            Saleform saleform = new Saleform(this);
            this.Hide();
           saleform.Show();
        }
    }
}
