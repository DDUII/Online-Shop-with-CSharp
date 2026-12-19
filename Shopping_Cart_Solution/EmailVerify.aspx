<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="EmailVerify.aspx.cs" Inherits="EmailVerify" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!DOCTYPE html>

<head>
    <title></title>

    <style>
        h1{
            font:bold;
            text-align:center;
        }
        h2 {
            text-align: center;
            //margin-top:20px;
            //margin-bottom:20px;
            font-family: 'Anton', sans-serif;
        }

    </style>
</head>
<body>
        <div>
            <h2>Email has been Verifed. Please go back to Main Menu to login</h2>
        </div>
            <div class="form-group" runat="server">
            <asp:Button ID="Button1" runat="server" class="btn btn-lg btn-primary btn-block" OnClick="Button1_Click" Text="Return to Main Page" />

                </div>
</body>
</asp:Content>
