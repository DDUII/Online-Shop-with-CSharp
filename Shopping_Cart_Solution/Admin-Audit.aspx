<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeFile="Admin-Audit.aspx.cs" Inherits="Admin_Audit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
            <!DOCTYPE html>
    <html>
    <head>
        <title>Admin - Users</title>
        <style>
            .GVcontainer {
                height: auto;
                width: 100%;
                border: 0.6px solid;
                margin-top: 40px;
                margin-bottom: 40px;
            }
        </style>
    </head>

    <body>
        <div class="GVcontainer">
            <asp:GridView ID="eventlogview" runat="server" AutoGenerateColumns="False" AllowPaging="True" DataSourceID="eventlogDB" OnRowDeleting="gvUsers_RowDeleting" DataKeyNames="Id">
                <Columns>
                    <asp:BoundField DataField="datetime" HeaderText="Date & Time" SortExpression="datetime" />
                    <asp:BoundField DataField="email" HeaderText="Email" SortExpression="email" />
                    <asp:BoundField DataField="event" HeaderText="Event" SortExpression="event" />
                </Columns>
            </asp:GridView>
            <asp:SqlDataSource ID="eventlogDB" runat="server" ConnectionString="<%$ ConnectionStrings:SunnyCS %>" SelectCommand="SELECT [Id], [event], [email], [datetime] FROM [eventlogging] ORDER BY [datetime] DESC"></asp:SqlDataSource>
        </div>
    </body>
    </html>
</asp:Content>

