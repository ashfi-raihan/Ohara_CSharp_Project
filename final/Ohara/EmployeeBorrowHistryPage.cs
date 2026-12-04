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
    public partial class EmployeeBorrowHistryPage : Form
    {
        public EmployeeBorrowHistryPage()
        {
            InitializeComponent();
        }

        public void LoadData()
        {
            string query = "SELECT * FROM BorrowList";
            var result = DbHelper.GetQuaryData(query);

            if (result.HasError)
            {
                MessageBox.Show(result.Message);
            }
            DataTable dt = result.Data;
            this.dgvBorrowHistoryPage.AutoGenerateColumns = false;
            this.dgvBorrowHistoryPage.DataSource = dt;
            this.dgvBorrowHistoryPage.ClearSelection();
            this.dgvBorrowHistoryPage.Refresh();

        }

        private void EmployeeBorrowHistryPage_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dgvBorrowHistoryPage_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            var id = this.dgvBorrowHistoryPage.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtReqID.Text = id;

            string query = $"SELECT * FROM BorrowList WHERE ID ={id}";

            var result = DbHelper.GetQuaryData(query);

            if (result.HasError)
            {
                MessageBox.Show(result.Message);
                return;
            }
            DataTable dt = result.Data;

            var bId = dt.Rows[0]["BookID"].ToString();
            txtBId.Text = bId;

            var title = dt.Rows[0]["BookTitle"].ToString();
            txtTitle.Text = title;

            var returnDate = dt.Rows[0]["ReturnDate"].ToString();
            DateTime dtReturnDate = Convert.ToDateTime(returnDate);
            dtpReturnDate.Value = dtReturnDate;

            var CId = dt.Rows[0]["CustomerID"].ToString();
            txtCId.Text = CId;

            var name = dt.Rows[0]["CustomerName"].ToString();
            txtName.Text = name;

            var phn = dt.Rows[0]["CustomerPhone"].ToString();
            txtPhone.Text = phn;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            EmployeeHomePage employeeHomePage = new EmployeeHomePage();
            employeeHomePage.Show();
            this.Hide();
        }
    }
}
