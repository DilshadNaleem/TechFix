using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SOC.Customer
{
    public partial class OrderItemCustomer : System.Web.UI.Page
    {
        CustomerServiceReference.CustomerManageSoapClient obj = new CustomerServiceReference.CustomerManageSoapClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtCustomerId.Text = obj.AutoOrderId();
                LoadCategories();
                BindGrid();

                DataSet dataSet = obj.getItemName();
                if (dataSet.Tables["Item_table"] != null)
                {
                    txtItemName.DataSource = dataSet.Tables["Item_table"];
                    txtItemName.DataTextField = "item_name";
                    txtItemName.DataValueField = "Item_ID";
                    txtItemName.DataBind();
                }
                
            }
        }

        private void LoadCategories()
        {
            DataSet ds = obj.getCategoryName();
            ddlCategory.DataSource = ds;
            ddlCategory.DataTextField = "CategoryName";
            ddlCategory.DataValueField = "CategoryId";
            ddlCategory.DataBind();
        }

        private DataTable GetItemsTable()
        {
            if (ViewState["ItemsTable"] == null)
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("ItemID");
                dt.Columns.Add("ItemName");
                dt.Columns.Add("Category");
                dt.Columns.Add("Price", typeof(double));
                dt.Columns.Add("Quantity", typeof(int));
                dt.Columns.Add("TotalPrice", typeof(double));
                ViewState["ItemsTable"] = dt;
            }
            return (DataTable)ViewState["ItemsTable"];
        }

        private void BindGrid()
        {
            gvItems.DataSource = GetItemsTable();
            gvItems.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
               
                string itemName = txtItemName.SelectedValue; // Ensure txtItemName is a DropDownList
                string category = ddlCategory.SelectedValue;
                double price = Convert.ToDouble(txtPrice.Text);
                int quantity = Convert.ToInt32(txtQuantity.Text);

                double totalPrice = price * quantity;

                DataTable dt = GetItemsTable();
                DataRow row = dt.NewRow();
               
                row["ItemName"] = itemName;
                row["Category"] = category;
                row["Price"] = price;
                row["Quantity"] = quantity;
                row["TotalPrice"] = totalPrice;
                dt.Rows.Add(row);

                BindGrid();
                ClearForm();

                txtLabel.Text = "Item Added Successfully";
                txtLabel.ForeColor = System.Drawing.Color.Green;
            }
            catch(Exception ex)
            {
                txtLabel.Text = "Error adding item: " + ex.Message;
                txtLabel.ForeColor = System.Drawing.Color.Red;
            }
        }

       

        

        private void ClearForm()
        {
            // Assuming txtItemName is a DropDownList
            if (txtItemName.Items.Count > 0)
            {
                txtItemName.SelectedIndex = -1; // Deselect any selected item
            }

            txtPrice.Text = "";
            txtQuantity.Text = "";
        }

        protected void gvItems_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Remove")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                DataTable dt = GetItemsTable();
                dt.Rows.RemoveAt(rowIndex);
                ViewState["ItemsTable"] = dt;
                BindGrid();
                txtLabel.Text = "Item removed successfully.";
                txtLabel.ForeColor = System.Drawing.Color.Green;
            }
        }


        private void LoadOrders()
        {
            DataSet ds = obj.GetItems();
            gvItems.DataSource = ds;
            gvItems.DataBind();
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                // Get the items from the GridView
                DataTable dt = GetItemsTable();
                if (dt.Rows.Count > 0)
                {
                    // Create a flag to check overall success
                    bool allItemsInserted = true;

                    foreach (DataRow row in dt.Rows)
                    {
                        string itemId = row["ItemID"].ToString();
                        string itemName = row["ItemName"].ToString();
                        string category = row["Category"].ToString();
                        double price = Convert.ToDouble(row["Price"]);
                        int quantity = Convert.ToInt32(row["Quantity"]);

                        // Call the service to insert each item
                        string result = obj.InsertItem(itemId, itemName, category, price, quantity);

                        if (result != "1") // Assuming 1 indicates success
                        {
                            allItemsInserted = false;
                            txtLabel.Text = "Error inserting item: " + result; // Display error message
                            txtLabel.ForeColor = System.Drawing.Color.Red;
                            break; // Exit loop on first error
                        }
                    }

                    if (allItemsInserted)
                    {
                        txtLabel.Text = "Order confirmed successfully.";
                        txtLabel.ForeColor = System.Drawing.Color.Green;

                        // Optionally, clear the items and reset form
                        ViewState["ItemsTable"] = null; // Clear ViewState
                        BindGrid(); // Refresh grid
                        ClearForm();
                        txtCustomerId.Text = obj.AutoOrderId(); // Generate new order ID
                    }
                }
                else
                {
                    txtLabel.Text = "No items to confirm.";
                    txtLabel.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                txtLabel.Text = "Error confirming order: " + ex.Message;
                txtLabel.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void txtItemName_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Get the selected item ID from the DropDownList
            string selectedItemId = txtItemName.SelectedValue;

            // Retrieve the price of the selected item from the database
            string query = "SELECT price FROM Item_table WHERE Item_ID = @ItemId";
            string SQLCon = "Data Source=DILSHAD\\SQLEXPRESS;Initial Catalog=TechFix;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(SQLCon))
                
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ItemId", selectedItemId);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        // Set the price in the TextBox
                        txtPrice.Text = result.ToString();
                    }
                    conn.Close();
                }
            }
        }

        protected void gvItems_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
