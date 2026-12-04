namespace Ohara
{
    partial class EmployeeHomePage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnBorrowedBooks = new System.Windows.Forms.Button();
            this.btnBookShelf = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnConfirmBorrow = new System.Windows.Forms.Button();
            this.btnConfirmBuy = new System.Windows.Forms.Button();
            this.btnLogOut = new System.Windows.Forms.Button();
            this.txtWelcomeName = new System.Windows.Forms.TextBox();
            this.txtWelcomeID = new System.Windows.Forms.TextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.managementToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.booksToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.returnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.confirmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.borrowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnBorrowedBooks
            // 
            this.btnBorrowedBooks.Location = new System.Drawing.Point(224, 90);
            this.btnBorrowedBooks.Name = "btnBorrowedBooks";
            this.btnBorrowedBooks.Size = new System.Drawing.Size(97, 44);
            this.btnBorrowedBooks.TabIndex = 7;
            this.btnBorrowedBooks.Text = "Borrow History";
            this.btnBorrowedBooks.UseVisualStyleBackColor = true;
            this.btnBorrowedBooks.Click += new System.EventHandler(this.btnBorrowedBooks_Click);
            // 
            // btnBookShelf
            // 
            this.btnBookShelf.Location = new System.Drawing.Point(224, 40);
            this.btnBookShelf.Name = "btnBookShelf";
            this.btnBookShelf.Size = new System.Drawing.Size(97, 44);
            this.btnBookShelf.TabIndex = 4;
            this.btnBookShelf.Text = "Book Shelf";
            this.btnBookShelf.UseVisualStyleBackColor = true;
            this.btnBookShelf.Click += new System.EventHandler(this.btnBookShelf_Click);
            // 
            // btnReturn
            // 
            this.btnReturn.Location = new System.Drawing.Point(224, 190);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(97, 44);
            this.btnReturn.TabIndex = 8;
            this.btnReturn.Text = "Return";
            this.btnReturn.UseVisualStyleBackColor = true;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // btnConfirmBorrow
            // 
            this.btnConfirmBorrow.Location = new System.Drawing.Point(224, 140);
            this.btnConfirmBorrow.Name = "btnConfirmBorrow";
            this.btnConfirmBorrow.Size = new System.Drawing.Size(97, 44);
            this.btnConfirmBorrow.TabIndex = 9;
            this.btnConfirmBorrow.Text = "Confirm Borrow";
            this.btnConfirmBorrow.UseVisualStyleBackColor = true;
            this.btnConfirmBorrow.Click += new System.EventHandler(this.btnConfirmBorrow_Click);
            // 
            // btnConfirmBuy
            // 
            this.btnConfirmBuy.Location = new System.Drawing.Point(224, 240);
            this.btnConfirmBuy.Name = "btnConfirmBuy";
            this.btnConfirmBuy.Size = new System.Drawing.Size(97, 44);
            this.btnConfirmBuy.TabIndex = 10;
            this.btnConfirmBuy.Text = "Confirm Buy";
            this.btnConfirmBuy.UseVisualStyleBackColor = true;
            this.btnConfirmBuy.Click += new System.EventHandler(this.btnConfirmBuy_Click);
            // 
            // btnLogOut
            // 
            this.btnLogOut.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnLogOut.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogOut.Location = new System.Drawing.Point(12, 316);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(78, 30);
            this.btnLogOut.TabIndex = 11;
            this.btnLogOut.Text = "Log Out";
            this.btnLogOut.UseVisualStyleBackColor = false;
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // txtWelcomeName
            // 
            this.txtWelcomeName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWelcomeName.Location = new System.Drawing.Point(404, 27);
            this.txtWelcomeName.Name = "txtWelcomeName";
            this.txtWelcomeName.ReadOnly = true;
            this.txtWelcomeName.Size = new System.Drawing.Size(151, 22);
            this.txtWelcomeName.TabIndex = 12;
            // 
            // txtWelcomeID
            // 
            this.txtWelcomeID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWelcomeID.Location = new System.Drawing.Point(425, 55);
            this.txtWelcomeID.Name = "txtWelcomeID";
            this.txtWelcomeID.ReadOnly = true;
            this.txtWelcomeID.Size = new System.Drawing.Size(100, 22);
            this.txtWelcomeID.TabIndex = 13;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.managementToolStripMenuItem,
            this.confirmToolStripMenuItem,
            this.logOutToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(555, 24);
            this.menuStrip1.TabIndex = 14;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // managementToolStripMenuItem
            // 
            this.managementToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.booksToolStripMenuItem,
            this.returnToolStripMenuItem});
            this.managementToolStripMenuItem.Name = "managementToolStripMenuItem";
            this.managementToolStripMenuItem.Size = new System.Drawing.Size(125, 20);
            this.managementToolStripMenuItem.Text = "Manage And Return";
            // 
            // booksToolStripMenuItem
            // 
            this.booksToolStripMenuItem.Name = "booksToolStripMenuItem";
            this.booksToolStripMenuItem.Size = new System.Drawing.Size(109, 22);
            this.booksToolStripMenuItem.Text = "Books";
            this.booksToolStripMenuItem.Click += new System.EventHandler(this.booksToolStripMenuItem_Click);
            // 
            // returnToolStripMenuItem
            // 
            this.returnToolStripMenuItem.Name = "returnToolStripMenuItem";
            this.returnToolStripMenuItem.Size = new System.Drawing.Size(109, 22);
            this.returnToolStripMenuItem.Text = "Return";
            this.returnToolStripMenuItem.Click += new System.EventHandler(this.returnToolStripMenuItem_Click);
            // 
            // confirmToolStripMenuItem
            // 
            this.confirmToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.borrowToolStripMenuItem,
            this.buyToolStripMenuItem});
            this.confirmToolStripMenuItem.Name = "confirmToolStripMenuItem";
            this.confirmToolStripMenuItem.Size = new System.Drawing.Size(63, 20);
            this.confirmToolStripMenuItem.Text = "Confirm";
            // 
            // borrowToolStripMenuItem
            // 
            this.borrowToolStripMenuItem.Name = "borrowToolStripMenuItem";
            this.borrowToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
            this.borrowToolStripMenuItem.Text = "Borrow";
            this.borrowToolStripMenuItem.Click += new System.EventHandler(this.borrowToolStripMenuItem_Click);
            // 
            // buyToolStripMenuItem
            // 
            this.buyToolStripMenuItem.Name = "buyToolStripMenuItem";
            this.buyToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
            this.buyToolStripMenuItem.Text = "Buy";
            this.buyToolStripMenuItem.Click += new System.EventHandler(this.buyToolStripMenuItem_Click);
            // 
            // logOutToolStripMenuItem
            // 
            this.logOutToolStripMenuItem.Name = "logOutToolStripMenuItem";
            this.logOutToolStripMenuItem.Size = new System.Drawing.Size(62, 20);
            this.logOutToolStripMenuItem.Text = "Log Out";
            this.logOutToolStripMenuItem.Click += new System.EventHandler(this.logOutToolStripMenuItem_Click);
            // 
            // EmployeeHomePage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(555, 358);
            this.Controls.Add(this.txtWelcomeID);
            this.Controls.Add(this.txtWelcomeName);
            this.Controls.Add(this.btnLogOut);
            this.Controls.Add(this.btnConfirmBuy);
            this.Controls.Add(this.btnConfirmBorrow);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.btnBorrowedBooks);
            this.Controls.Add(this.btnBookShelf);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "EmployeeHomePage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EmployeeHomePage";
            this.Load += new System.EventHandler(this.EmployeeHomePage_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnBorrowedBooks;
        private System.Windows.Forms.Button btnBookShelf;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnConfirmBorrow;
        private System.Windows.Forms.Button btnConfirmBuy;
        private System.Windows.Forms.Button btnLogOut;
        private System.Windows.Forms.TextBox txtWelcomeName;
        private System.Windows.Forms.TextBox txtWelcomeID;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem managementToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem confirmToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem booksToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem returnToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem borrowToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem buyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logOutToolStripMenuItem;
    }
}