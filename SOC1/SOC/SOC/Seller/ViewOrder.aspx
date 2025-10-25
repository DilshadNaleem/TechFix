<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewOrder.aspx.cs" Inherits="SOC.Seller.ViewOrder" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Supplier Orders</title>
    <style>
        body {
    font-family: 'Arial', sans-serif;
    background-color: #f2f4f8;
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
    max-width: 900px;
    margin: 0 auto;
    background-color: #fff;
    padding: 30px;
    border-radius: 8px;
    box-shadow: 0 8px 16px rgba(0, 0, 0, 0.1);
}

asp\:gridview {
    width: 100%;
    border-collapse: collapse;
    margin-top: 20px;
    font-size: 16px;
    background-color: #f9f9f9;
}

asp\:gridview th, asp\:gridview td {
    padding: 12px 15px;
    border: 1px solid #ddd;
    text-align: left;
}

asp\:gridview th {
    background-color: #34495e;
    color: white;
    font-weight: bold;
}

asp\:gridview tr:nth-child(even) {
    background-color: #f0f0f0;
}

asp\:gridview tr:hover {
    background-color: #e0e0e0;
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
            <h1>Supplier Orders</h1>
            <asp:GridView ID="gvOrders" runat="server" AutoGenerateColumns="True"></asp:GridView>
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
        </div>
    </form>
</body>
</html>
