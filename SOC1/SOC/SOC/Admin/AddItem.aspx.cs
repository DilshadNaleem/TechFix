using SOC.WebServices;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace SOC.Admin
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        AdminItemReference.AddItemSoapClient obj = new AdminItemReference.AddItemSoapClient();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {       if(string.IsNullOrEmpty(txtItemId.Text))
                {
                    txtItemId.Text = obj.AutoItemID();
                }
                DataSet ds = obj.getItemName();

                if (ds.Tables["Category_table"].Rows.Count > 0)
                {
                    txtCategoryName.DataSource = ds.Tables["Category_table"];
                    txtCategoryName.DataTextField = "CategoryName"; 
                    txtCategoryName.DataValueField = "CategoryId";  
                    txtCategoryName.DataBind();
                }
                else
                {
                    lblText.Text = "No categories found.";
                }
            }

        }


        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtItemId.Text) ||
                string.IsNullOrEmpty(txtitemname.Text) ||
                string.IsNullOrEmpty(txtCategoryName.Text) ||
                string.IsNullOrEmpty(txtPrice.Text) ||
                string.IsNullOrEmpty(txtquantity.Text))
            {
                lblText.Text = "Error: All fields are required.";
                return;
            }

            int price, quantity;
            if (!int.TryParse(txtPrice.Text, out price) || !int.TryParse(txtquantity.Text, out quantity))
            {
                lblText.Text = "Error: Price and Quantity must be numeric.";
                return;
            }

            string CategoryId = obj.getItemID(txtCategoryName.Text);

            string value = obj.InsertItem(txtItemId.Text, txtitemname.Text, txtCategoryName.Text, Convert.ToInt32(txtPrice.Text), Convert.ToInt32(txtquantity.Text));

            int record;
            bool isNumeric = Int32.TryParse(value, out record);

            if (isNumeric && record >= 1)
            {
                lblText.Text = "Data Inserted";
            }
            else if (!isNumeric)
            {
                lblText.Text = "Error: " + value; 
            }
            else
            {
                lblText.Text = "Data not Found";
            }
        }


        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtItemId.Text) ||
               string.IsNullOrEmpty(txtitemname.Text) ||
               string.IsNullOrEmpty(txtCategoryName.Text) ||
               string.IsNullOrEmpty(txtPrice.Text) ||
               string.IsNullOrEmpty(txtquantity.Text))
            {
                lblText.Text = "Error: All fields are required.";
                return;
            }

            int price, quantity;
            if (!int.TryParse(txtPrice.Text, out price) || !int.TryParse(txtquantity.Text, out quantity))
            {
                lblText.Text = "Error: Price and Quantity must be numeric.";
                return;
            }
            string itemId = txtItemId.Text.Trim();
            string itemName = txtitemname.Text.Trim();

            lblText.Text = $"ID: {itemId}, Name: {itemName}";
            string result = obj.UpdateItem(itemId, itemName);
            int noRecords;

            if (int.TryParse(result, out noRecords))
            {
                if (noRecords > 0)
                    lblText.Text = "Record Successfully Updated";
                else
                    lblText.Text = "Record Failed to Update";
            }
            else
            {
                lblText.Text = "Error: " + result;
            }
        }

        protected void btnDelete_Click(object sender,EventArgs e)
        {
           
                // Validate input fields for deletion
                if (string.IsNullOrEmpty(txtItemId.Text) || string.IsNullOrEmpty(txtitemname.Text))
                {
                    lblText.Text = "Error: Item ID and Name are required.";
                    return;
                }

                string itemId = txtItemId.Text.Trim();
                string itemName = txtitemname.Text.Trim();

                // Call the DeleteItem method from the web service
                string result = obj.DeleteItem(itemId, itemName);
                int noRecords;

                // Check if the result is a number (number of affected rows)
                if (int.TryParse(result, out noRecords))
                {
                    if (noRecords > 0)
                        lblText.Text = "Record Successfully Deleted";
                    else
                        lblText.Text = "No record found to delete.";
                }
                else
                {
                    lblText.Text = result; // Display the error message returned from the web service
                }
            }

        }

    }
