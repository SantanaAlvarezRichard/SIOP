<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="wfrmBuscar_ClientesPortados.aspx.vb"
    Inherits="SIOP.wfrmBuscar_ClientesPortados" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
TagPrefix="rjs" %>


<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Busqueda de Clientes</title>
    <link href="../../Styles/General.css" rel="stylesheet" type="text/css" />
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>
    <script type="text/javascript" src="../../Scripts/jquery/jquery-1.7.2.min.js"></script>
    <script type="text/javascript" src="../../Scripts/jquery/jquery.validate.min.js"></script>
    <script type="text/javascript" src="../../Scripts/paginas/wfrmReporteSaldosAFavor.aspx.js"></script>
    <script type="text/javascript" language="javascript">

        function f_cerrar() {

            window.close();
        }
        var postBackElement;

        function EjecutarPopupProgress() {

            Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginReq);
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endReq);
        }

        function OcultarPopupProgress() {
            Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(endReq);
        }

        function beginReq(sender, args) {
            // mostrar popup de progreso
            postBackElement = args.get_postBackElement();
            if (postBackElement.id == '<%=btnBuscar.ClientID %>') {
                $find(ModalProgress).show();
            }

        }

        function endReq(sender, args) {
            // ocultar popup de progreso
            $find(ModalProgress).hide();
        }

        var ModalProgress = '<%=modalProcesando.ClientID %>';
    </script>
    <style type="text/css">
        .tbl_detalle
        {
            width: 100%;
            background: #fffaf6;
            border: 1px solid #dedede;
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
            font-size: 11px;
            padding: 3px 0 3px 0;
            font-weight: bold;
            color: #444;
        }

        legend
        {
            font-size: 11px;
            color: #333;
            font-family: arial;
            text-decoration: none;
            font-weight: bold;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
     <asp:Literal ID="ltrmensaje" runat="server"></asp:Literal>
    <div style="padding: 10px;">
        <asp:UpdatePanel ID="upBuscarClientes" runat="server">
            <ContentTemplate>
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 100%; text-align: center;" class="myHeader TituloConsulta">
                            Busqueda de Clientes - <asp:Label id="lblTipoPort" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 10px;">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100%;">
                            <fieldset>
                                <legend>Busqueda</legend>
                                <table style="width: 100%;">
                                    <tr>
                                        <td>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td class="Arial10B">
                                                        Linea:
                                                    </td>
                                                    <td>
                                                        <asp:TextBox runat="server" ID="txtNroLinea" Width="110" CssClass="clsInputEnableB" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td class="Arial10B">
                                                        Tipo Doc Ident.
                                                    </td>
                                                    <td>
                                                        <asp:DropDownList runat="server" CssClass="ArialFrm" Width="120" ID="ddlTipoDocIden">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td class="Arial10B">
                                                        Nro.
                                                    </td>
                                                    <td>
                                                        <asp:TextBox runat="server" ID="txtNroDocumento" Width="110" CssClass="clsInputEnableB" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 10px;">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100%; text-align: center;">
                            <asp:UpdatePanel ID="upBuscar" runat="server">
                                <ContentTemplate>
                                    <asp:Button Text="Buscar" CssClass="Boton" ID="btnBuscar" runat="server" OnClientClick="javascript:EjecutarPopupProgress();" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                    <td style="height:15px;">
                    </td>
                    </tr>
                    <tr>
                        <td style="width: 100%;">
                            <table style="width: 100%;">
                                <tr>
                                    <td>
                                       <div class="frame2" style="z-index: 1; border-bottom: 1px; position: relative; text-align: center;
                                        border-left: 1px; overflow-x: none; overflow-y: scroll; width: 750px; height: 250px;
                                        border-top: 1px; border-right: 1px">
                                        <asp:GridView ID="dgClientesPort" CssClass="tbl_detalle" runat="server" AutoGenerateColumns="false"
                                            BorderColor="#C9DFFD" Width="100%">
                                            <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                                            <RowStyle Font-Size="9px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                                            </RowStyle>
                                            <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                                            <Columns>
                                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Cliente" DataField="Cliente">
                                                </asp:BoundField>
                                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Tipo Doc. Ident" DataField="TipoDocumentoIden">
                                                </asp:BoundField>
                                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Doc. Ident" DataField="NroDocumentoIden">
                                                </asp:BoundField>
                                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Recibo" DataField="Recibo">
                                                </asp:BoundField>
                                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Linea" DataField="NroLinea">
                                                </asp:BoundField>
                                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Deuda" DataField="Deuda">
                                                </asp:BoundField>
                                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Estado" DataField="DescEstadoError">
                                                </asp:BoundField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" HeaderText="Seleccionar" HeaderStyle-BorderWidth="1px"
                                                    HeaderStyle-BorderColor="#999999">
                                                    <ItemTemplate >
                                                        <asp:CheckBox ID="chkClientePortado" Enabled='<%# Convert.ToBoolean(Convert.ToInt32(IIF(DataBinder.Eval(Container.DataItem , "FlagEstadoError").Equals(DBNull.value),0,DataBinder.Eval(Container.DataItem , "FlagEstadoError"))))%>' runat="server"  />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <PagerStyle HorizontalAlign="Right" CssClass="GridPager"></PagerStyle>
                                            <EmptyDataTemplate>
                                                <strong>
                                                    <asp:Label ID="Label21" Style="color: Red; font-size: 12px; text-align: center; width: 100%;
                                                        font-family: Calibri;" runat="server" Text="No se encontraron Registros." />
                                                </strong>
                                            </EmptyDataTemplate>
                                        </asp:GridView>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 10px;">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100%;">
                            <asp:UpdatePanel ID="upProcesar" runat="server">
                                <ContentTemplate>
                                    <fieldset>
                                        <table style="width: 100%;">
                                            <tr>
                                                <td style="width: 50%; text-align: right;">
                                                    <asp:Button Text="Aceptar" CssClass="Boton" ID="btnAceptar" runat="server" />
                                                </td>
                                                <td style="width: 50%; text-align: left;">
                                                    <asp:Button Text="Salir" CssClass="Boton" OnClientClick="f_cerrar();" ID="btnSalir" runat="server" />
                                                </td>
                                            </tr>
                                        </table>
                                    </fieldset>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <table style="width: 100%;">
        <tr>
            <td>
                <asp:Panel ID="pnlProcesando" runat="server" CssClass="updateProgressCONC">
                    <asp:UpdateProgress ID="uProgressPagos" DisplayAfter="0" runat="server">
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
            </td>
        </tr>
    </table>
    
    </div>
    </form>
</body>
</html>
