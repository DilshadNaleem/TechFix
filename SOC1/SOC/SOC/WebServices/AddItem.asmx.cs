using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Policy;
using System.Web.Services;

namespace SOC.WebServices
{
    /// <summary>
    /// Summary description for AddItem
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
    // [System.Web.Script.Services.ScriptService]
    public class AddItem : System.Web.Services.WebService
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
        public string AutoItemID()
        {
            string itemid = null;

            try
            {
                using (SqlConnection SQLCon = GetConnection())
                {
                    if (SQLCon == null || SQLCon.State != ConnectionState.Open)
                    {
                        throw new Exception("Database connection is not available.");
                    }

                    // SQL Command to fetch the latest Item_ID
                    SqlCommand cmd = new SqlCommand("SELECT TOP 1 Item_ID FROM Item_table ORDER BY Item_ID DESC", SQLCon);
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        string id = dr["Item_ID"].ToString();
                        dr.Close();

                        // Extracting numeric part and incrementing
                        string IdString = id.Substring(2);  // Assuming the ID has the format "IT001"
                        if (int.TryParse(IdString, out int CTR))
                        {
                            CTR++;  // Increment the ID

                            // Formatting the new ID based on the incremented value
                            if (CTR < 10)
                                itemid = "IT00" + CTR;
                            else if (CTR < 100)
                                itemid = "IT0" + CTR;
                            else
                                itemid = "IT" + CTR;
                        }
                        else
                        {
                            throw new Exception("The ID format is not valid.");
                        }
                    }
                    else
                    {
                        // No records found, start with the first ID
                        itemid = "IT001";
                    }
                }
            }
            catch (Exception ex)
            {
                // Capture and return the error message
                itemid = "Error: " + ex.Message;
            }

            return itemid;
        }


        [WebMethod]
        
        public DataSet getItemName()
        {
            DataSet ds = new DataSet();
            try
            {
                GetConnection();
                SqlCommand cmdItem = new SqlCommand("SELECT CategoryId, CategoryName FROM Category_table", SQLCon);
                SqlDataAdapter da = new SqlDataAdapter(cmdItem);
                da.Fill(ds, "Category_table");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Loading name: " + ex.Message);
            }
            return ds;
        }


        [WebMethod]
        public string getItemID(string itemname)
        {
            string itemId = "";
            try
            {
                GetConnection();
                SqlCommand cmd = new SqlCommand("SELECT Item_ID from item_name WHERE item_name = '" + itemname + "'", SQLCon);
                SqlDataReader dr = cmd.ExecuteReader();

                Boolean records = dr.HasRows;

                if(records)
                {
                    while(dr.Read())
                    {
                        itemId = dr[0].ToString();
                    }
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Searching Category Name " + ex);
            }
            return itemId;
        }

        [WebMethod]
        public string InsertItem(string itemId,string itemname, string category, int price, int quantity)
        {
            int noRows = 0;

            try
            {
                GetConnection();
                SqlCommand cmd = new SqlCommand("INSERT INTO Item_table VALUES ('"+ itemId +"','" + itemname +"','"+category+"'," + price + ","+ quantity + ");",SQLCon);
                noRows = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
            return noRows.ToString();
                
        }

        [WebMethod]
        public DataSet SearchProduct(string itemid)
        {
            DataSet ds = new DataSet();
            try
            {
                GetConnection();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Item_table WHERE Item_name = @ItemID", SQLCon))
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

        public string DeleteItem(string id, string name)
        {
            int noRows = 0;
            try
            {
                GetConnection();
                SqlCommand cmd = new SqlCommand("DELETE FROM Item_table WHERE Item_ID = @id AND item_name = @name", SQLCon);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", name);
                noRows = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
            return noRows.ToString();
        }
        [WebMethod]
        public string UpdateItem(string id, string name)
        {
            int noRows = 0;
            try
            {
                GetConnection();
                SqlCommand cmd = new SqlCommand("UPDATE  Item_table SET Item_name = @name WHERE Item_Id = @id", SQLCon);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", name);
                noRows = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
            return noRows.ToString();
        }

       
    }
}
