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
    public partial class ReturnBookPage : Form
    {
        public ReturnBookPage()
        {
            InitializeComponent();
        }

        public void LoadData()
        {
            var CId = txtCId.Text;

            string query = $"SELECT * FROM BorrowList WHERE CustomerID = {CId}";

            var result = DbHelper.GetQuaryData(query);

            if (result.HasError)
            {
                MessageBox.Show(result.Message);
                return;
            }

            DataTable dt = result.Data;
            this.dgvBorrowList.AutoGenerateColumns = false;
            this.dgvBorrowList.DataSource = dt;
            this.dgvBorrowList.ClearSelection();
            this.dgvBorrowList.Refresh();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dgvBorrowList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                var id = this.dgvBorrowList.Rows[e.RowIndex].Cells[0].Value.ToString();

                string query = $"SELECT * FROM BorrowList WHERE ID = {id}";

                var result = DbHelper.GetQuaryData(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                DataTable dt = result.Data;

                var reqID = dt.Rows[0]["ID"].ToString();
                txtReqID.Text = reqID;

                var bId = dt.Rows[0]["BookID"].ToString();
                txtBId.Text = bId;
                var title = dt.Rows[0]["BookID"].ToString();
                txtTitle.Text = bId;



                var dtReturn = dt.Rows[0]["ReturnDate"].ToString();
                DateTime returnDate = Convert.ToDateTime(dtReturn);
                dtpReturnDate.Value = returnDate;

                var dtpToday = DateTime.Today;

                if (dtpToday > dtpReturnDate.Value)
                {
                    txtFine.Text = "100";
                }
                else
                {
                    txtFine.Text = "00";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            try
            {
                var reqId = txtReqID.Text;
                string query = $"Delete FROM BorrowList WHERE ID = {reqId}";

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

            string queryQuantity = $"UPDATE BookInfo SET Quantity = Quantity+1 WHERE ID = {txtBId.Text}";
            var resultQuantity = DbHelper.ExecuteNonResultQuery(queryQuantity);
            if (resultQuantity.HasError)
            {
                MessageBox.Show(resultQuantity.Message);
                return;
            }
            LoadData();
            MessageBox.Show("Thank you for returing the book!");
        }

        private void BtnSearch_Click_1(object sender, EventArgs e)
        {
            var CId = txtCId.Text;

            string query = $"SELECT * FROM BorrowList WHERE CustomerID = {CId}";

            var result = DbHelper.GetQuaryData(query);

            if (result.HasError)
            {
                MessageBox.Show(result.Message);
                return;
            }

            DataTable dt = result.Data;
            this.dgvBorrowList.AutoGenerateColumns = false;
            this.dgvBorrowList.DataSource = dt;
            this.dgvBorrowList.ClearSelection();
            this.dgvBorrowList.Refresh();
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
    }
}
