using RegistrationPage;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ohara
{
    public partial class CustomerManagementPage : Form
    {
        public CustomerManagementPage()
        {
            InitializeComponent();
        }

        public bool search = false;

        public void ClearField()
        {
            txtBId.Text = "To Be Filled Auto";
            txtName.Text = txtPassword.Text = txtPhone.Text = rtxtAddress.Text = "";
            txtSearch.Text = "";
        }

        public void LoadUserInfoData()
        {
            string query;
            if (search)
            {
                query = $"SELECT * FROM CustomerInfoDb WHERE ID = {txtSearch.Text}";
            }
            else
            {
                query = $"SELECT ID,FullName,Phone,Address FROM CustomerInfoDb ";
            }

                
            var result = DbHelper.GetQuaryData(query);

            if (result.HasError)
            {
                MessageBox.Show(result.Message);
                return;
            }
            DataTable dt = result.Data;
            this.dgvCustomerInfoPage.AutoGenerateColumns = false;
            this.dgvCustomerInfoPage.DataSource = dt;
            this.dgvCustomerInfoPage.ClearSelection();
            this.dgvCustomerInfoPage.Refresh();
        }

        private void CustomerManagementPage_Load(object sender, EventArgs e)
        {
            this.LoadUserInfoData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            search = false;
            this.ClearField();
            this.LoadUserInfoData();
        }

        private void dgvCustomerInfoPage_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.ClearField();

            var id = this.dgvCustomerInfoPage.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtBId.Text = id;
            string query = $"SELECT * FROM CustomerInfoDb WHERE ID ={id}";

            var result = DbHelper.GetQuaryData(query);

            if (result.HasError)
            {
                MessageBox.Show(result.Message);
                return;
            }

            DataTable dt = result.Data;

            var name = dt.Rows[0]["FullName"].ToString();
            txtName.Text = name;

            var pass = dt.Rows[0]["Password"].ToString();
            txtPassword.Text = pass;

            var phn = dt.Rows[0]["Phone"].ToString();
            txtPhone.Text = phn;

            var address = dt.Rows[0]["Address"].ToString();
            rtxtAddress.Text = address;

            var enroll = dt.Rows[0]["Enrollment_Date"].ToString();
            DateTime dtDob = Convert.ToDateTime(enroll);
            this.dtpEnrollmentDate.Value = dtDob;
        }

        private void btnHideNShow_Click(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = txtPassword.PasswordChar == '*' ? '\0' : '*';
            btnHideNShow.Text = txtPassword.PasswordChar == '*' ? "Show" : "Hide";
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (txtBId.Text == "To Be Filled Auto")
            {
                MessageBox.Show("Please select a row first!");
                return;
            }

            try
            {

                string query = $"Delete from CustomerInfoDb where ID = {txtBId.Text} ";

                var result = DbHelper.ExecuteNonResultQuery(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                MessageBox.Show("Deleted!");
                LoadUserInfoData();
                
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

            ClearField();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            var name = txtName.Text;
            var pass = txtPassword.Text;
            var phn = txtPhone.Text;
            var address = rtxtAddress.Text;
            var enroll = this.dtpEnrollmentDate.Value;

            try
            {
                if(txtBId.Text == "To Be Filled Auto")
                {
                    MessageBox.Show("Can not add new Customer. Select a row to update. Thank you.");
                    this.ClearField();
                    return;
                }

                string query = $"UPDATE CustomerInfoDb  SET FullName = '{name}',  Phone = '{phn}', Password = '{pass}', Address = '{address}', Enrollment_Date = '{enroll}'" +
                    $"where ID = {txtBId.Text} ";

                var result = DbHelper.ExecuteNonResultQuery(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                LoadUserInfoData();
                MessageBox.Show("Saved!");
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

            ClearField();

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

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            search = true;
            LoadUserInfoData();
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            search = false;
            this.ClearField();
            this.LoadUserInfoData();
        }

        
    }
}
