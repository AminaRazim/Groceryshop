<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Feedback.aspx.cs" Inherits="Groceryshop.Feedback" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Feedback</title>
    <style type="text/css">
        .auto-style1 { width: 100%; }
        .auto-style2 { height: 26px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <table class="auto-style1">
            <tr>
                <td>
                    <asp:GridView 
                        ID="GridView1" 
                        runat="server" 
                        AutoGenerateColumns="False"
                        DataKeyNames="Order_Id,Product_Id"
                        OnRowCommand="GridView1_RowCommand"
                        GridLines="Both" 
                        BorderColor="#CCCCCC" 
                        CellPadding="8">

                        <Columns>
                            <asp:BoundField DataField="Product_Id" HeaderText="Product Id" />
                            <asp:BoundField DataField="Product_Name" HeaderText="Product Name" />
                            <asp:ImageField DataImageUrlField="Product_Photo" HeaderText="Image" ControlStyle-Width="100px" ControlStyle-Height="100px"></asp:ImageField>
                            <asp:BoundField DataField="Product_Price" HeaderText="Price" DataFormatString="₹{0}" />
                            <asp:BoundField DataField="Order_Status" HeaderText="Status" />
                            <asp:TemplateField HeaderText="Feedback">
                                <ItemTemplate>
                                    <asp:LinkButton 
                                        ID="LinkButton1" 
                                        runat="server" 
                                        Text="Send Feedback"
                                        CommandName="SendFeedback"
                                        CommandArgument='<%# Eval("Order_Id") + "," + Eval("Product_Id") %>'>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
