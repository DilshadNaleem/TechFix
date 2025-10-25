using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;

namespace SOC.WebServices
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class CustomerManage : System.Web.Services.WebService
    {
        private SqlConnection SQLCon;

        private SqlConnection GetConnection()
        {
            try
            {
                SQLCon = new SqlConnection("Data Source=DILSHAD\\SQLEXPRESS;Initial Catalog=TechFix;Integrated Security=True");
                SQLCon.Open();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error connecting to the database: " + ex.Message);
            }

            return SQLCon;
        }



        [WebMethod]
        public string AutoOrderId()
        {
            string newId = "COR001"; 

            try
            {
                GetConnection();
                SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(Order_ID), 'COR000') FROM Customer_Order", SQLCon);
                string lastId = cmd.ExecuteScalar().ToString(); // Get the maximum ID

                if (lastId.StartsWith("COR"))
                {
                    string idPart = lastId.Substring(3); // Get numeric part
                    int numericId = int.Parse(idPart);

                    numericId++; // Increment the numeric part
                    if (numericId < 10)
                        newId = "COR00" + numericId;
                    else if (numericId < 100)
                        newId = "COR0" + numericId;
                    else
                        newId = "COR" + numericId;
                }
            }
            catch (Exception ex)
            {
                // Log the exception
                newId = "Error: " + ex.Message;
            }

            return newId;
        }



        [WebMethod]
        public DataSet getCategoryName()
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection SQLCon = GetConnection())
                {
                    SqlCommand cmdItem = new SqlCommand("SELECT CategoryId, CategoryName FROM Category_table", SQLCon);
                    SqlDataAdapter da = new SqlDataAdapter(cmdItem);
                    da.Fill(ds, "Category_table");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Loading name: " + ex.Message);
            }
            return ds;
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
            catch(Exception ex)
            {
                Console.WriteLine("Error Loading Name " + ex.Message);
            }
            return ds;
        }




        [WebMethod]
        public string RemoveItem(string itemId)
        {
            int noRows = 0;
            try
            {
                using (SqlConnection SQLCon = GetConnection())
                {
                    string query = "DELETE FROM Customer_Order WHERE Order_ID = @ItemID";
                    using (SqlCommand cmd = new SqlCommand(query, SQLCon))
                    {
                        cmd.Parameters.AddWithValue("@ItemID", itemId);
                        noRows = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
            return noRows.ToString();
        }

        [WebMethod]
        public DataSet GetItems()
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection SQLCon = GetConnection())
                {
                    string query = "SELECT * FROM Customer_Order";
                    using (SqlCommand cmd = new SqlCommand(query, SQLCon))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(ds, "Cusomer_Order");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Loading items: " + ex.Message);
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
                using (SqlCommand cmd = new SqlCommand("SELECT item_name, Item_ID FROM Item_table WHERE Item_name = @ItemID", SQLCon))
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


        [WebMethod]
        public string InsertItem(string itemId, string itemName, string category, double price, int quantity)
        {
            int noRows = 0;
            try
            {
                string newOrderId = AutoOrderId(); // Generate new Order_ID
                using (SqlConnection SQLCon = GetConnection())
                {
                    double totalPrice = price * quantity;

                    string query = "INSERT INTO Customer_Order(Order_ID, Category_name, item_name, quantity, total_price) VALUES (@OrderID, @Category, @ItemName, @Quantity, @TotalPrice)";
                    using (SqlCommand cmd = new SqlCommand(query, SQLCon))
                    {
                        cmd.Parameters.AddWithValue("@OrderID", newOrderId); // Use generated Order_ID
                        cmd.Parameters.AddWithValue("@Category", category);
                        cmd.Parameters.AddWithValue("@ItemName", itemName);
                        cmd.Parameters.AddWithValue("@Quantity", quantity);
                        cmd.Parameters.AddWithValue("@TotalPrice", totalPrice);
                        noRows = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
            return noRows.ToString();
        }


    }
}
