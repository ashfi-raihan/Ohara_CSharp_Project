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
    public partial class AdminHomePage : Form
    {
        public AdminHomePage()
        {
            InitializeComponent();
        }

        private void btnBookShelf_Click(object sender, EventArgs e)
        {
            BookManagementPage bookManagementPage = new BookManagementPage();
            bookManagementPage.Show();
            this.Hide();
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            EmployeeManagementPage employeeManagementPage = new EmployeeManagementPage();
            employeeManagementPage.Show();
            this.Hide();
        }

        private void btnCustomerList_Click(object sender, EventArgs e)
        {
            CustomerManagementPage customerManagementPage = new CustomerManagementPage();
            customerManagementPage.Show();
            this.Hide();
        }

        private void btnBorrowedBooks_Click(object sender, EventArgs e)
        {
            BorrowHistryPage borrowHistryPage = new BorrowHistryPage();
            borrowHistryPage.Show();
            this.Hide();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            LoginPage loginPage = new LoginPage();
            loginPage.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BuyHistoryPage buyHistoryPage = new BuyHistoryPage();
            buyHistoryPage.Show();
            this.Hide();
        }

        /*
        private void booksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BookManagementPage bookManagementPage = new BookManagementPage();
            bookManagementPage.Show();
            this.Hide();
        }

        private void stuffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmployeeManagementPage employeeManagementPage = new EmployeeManagementPage();
            employeeManagementPage.Show();
            this.Hide();
        }

        private void customersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CustomerManagementPage customerManagementPage = new CustomerManagementPage();
            customerManagementPage.Show();
            this.Hide();
        }

        private void borrowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BorrowHistryPage borrowHistryPage = new BorrowHistryPage();
            borrowHistryPage.Show();
            this.Hide();
        }

        private void buyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BuyHistoryPage buyHistoryPage = new BuyHistoryPage();
            buyHistoryPage.Show();
            this.Hide();
        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoginPage loginPage = new LoginPage();
            loginPage.Show();
            this.Hide();
        }*/

        private void boooksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BookManagementPage bookManagementPage = new BookManagementPage();
            bookManagementPage.Show();
            this.Hide();
        }

        private void staffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmployeeManagementPage employeeManagementPage = new EmployeeManagementPage();
            employeeManagementPage.Show();
            this.Hide();
        }

        private void customerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CustomerManagementPage customerManagementPage = new CustomerManagementPage();
            customerManagementPage.Show();
            this.Hide();
        }

        private void borrowToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            BorrowHistryPage borrowHistryPage = new BorrowHistryPage();
            borrowHistryPage.Show();
            this.Hide();
        }

        private void buyToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            BuyHistoryPage buyHistoryPage = new BuyHistoryPage();
            buyHistoryPage.Show();
            this.Hide();
        }

        private void logoutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            LoginPage loginPage = new LoginPage();
            loginPage.Show();
            this.Hide();
        }
    }
}
