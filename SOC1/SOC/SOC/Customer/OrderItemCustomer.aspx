<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OrderItemCustomer.aspx.cs" Inherits="SOC.Customer.OrderItemCustomer" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Order Items</title>
    <script type="text/javascript">
        function confirmDeletion() {
            return confirm('Are you sure you want to remove this item?');
            }
        }
    </script>

    <style>
       body {
    font-family: 'Arial', sans-serif;
    background-color: #f2f2f2;
    color: #333;
    margin: 0;
    padding: 20px;
}

h2 {
    text-align: center;
    color: #2c3e50;
    font-size: 32px;
    margin-bottom: 20px;
}

form {
    max-width: 800px;
    margin: 0 auto;
    background-color: #ffffff;
    padding: 30px;
    border-radius: 10px;
    box-shadow: 0 8px 16px rgba(0, 0, 0, 0.1);
}

label {
    display: block;
    font-size: 16px;
    color: #555;
    margin-bottom: 8px;
}

asp\:textbox, asp\:dropdownlist {
    width: 100%;
    padding: 10px;
    font-size: 14px;
    border: 1px solid #ddd;
    border-radius: 4px;
    margin-bottom: 20px;
    box-sizing: border-box;
}

asp\:button {
    background-color: #3498db;
    color: white;
    border: none;
    padding: 10px 20px;
    font-size: 16px;
    cursor: pointer;
    border-radius: 4px;
    transition: background-color 0.3s ease;
    display: inline-block;
    margin-top: 10px;
}

asp\:button:hover {
    background-color: #2980b9;
}

asp\:gridview {
    width: 100%;
    border-collapse: collapse;
    margin-top: 20px;
}

asp\:gridview th, asp\:gridview td {
    padding: 12px 15px;
    border: 1px solid #ddd;
    text-align: left;
    font-size: 14px;
}

asp\:gridview th {
    background-color: #3498db;
    color: white;
    font-weight: bold;
}

asp\:gridview tr:nth-child(even) {
    background-color: #f9f9f9;
}

asp\:gridview tr:hover {
    background-color: #ecf0f1;
}

asp\:gridview .btnRemove {
    background-color: #e74c3c;
    color: white;
    padding: 5px 10px;
    border: none;
    border-radius: 4px;
    cursor: pointer;
    transition: background-color 0.3s ease;
}

asp\:gridview .btnRemove:hover {
    background-color: #c0392b;
}

#txtLabel {
    width: 100%;
    padding: 10px;
    font-size: 14px;
    margin-top: 20px;
    border: 1px solid #ddd;
    border-radius: 4px;
    background-color: #f9f9f9;
}

div {
    margin-bottom: 20px;
}


    </style>
</head>
<body>
    <form id="form1" runat="server">
         <div>
            <h2>Order Management</h2>
            <!-- Customer ID -->
            <label>Order ID:</label>
            <asp:TextBox ID="txtCustomerId" runat="server" ReadOnly ="True"></asp:TextBox>
            <br /><br />

            <!-- Item Name -->
            <label>Item Name:</label>
            <asp:DropDownList ID="txtItemName" runat="server" AutoPostBack="True" OnSelectedIndexChanged="txtItemName_SelectedIndexChanged"></asp:DropDownList>
            <br /><br />

            <!-- Category -->
            <label>Category:</label>
            <asp:DropDownList ID="ddlCategory" runat="server"></asp:DropDownList>
            <br /><br />

            <!-- Price -->
            <label>Price (INR):</label>
            <asp:TextBox ID="txtPrice" runat="server" ReadOnly="True"></asp:TextBox>
            <br /><br />

            <!-- Quantity -->
            <label>Quantity:</label>
            <asp:TextBox ID="txtQuantity" runat="server"></asp:TextBox>
            <br /><br />

            <!-- Add Button -->
            <asp:Button ID="btnAdd" runat="server" Text="Add Item" OnClick="btnAdd_Click" />

            <!-- GridView to display added items -->
            <asp:GridView ID="gvItems" runat="server" AutoGenerateColumns="False" OnRowCommand="gvItems_RowCommand">
                <Columns>
                    <asp:BoundField DataField="ItemID" HeaderText="Item ID" />
                    <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                    <asp:BoundField DataField="Category" HeaderText="Category" />
                    <asp:BoundField DataField="Price" HeaderText="Price (INR)" />
                    <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                    <asp:BoundField DataField="TotalPrice" HeaderText="Total Price (INR)" />
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:Button ID="btnRemove" runat="server" CommandName="Remove" CommandArgument='<%# Container.DataItemIndex %>' Text="Remove" OnClientClick="return confirmDeletion();" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            <br /><br />

            <!-- Confirm Button -->
            <asp:Button ID="btnConfirm" runat="server" Text="Confirm Orders" OnClick="btnConfirm_Click" />
            
            <!-- Feedback Label -->
            <asp:TextBox ID="txtLabel" runat="server" ReadOnly="True"></asp:TextBox>
        </div>
    </form>
</body>
</html>
