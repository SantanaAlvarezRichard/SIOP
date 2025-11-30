<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="wfrmDetalle_ClientesPortados.aspx.vb" Inherits="SIOP.wfrmDetalle_ClientesPortados" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Detalle de Proceso de Gestion de Clientes Portados</title>
    <link href="../../Styles/General.css" type="text/css" rel="Stylesheet" />
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js">
    </script>
    <script language="javascript" type="text/javascript">
        var ModalProgress;

        function ExportarPagina() {
            document.getElementById('hfAccion').value = 'E';
            form1.submit();
        }
        function ActualizarPagina() {
            document.getElementById('hfAccion').value = 'R';
            form1.submit();
        }
    </script>
    <script type="text/javascript">
        document.oncontextmenu = function () { return false; }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr style="text-align: center;">
            <td class="myHeader" colspan="2">
                Detalle de Proceso de Gestion de Clientes Portados
            </td>
        </tr>
        <tr style="text-align: center;" width="100%;">
            <td style="padding-top: 20px; height: 56px" colspan="2">
                <table class="Arial10B" cellspacing="0" cellpadding="0" width="100%" border="0">
                    <tr visible="true">
                        <td colspan="2" style="width: 100%;">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <table width="100%">
                                        <tr>
                                            <td>
                                                <table style="width: 100%; text-align: center;">
                                                    <tr>
                                                        <td style="width: 15%; text-align: right; padding-right: 15px;">
                                                            Id Proceso:
                                                        </td>
                                                        <td style="width: 15%; text-align: left">
                                                            <asp:Label ID="lblCodProceso" runat="server"></asp:Label>
                                                        </td>
                                                        <td style="width: 15%; text-align: right; padding-right: 15px;">
                                                            Tipo Portabilidad:
                                                        </td>
                                                        <td style="width: 15%; text-align: left">
                                                            <asp:Label ID="lblTipoPorta" runat="server"></asp:Label>
                                                        </td>
                                                        <td style="width: 15%; text-align: right; padding-right: 15px;">
                                                            Estado:
                                                        </td>
                                                        <td style="width: 15%; text-align: left">
                                                            <asp:Label ID="lblEstado" runat="server"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <table style="width: 100%; text-align: center;">
                                                    <tr>
                                                        <td style="width: 15%; text-align: right; padding-right: 15px;">
                                                            <asp:Label ID="lblTipoProceso" runat="server"></asp:Label>
                                                        </td>
                                                        <td style="width: 15%; text-align: left">
                                                            <asp:Label ID="lblArchivo" runat="server"></asp:Label>
                                                        </td>
                                                        <td style="width: 15%; text-align: right; padding-right: 15px;">
                                                            Fecha de Proceso:
                                                        </td>
                                                        <td style="width: 15%; text-align: left">
                                                            <asp:Label ID="lblFecha" runat="server"></asp:Label>
                                                        </td>
                                                        <td style="width: 15%; text-align: right; padding-right: 15px;">
                                                            Usuario:
                                                        </td>
                                                        <td style="width: 15%; text-align: left">
                                                            <asp:Label ID="lblUsuario" runat="server"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <table style="width: 100%; text-align: center;">
                                                    <tr>
                                                        <td style="width: 15%; text-align: right; padding-right: 15px;">
                                                            Numero Reg. :
                                                        </td>
                                                        <td style="width: 15%; text-align: left">
                                                            <asp:Label ID="lblNumRegistros" runat="server"></asp:Label>
                                                        </td>
                                                        <td style="width: 15%; text-align: right; padding-right: 15px;">
                                                            Numero Reg. Exitosos:
                                                        </td>
                                                        <td style="width: 15%; text-align: left">
                                                            <asp:Label ID="lblNumRegistrosOk" runat="server"></asp:Label>
                                                        </td>
                                                        <td style="width: 15%; text-align: right; padding-right: 15px;">
                                                            Numero Reg. Error:
                                                        </td>
                                                        <td style="width: 15%; text-align: left">
                                                            <asp:Label ID="lblNumRegistrosError" runat="server"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr style="text-align: center;">
                                            <td>
                                                <table style="width: 100%; text-align: center;">
                                                    <tr>
                                                        <td style="width: 15%; text-align: right; padding-right: 15px;">
                                                           
                                                        </td>
                                                        <td style="width: 15%; text-align: left">
                                                          
                                                        </td>
                                                        <td style="width: 15%; text-align: right; padding-right: 15px;">
                                                             Observacion:
                                                        </td>
                                                        <td style="width: 15%; text-align: left">
                                                           <asp:Label ID="lblObervacion" runat="server" Text=""></asp:Label>
                                                        </td>
                                                        <td style="width: 15%; text-align: right; padding-right: 15px;">
                                                         
                                                        </td>
                                                        <td style="width: 15%; text-align: left">
                                                       
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr style="text-align: center;">
                                            <td style="width: 100%;">
                                                &nbsp;
                                                <asp:Label ID="lblMensaje" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="height: 30px" align="center" colspan="2">
                <asp:UpdatePanel ID="updBotonera" runat="server">
                    <ContentTemplate>
                        <table width="100%">
                            <tr>
                                <td align="center">
                                    <input id="btnExportar" style="width: 79px; cursor: hand;" type="button" value="Exportar"
                                        name="btnExportar" class="Boton" runat="server" onclick="ExportarPagina()" />
                                </td>
                                <td align="center">
                                    <input id="btnActualizar" style="width: 79px; cursor: hand;" type="button" value="Actualizar"
                                        name="btnActualizar" class="Boton" runat="server" onclick="ActualizarPagina()" />
                                </td>
                            </tr>

                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr id="trGrillaConciliacion">
            <td class="TDCenter" colspan="2" align="center">
                <asp:UpdatePanel ID="updGrillaConciliacion" runat="server">
                    <ContentTemplate>
                        <table align="center">
                            <tr id="trGrilla" runat="server" align="center">
                                <td class="TDCenter" align="center">
                                    <div style="overflow: auto; height: 300px; width: 900px">
                                        <asp:Panel ID="panelGrilla" runat="server" Width="900px" ScrollBars="Both" Visible="False"
                                            HorizontalAlign="Center" Height="250px">
                                            <asp:GridView ID="gvDetalle" runat="server" AutoGenerateColumns="False" CaptionAlign="Left"
                                                BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" BackColor="White"
                                                CellPadding="1" GridLines="Vertical" AllowPaging="True" Width="1790px" PageSize="40">
                                                <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                                                <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                                                </RowStyle>
                                                <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                                                <PagerTemplate>
                                                </PagerTemplate>
                                                <Columns>
                                                    <asp:BoundField DataField="ProcesoDetId" HeaderText="Cód.Proceso">
                                                        <ItemStyle Width="50px" HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Custnum" HeaderText="Cuenta">
                                                        <ItemStyle Width="100px" HorizontalAlign="Center" />
                                                    </asp:BoundField>                                              
                                                    <asp:BoundField DataField="NroDocumentoIden" HeaderText="DNI_RUC">
                                                        <ItemStyle Width="40px" HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="NroLinea" HeaderText="Telefono">
                                                        <ItemStyle Width="40px" HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="CantidadLineas" HeaderText="Nro Lineas">
                                                        <ItemStyle Width="30px" HorizontalAlign="Left" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="OperadorCedente" HeaderText="Operador Cedente">
                                                        <ItemStyle Width="120px" HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="OperadorReceptor" HeaderText="Operador Receptor">
                                                        <ItemStyle Width="120px" HorizontalAlign="Left" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="FechaPortabilidad" HeaderText="Fecha Portabilidad">
                                                        <ItemStyle Width="40px" HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                       <asp:BoundField DataField="Recibo" HeaderText="Recibo">
                                                        <ItemStyle Width="50px" HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                       <asp:BoundField DataField="FechaEmision" HeaderText="Fecha Emision">
                                                        <ItemStyle Width="40px" HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                       <asp:BoundField DataField="FechaVcto" HeaderText="Fecha Vcto">
                                                        <ItemStyle Width="40px" HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                         <asp:BoundField DataField="MontoOriginal" HeaderText="Monto Original">
                                                        <ItemStyle Width="40px" HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                       <asp:BoundField DataField="MontoSaldo" HeaderText="Monto Saldo">
                                                        <ItemStyle Width="40px" HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                       <asp:BoundField DataField="MontoReclamo" HeaderText="Monto Reclamo">
                                                        <ItemStyle Width="40px" HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                       <asp:BoundField DataField="EstadoDesc" HeaderText="Estado">
                                                        <ItemStyle Width="150px" HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                    <div id="divpager" runat="server" style="text-align: center; width: 100%;">
                                        <pag:PagerGridView ID="PagerGridResultados" runat="server" />
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr id="trPie" runat="Server" visible="true">
            <td class="TDLeft" style="padding-left: 0px; height: 56px" colspan="2">
                <table class="Arial10B" style="padding-left: 8px" cellspacing="0" cellpadding="0"
                    width="100%" border="0">
                    <tr>
                        <td class="TDCenter" colspan="4">
                            <table width="100%">
                                <tr id="tr10" runat="Server">
                                    <td style="width: 5%">
                                        &nbsp;
                                    </td>
                                    <td style="width: 35%" align="right">
                                        <asp:Label ID="Label2" runat="server" Text="Total de Registros :"></asp:Label>
                                    </td>
                                    <td style="width: 55%" class="TDLeft">
                                        <asp:Label ID="txtTotalRegistros" runat="server"></asp:Label>
                                    </td>
                                    <td style="width: 5%">
                                        &nbsp;
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hfAccion" runat="server" />
    <asp:Panel ID="pnlProcesando" runat="server" CssClass="updateProgress">
        <asp:UpdateProgress ID="prsProcesando" DisplayAfter="0" runat="server">
            <ProgressTemplate>
                <div class="TDLeft" style="position: relative; top: 30%; text-align: center;">
                    <img src="../../images/loading.gif" style="vertical-align: middle" alt="Processing" />
                    Procesando ...
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </asp:Panel>
    <cc1:ModalPopupExtender ID="modalProcesando" runat="server" TargetControlID="pnlProcesando"
        BackgroundCssClass="modalBackground" PopupControlID="pnlProcesando">
    </cc1:ModalPopupExtender>
    <asp:HiddenField ID="hfCodProceso" runat="server" />
    </form>
</body>
</html>

