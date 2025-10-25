using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SOC.Admin
{
    public partial class Categories : System.Web.UI.Page
    {
        CategoryReference.CategorySoapClient obj = new CategoryReference.CategorySoapClient();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (string.IsNullOrEmpty(txtCategoryId.Text))
                {
                    txtCategoryId.Text = obj.AutoCategoryId();
                }
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string value = obj.insertCategory(txtCategoryId.Text, txtCategoryName.Text);
            int norecords = Int32.Parse(value);


            if (norecords > 0)

                lblText.Text = "Record Successfully Added";

            else
            {
                lblText.Text = "Record Fail to Added";
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string categoryId = txtCategoryId.Text.Trim();  // Trim any extra spaces
            string categoryName = txtCategoryName.Text.Trim();

            // Add a temporary label to display the values for debugging
            lblText.Text = $"ID: {categoryId}, Name: {categoryName}";

            string result = obj.UpdateCategory(categoryId, categoryName);
            int norecords;

            if (int.TryParse(result, out norecords))
            {
                if (norecords > 0)
                    lblText.Text = "Record Successfully Updated";
                else
                    lblText.Text = "Record Failed to Update";
            }
            else
            {
                lblText.Text = "Error: " + result;  // Show the error message from the web service
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string categoryid = txtCategoryId.Text.Trim();
            string categoryname = txtCategoryName.Text.Trim();

            DataSet ds = obj.SearchCategory(categoryid, categoryname);

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                gvCategories.DataSource = ds;
                gvCategories.DataBind();
                gvCategories.Visible = true;
                lblText.Text = "Search Results:";
            }
            else
            {
                gvCategories.Visible = false;
                lblText.Text = "No records found.";
            }
        }
    }
}