using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ohara
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // log in page
            Application.Run(new LoginPage());
            //Application.Run(new RegistrationPage()); 

            // Admin
            //Application.Run(new AdminHomePage());
            //Application.Run(new BookManagementPage());
            //Application.Run(new EmployeeManagementPage());
            //Application.Run(new CustomerManagementPage());
            //Application.Run(new BorrowHistryPage());
            //Application.Run(new BuyHistoryPage());


            // Employee
            //Application.Run(new EmployeeHomePage());
            //Application.Run(new EmployeeBookManagementPage());
            //Application.Run(new EmployeeBorrowHistryPage());
            //Application.Run(new ReturnBookPage());
            //Application.Run(new BorrowRequestPage());
            //Application.Run(new BuyPage());


            //customer
            //Application.Run(new AvailableBookPage());

        }
    }
}
