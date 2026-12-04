using RegistrationPage;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ohara
{
    public partial class RegistrationPage : Form
    {
        public RegistrationPage()
        {
            InitializeComponent();
        }

        public void ClearField()
        {
            txtName.Text = "";
            txtPassword.Text = "";
            txtConfirm.Text = "";
            txtPhone.Text = "";
            rtxtAddress.Text = "";
            dtpEnrollment.Value = DateTime.Today;
        }

        private void btnHideNShow_Click(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = txtPassword.PasswordChar == '*' ? '\0' : '*';
            btnHideNShow.Text = txtPassword.PasswordChar == '*' ? "Show" : "Hide";
        }

        private void btnHideNShow2_Click(object sender, EventArgs e)
        {
            txtConfirm.PasswordChar = txtConfirm.PasswordChar == '*' ? '\0' : '*';
            btnHideNShow2.Text = txtPassword.PasswordChar == '*' ? "Show" : "Hide";
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var name = txtName.Text;
            if (String.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter your Fullname!");
                return;
            }

            var pass = txtPassword.Text;
            if (String.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Please enter your password!");
                return;
            }
            var confirm = txtConfirm.Text;
            if (String.IsNullOrWhiteSpace(confirm))
            {
                MessageBox.Show("Please enter your password!");
                return;
            }
            if (pass != confirm)
            {
                MessageBox.Show("Password does not match!!");
                return; 
            }

            var phn = txtPhone.Text;
            if (String.IsNullOrWhiteSpace(phn))
            {
                MessageBox.Show("Please enter your Phone Number!");
                return;
            }

            
            var enroll = this.dtpEnrollment.Value;
            if (enroll == null || enroll == DateTime.MinValue || enroll == DateTime.MaxValue)
            {
                MessageBox.Show("Please enter your date of birth!");
                return;
            }

            var address = rtxtAddress.Text;
            if (String.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("Please enter your address!");
                return;
            }

            try
            {

                string query = $"Insert Into CustomerInfoDb VALUES('{name}','{phn}','{pass}','{address}','{enroll}') ";
                   

                var result = DbHelper.ExecuteNonResultQuery(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                MessageBox.Show("Welcome to OHARA!");
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

            // to insert in UserInfo
            try
            {

                string query = $"Insert Into UserInfo VALUES('{name}','{pass}','Customer') ";


                var result = DbHelper.ExecuteNonResultQuery(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            ClearField();

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            LoginPage loginPage = new LoginPage();
            loginPage.Show();
            this.Hide();
        }

        private void RegistrationPage_Load(object sender, EventArgs e)
        {
            dtpEnrollment.Value = DateTime.Today;
        }
    }
}
