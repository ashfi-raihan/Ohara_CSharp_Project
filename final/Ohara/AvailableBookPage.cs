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
    public partial class AvailableBookPage : Form
    {
        public AvailableBookPage()
        {
            InitializeComponent();
        }

        public bool search;

        public void ClearField()
        {
            txtBId.Text = "To Be Filled Auto";
            txtTitle.Text = txtAuthor.Text = txtQuantity.Text = txtPrice.Text = txtRating.Text = "";
            dtpIssuedDate.Value = DateTime.Today;
            txtSearch.Text = "";
        }

        public void LoadCustomerData()
        {
            try
            {
                var cId = txtCId.Text;
                string queryCustomer = $"SELECT * FROM CustomerInfoDb WHERE ID = {cId}";

                var resultCustomer = DbHelper.GetQuaryData(queryCustomer);

                if (resultCustomer.HasError)
                {
                    MessageBox.Show(resultCustomer.Message);
                    return;
                }

                DataTable dtCustomer = resultCustomer.Data;

                var name = dtCustomer.Rows[0]["FullName"].ToString();
                txtCName.Text = name;

                var phn = dtCustomer.Rows[0]["Phone"].ToString();
                txtPhone.Text = phn;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }
        public void LoadData()
        {
            txtCId.Text = UserInfo.id.ToString();
            this.LoadCustomerData();

            string query;
            if (search)
            {
                query = $"SELECT ID,Title,Author,Price FROM BookInfo Where Quantity != 0 AND ID = {txtSearch.Text}";
            }
            else
            {
                query = $"SELECT ID,Title,Author,Price FROM BookInfo Where Quantity != 0";
            }

            var result = DbHelper.GetQuaryData(query);

            if (result.HasError)
            {
                MessageBox.Show(result.Message);
                return;
            }

            DataTable dt = result.Data;
            this.dgvAvailableBookPage.AutoGenerateColumns = false;
            this.dgvAvailableBookPage.DataSource = dt;
            this.dgvAvailableBookPage.ClearSelection();
            this.dgvAvailableBookPage.Refresh();
        }

        private void AvailableBookPage_Load(object sender, EventArgs e)
        {
            this.LoadData();
        }

        private void dgvAvailableBookPage_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.ClearField();
            try
            {
                var id = this.dgvAvailableBookPage.Rows[e.RowIndex].Cells[0].Value.ToString();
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

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            LoginPage loginPage = new LoginPage();
            loginPage.Show();
            this.Hide();
        }

        

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            search = true;
            LoadData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            search = false;
            this.ClearField();
            this.LoadData();
        }

        private void BtnBorrow_Click(object sender, EventArgs e)
        {
            if (txtCId.Text == "" || txtBId.Text == " ")
            {
                MessageBox.Show("Please Enter Customer And Book Information");
                return;
            }

            var bId = txtBId.Text;
            var title = txtTitle.Text;
            var author = txtAuthor.Text;
            var cId = txtCId.Text;
            var phone = txtPhone.Text;
            var name = txtCName.Text;
            var borrowdate = DateTime.Today;
            var returndate = DateTime.Today.AddDays(7);

            if (String.IsNullOrWhiteSpace(phone) || String.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Incomplete Information.");
                return;
            }

            try
            {
                string query = $"Insert Into BorrowList VALUES('{borrowdate}','{returndate}','{bId}','{title}','{author}','{cId}','{name}','{phone}') ";

                var result = DbHelper.ExecuteNonResultQuery(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                MessageBox.Show("Please receive the book from counter. ");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            ClearField();
        }

        private void BtnBuy_Click(object sender, EventArgs e)
        {
            if (txtCId.Text == "" || txtBId.Text == " ")
            {
                MessageBox.Show("Please Enter Customer And Book Information");
            }

            var bId = txtBId.Text;
            var title = txtTitle.Text;
            var author = txtAuthor.Text;
            var cId = txtCId.Text;
            var phone = txtPhone.Text;
            var name = txtCName.Text;

            try
            {
                string query = $"Insert Into BuyList VALUES('{bId}','{title}','{author}','{cId}','{name}','{phone}','Unpaid', NULL, NULL) ";

                var result = DbHelper.ExecuteNonResultQuery(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                MessageBox.Show("Proceed for payment! ");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            ClearField();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            
        }
    }
}
