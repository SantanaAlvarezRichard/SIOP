<%@ Page Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" Inherits="SIOP.wfrmAfiliacionDesafiliacion"
    CodeBehind="wfrmAfiliacionDesafiliacion.aspx.vb" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <%--
<script type="text/javascript" language="javascript">


    function SetVisibleLabels(band) {
        
        if (band == true) {

            document.getElementById("TotRegistros").style.display = 'block';
            document.getElementById("TotAfiliados").style.display = 'block';
            document.getElementById("TotDesafiliados").style.display = 'block';
            document.getElementById("TotNoProcesados").style.display = 'block';

        } else {

            document.getElementById("TotRegistros").style.display = 'none';
            document.getElementById("TotAfiliados").style.display = 'none';
            document.getElementById("TotDesafiliados").style.display = 'none';
            document.getElementById("TotNoProcesados").style.display = 'none';
        
        }
       
    } 


</script>
    --%>
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
        width="100%" border="0">
        <tr>
            <td class="myHeader" align="center" colspan="2">
                AFILIACION / DESAFILIACION MASIVA
            </td>
        </tr>
        <tr>
            <td colspan="2">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td class="TDLeft" style="padding-left: 0px; height: 56px" colspan="2">
                <table class="Arial10B" style="padding-left: 8px" cellspacing="0" cellpadding="0"
                    width="100%" border="0">
                    <tr>
                        <td class="TDCenter" colspan="2" align="center">
                            Archivo a Cargar: &nbsp;<input id="fldArchivo" style="width: 431px; height: 22px"
                                type="file" size="52" name="fldArchivo" runat="server" />
                            <asp:Button ID="btnBuscar" runat="server" Width="69px" CssClass="Boton" Text="Cargar">
                            </asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 50%">
                            &nbsp;
                        </td>
                        <td style="width: 50%" class="TDLeft">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="TDCenter" style="height: 30px" align="center" colspan="2">
                <asp:UpdatePanel ID="upBotones" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnProcesar" runat="server" Width="69px" CssClass="Boton" Text="Procesar"
                            Enabled="False"></asp:Button><cc1:ConfirmButtonExtender ID="btnProcesar_ConfirmButtonExtender"
                                runat="server" ConfirmText="Esta seguro de procesar toda la información correcta?"
                                Enabled="True" TargetControlID="btnProcesar">
                            </cc1:ConfirmButtonExtender>
                        &nbsp;
                        <asp:Button ID="btnExportar" runat="server" Width="69px" CssClass="Boton" Text="Exportar"
                            Enabled="False"></asp:Button></ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnBuscar" />
                        <asp:PostBackTrigger ControlID="btnExportar" />
                    </Triggers>
                </asp:UpdatePanel>
            </td>
        </tr>
        <%---------------------------
        ---------------------------------------------------%>
        <%--<asp:BoundField HeaderText="ID Cliente" DataField="IdCliente_DebitoLDI"></asp:BoundField>--%>
        <%--<asp:BoundField HeaderText="Apellido Contacto" DataField="ApeCont_DebitoLDI"></asp:BoundField>--%>
        <tr>
            <td class="TDCenter" align="left" colspan="2">
                <asp:UpdatePanel ID="up1" runat="server" UpdateMode="Always">
                    <ContentTemplate>
                        <table class="Arial10B" width="100%" cellspacing="0" cellpadding="0" border="0">
                            <tr>
                                <td align="center">
                                    <table width="90%" cellpadding="0" cellspacing="0" align="center">
                                        <tr>
                                            <td align="left" colspan="2" style="height: 40px;">
                                                <asp:UpdateProgress ID="UpdateProgress1" runat="server" DisplayAfter="0">
                                                    <ProgressTemplate>
                                                        <div id="processMessage">
                                                            <img src="../../images/loading.gif" alt="" title="" />Procesando...</div>
                                                    </ProgressTemplate>
                                                </asp:UpdateProgress>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="TDCenter" colspan="2">
                <asp:UpdatePanel ID="up8" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:GridView ID="dgLista" runat="server" AutoGenerateColumns="false" CaptionAlign="Left"
                            PageSize="10" BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" BackColor="White"
                            CellPadding="1" GridLines="Vertical" AllowPaging="True" Width="100%">
                            <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                            <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                            </RowStyle>
                            <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                            <Columns>
                                <%--<asp:BoundField HeaderText="ID Cliente" DataField="IdCliente_DebitoLDI"></asp:BoundField>--%>
                                <asp:BoundField HeaderText="Tipo Operación" DataField="Tipo_Operacion"></asp:BoundField>
                                <asp:BoundField HeaderText="Tipo Afiliación" DataField="Tipo_Afiliacion"></asp:BoundField>
                                <asp:BoundField HeaderText="Código de Cliente" DataField="Codigo_Cliente"></asp:BoundField>
                                <asp:BoundField HeaderText="Nro. Telefonico" DataField="Nro_Telefonico"></asp:BoundField>
                                <asp:BoundField HeaderText="Moneda" DataField="Moneda"></asp:BoundField>
                                <asp:BoundField HeaderText="Número de Cuenta" DataField="Numero_Cuenta"></asp:BoundField>
                                <asp:BoundField HeaderText="Entidad  Bancaria" DataField="Entidad_Bancaria"></asp:BoundField>
                                <asp:BoundField HeaderText="Tipo de Cuenta" DataField="Tipo_Cuenta"></asp:BoundField>
                                <asp:BoundField HeaderText="Monto Máximo" DataField="Monto_Maximo"></asp:BoundField>
                                <asp:BoundField HeaderText="Fecha Solicitud" DataField="Fecha_Solicitud"></asp:BoundField>
                                <asp:BoundField HeaderText="Observación" DataField="Observacion"></asp:BoundField>
                                <%--<asp:BoundField HeaderText="Apellido Contacto" DataField="ApeCont_DebitoLDI"></asp:BoundField>--%>
                            </Columns>
                        </asp:GridView>
                        <asp:GridView ID="dgInsercion" runat="server" AutoGenerateColumns="false" CaptionAlign="Left"
                            PageSize="10" BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" BackColor="White"
                            CellPadding="1" GridLines="Vertical" AllowPaging="True" Width="100%">
                            <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                            <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                            </RowStyle>
                            <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                            <Columns>
                                <asp:BoundField HeaderText="Nro" DataField="Nro"></asp:BoundField>
                                <asp:BoundField HeaderText="Código de Cliente" DataField="Codigo_Cliente"></asp:BoundField>
                                <asp:BoundField HeaderText="Nro. Telefonico" DataField="Nro_Telefonico"></asp:BoundField>
                                <asp:BoundField HeaderText="Entidad  Bancaria" DataField="Entidad_Bancaria"></asp:BoundField>
                                <asp:BoundField HeaderText="Moneda" DataField="Moneda"></asp:BoundField>
                                <asp:BoundField HeaderText="Tipo de Cuenta" DataField="Tipo_Cuenta"></asp:BoundField>
                                <asp:BoundField HeaderText="Número de Cuenta" DataField="Numero_Cuenta"></asp:BoundField>
                                <asp:BoundField HeaderText="Monto Máximo" DataField="Monto_Maximo"></asp:BoundField>
                                <asp:BoundField HeaderText="Estado" DataField="Estado"></asp:BoundField>
                                <asp:BoundField HeaderText="Fecha Solicitud" DataField="Fecha_Solicitud"></asp:BoundField>
                                <asp:BoundField HeaderText="Tipo Afiliación" DataField="Tipo_Afiliacion"></asp:BoundField>
                                <asp:BoundField HeaderText="Tipo Operación" DataField="Tipo_Operacion"></asp:BoundField>
                                <asp:BoundField HeaderText="Observación" DataField="Observacion"></asp:BoundField>
                            </Columns>
                        </asp:GridView>
                    </ContentTemplate>
                    <%-- <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnBuscar" EventName="Click" />
                    </Triggers>--%>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <asp:UpdatePanel ID="upReporte" runat="server">
        <ContentTemplate>
            <asp:Panel runat="server" ID="pReporte" Visible="False">
                <br />
                <br />
                <table>
                    <tr id="TotRegistros">
                        <td class="TDLeft">
                            <asp:Label ID="Label1" runat="server" Text="Total de registros en el Archivo (Válidos): "
                                Visible="False"></asp:Label>
                            <asp:Label ID="lblTotRegistros" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr id="TotAfiliados">
                        <td class="TDLeft">
                            <asp:Label ID="Label2" runat="server" Text="Total de registros Afiliados: " Visible="False"></asp:Label>
                            <asp:Label ID="lblTotAfiliados" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr id="TotDesafiliados">
                        <td class="TDLeft">
                            <asp:Label ID="Label3" runat="server" Text="Total de registros Desafiliados: " Visible="False"></asp:Label>
                            <asp:Label ID="lblTotDesafiliados" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr id="TotNoProcesados">
                        <td class="TDLeft">
                            <asp:Label ID="Label4" runat="server" Text="Total de registros No Procesados: " Visible="False"></asp:Label>
                            <asp:Label ID="lblTotNoProcesados" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:HiddenField ID="hidMsg" runat="server" />
    <asp:HiddenField ID="hidNombreArchivo" runat="server" />
</asp:Content>
