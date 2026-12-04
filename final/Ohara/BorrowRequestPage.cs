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
    public partial class BorrowRequestPage : Form
    {
        public BorrowRequestPage()
        {
            InitializeComponent();
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            
            string query = $"UPDATE BookInfo SET Quantity = Quantity - 1 WHERE ID = {txtBId.Text}";
            var result = DbHelper.ExecuteNonResultQuery(query);
            if(result.HasError)
            {
                MessageBox.Show(result.Message);
                return;
            }
            MessageBox.Show("You Have received the Book.");
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            var reqId = txtRID.Text;
            if (String.IsNullOrWhiteSpace(reqId))
            {
                MessageBox.Show("Please Enter your request ID!");
            }

            try
            {
                string query = $"SELECT * FROM BorrowList WHERE ID = {reqId}";

                var result = DbHelper.GetQuaryData(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                DataTable dt = result.Data;

                dtpBorrowrdDate.Value = DateTime.Today;
                dtpReturnDate.Value = DateTime.Today.AddDays(7);


                var bId = dt.Rows[0]["BookID"].ToString();
                txtBId.Text = bId;

                var bTitle = dt.Rows[0]["BookTitle"].ToString();
                txtTitle.Text = bTitle;

                var bAuthor = dt.Rows[0]["BookAuthor"].ToString();
                txtAuthor.Text = bAuthor;

                var cId = dt.Rows[0]["CustomerID"].ToString();
                txtCId.Text = cId;

                var cName = dt.Rows[0]["CustomerName"].ToString();
                txtCName.Text = cName;

                var cPhn = dt.Rows[0]["CustomerPhone"].ToString();
                txtPhone.Text = cPhn;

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
            EmployeeHomePage employeeHomePage = new EmployeeHomePage();
            employeeHomePage.Show();
            this.Hide();
        }
    }
}
