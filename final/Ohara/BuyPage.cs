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
    public partial class BuyPage : Form
    {
        public BuyPage()
        {
            InitializeComponent();
        }

        private void BuyPage_Load(object sender, EventArgs e)
        {

        }

        public void ClearField()
        {
            txtInvoiceID.Text = txtTId.Text = "";
            txtBId.Text = txtTitle.Text = txtAuthor.Text = "";
            txtCId.Text = txtCName.Text = txtPhone.Text = "";
            cbTMethod.SelectedItem = null;
        }

        private void btnProceed_Click(object sender, EventArgs e)
        {
            var invId = txtInvoiceID.Text;
            var method = cbTMethod.SelectedItem.ToString();
            var transectionID = txtTId.Text;
            var bId = txtBId.Text;
            var title = txtTitle.Text;
            var author = txtAuthor.Text;
            var cId = txtCId.Text;
            var phone = txtPhone.Text;
            var name = txtCName.Text;

            try
            {
                string queryBuy = $"UPDATE  BuyList SET Status = 'Paid', TransectionID = '{transectionID}', PaymentMethod = '{method}' WHERE ID = {invId}";

                var resultBuy = DbHelper.ExecuteNonResultQuery(queryBuy);

                if (resultBuy.HasError)
                {
                    MessageBox.Show(resultBuy.Message);
                    return;
                }
                MessageBox.Show("Enjoy the book! ");
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            string queryQuantity = $"UPDATE BookInfo SET Quantity = Quantity-1 WHERE ID = {txtBId.Text}";
            var result = DbHelper.ExecuteNonResultQuery(queryQuantity);
            if (result.HasError)
            {
                MessageBox.Show(result.Message);
                return;
            }
            ClearField();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            var invId = txtInvoiceID.Text;

            string query = $"SELECT * FROM BuyList WHERE ID = {invId}";

            var result = DbHelper.GetQuaryData(query);

            if (result.HasError)
            {
                MessageBox.Show(result.Message);
                return;
            }

            DataTable dt = result.Data;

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

        private void btnBack_Click(object sender, EventArgs e)
        {
            EmployeeHomePage employeeHomePage = new EmployeeHomePage();
            employeeHomePage.Show();
            this.Hide();
        }
    }
}
