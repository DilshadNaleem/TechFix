<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewCustomerOrder.aspx.cs" Inherits="SOC.Admin.ViewCustomerOrder" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
<style>
    body {
    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
    background-color: #f2f2f2;
    color: #333;
    margin: 0;
    padding: 0;
}

h1 {
    text-align: center;
    color: #4CAF50;
    font-size: 30px;
    margin-top: 30px;
    margin-bottom: 30px;
}

form {
    max-width: 900px;
    margin: 0 auto;
    background-color: white;
    padding: 20px;
    border-radius: 8px;
    box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
}

asp\:gridview {
    width: 100%;
    border-collapse: collapse;
    margin-top: 20px;
}

asp\:gridview th, asp\:gridview td {
    border: 1px solid #ddd;
    padding: 12px 15px;
    text-align: left;
}

asp\:gridview th {
    background-color: #4CAF50;
    color: white;
    font-weight: bold;
}

asp\:gridview tr:nth-child(even) {
    background-color: #f9f9f9;
}

asp\:gridview tr:hover {
    background-color: #f1f1f1;
}

#lblMessage {
    display: block;
    text-align: center;
    font-size: 16px;
    color: #e74c3c;
    margin-top: 20px;
}

</style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Customer Orders</h1>
<asp:GridView ID="gvOrders" runat="server" AutoGenerateColumns="True"></asp:GridView>
<asp:Label ID="lblMessage" runat="server"></asp:Label>
        </div>
    </form>
</body>
</html>
