<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="wfrmDetalleDocumento_OAC.aspx.vb" Inherits="SIOP.wfrmDetalleDocumento_OAC" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>DETALLE DE DOCUMENTOS FINANCIADOS</title>
    <link href="../../Styles/General.css" type="text/css" rel="Stylesheet" />
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>
    <script language="javascript">
        /*bloqueo clic derecho*/
        document.oncontextmenu = function () { return false }

        function Cerrar() {
            var win = window.open("", "_self");
            win.close();
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">

        <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
        </asp:ScriptManager>
            <table style="width:100%">
                <tr>
                    <td class="myHeader" >
                        DETALLE DE DOCUMENTOS FINANCIADOS
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <table width="100%">
                            <tr>
                                <td align="center">

                                        <asp:GridView ID="gvMontoAjuste" runat="server"
                                            AutoGenerateColumns="False" BackColor="White" BorderColor="#C9DFFD" 
                                            BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                            GridLines="Vertical" Width="100%" ShowHeaderWhenEmpty="True"   
                                            EmptyDataText=" " >
                                            <AlternatingRowStyle BackColor="#E2F0FE" />
                                            <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                            <EmptyDataRowStyle ForeColor="Red" />
                                            <HeaderStyle CssClass="MyDataGridHeader" />
                                            
                                            <Columns>
                                                
                                                <asp:BoundField DataField="SIOPTV_NRO_DOC_NEW" HeaderText="Nro. Documento" >
                                                <HeaderStyle Width="100px" HorizontalAlign="Center" />
                                                <ItemStyle Width="100px" />
                                                </asp:BoundField>
                                                
                                                <asp:BoundField DataField="SIOPTD_FEC_EMI" HeaderText="Fecha Emision" 
                                                    DataFormatString=" {0:d}" >
                                                <ItemStyle Width="100px" HorizontalAlign="Center" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="SIOPTD_FEC_VEN" HeaderText="Fecha Vencimiento" 
                                                    DataFormatString="{0:d}" >
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle Width="100px" HorizontalAlign="Center" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="SIOPTV_MONEDA" HeaderText="Moneda" >
                                                <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                
                                                <asp:BoundField DataField="SIOPTN_MONT_DOC" HeaderText="Monto Doc" >
                                                <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>

                                                  <asp:BoundField DataField="SIOPTN_NRO_CUO" HeaderText="Nro Cuota" >
                                                <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>

                                               <asp:BoundField DataField="SIOPTN_MONT_CUO" HeaderText="Monto Cuota" >
                                                <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                
                                            </Columns>
                                        </asp:GridView>  
                                        
                                    
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="MyDataGridHeader">
                                    <asp:Literal id="ltrdetalle" runat="server"></asp:Literal>
                                </td>
                            </tr>
                            <tr>
                                <td align="center" style="height: 40px" >

                                    <input id="btnCancelar" style="WIDTH: 79px; CURSOR: hand;" runat="server" 
                                    type="button" value="Cancelar" name="btnMasivoCancelar" class="Boton" onclick="Cerrar()" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>


            </table>    
             


    </form>
</body>
</html>
