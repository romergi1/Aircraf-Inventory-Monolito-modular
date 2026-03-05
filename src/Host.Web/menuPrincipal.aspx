<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="menuPrincipal.aspx.cs" Inherits="AircraftSolutionManager.menuPrincipal" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
       <link href="/Content/bootstrap.min.css" rel="stylesheet" />
    <script src="/scripts/jquery-1.10.2.min.js"></script>    
<script src="/scripts/bootstrap.min.js"></script>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table class="table">
                <tr>
                    <td colspan="2"> <h2>OPCIONES</h2></td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="Button1" runat="server" Text="CRUD AIRCRAFT INVENTORY" class="btn btn-primary btn-lg btn-block" OnClick="Button1_Click" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="Button2" runat="server" Text="EXIT" class="btn btn-danger btn-lg btn-block" OnClick="Button2_Click"/>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
