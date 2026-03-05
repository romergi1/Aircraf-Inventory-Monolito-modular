<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="AircraftSolutionManager.Login" %>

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
                    <td colspan="2">  <h2>Ingreso a Aircraft Manager inventory</h2></td>
                </tr>
                <tr>
                    
                    <td>
                        User Name:
                    </td>
                    <td>
                        <input id="Text1" type="text" runat="server"  class="form-control"/>
                    </td>
                </tr>
                <tr>
                    <td>Password</td>
                    <td>
                        <input id="Password1" type="password" runat="server"  class="form-control"/></td>
                </tr>
                <tr>
                    <td colspan ="2" class="auto-style1">
                        <asp:Button ID="btoEnviar" runat="server" OnClick="btoEnviar_Click" Text="Enviar" class="btn btn-primary btn-block btn-lg btn-block"  />
                    </td>
                </tr>
            </table>
        </div>
        <asp:Label ID="lblMessage" runat="server"></asp:Label>
    </form>
</body>
</html>
