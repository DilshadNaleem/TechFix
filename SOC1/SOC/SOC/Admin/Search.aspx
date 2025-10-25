<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Search.aspx.cs" Inherits="SOC.Admin.Search" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Search Items</title>
    <style>
        body {
    font-family: Arial, sans-serif;
    background-color: #f4f7f6;
    color: #333;
    margin: 0;
    padding: 0;
}

h1 {
    color: #444;
    text-align: center;
    font-size: 28px;
    margin-top: 20px;
    margin-bottom: 20px;
    letter-spacing: 1px;
}

form {
    max-width: 600px;
    margin: 0 auto;
    background-color: white;
    padding: 20px;
    border-radius: 8px;
    box-shadow: 0 0 15px rgba(0, 0, 0, 0.1);
}

table {
    width: 100%;
    margin-bottom: 20px;
}

td {
    padding: 10px 0;
}

h3 {
    font-size: 18px;
    margin-bottom: 5px;
}

input[type="text"], input[type="button"], button {
    width: 100%;
    padding: 10px;
    margin-top: 5px;
    border-radius: 5px;
    border: 1px solid #ccc;
    box-sizing: border-box;
}

input[type="text"] {
    background-color: #fafafa;
    color: #333;
}

input[type="button"], button {
    background-color: #28a745;
    color: white;
    cursor: pointer;
    font-size: 16px;
    transition: background-color 0.3s ease;
}

input[type="button"]:hover, button:hover {
    background-color: #218838;
}

asp\:gridview {
    width: 100%;
    border: 1px solid #ddd;
    margin-bottom: 20px;
    border-collapse: collapse;
}

asp\:gridview th, asp\:gridview td {
    padding: 10px;
    border-bottom: 1px solid #ddd;
    text-align: left;
}

asp\:gridview th {
    background-color: #f2f2f2;
    color: #333;
}

asp\:gridview tr:nth-child(even) {
    background-color: #f9f9f9;
}

#lblText {
    display: block;
    text-align: center;
    font-size: 16px;
    margin-top: 10px;
    color: #d9534f;
}

    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Search Items</h1>
            <table>
                <tr>
                    <td><h3>Enter Item Name</h3></td>
                    <td><asp:TextBox ID="txtItemName" runat="server"></asp:TextBox></td>
                    <td><asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click"/></td>
                </tr>
            </table>
            <asp:GridView ID="dlItem" runat="server"></asp:GridView>
            <asp:Label ID="lblText" runat="server" ForeColor="Red"></asp:Label>
        </div>
    </form>
</body>
</html>
