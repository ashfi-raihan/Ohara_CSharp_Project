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
    public partial class EmployeeManagementPage : Form
    {
        public EmployeeManagementPage()
        {
            InitializeComponent();
        }

        public bool search = false;


        public void ClearField()
        {
            txtEId.Text = "To Be Filled Auto";
            txtName.Text = txtPassword.Text = txtPhone.Text = txtEmail.Text = txtSalary.Text = txtDesignation.Text = "";
            dtpJoiningDate.Value = DateTime.Today;
            txtSearch.Text = "";
        }


        public void LoadData()
        {
            string query;
            if (search)
            {
                query = $"SELECT * FROM EmployeeInfo WHERE ID = {txtSearch.Text}";
            }
            else
            {
                query = $"SELECT * FROM EmployeeInfo";
            }
           

            var result = DbHelper.GetQuaryData(query);
            if (result.HasError)
            {
                MessageBox.Show(result.Message);
                return;
            }

            DataTable dt = result.Data; 
            this.dgvEmployeePage.AutoGenerateColumns = false;
            this.dgvEmployeePage.DataSource = dt;
            this.dgvEmployeePage.ClearSelection();
            this.dgvEmployeePage.Refresh();
        }


        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearField();
        }

        private void EmployeeManagementPage_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void BtnShowNHide_Click(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = txtPassword.PasswordChar == '*' ? '\0' : '*';
            BtnShowNHide.Text = txtPassword.PasswordChar == '*' ? "Show" : "Hide";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            search = false;
            ClearField();
            LoadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (txtEId.Text == "To Be Filled Auto")
            {
                MessageBox.Show("Please select a book first!");
                return;
            }

            try
            {
                string query = $"Delete from EmployeeInfo where ID = {txtEId.Text} ";

                var result = DbHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                this.LoadData();
                MessageBox.Show("Deleted!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            ClearField();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            var name = this.txtName.Text;
            if (String.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter name!");
                return;
            }

            var pass = this.txtPassword.Text;
            if (String.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Please enter password !");
                return;
            }

            var phn = this.txtPhone.Text;
            if (String.IsNullOrWhiteSpace(phn))
            {
                MessageBox.Show("Please enter phone number !");
                return;
            }

            var email = this.txtEmail.Text;
            if (String.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please enter your mail !");
                return;
            }

            var salary = this.txtSalary.Text;
            if (String.IsNullOrWhiteSpace(salary))
            {
                MessageBox.Show("Please enter salary amount !");
                return;
            }

            var designation = this.txtDesignation.Text;
            if (String.IsNullOrWhiteSpace(designation))
            {
                MessageBox.Show("Please enter designation !");
                return;
            }

            var joiningDate = this.dtpJoiningDate.Value;
            if (joiningDate == null || joiningDate == DateTime.MinValue || joiningDate == DateTime.MaxValue)
            {
                MessageBox.Show("Please enter joining date !");
                return;
            }

            try
            {   

                string query = txtEId.Text == "To Be Filled Auto" ? $"Insert Into EmployeeInfo VALUES('{name}','{pass}','{phn}','{email}','{salary}','{designation}','{joiningDate}') " :
                    $"UPDATE EmployeeInfo SET Name = '{name}', Password = '{pass}', Phone = '{phn}', Email ='{email}', Salary = '{salary}', Designation = '{designation}', Joining_Date = '{joiningDate}' WHERE ID = {txtEId.Text}";

                var result = DbHelper.ExecuteNonResultQuery(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                this.LoadData();
                MessageBox.Show("Saved!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            try
            {
                string query = txtEId.Text == "To Be Filled Auto" ? $"Insert Into UserInfo VALUES('{name}','{pass}','Employee') " :
                    $"UPDATE UserInfo SET UserName = '{name}', Password ='{pass}', UserStatus ='Employee' WHERE ID = {txtEId.Text}";

                var result = DbHelper.ExecuteNonResultQuery(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                this.LoadData();
                MessageBox.Show("Saved!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            ClearField();
        }

        private void dgvEmployeePage_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                var id = this.dgvEmployeePage.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtEId.Text = id;

                string query = $"SELECT * FROM EmployeeInfo WHERE ID = {id}";

                var result = DbHelper.GetQuaryData(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                DataTable dt = result.Data;

                var name = dt.Rows[0]["Name"].ToString();
                txtName.Text = name;

                var pass = dt.Rows[0]["Password"].ToString();
                txtPassword.Text = pass;

                var phn = dt.Rows[0]["Phone"].ToString();
                txtPhone.Text = phn;

                var email = dt.Rows[0]["Email"].ToString();
                txtEmail.Text = email;

                var salary = dt.Rows[0]["Salary"].ToString();
                txtSalary.Text = salary;

                var designation = dt.Rows[0]["Designation"].ToString();
                txtDesignation.Text = designation;

                var joiningDate = dt.Rows[0]["Joining_Date"].ToString();
                var dtjoiningDate = Convert.ToDateTime(joiningDate);
                dtpJoiningDate.Value = dtjoiningDate;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            LoginPage loginPage = new LoginPage();
            loginPage.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminHomePage adminHomePage = new AdminHomePage();
            adminHomePage.Show();
            this.Hide();
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            search = false;
            this.ClearField();
            this.LoadData();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            search = true;
            this.LoadData();
        }
    }
}
