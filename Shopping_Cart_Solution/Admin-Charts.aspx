<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Admin-Charts.aspx.cs" Inherits="Admin_Charts" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
        <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no">
    <link rel="stylesheet" href="assets/css/StyleSheet.css" />
    <link rel="stylesheet" type="text/css" href="assets/css/MasterPage.css" />
    <link href="https://fonts.googleapis.com/icon?family=Material+Icons" rel="stylesheet">


    <style>
        #DropDownList2{
            all: initial;
        }
    </style>
</head>
<body>
    <div class="topnav">
        <div class="topnavdd">
            <a href="#">
                <asp:Label ID="lblAftLogin" runat="server" Text="ADMIN" Font-Bold="True"></asp:Label></a>
            <div class="topnavdd-content">
                <a href="home" style="font-family: 'Oswald', sans-serif; color: #EC7063">Sign Out</a>
            </div>
        </div>
        <a href="Admin-Charts.aspx">Charts</a>
        <a href="Admin-Audit.aspx">Audit Log</a>
        <a href="AdminManageUsers">Manage Users</a>
        <a href="AdminOrderSummary">Manage Orders</a>
        
        

    </div>

    <div class="midnav">
        <a style="color: #a83287; float: left; margin-left: 10px; font-size: 32px; font-family: 'Anton', sans-serif;"
            href="AdminIndex">Caonima Skins
        </a>
    </div>



  <form id="form1" runat="server">
        <div>
          <table style="border: 1px solid black; font-family: Arial">
        <tr>
            <td>
                <b>Select Chart Type:</b>
            </td>
            <td >
                <asp:DropDownList ID="DropDownList2" runat="server" AutoPostBack="true" OnLoad="chartidk">
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td colspan="2">

                <asp:Chart ID="chartinggraph" runat="server" Width="1661px" Height="345px">
                    <Titles>
                        <asp:Title Text="Sales Performance">
                        </asp:Title>
                    </Titles>
                    <Series>
                        <asp:Series Name="data" ChartArea="ChartArea1" ChartType="Line">
                               <Points>

                               </Points>
                        </asp:Series>
                    </Series>
                    <ChartAreas>
                        <asp:ChartArea Name="ChartArea1">
                            <AxisX Title="Date & Time">
                            </AxisX>
                            <AxisY Title="Total Amount of Revenue in $">
                            </AxisY>
                        </asp:ChartArea>
                    </ChartAreas>
                </asp:Chart>
            </td>
        </tr>
    </table>
        </div>
    </form>

  
</body>
</html>
    </asp:Content>
