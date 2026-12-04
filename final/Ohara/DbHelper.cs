using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegistrationPage
{
    public class Result
    {
        public DataTable Data;
        public bool HasError;
        public string Message;
    }

    
    internal class DbHelper
    {
        public static SqlConnection con = new SqlConnection("Data Source=DESKTOP-LL8CB40\\SQLEXPRESS;Initial Catalog=Ohara;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");

        public static Result GetQuaryData(string query)
        {
            var result = new Result();

            try
            {

                con.Open();

                SqlDataAdapter adp = new SqlDataAdapter(query, con);
                DataSet dataset = new DataSet();

                adp.Fill(dataset);

                result.Data = dataset.Tables[0];

                
            }
            catch (Exception ex)
            {
               result.HasError = true;
               result.Message = ex.Message;
            }
            con.Close();
            return result;
        }


        public static Result ExecuteNonResultQuery(string query)
        {
            var result = new Result();
            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery(); 
            }
            catch (Exception ex)
            {
                result.HasError = true;
                result.Message = ex.Message;
            }
            con.Close();
            return result;
        }
    }
}
