using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace SOC.Seller
{
    public partial class itemSearch : System.Web.UI.Page
    {
        ViewOrderSupplierReference.OrderViewSellerSoapClient obj = new ViewOrderSupplierReference.OrderViewSellerSoapClient();
        protected void Page_Load(object sender, EventArgs e)
        {
           
            DataSet ds = obj.SearchProduct(txtItemName.Text);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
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