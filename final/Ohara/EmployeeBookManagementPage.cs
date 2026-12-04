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
    public partial class EmployeeBookManagementPage : Form
    {
        public EmployeeBookManagementPage()
        {
            InitializeComponent();
        }

        public bool search = false;

        public void ClearField()
        {
            txtBId.Text = "To Be Filled Auto";
            txtTitle.Text = txtAuthor.Text = txtQuantity.Text = txtPrice.Text = txtRating.Text = "";
            dtpIssuedDate.Value = DateTime.Today;
            txtSearch.Text = "";
        }

        public void LoadData()
        {
            string query;
            if (search)
            {
                query = $"SELECT ID,Title,Author,Quantity,Price FROM BookInfo WHERE ID = {txtSearch.Text}";
            }
            else
            {
                query = $"SELECT ID,Title,Author,Quantity,Price FROM BookInfo ";
            }

                var result = DbHelper.GetQuaryData(query);

            if (result.HasError)
            {
                MessageBox.Show(result.Message);
                return;
            }

            DataTable dt = result.Data;
            this.dgvBookManagementPage.AutoGenerateColumns = false;
            this.dgvBookManagementPage.DataSource = dt;
            this.dgvBookManagementPage.ClearSelection();
            this.dgvBookManagementPage.Refresh();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            search = true;
            LoadData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            search = false;
            this.LoadData();
            this.ClearField();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            this.ClearField();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            var title = txtTitle.Text;
            if (String.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Please enter the title !");
                return;
            }
            var author = txtAuthor.Text;
            if (String.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show("Please enter the author name !");
                return;
            }
            var quantity = txtQuantity.Text;
            if (String.IsNullOrWhiteSpace(quantity))
            {
                MessageBox.Show("Please enter quantity stored!");
                return;
            }

            var issueDate = this.dtpIssuedDate.Value;
            if (issueDate == null || issueDate == DateTime.MinValue || issueDate == DateTime.MaxValue)
            {
                MessageBox.Show("Please enter Issuing date!");
                return;
            }


            var price = txtPrice.Text;
            if (String.IsNullOrWhiteSpace(price))
            {
                MessageBox.Show("Please enter the price!");
                return;
            }
            var rating = txtRating.Text;
            if (String.IsNullOrWhiteSpace(rating))
            {
                MessageBox.Show("Please rate the book !");
                return;
            }


            try
            {

                string query = txtBId.Text == "To Be Filled Auto" ? $"Insert Into BookInfo VALUES('{title}','{author}','{quantity}','{issueDate}','{price}','{rating}') " :
                    $"UPDATE BookInfo  SET Title = '{title}',Author = '{author}',Quantity='{quantity}',Issued_Date = '{issueDate}',Price = '{price}', Rating ='{rating}'" +
                    $"where ID = {txtBId.Text} ";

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

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (txtBId.Text == "To Be Filled Auto")
            {
                MessageBox.Show("Please select a row first!");
                return;
            }

            try
            {
                string query = $"Delete from BookInfo where ID = {txtBId.Text} ";

                var result = DbHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                LoadData();
                MessageBox.Show("Deleted!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            ClearField();
        }

        private void dgvBookManagementPage_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.ClearField();
            try
            {
                var id = this.dgvBookManagementPage.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtBId.Text = id;
                string query = $"SELECT * FROM BookInfo WHERE ID ={id}";

                var result = DbHelper.GetQuaryData(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                DataTable dt = result.Data;

                var title = dt.Rows[0]["Title"].ToString();
                txtTitle.Text = title;

                var author = dt.Rows[0]["Author"].ToString();
                txtAuthor.Text = author;

                var quantity = dt.Rows[0]["Quantity"].ToString();
                txtQuantity.Text = quantity;

                var issuedDate = dt.Rows[0]["Issued_Date"].ToString();
                DateTime dtIssuedDate = Convert.ToDateTime(issuedDate);
                this.dtpIssuedDate.Value = dtIssuedDate;

                var price = dt.Rows[0]["Price"].ToString();
                txtPrice.Text = price;

                var rating = dt.Rows[0]["Rating"].ToString();
                txtRating.Text = rating;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void EmployeeBookManagementPage_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            LoginPage loginPage = new LoginPage();
            loginPage.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            EmployeeHomePage employeeHomePage = new EmployeeHomePage();
            employeeHomePage.Show();
            this.Hide();
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            search = false;
            this.LoadData();
            this.ClearField();
        }

        private void BtnSearch_Click_1(object sender, EventArgs e)
        {
            search = true;
            LoadData();
        }
    }
}
