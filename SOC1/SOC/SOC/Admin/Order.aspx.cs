using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SOC.Admin
{
    [Serializable] // This attribute makes the class serializable
    public class OrderItem
    {
        public string ItemName { get; set; }
        public string SellerName { get; set; }
        public int Quantity { get; set; }
    }

    public partial class Order : System.Web.UI.Page
    {
        OrderServiceReference.OrderServiceSoapClient obj = new OrderServiceReference.OrderServiceSoapClient();

        private List<OrderItem> OrderItems
        {
            get
            {
                if (ViewState["OrderItems"] == null)
                {
                    ViewState["OrderItems"] = new List<OrderItem>();
                }
                return (List<OrderItem>)ViewState["OrderItems"];
            }
            set
            {
                ViewState["OrderItems"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtorderId.Text = obj.AutoOrderId();

                // Bind item dropdown
                DataSet dsItems = obj.getItemName();
                if (dsItems.Tables["Item_table"] != null)
                {
                    ddlItemName.DataSource = dsItems.Tables["Item_table"];
                    ddlItemName.DataTextField = "item_name";
                    ddlItemName.DataValueField = "Item_ID";
                    ddlItemName.DataBind();
                }

                // Bind seller dropdown
                DataSet dsSellers = obj.SellerName();
                if (dsSellers.Tables["Supplier_table"] != null)
                {
                    ddlSellerName.DataSource = dsSellers.Tables["Supplier_table"];
                    ddlSellerName.DataTextField = "gmail";
                    ddlSellerName.DataValueField = "Supplier_ID";
                    ddlSellerName.DataBind();
                }
            }
        }

        protected void btnAddItem_Click(object sender, EventArgs e)
        {
            int quantity;
            if (int.TryParse(txtQuantity.Text, out quantity))
            {
                // Add item to the OrderItems list
                OrderItems.Add(new OrderItem
                {
                    ItemName = ddlItemName.SelectedItem.Text,
                    SellerName = ddlSellerName.SelectedItem.Text,
                    Quantity = quantity
                });

                // Bind updated list to GridView
                BindOrderItems();
            }
            else
            {
                lblText.Text = "Please enter a valid quantity.";
            }
        }

        protected void gvOrderItems_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Remove")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                if (index >= 0 && index < OrderItems.Count)
                {
                    // Remove item from the OrderItems list
                    OrderItems.RemoveAt(index);
                    BindOrderItems();
                }
            }
        }

        protected void btnSubmitOrder_Click(object sender, EventArgs e)
        {
            if (OrderItems.Count == 0)
            {
                lblText.Text = "No items to submit.";
                return;
            }

            try
            {
                foreach (var item in OrderItems)
                {
                    string value = obj.InsertOrder(txtorderId.Text, item.ItemName, item.SellerName, item.Quantity);
                    if (int.TryParse(value, out int norecords))
                    {
                        if (norecords <= 0)
                        {
                            lblText.Text = "Failed to Add";
                            return;
                        }
                    }
                    else
                    {
                        lblText.Text = "Unexpected response from InsertOrder: " + value;
                        return;
                    }
                }
                lblText.Text = "Record Successfully Added";
            }
            catch (Exception ex)
            {
                lblText.Text = "An error occurred: " + ex.Message;
            }
        }

        private void BindOrderItems()
        {
            gvOrderItems.DataSource = OrderItems;
            gvOrderItems.DataBind();
        }
    }
}
