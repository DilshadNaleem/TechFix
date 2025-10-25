<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Order.aspx.cs" Inherits="SOC.Admin.Order" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Order Items</title>
    <script type="text/javascript">
        function removeOrder(index) {
            document.getElementById("hdnRemoveIndex").value = index;
            document.getElementById("btnRemove").click();
        }
    </script>
    <style>
     body {
            font-family: Arial, sans-serif;
            background-color: #f4f4f4;
            margin: 0;
            padding: 0;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
        }

        form {
            background-color: #fff;
            border-radius: 8px;
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
            padding: 20px;
            width: 80%;
            max-width: 700px;
        }

        h1 {
            color: #333;
            margin-bottom: 20px;
            text-align: center;
        }

        table {
            width: 100%;
            border-spacing: 15px;
            margin-bottom: 20px;
        }

        td {
            padding: 10px;
            vertical-align: middle;
        }

        h3 {
            margin: 0;
            color: #555;
        }

        .textbox, .dropdown {
            width: 100%;
            padding: 10px;
            border: 1px solid #ced4da;
            border-radius: 4px;
            font-size: 16px;
        }

        .button-container {
            text-align: center;
            margin-top: 20px;
        }

        .btn {
            background-color: #007bff;
            border: none;
            border-radius: 5px;
            color: #fff;
            cursor: pointer;
            font-size: 16px;
            padding: 10px 20px;
            margin: 5px;
            transition: background-color 0.3s ease;
        }

        .btn:hover {
            background-color: #0056b3;
        }

        .btn:active {
            background-color: #003d7a;
        }

        .btn-submit {
            background-color: #28a745;
        }

        .btn-submit:hover {
            background-color: #218838;
        }

        .btn-remove {
            background-color: #dc3545;
            padding: 8px 16px;
        }

        .btn-remove:hover {
            background-color: #c82333;
        }

        .gridview {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }

        .gridview th, .gridview td {
            padding: 10px;
            border: 1px solid #dee2e6;
            text-align: center;
        }

        .gridview th {
            background-color: #007bff;
            color: #fff;
        }

        .gridview td {
            background-color: #f9f9f9;
        }

        .gridview tr:nth-child(even) td {
            background-color: #f1f1f1;
        }

        .label-error {
            color: #dc3545;
            font-size: 14px;
            text-align: center;
            margin-top: 10px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Order Items</h1>
            <table>
                <tr>
                    <td><h3>Order ID : </h3></td>
                    <td><asp:TextBox ID="txtorderId" runat="server"></asp:TextBox></td>
                </tr>
                <tr>
                    <td><h3>Item Name: </h3></td>
                    <td><asp:DropDownList ID="ddlItemName" runat="server"></asp:DropDownList></td>
                </tr>
                <tr>
                    <td><h3>Seller Name: </h3></td>
                    <td><asp:DropDownList ID="ddlSellerName" runat="server"></asp:DropDownList></td>
                </tr>
                <tr>
                    <td><h3>Quantity: </h3></td>
                    <td><asp:TextBox ID="txtQuantity" runat="server"></asp:TextBox></td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Button ID="btnAddItem" Text="Add Item" runat="server" OnClick="btnAddItem_Click" />
                    </td>
                </tr>
            </table>

            <asp:GridView ID="gvOrderItems" runat="server" AutoGenerateColumns="False" OnRowCommand="gvOrderItems_RowCommand">
                <Columns>
                    <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                    <asp:BoundField DataField="SellerName" HeaderText="Seller Name" />
                    <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:Button ID="btnRemove" runat="server" Text="Remove" CommandName="Remove" CommandArgument="<%# Container.DataItemIndex %>" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>

            <asp:HiddenField ID="hdnOrderItems" runat="server" />
            <asp:Button ID="btnSubmitOrder" Text="Submit Order" runat="server" OnClick="btnSubmitOrder_Click" />
            <asp:Label ID="lblText" Text="" ForeColor="Red" runat="server"></asp:Label>
        </div>
    </form>
</body>
</html>
