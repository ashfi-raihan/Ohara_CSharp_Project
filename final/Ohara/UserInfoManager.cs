using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace RegistrationPage
{
    public partial class UserInfoManager : Form
    {
        public UserInfoManager()
        {
            InitializeComponent();
        }

        public void ClearField()
        {
            txtID.Text = "To Be Filled Automatically";
            txtFullName.Text = txtPassword.Text = cbDept.Text = rtxtAddress.Text = "";

            rbMale.Checked = false;
            rbFemale.Checked = false;
            rbOther.Checked = false;

            rbPartTime.Checked = false;
            rbFullTime.Checked = false;

            cbCpp.Checked = false;
            cbJava.Checked = false;
            cbCS.Checked = false;

            this.dgvUserInfo.ClearSelection();

        }

        public void LoadUserInfoData()
        {

            string query = $"SELECT ID,FullName,Gender,Type FROM UserInfo ";
            var result = DbHelper.GetQuaryData(query);

            if(result.HasError)
            {
                MessageBox.Show(result.Message);
                return; 
            }
            DataTable dt = result.Data;
            this.dgvUserInfo.AutoGenerateColumns = false;
            this.dgvUserInfo.DataSource = dt;
            this.dgvUserInfo.ClearSelection();
            this.dgvUserInfo.Refresh();


            //try
            //{

            //    DbHelper.con.Open();

            //    string query = $"SELECT ID,FullName,Gender,Type FROM UserInfo ";

            //    SqlDataAdapter adp = new SqlDataAdapter(query, DbHelper.con);
            //    DataSet dataset = new DataSet();

            //    adp.Fill(dataset);

            //    DataTable dt = dataset.Tables[0];
            //    this.dgvUserInfo.AutoGenerateColumns = false;
            //    this.dgvUserInfo.DataSource = dt;
            //    this.dgvUserInfo.ClearSelection();
            //    this.dgvUserInfo.Refresh();

            //    DbHelper.con.Close();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
        }

        private void btnRefreash_Click(object sender, EventArgs e)
        {
            this.LoadUserInfoData();
            this.ClearField();
        }



        private void UserInfoManager_Load(object sender, EventArgs e)
        {
            this.LoadUserInfoData();
        }

        private void dgvUserInfo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.ClearField();

                var id = this.dgvUserInfo.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtID.Text = id;
                string query = $"SELECT * FROM UserInfo WHERE ID ={id}";

                var result = DbHelper.GetQuaryData(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                DataTable dt = result.Data;

                var name = dt.Rows[0]["FullName"].ToString();
                txtFullName.Text = name;

                var pass = dt.Rows[0]["Password"].ToString();
                txtPassword.Text = pass;

                var address = dt.Rows[0]["Address"].ToString();
                rtxtAddress.Text = address;

                var gender = dt.Rows[0]["Gender"].ToString();
                if (gender == "Male")
                    rbMale.Checked = true;
                else if (gender == "Female")
                    rbFemale.Checked = true;
                else
                    rbOther.Checked = true;

                var type = dt.Rows[0]["Type"].ToString();
                if (gender == "Part Time")
                    rbPartTime.Checked = true;
                else
                    rbFullTime.Checked = true;


                var skills = dt.Rows[0]["Skills"].ToString();
                var skillsArray = skills.Split(',');
                foreach (var skill in skillsArray)
                {
                    if (skill.Trim() == cbCpp.Text)
                    {
                        cbCpp.Checked = true;
                    }
                    if (skill.Trim() == cbJava.Text)
                    {
                        cbJava.Checked = true;
                    }
                    if (skill.Trim() == cbCS.Text)
                    {
                        cbCS.Checked = true;
                    }

                    var dept = dt.Rows[0]["Department"].ToString();
                    cbDept.SelectedItem = dept;

                    var dob = dt.Rows[0]["DateOfBirth"].ToString();
                    DateTime dtDob = Convert.ToDateTime(dob);
                    this.dtpDob.Value = dtDob;
                }

                DbHelper.con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = txtPassword.PasswordChar == '*' ? '\0' : '*';
            btnHide.Text = txtPassword.PasswordChar == '*' ? "Show" : "Hide";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearField();
        }



        private void btnNew_Click(object sender, EventArgs e)
        {
            this.ClearField();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var name = txtFullName.Text;
            if (String.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter your Fullname!");
                return;
            }

            var pass = txtPassword.Text;
            if (String.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Please enter your password!");
                return;
            }


            var gender = "";
            if (rbMale.Checked)
            {
                gender = rbMale.Text;
            }
            if (rbFemale.Checked)
            {
                gender = rbFemale.Text;
            }
            if (rbOther.Checked)
            {
                gender = rbOther.Text;
            }
            if (String.IsNullOrWhiteSpace(gender))
            {
                MessageBox.Show("Please enter your gender!");
                return;
            }


            var type = "";
            if (rbPartTime.Checked)
            {
                type = rbPartTime.Text;
            }
            if (rbFullTime.Checked)
            {
                type = rbFullTime.Text;
            }
            if (String.IsNullOrWhiteSpace(type))
            {
                MessageBox.Show("Please enter your Work type!");
                return;
            }


            string skills = "";
            if (cbCpp.Checked)
            {
                skills += cbCpp.Text;
            }
            if (cbJava.Checked)
            {
                skills += string.IsNullOrWhiteSpace(skills) ? cbJava.Text : "," + cbJava.Text;
            }
            if (cbCS.Checked)
            {
                skills += string.IsNullOrWhiteSpace(skills) ? cbCS.Text : "," + cbCS.Text;
            }
            if (String.IsNullOrWhiteSpace(skills))
            {
                MessageBox.Show("Please enter One Skill!");
                return;
            }


            var dept = cbDept.SelectedItem == null ? " " : cbDept.SelectedItem.ToString();
            if (String.IsNullOrWhiteSpace(dept))
            {
                MessageBox.Show("Please enter your department!");
                return;
            }



            var address = rtxtAddress.Text;
            var dob = this.dtpDob.Value;
            if(dob == null || dob == DateTime.MinValue || dob == DateTime.MaxValue)
            {
                MessageBox.Show("Please enter your date of birth!");
                return;
            }
            //var dobString = dob.ToString("yyyy-mm-dd");

            //bool checkAge = ((DateTime.Now - dob).TotalDays / 365) >= 18;
            //if (checkAge)
            //{
            //    MessageBox.Show("your age is above 18");
            //}

            try
            {

                string query = txtID.Text == "To Be Filled Automatically" ? $"Insert Into UserInfo VALUES('{name}','{pass}','{gender}','{type}','{skills}','{dept}','{address}','{dob}') " :
                    $"UPDATE UserInfo  SET FullName = '{name}', Password = '{pass}',Gender = '{gender}',Type = '{type}',Skills = '{skills}',Department = '{dept}', Address = '{address}' DataOfBirth = '{dob}'" +
                    $"where ID = {txtID.Text} ";

                var result = DbHelper.ExecuteNonResultQuery(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                LoadUserInfoData();
                MessageBox.Show("Saved!");
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

            ClearField();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(txtID.Text == "To Be Filled Automatically")
            {
                MessageBox.Show("Please select a row first!");
                return;
            }

            try
            {

                string query = $"Delete from UserInfo where ID = {txtID.Text} ";

                var result = DbHelper.ExecuteNonResultQuery(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                LoadUserInfoData();
                MessageBox.Show("Deleted!");
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

            ClearField();
        }
    }
}
