<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="itemSearch.aspx.cs" Inherits="SOC.Seller.itemSearch" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <style>
        body {
    font-family: 'Arial', sans-serif;
    background-color: #f4f6f9;
    color: #333;
    margin: 0;
    padding: 20px;
}

h1 {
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

table {
    width: 100%;
    margin: 20px 0;
}

table td {
    padding: 10px;
}

h3 {
    font-size: 18px;
    color: #555;
    margin-bottom: 10px;
}

asp\:textbox {
    width: 300px;
    padding: 10px;
    font-size: 16px;
    border: 1px solid #ddd;
    border-radius: 4px;
    margin-right: 10px;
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
}

asp\:button:hover {
    background-color: #2980b9;
}

asp\:gridview {
    width: 100%;
    border-collapse: collapse;
    margin-top: 20px;
    font-size: 16px;
}

asp\:gridview th, asp\:gridview td {
    padding: 12px 15px;
    border: 1px solid #ddd;
    text-align: left;
}

asp\:gridview th {
    background-color: #2c3e50;
    color: white;
    font-weight: bold;
}

asp\:gridview tr:nth-child(even) {
    background-color: #f9f9f9;
}

asp\:gridview tr:hover {
    background-color: #f1f1f1;
}

asp\:label {
    display: block;
    margin-top: 20px;
    font-size: 16px;
    color: #e74c3c;
    text-align: center;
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
    <td><asp:Button ID="btnSearch" runat="server" Text="Search"/></td>
</tr>
    </table>
<asp:GridView ID="dlItem" runat="server" ></asp:GridView>
<asp:Label ID="lblText" runat="server"></asp:Label>
        </div>
        
    </form>
</body>
</html>
