<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Categories.aspx.cs" Inherits="SOC.Admin.Categories" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Category Management</title>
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

        h2 {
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

        .btn-search {
            background-color: #17a2b8;
        }

        .btn-search:hover {
            background-color: #138496;
        }

        .label-error {
            color: #dc3545;
            font-size: 14px;
            margin-top: 10px;
            text-align: center;
        }

        .textbox {
            width: 100%;
            padding: 8px;
            border: 1px solid #ced4da;
            border-radius: 4px;
            font-size: 16px;
        }

        .dropdown {
            width: 100%;
            padding: 8px;
            border: 1px solid #ced4da;
            border-radius: 4px;
            font-size: 16px;
        }

        .gridview {
            margin-top: 20px;
            width: 100%;
            border-collapse: collapse;
        }

        .gridview th, .gridview td {
            padding: 10px;
            border: 1px solid #dee2e6;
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
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Category Form</h2>
            <table>
                <tr>
                    <td><h3>Category ID</h3></td>
                    <td><asp:TextBox ID="txtCategoryId" runat="server" ReadOnly="false"></asp:TextBox></td>
                </tr>
                <tr>
                    <td><h3>Category Name</h3></td>
                    <td><asp:TextBox ID="txtCategoryName" runat="server"></asp:TextBox></td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
                    </td>
                    <td>
                        <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" style="height: 29px" />
                    </td>
                    <td>
                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
                    </td>
                </tr>
            </table>
            <asp:Label ID="lblText" runat="server" Text="" ForeColor="Red"></asp:Label>
            <asp:GridView ID="gvCategories" runat="server" AutoGenerateColumns="True" Visible="False" />
        </div>
    </form>
</body>
</html>
