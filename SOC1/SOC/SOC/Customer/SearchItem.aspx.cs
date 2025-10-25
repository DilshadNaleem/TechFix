using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SOC.Customer
{
    public partial class SearchItem : System.Web.UI.Page
    {
        CustomerServiceReference.CustomerManageSoapClient obj = new CustomerServiceReference.CustomerManageSoapClient();
        protected void Page_Load(object sender, EventArgs e)
        {

            DataSet ds = obj.SearchProduct(txtItemName.Text);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                // Debugging output
                lblText.Text = "Results found: " + ds.Tables[0].Rows.Count.ToString();
                dlItem.DataSource = ds;
                dlItem.DataBind();
            }
            else
            {
                lblText.Text = "No results found.";
            }
        }
    }
}