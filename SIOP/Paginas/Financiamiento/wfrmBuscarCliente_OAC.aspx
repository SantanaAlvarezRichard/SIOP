<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="wfrmBuscarCliente_OAC.aspx.vb" Inherits="SIOP.wfrmBuscarCliente_OAC" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>BUSQUEDA DE CLIENTES</title>
    <link href="../../Styles/General.css" type="text/css" rel="Stylesheet" />
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>


    <style type="text/css">
        .style1
        {
            height: 204px;
        }
        
         #tblGeneradoLineasDetalle
        {
            width: 100%;
        }
        
        #tblGeneradoLineas
        {
            width: 99%;
        }
        
         #form1
        {
            width: 100%;
        }
        
    </style>
    <script language="javascript">
        /*bloqueo clic derecho*/
        document.oncontextmenu = function () { return false }

        function aceptar() {
            window.opener.location.reload(false);
            var win = window.open("", "_self");
            win.close();
        }

        function cancelar() {
            var win = window.open("", "_self");
            win.close();
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
    

    <asp:Literal runat="server" ID="mensaje"></asp:Literal>
            <table style="width:100%" >
                <tr>
                    <td class="myHeader" >
                       BUSQUEDA DE CLIENTE
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <table width="95%">
                            <tr id ="busqueda" runat="server">
                                <td class="TDLeft" colspan="2" style="height: 50px">


                                            Buscar por :
                                            &nbsp;
                                            <asp:DropDownList ID="ddlTipo" runat="server" CssClass="ArialFrm" AutoPostBack="True">
                                                <asp:ListItem Value="1">Doc. de Identidad</asp:ListItem>
                                                <asp:ListItem Value="2">Nombre/Razon social</asp:ListItem>
                                            </asp:DropDownList>
                                            &nbsp;
                                            <asp:TextBox ID="txtBuscar" runat="server" Width="100px" MaxLength="20" ></asp:TextBox>
                                            &nbsp;
                                            <asp:Button ID="btnBuscar" Width="79"  runat="server" Text="Buscar" CssClass="Boton" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" align="center">
                                    
                                    <div style="width: 100%; height: 100%; border: 1px">
                                        
                                        <asp:GridView ID="gvClientes" runat="server"
                                            AutoGenerateColumns="False" BackColor="White" BorderColor="#C9DFFD" 
                                            BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                            GridLines="Vertical" Width="100%" style="position: relative" 
                                            ShowHeaderWhenEmpty="True"  EmptyDataText=" ">
                                            <AlternatingRowStyle BackColor="#E2F0FE" />
                                            <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                            <EmptyDataRowStyle ForeColor="Red" />
                                            <HeaderStyle CssClass="MyDataGridHeader" />
                                            
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <input name="rdbselect" id="rdbselect" type="radio" value='<%# Eval("id_cliente") & "||" & Eval("tipo_producto") & "||" & Eval("origen") & "||" & txtBuscar.text  %>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="25px" />
                                                    <ItemStyle Width="25px" HorizontalAlign="Center"/>
                                                </asp:TemplateField>


                                                 <asp:BoundField DataField="tipo_documento" HeaderText="Tipo Documento" >
                                                    <ItemStyle Width="350px" />
                                                </asp:BoundField>

                                                 <asp:BoundField DataField="codigo_cliente_unico" HeaderText="Cod Cliente" >
                                                <ItemStyle Width="295px" />
                                                </asp:BoundField>
 

                                                <asp:BoundField DataField="razonsocial_cliente" HeaderText="Cliente" >
                                                <ItemStyle Width="295px" />
                                                </asp:BoundField>
                                                
                                                <asp:BoundField DataField="id_cliente" HeaderText="ID Cliente" >
                                                <ItemStyle Width="100px" />
                                                </asp:BoundField>


                                                <asp:BoundField DataField="tipo_producto" HeaderText="Tipo de Producto" >
                                                <ItemStyle Width="100px" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="origen" HeaderText="Origen" >
                                                <ItemStyle Width="100px" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="estado_cuenta" HeaderText="Estado OAC" >
                                                <ItemStyle Width="100px" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="estado_financiamiento" HeaderText="Estado SIOP" >
                                                <ItemStyle Width="100px" />
                                                </asp:BoundField>

                                            </Columns>
                                        </asp:GridView>  
                                    </div>
                                    


                                    
                                </td>
                                </tr>

                                <tr>
                                <td>
                                
                                <input type="hidden" id="cant_registrados" runat="server" />
                                <input type="hidden" id="cant_vigentes" runat="server" />

                                </td>
                                </tr>
                            <tr>
                                <td align="center" colspan="2" style="height: 40px" >
                                    <asp:Button id="btnAceptar" Text="Aceptar" CssClass="Boton" width="79px" runat="server" />
                                    <input id="btnCancelar" style="WIDTH: 79px; CURSOR: hand;" runat="server" type="button" value="Cancelar" name="btnMasivoCancelar" class="Boton" onclick="cancelar()" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
    </form>
</body>
</html>
