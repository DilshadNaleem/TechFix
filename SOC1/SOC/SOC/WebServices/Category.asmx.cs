using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace SOC.WebServices
{
    /// <summary>
    /// Summary description for Category
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class Category : System.Web.Services.WebService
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
        public string AutoCategoryId()
        {
            string CategoryId = null;

            try
            {
                GetConnection();
                SqlCommand cmd = new SqlCommand(" Select CategoryId from  Category_table", SQLCon);
                SqlDataReader dr = cmd.ExecuteReader();
                string id = ""
; bool records = dr.HasRows;
                if (records)
                {

                    while (dr.Read())
                    {

                        id = dr[0].ToString();

                    }
                    string IdString = id.Substring(1);
                    int CTR = Int32.Parse(IdString);
                    if (CTR >= 1 && CTR < 9)
                    {
                        CTR = CTR + 1;
                        CategoryId = "C00" + CTR;
                    }
                    else if (CTR >= 10 && CTR < 99)
                    {
                        CTR = CTR + 1;
                        CategoryId = "C0" + CTR;

                    }
                    else if (CTR > 99)
                    {
                        CTR = CTR + 1;
                        CategoryId = "C" + CTR;
                    }

                }

                else
                {
                    CategoryId = "C001";
                }
                dr.Close();

            }
            catch (Exception e1)
            {
                CategoryId = e1.ToString();
            }
            return CategoryId;
        }

        [WebMethod]
        public string insertCategory(string CategoryId, string CategoryName)
        {
            int NoRows = 0;

            try
            {
                GetConnection();
                SqlCommand cmd = new SqlCommand("insert into Category_table values ('" + CategoryId + "' , '" + CategoryName + "');", SQLCon);
                NoRows = cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
            return NoRows.ToString();
        }


        [WebMethod]
        public string DeleteCategory(string id, string name)
        {
            int noRows = 0;
            try
            {
                GetConnection();
                SqlCommand cmd = new SqlCommand("DELETE FROM Category_table WHERE CategoryId = @id AND Categoryname = @name", SQLCon);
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
        public string UpdateCategory(string id, string name)
        {
            int noRows = 0;
            try
            {
                GetConnection();
                SqlCommand cmd = new SqlCommand("UPDATE  Category_table SET Categoryname = @name WHERE CategoryId = @id", SQLCon);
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
        public DataSet SearchCategory(string id, string name)
        {
            DataSet ds = new DataSet();
            try
            {
                GetConnection();
                string query = "SELECT CategoryId, Categoryname FROM Category_table WHERE CategoryId = @id OR Categoryname = @name";
                SqlCommand cmd = new SqlCommand(query, SQLCon);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", name);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
            }
            catch (Exception ex)
            {
                throw new Exception("Error during search: " + ex.Message);
            }
            return ds;
        }
    }
}
