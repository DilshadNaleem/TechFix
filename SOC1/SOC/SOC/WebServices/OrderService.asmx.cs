using SOC.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace SOC.WebServices
{
    /// <summary>
    /// Summary description for OrderService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class OrderService : System.Web.Services.WebService
    {
        SqlConnection SQLCon;
        private static List<string> orders = new List<string>();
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
        public string AutoOrderId()
        {
            string orderId = "ODR001"; // Default value for the very first record

            try
            {
                GetConnection();
                SqlCommand cmd = new SqlCommand("SELECT Order_id FROM Order_table ORDER BY Order_id DESC", SQLCon); // Sort to get the latest order
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    string id = dr["Order_id"].ToString();

                    // Assuming Order_id has a format like "ODR001", "ODR002", etc.
                    if (id.Length > 3)
                    {
                        string idString = id.Substring(3); // Remove "ODR" prefix
                        if (int.TryParse(idString, out int currentId))
                        {
                            currentId++;
                            if (currentId < 10)
                            {
                                orderId = "ODR00" + currentId;
                            }
                            else if (currentId < 100)
                            {
                                orderId = "ODR0" + currentId;
                            }
                            else
                            {
                                orderId = "ODR" + currentId;
                            }
                        }
                        else
                        {
                            // Handle case where the idString is not a valid integer
                            throw new FormatException("Order_id format is invalid.");
                        }
                    }
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                // Log or handle the exception
                orderId = "Error: " + ex.Message;
            }
            return orderId;
        }


        [WebMethod]
        public string InsertOrder(string OrderId, string items, string SupplierName, int quantity)
        {
            int NoRows = 0;

            try
            {
                GetConnection();
                string query = "INSERT INTO Order_table (Order_id, items, Supplier_ID, quantity) VALUES (@OrderId, @Items, @SupplierName, @Quantity)";

                using (SqlCommand cmd = new SqlCommand(query, SQLCon))
                {
                    cmd.Parameters.AddWithValue("@OrderId", OrderId);
                    cmd.Parameters.AddWithValue("@Items", items);
                    cmd.Parameters.AddWithValue("@SupplierName", SupplierName);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);

                    NoRows = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException sqlEx)
            {
                // Log SQL exception details
                return "SQL Error: " + sqlEx.Message;
            }
            catch (Exception ex)
            {
                // Log general exception details
                return "Error: " + ex.Message;
            }
            return NoRows.ToString();
        }

        [WebMethod]
        public DataSet getItemName()
        {
            DataSet ds = new DataSet();
            try
            {
                GetConnection();
                SqlCommand cmdItem = new SqlCommand("SELECT Item_ID,item_name FROM Item_table", SQLCon);
                SqlDataAdapter da = new SqlDataAdapter(cmdItem);
                da.Fill(ds, "Item_table");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Loading Name " + ex.Message);
            }
            return ds;
        }

        [WebMethod]
        public DataSet SellerName()
        {
            DataSet ds = new DataSet();
            try
            {
                GetConnection();
                if (SQLCon.State == System.Data.ConnectionState.Closed)
                {
                    SQLCon.Open(); // Ensure the connection is open
                }

                SqlCommand cmdItem = new SqlCommand("SELECT Supplier_ID, gmail FROM Supplier_table", SQLCon);
                SqlDataAdapter da = new SqlDataAdapter(cmdItem);
                da.Fill(ds, "Supplier_table");
            }
            catch (Exception ex)
            {
                // Log or display the error message
                Console.WriteLine("Error Loading Names: " + ex.Message);
                // You might want to rethrow the exception or return an appropriate error message
                throw new ApplicationException("An error occurred while loading seller names.", ex);
            }
            finally
            {
                if (SQLCon.State == System.Data.ConnectionState.Open)
                {
                    SQLCon.Close(); // Ensure the connection is closed
                }
            }
            return ds;
        }

    }
}
