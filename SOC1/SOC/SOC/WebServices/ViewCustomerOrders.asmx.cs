using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Services;

namespace SOC.WebServices
{
    /// <summary>
    /// Web service to view customer orders.
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    [System.Web.Script.Services.ScriptService]  // Uncomment this if you want to call from JavaScript
    public class ViewCustomerOrders : System.Web.Services.WebService
    {
        private string GetConnectionString()
        {
            // You should retrieve the connection string from a configuration file
            return "Data Source=DILSHAD\\SQLEXPRESS;Initial Catalog=TechFix;Integrated Security=True";
        }

        private SqlConnection GetConnection()
        {
            SqlConnection SQLCon = null;
            try
            {
                SQLCon = new SqlConnection(GetConnectionString());
                SQLCon.Open();
            }
            catch (Exception ex)
            {
                // Log the exception properly
                // Consider using a logging framework or logging to a file/database
                Console.WriteLine("Error connecting to the database: " + ex.Message);
                throw;  // Re-throw the exception to let the caller handle it
            }

            return SQLCon;
        }
        [WebMethod]
        public DataSet GetAllOrders()
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    string query = "SELECT * FROM Customer_Order"; // Adjust the table name if necessary
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(ds, "Customer_Order");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception properly
                Console.WriteLine("Error Retrieving Orders: " + ex.Message);
                throw new ApplicationException("An error occurred while retrieving orders.", ex);
            }
            return ds;
        }
    }
}
