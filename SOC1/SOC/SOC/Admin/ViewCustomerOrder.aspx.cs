using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace SOC.Admin
{       
    public partial class ViewCustomerOrder : System.Web.UI.Page
    {
        ViewCusOrderReference.ViewCustomerOrdersSoapClient obj = new ViewCusOrderReference.ViewCustomerOrdersSoapClient();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                try
                {
                    DataSet dsOrders = obj.GetAllOrders();
                    if (dsOrders.Tables["Customer_Order"] != null && dsOrders.Tables["Customer_Order"].Rows.Count > 0)
                    {
                        gvOrders.DataSource = dsOrders.Tables["Customer_Order"];
                        gvOrders.DataBind();
                    }
                    else
                    {
                        gvOrders.DataSource = null;
                        gvOrders.DataBind();
                        lblMessage.Text = "No Record found for the Specified Customer. ";
                    } 
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "An Error Occured " +ex.Message;
                }
            }
        }
        private string GetOrderIDFromSession()
        {
            return "COR001";
        }
    }
}