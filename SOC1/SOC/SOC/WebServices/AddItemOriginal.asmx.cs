using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace SOC.WebServices
{
    /// <summary>
    /// Summary description for AddItemOriginal
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class AddItemOriginal : System.Web.Services.WebService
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
                SqlCommand cmd = new SqlCommand(" SELECT ItemId FROM AddItem_table", SQLCon);
                SqlDataReader dr = cmd.ExecuteReader();
                string id = ""
;                bool records = dr.HasRows;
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
                        CategoryId = "IT00" + CTR;
                    }
                    else if (CTR >= 10 && CTR < 99)
                    {
                        CTR = CTR + 1;
                        CategoryId = "IT0" + CTR;

                    }
                    else if (CTR > 99)
                    {
                        CTR = CTR + 1;
                        CategoryId = "IT" + CTR;
                    }

                }

                else
                {
                    CategoryId = "IT001";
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
                SqlCommand cmd = new SqlCommand("insert into AddItem_table values ('" + CategoryId + "' , '" + CategoryName + "');", SQLCon);
                NoRows = cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
            return NoRows.ToString();
        }
    }
}
