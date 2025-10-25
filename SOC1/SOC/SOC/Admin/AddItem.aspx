<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddItem.aspx.cs" Inherits="SOC.Admin.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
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
            max-width: 600px;
        }

        h1 {
            color: #333;
            margin-bottom: 20px;
            text-align: center;
        }

        table {
            width: 100%;
            border-spacing: 10px;
        }

        td {
            padding: 10px;
            vertical-align: middle;
        }

        h3 {
            margin: 0;
            color: #555;
        }

        .auto-style1 {
            text-align: center;
        }

        .btn {
            background-color: #007bff;
            border: none;
            border-radius: 5px;
            color: #fff;
            cursor: pointer;
            font-size: 16px;
            padding: 10px 20px;
            transition: background-color 0.3s ease;
        }

        .btn:hover {
            background-color: #0056b3;
        }

        .btn:active {
            background-color: #003d7a;
        }

        .btn-update {
            background-color: #28a745;
        }

        .btn-update:hover {
            background-color: #218838;
        }

        .btn-delete {
            background-color: #dc3545;
        }

        .btn-delete:hover {
            background-color: #c82333;
        }

        .label-error {
            color: #dc3545;
            font-size: 14px;
            margin-top: 10px;
            text-align: center;
        }

        .dropdown {
            width: 100%;
            padding: 8px;
            border: 1px solid #ced4da;
            border-radius: 4px;
            font-size: 16px;
        }

        .textbox {
            width: 100%;
            padding: 8px;
            border: 1px solid #ced4da;
            border-radius: 4px;
            font-size: 16px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
             <h1>Add Item to Interface</h1>
 <table>
     <tr>
         <td><h3>Item ID: </h3></td>
         <td><asp:TextBox ID="txtItemId" runat="server"></asp:TextBox></td>
     </tr>

     <tr>
         <td><h3>Item Name: </h3></td>
         <td>
             <asp:TextBox ID="txtitemname" runat="server"></asp:TextBox></td>
     </tr>

     <tr>
         <td><h3>Category Name</h3></td>
         <td><asp:DropdownList ID="txtCategoryName" runat="server"></asp:DropdownList></td>
     </tr>

     <tr>
         <td><h3>Price LKR:</h3></td>
         <td><asp:TextBox ID="txtPrice" runat="server"></asp:TextBox></td>
     </tr>

     <tr>
         <td><h3>Quantity: </h3></td>
         <td><asp:TextBox ID="txtquantity" runat="server"></asp:TextBox></td>
     </tr>

     <tr>
         <td class="auto-style1"><asp:Button ID="btnAdd" runat="server" Text="Add Item" OnClick="btnAdd_Click"/></td>
          <td> <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" style="height: 29px" /></td>
          <td> <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" style="height: 29px" /></td>
 
     </tr>

     <tr>
         <td><asp:Label ID="lblText" runat="server" Text="" ForeColor="Red"> </asp:Label></td>
     </tr>
 </table>
        </div>
    </form>
</body>
</html>
