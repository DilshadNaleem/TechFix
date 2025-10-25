using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace SOC.WebServices
{
    /// <summary>
    /// Summary description for OrderViewSeller
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class OrderViewSeller : System.Web.Services.WebService
    {
        SqlConnection SQLCon;
        public SqlConnection GetConnection()
        {

            try
            {
                SQLCon = new SqlConnection("Data Source=DILSHAD\\SQLEXPRESS;Initial Catalog=TechFix;Integrated Security=True");

                SQLCon.Open();
            }
            catch (Exception ex)
            {
                // Log the exception, consider throwing it again or handling it accordingly
                Console.WriteLine("Error connecting to the database: " + ex.Message);
            }

            return SQLCon;
        }

        [WebMethod]
        public DataSet GetOrdersBySupplier(string supplierId)
        {
            DataSet ds = new DataSet();
            try
            {
                GetConnection();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Order_table ", SQLCon);
                cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds, "Order_table");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Retrieving Orders: " + ex.Message);
                throw new ApplicationException("An error occurred while retrieving orders.", ex);
            }
            finally
            {
                if (SQLCon.State == System.Data.ConnectionState.Open)
                {
                    SQLCon.Close();
                }
            }
            return ds;
        }


        [WebMethod]
        public DataSet SearchProduct(string itemid)
        {
            DataSet ds = new DataSet();
            try
            {
                GetConnection();
                using (SqlCommand cmd = new SqlCommand("SELECT item_name FROM Item_table WHERE Item_name = @ItemID", SQLCon))
                {
                    cmd.Parameters.AddWithValue("@ItemID", itemid);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds, "Item_table");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Searching Data " + ex);
            }
            return ds;

        }
        }
}
