<%@ Page Title="" Language="C#" MasterPageFile="~/Afterlogin.master" AutoEventWireup="true" CodeFile="searchL.aspx.cs" Inherits="Search" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!DOCTYPE html>
    <html>
    <head>
        <title>Search</title>
        <link rel="stylesheet" type="text/css" href="assets/css/Search.css" />
    </head>
    <body>
        <br />
        <div class="pagetitle">Search Result</div>
        <br />

        <div>
            <asp:TextBox ID="txtSearch" Style="height: 0.1px; width: 0.1px; border: none" runat="server"></asp:TextBox>
        </div>

        <div class="sidecontainer">
            <div style="width: auto; height: auto; float: right">
                <a style="font-family: 'Oswald', sans-serif;">CUSTOMER FAVOURITES</a>
                <a href="#" style="font-family: 'Oswald', sans-serif; color: #a83287; font-size: 12.5px">Skins</a>
                <a href="#" style="font-family: 'Oswald', sans-serif; color: #a83287; font-size: 12.5px">Special Skins</a>
                <a href="#" style="font-family: 'Oswald', sans-serif; color: #a83287; font-size: 12.5px">New Releases</a>
                <a href="#" style="font-family: 'Oswald', sans-serif; color: #a83287; font-size: 12.5px">Limited Editions</a>
                <a style="font-family: 'Oswald', sans-serif;"></a>
                <a style="font-family: 'Oswald', sans-serif;">CATEGORIES</a>
                <a href="#" style="font-family: 'Oswald', sans-serif; color: #a83287; font-size: 12.5px">League of Legends</a>
                <a href="#" style="font-family: 'Oswald', sans-serif; color: #a83287; font-size: 12.5px">MLBB</a>
                <a href="#" style="font-family: 'Oswald', sans-serif; color: #a83287; font-size: 12.5px">Fortnite</a>
                <a href="#" style="font-family: 'Oswald', sans-serif; color: #a83287; font-size: 12.5px">See All Categories</a>
            </div>
        </div>

        <div class="bookcontainer">
            <asp:Label ID="lblnoresult" runat="server" Text="No results found." Font-Size="Larger" Visible="False"></asp:Label>
            <div class="bookshelf">
                <asp:Repeater ID="Repeater1" runat="server">
                    <ItemTemplate>
                        <div style="width: 146px;">
                            <asp:ImageButton PostBackUrl='<%# ResolveClientUrl("ProductDetails2.aspx?ProdID=" + Eval("ID") ) %>' class="bookimage" ID="imgBooks" ImageUrl='<%#Eval("Image") %>' runat="server" />
                            <asp:Label class="booktitle" ID="lblTitle" runat="server" Text='<%#Eval("Title")%>'></asp:Label><br />
                            <asp:Label class="bookauthor" ID="lblAuthor" runat="server" Text='<%#Eval("Author") %>' Style="color: #a83287"></asp:Label>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </body>
    </html>
</asp:Content>
