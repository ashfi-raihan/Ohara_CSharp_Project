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
using System.Xml.Linq;

namespace Ohara
{
    public partial class LoginPage : Form
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void btnHideNShow_Click(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = txtPassword.PasswordChar == '*' ? '\0' : '*';
            btnHideNShow.Text = txtPassword.PasswordChar == '*' ? "Show" : "Hide";
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            var name = txtName.Text;
            var pass = txtPassword.Text;

            string query = $"SELECT * FROM UserInfo WHERE UserName = '{name}' and Password = '{pass}'";

            var result = DbHelper.GetQuaryData(query);

            if (result.HasError)
            {
                MessageBox.Show(result.Message);
            }
            DataTable dt = result.Data;

            if (dt.Rows.Count != 1)
            {
                MessageBox.Show("Invalid Username or Password");
            }

            var userStatus = dt.Rows[0]["UserStatus"].ToString();
            UserInfo.name = dt.Rows[0]["UserName"].ToString();



            if (userStatus == "Admin")
            {

                UserInfo.id = 101;

                AdminHomePage adminHome = new AdminHomePage();
                adminHome.Show();
                this.Hide();
            }
            else if (userStatus == "Employee")
            {
                string queryUser = $"SELECT * FROM EmployeeInfo WHERE Name = '{UserInfo.name}'";
                var resultUser = DbHelper.GetQuaryData(queryUser);
                if (resultUser.HasError)
                {
                    MessageBox.Show(resultUser.Message);
                    return;
                }
                DataTable dtUser = resultUser.Data;
                UserInfo.id = int.Parse(dtUser.Rows[0]["ID"].ToString());


                EmployeeHomePage em = new EmployeeHomePage();
                em.Show();
                this.Hide();
            }


            else if (userStatus == "Customer")
            {
                
                string queryUser = $"SELECT * FROM CustomerInfoDb WHERE FullName = '{UserInfo.name}' ";
                var resultUser = DbHelper.GetQuaryData(queryUser);

                if (resultUser.HasError)
                {
                    MessageBox.Show(resultUser.Message);
                    return;
                }
                DataTable dtUser = resultUser.Data;
                if (dtUser.Rows.Count == 0)
                {
                    MessageBox.Show("Customer not found.");
                    return;
                }
                UserInfo.id = int.Parse(dtUser.Rows[0]["ID"].ToString());
                
                AvailableBookPage buyOrBorrowPage = new AvailableBookPage();
                buyOrBorrowPage.Show();
                this.Hide();
            }
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            RegistrationPage reg = new RegistrationPage();
            reg.Show();
            this.Hide();
        }


        /*
        private void button1_Click(object sender, EventArgs e)
        {
            var name = txtName.Text;
            var pass = txtPassword.Text;

            string query = $"SELECT * FROM UserInfo WHERE UserName = '{name}' and Password = '{pass}'";

            var result = DbHelper.GetQuaryData(query);

            if (result.HasError)
            {
                MessageBox.Show(result.Message);
            }
            DataTable dt = result.Data;

            if (dt.Rows.Count != 1)
            {
                MessageBox.Show("Invalid Username or Password");
            }

            var userStatus = dt.Rows[0]["UserStatus"].ToString();
            UserInfo.name = dt.Rows[0]["UserName"].ToString();

            if (userStatus == "Admin")
            {
                UserInfo.id = 101;
            }

            else if (userStatus == "Employee")
            {
              
                string queryUser = $"SELECT * FROM EmployeeInfo WHERE Name = '{UserInfo.name}'";

                var resultUser = DbHelper.GetQuaryData(queryUser);

                if (resultUser.HasError)
                {
                    MessageBox.Show(resultUser.Message);
                    return;
                }

                DataTable dtUser = resultUser.Data;

                UserInfo.id = int.Parse(dtUser.Rows[0]["ID"].ToString());
            }

            else if (userStatus == "Customer")
            {
                string queryUser = $"SELECT * FROM CustomerInfoDb WHERE FullName = '{UserInfo.name}' ";

                var resultUser = DbHelper.GetQuaryData(queryUser);

                if (resultUser.HasError)
                {
                    MessageBox.Show(resultUser.Message);
                    return;
                }

                DataTable dtUser = resultUser.Data;

                UserInfo.id = int.Parse(dtUser.Rows[0]["ID"].ToString());
            }

            MessageBox.Show($"{UserInfo.name} + {UserInfo.id}");
        }*/
    }
}
