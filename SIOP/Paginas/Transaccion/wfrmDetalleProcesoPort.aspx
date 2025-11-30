<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="wfrmDetalleProcesoPort.aspx.vb"
    Inherits="SIOP.wfrmDetalleProcesoPort" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Detalle de Resultados</title>
    <link href="../../Styles/General.css" rel="stylesheet" type="text/css" />
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>
    <script type="text/javascript" src="../../Scripts/jquery/jquery-1.7.2.min.js"></script>
    <script type="text/javascript" src="../../Scripts/jquery/jquery.validate.min.js"></script>
    <script type="text/javascript" src="../../Scripts/paginas/wfrmReporteSaldosAFavor.aspx.js"></script>
    <script type="text/javascript" language="javascript">

        function f_cerrar() {

            window.close();
        }
       

    </script>
    <style type="text/css">
        .tbl_detalle
        {
            width: 100%;
            background: #fffaf6;
            border: 1px solid #ccc;
            font-family: Calibri;
            font-weight: bold;
            border-collapse: collapse;
        }
        
        .tbl_detalle th
        {
            padding: 4px 0 4px 0;
        }
        
        .tbl_detalle td
        {
            font-size: 10px;
            padding: 3px 0 3px 0;
            font-weight: bold;
            color: #444;
        }
        
        .GridPager a, .GridPager span
        {
            display: block;
            height: 15px;
            width: 15px;
            font-weight: bold;
            text-align: center;
            text-decoration: none;
        }
        .GridPager a
        {
            background-color: #f5f5f5;
            color: #969696;
            border: 1px solid #969696;
        }
        .GridPager span
        {
            background-color: #A1DCF2;
            color: #000;
            border: 1px solid #3AC0F2;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    <asp:Literal ID="ltrmensaje" runat="server"></asp:Literal>
    <div style="padding: 10px;">
        <table style="width: 100%;">
            <tr>
                <td style="width: 100%; text-align: center;" class="myHeader TituloConsulta">
                    Resultados
                </td>
            </tr>
            <tr>
                <td style="width: 100%;">
                    <div class="frame2" style="z-index: 1; border-bottom: 1px; position: relative; text-align: center;
                        border-left: 1px; overflow-x: none; overflow-y: scroll; width: 570px; height: 250px;
                        border-top: 1px; border-right: 1px">
                        <asp:GridView ID="dgResultProceso" CssClass="tbl_detalle" runat="server" AutoGenerateColumns="false"
                            BorderColor="#C9DFFD" Width="100%">
                            <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                            <RowStyle Font-Size="9px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                            </RowStyle>
                            <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                            <Columns>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Customer ID" DataField="CustomerId">
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Nro Linea" DataField="NroLinea">
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Motivo" DataField="DescEstadoError">
                                </asp:BoundField>
                            </Columns>
                            <EmptyDataTemplate>
                                <strong>
                                    <asp:Label ID="Label21" Style="color: Red; font-size: 12px; text-align: center; width: 100%;
                                        font-family: Calibri;" runat="server" Text="No se encontraron pagos." />
                                </strong>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </td>
            </tr>
            <tr>
                <td style="width: 100%; text-align: center;">
                    <table style="width: 100%;">
                        <tr>
                            <td style="width: 45%; text-align: center;">
                                <asp:Button ID="btnExportar" runat="server" Width="80px" CssClass="Boton" Text="Descargar" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="button" name="name" value="Cerrar" style="width: 80px;" class="Boton"
                                    onclick="f_cerrar();" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
