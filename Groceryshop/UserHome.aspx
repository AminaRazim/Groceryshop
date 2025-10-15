<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserHome.aspx.cs" Inherits="Groceryshop.UserHome" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>
      <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>FreshMart - Your Daily Grocery</title>
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
    <link
      href="https://fonts.googleapis.com/css2?family=Nunito:wght@400;700&family=Poppins:wght@400;600;700&display=swap"
      rel="stylesheet"
    />
    <link
      rel="stylesheet"
      href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css"
    />
    <link rel="stylesheet" href="style.css" />
    </asp:ContentPlaceHolder>  
    </title>
    <style type="text/css">
        .auto-style9 {
            width: 100%;
        }
        .auto-style10 {
            width: 223px;
        }
        .auto-style11 {
            width: 294px;
        }
        .auto-style13 {
            width: 279px;
        }
        .auto-style14 {
            width: 230px;
        }
        .auto-style15 {
            height: 34px;
        }
        .auto-style16 {
            width: 223px;
            height: 34px;
        }
        .auto-style17 {
            width: 294px;
            height: 34px;
        }
        .auto-style18 {
            width: 230px;
            height: 34px;
        }
        .auto-style19 {
            width: 279px;
            height: 34px;
        }
        .auto-style20 {
            height: 104px;
        }
        .auto-style21 {
            width: 223px;
            height: 104px;
        }
        .auto-style22 {
            width: 294px;
            height: 104px;
        }
        .auto-style23 {
            width: 230px;
            height: 104px;
        }
        .auto-style24 {
            width: 279px;
            height: 104px;
        }
        .auto-style25 {
            width: 261px;
            height: 104px;
        }
        .auto-style26 {
            width: 261px;
        }
        .auto-style27 {
            width: 261px;
            height: 34px;
        }
    </style>
</head>
<body>
 <main>
     
          <section id="home" class="hero-section">
              <div class="container hero-content">
        <h1>Fresh Groceries Delivered Daily</h1>
        <p>Get the best quality produce, dairy, and pantry staples delivered to your doorstep.</p>
    </section>
     </div>

    <form id="form1" runat="server">
        <div>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="Label5" runat="server" Font-Bold="True" Font-Size="X-Large" ForeColor="#0000CC" Text="Shop By Category"></asp:Label>
        </div>
        <table class="auto-style9">
            <tr>
                <td class="auto-style25"></td>
                <td class="auto-style21"></td>
                <td class="auto-style22">
                    <asp:Label ID="Label6" runat="server" Font-Italic="True" Font-Size="Large" ForeColor="Red" Text="20% off on Organic Vegetables "></asp:Label>
                </td>
                <td class="auto-style23"></td>
                <td class="auto-style24"></td>
                <td class="auto-style20">&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style26">&nbsp;</td>
                <td class="auto-style10">
                    <asp:ImageButton ID="ImageButton1" runat="server" Height="68px" ImageUrl="~/PHS/Fruits.jpg" OnClick="ImageButton1_Click" Width="82px" />
                    <br />
                    <asp:Label ID="Label1" runat="server" Font-Bold="True" Text="Fruits"></asp:Label>
                    <br />
                </td>
                <td class="auto-style11">
                    <asp:ImageButton ID="ImageButton2" runat="server" Height="68px" ImageUrl="~/PHS/Veggies.jpg" OnClick="ImageButton2_Click" Width="82px" />
                    <br />
                    <asp:Label ID="Label2" runat="server" Font-Bold="True" Text="Vegetables"></asp:Label>
                    <br />
                </td>
                <td class="auto-style14">
                    <asp:ImageButton ID="ImageButton3" runat="server" Height="68px" ImageUrl="~/PHS/Dairy products.jpg" OnClick="ImageButton3_Click" Width="82px" />
                    <br />
                    <asp:Label ID="Label3" runat="server" Text="Dairy Products" Font-Bold="True"></asp:Label>
                    <br />
                </td>
                <td class="auto-style13">
                    <asp:ImageButton ID="ImageButton4" runat="server" Height="68px" ImageUrl="~/PHS/Snacks.jpg" OnClick="ImageButton4_Click" Width="82px" />
                    <br />
                    <asp:Label ID="Label4" runat="server" Font-Bold="True" Text="Snacks"></asp:Label>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style26">&nbsp;</td>
                <td class="auto-style10">&nbsp;</td>
                <td class="auto-style11">&nbsp;</td>
                <td class="auto-style14">&nbsp;</td>
                <td class="auto-style13">&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style26">
                    <asp:Button ID="Button1" runat="server" Font-Bold="True" ForeColor="Blue" OnClick="Button1_Click" Text="Sent FeedBack" />
                </td>
                <td class="auto-style10">&nbsp;</td>
                <td class="auto-style11">&nbsp;</td>
                <td class="auto-style14">&nbsp;</td>
                <td class="auto-style13">&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style27"></td>
                <td class="auto-style16"></td>
                <td class="auto-style17"></td>
                <td class="auto-style18"></td>
                <td class="auto-style19"></td>
                <td class="auto-style15"></td>
            </tr>
            <tr>
                <td class="auto-style27"></td>
                <td class="auto-style16"></td>
                <td class="auto-style17"></td>
                <td class="auto-style18"></td>
                <td class="auto-style19"></td>
                <td class="auto-style15"></td>
            </tr>
            <tr>
                <td class="auto-style26">&nbsp;</td>
                <td class="auto-style10">&nbsp;</td>
                <td class="auto-style11">&nbsp;</td>
                <td class="auto-style14">&nbsp;</td>
                <td class="auto-style13">&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style26">&nbsp;</td>
                <td class="auto-style10">&nbsp;</td>
                <td class="auto-style11">&nbsp;</td>
                <td class="auto-style14">&nbsp;</td>
                <td class="auto-style13">&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style26">&nbsp;</td>
                <td class="auto-style10">&nbsp;</td>
                <td class="auto-style11">&nbsp;</td>
                <td class="auto-style14">&nbsp;</td>
                <td class="auto-style13">&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
        </table>
    </form>
</body>
</html>
