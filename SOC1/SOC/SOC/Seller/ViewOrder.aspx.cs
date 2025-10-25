using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SOC.Seller
{
    public partial class ViewOrder : System.Web.UI.Page
    {
        ViewOrderSupplierReference.OrderViewSellerSoapClient obj = new ViewOrderSupplierReference.OrderViewSellerSoapClient();
        protected void Page_Load(object sender, EventArgs e)
        {
         
                if (!IsPostBack)
                {
                    string supplierId = GetSupplierIDFromSession();

                    try
                    {
                        DataSet dsOrders = obj.GetOrdersBySupplier(supplierId);
                        if (dsOrders.Tables["Order_table"] != null && dsOrders.Tables["Order_table"].Rows.Count > 0)
                        {
                            gvOrders.DataSource = dsOrders.Tables["Order_table"];
                            gvOrders.DataBind();
                        }
                        else
                        {
                            gvOrders.DataSource = null;
                            gvOrders.DataBind();
                            lblMessage.Text = "No orders found for the specified supplier.";
                        }
                    }
                    catch (Exception ex)
                    {
                        lblMessage.Text = "An error occurred: " + ex.Message;
                    }
                }
            }

            private string GetSupplierIDFromSession()
        {
            // Implement logic to retrieve SupplierID from session or authentication context
            return "SE01"; // Replace with actual retrieval logic
        }

    }
       
  }
