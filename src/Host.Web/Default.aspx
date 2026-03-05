<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="AircraftSolutionManager._Default" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
        <link href="/Content/bootstrap.min.css" rel="stylesheet" />
        <script src="/scripts/jquery-1.10.2.min.js"></script>    
        <script src="/scripts/bootstrap.min.js"></script>
   
</head>
<body>
    <form id="form1" runat="server">
    <div><h2>Aircraft  Solution Manager Inventory</h2>
        <br />
        &nbsp;&nbsp;
        <asp:Label ID="LabelResp" runat="server"></asp:Label><br />
        <br />
        <asp:Button ID="Button2" runat="server" Text="Return to Options" class="btn btn-block" OnClick="Button2_Click" />
        <table id="TABLA_DATOS_AVION" runat="server" class="table">
            <tr>
                <td colspan="2"> <h3>Aircraft Information</h3></td>
            </tr>
            
            <tr>
                <td>
                    <h4>Codigo avion</h4></td>
                <td>
                    <asp:TextBox ID="TextBoxCodigoAvion" runat="server" class="form-control">0</asp:TextBox></td>
               
            </tr>
            <tr>
                <td>
                    <h4>Descripcion avion</h4></td>
                <td>
                    <asp:TextBox ID="TextBoxDescripcionAvion" runat="server" class="form-control"></asp:TextBox></td>
            </tr>
            <tr>
                <td style="height: 24px">
                    <h4>Tipo avion</h4></td>
                <td style="height: 24px">
                    <asp:DropDownList ID="DropDownListTipoAvion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownListTipoAvion_SelectedIndexChanged" >
                    </asp:DropDownList></td>
               
            </tr>
            <tr>
                <td>
                    <h4>Fabricante avion</h4></td>
                <td>
                    <asp:DropDownList ID="DropDownListEmpresAvion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownListEmpresAvion_SelectedIndexChanged" >
                    </asp:DropDownList></td>
               
            </tr>
            <tr>
                <td>
                    <h4>Cantidad pasajeros</h4></td>
                <td>
                    <asp:TextBox ID="TextBoxNumeroPasa" runat="server" class="form-control"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="auto-style1">
                    <h4>Capacidad carga</h4></td>
                <td class="auto-style1">
                    <asp:TextBox ID="TextBoxCapacidadCarga" runat="server" class="form-control"></asp:TextBox></td>
            </tr>
            <tr>
                <td colspan ='2'>
       
                    
                </td>
            </tr>
        </table>
        <br />
        <table>
            <tr>
            <td><asp:Button ID="Button3" runat="server" Text="Nuevo Registro" OnClick="Button3_Click" class="btn btn-success" /></td>
            <td><asp:Button ID="Button1" runat="server" Text="Consultar codigo Aircraft" OnClick="Button1_Click" class="btn btn-info"/></td>
            <td><asp:Button ID="Button4" runat="server" Text="Adicionar / Actualizar Avion" OnClick="Button4_Click" class="btn btn-warning" /></td>
            <td><asp:Button ID="Button5" runat="server" Text="Eliminar Avion" OnClick="Button5_Click" class="btn btn-danger"/></td>
            <td><asp:Button ID="Button6" runat="server" OnClick="Button6_Click" Text="Consultar Todo" class="btn btn-default" /></td>
           </tr>
        </table>
    
    </div>
        <br />
        <asp:GridView ID="gvDatos" runat="server" AllowPaging="false" AllowSorting="True"
            AutoGenerateColumns="False" Font-Size="X-Small" Height="85px"  PageSize="5" Width="795px" OnSelectedIndexChanging="gvDatos_SelectedIndexChanging">
            <Columns>
                <asp:CommandField ButtonType="Button"  ShowSelectButton="True"  ControlStyle-CssClass="btn btn-success"/>
                <asp:BoundField DataField="ID_AVION" HeaderText="CODIGO AVION" />
                <asp:BoundField DataField="DESCRIP_AVION" HeaderText="DESCRIPCION AVION" />
                <asp:BoundField DataField="EMPRESA_DESCRIP" HeaderText="EMPRESA" />
                <asp:BoundField DataField="TIPO_AVION_DESCRIP" HeaderText="TIPO AVION" />                
                <asp:BoundField DataField="NUMERO_PASA" HeaderText="NUMERO PASAJEROS" />
                <asp:BoundField DataField="CAPACIDAD_CARGA" HeaderText="CAPACIDAD CARGA" />                                
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
