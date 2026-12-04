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
    public partial class EmployeeHomePage : Form
    {
        public EmployeeHomePage()
        {
            InitializeComponent();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            LoginPage loginPage = new LoginPage();
            loginPage.Show();
            this.Hide();
        }

        private void btnBookShelf_Click(object sender, EventArgs e)
        {
            EmployeeBookManagementPage employeeBookManagementPage = new EmployeeBookManagementPage();
            employeeBookManagementPage.Show();
            this.Hide();
        }

        private void btnBorrowedBooks_Click(object sender, EventArgs e)
        {
            EmployeeBorrowHistryPage employeeBorrowHistryPage = new EmployeeBorrowHistryPage();
            employeeBorrowHistryPage.Show();
            this.Hide();
        }

        private void btnConfirmBorrow_Click(object sender, EventArgs e)
        {
            BorrowRequestPage borrowRequestPage = new BorrowRequestPage();
            borrowRequestPage.Show();
            this.Hide();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            ReturnBookPage returnBookPage = new ReturnBookPage();
            returnBookPage.Show();
            this.Hide();
        }

        private void btnConfirmBuy_Click(object sender, EventArgs e)
        {
            BuyPage buyPage = new BuyPage();
            buyPage.Show();
            this.Hide();
        }

        private void EmployeeHomePage_Load(object sender, EventArgs e)
        {
            txtWelcomeName.Text = $"Welcome, {UserInfo.name}";
            txtWelcomeID.Text = UserInfo.id.ToString();
        }

        private void booksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmployeeBookManagementPage employeeBookManagementPage = new EmployeeBookManagementPage();
            employeeBookManagementPage.Show();
            this.Hide();
        }

        private void returnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReturnBookPage returnBookPage = new ReturnBookPage();
            returnBookPage.Show();
            this.Hide();
        }

        private void borrowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BorrowRequestPage borrowRequestPage = new BorrowRequestPage();
            borrowRequestPage.Show();
            this.Hide();
        }

        private void buyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BuyPage buyPage = new BuyPage();
            buyPage.Show();
            this.Hide();
        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoginPage loginPage = new LoginPage();
            loginPage.Show();
            this.Hide();
        }
    }
}
