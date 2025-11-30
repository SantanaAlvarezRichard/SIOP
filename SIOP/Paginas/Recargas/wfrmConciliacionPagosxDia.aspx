<%@ Page Language="vb" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="wfrmConciliacionPagosxDia.aspx.vb"
    Inherits="SIOP.wfrmConciliacionPagosxDia" %>

<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
    TagPrefix="rjs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag" %>
<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js">
    </script>
    <script type="text/javascript" src="../../Scripts/jsUpdateProgress.js"></script>
    <script language="javascript" type="text/javascript">
        var ModalProgress;

        function PostBackCombo() {
            ModalProgress = '<%= modalProcesando.ClientID %>';
        }

        function Procesando() {
            ModalProgress = '<%= modalProcesando.ClientID %>';
        }
      
        function ExportarPagina() {

            var par;
            var par = document.getElementById("<%= hddValidacion.ClientID %>");
            par.value = "0";
            ModalProgress = null;
            
            ModalProgress = '<%= modalProcesando.ClientID %>';
            par.value = "EXPORTAR";

        }
      
    </script>
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
        width="100%" border="0">
        <tr>
            <td class="myHeader" align="center" colspan="2">
                CONCILIACION DE PAGOS POR DIA
            </td>
        </tr>
        <tr>
            <td colspan="2">
                &nbsp;
            </td>
        </tr>
        <tr id="trBusqueda" runat="Server" visible="False">
            <td class="TDLeft" style="padding-left: 0px; height: 56px" colspan="2">
                <table class="Arial10B" style="padding-left: 8px" cellspacing="0" cellpadding="0"
                    width="100%" border="0">
                    <tr>
                        <td class="TDCenter" colspan="4">
                            <table width="100%">
                                <tr id="tr3" runat="Server">
                                    <td style="width: 5%">
                                        &nbsp;
                                    </td>
                                    <td style="width: 35%" align="right">
                                        Busqueda por :
                                    </td>
                                    <td style="width: 55%" class="TDLeft">
                                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlBusqueda" runat="server" CssClass="ArialFrm" Width="220px"
                                                    onclick="PostBackCombo()" AutoPostBack="True">
                                                    <asp:ListItem Value="1">Rango de fechas</asp:ListItem>
                                                    <asp:ListItem Value="2">Archivo Cargado</asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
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
        <tr id="trConciliarRangoFechas" runat="Server">
            <td class="TDLeft" style="padding-left: 0px; height: 56px" colspan="2">
                <table class="Arial10B" style="padding-left: 8px" cellspacing="0" cellpadding="0"
                    width="100%" border="0">
                    <tr>
                        <td class="TDCenter" colspan="4">
                            <asp:UpdatePanel ID="updFechas" runat="server">
                                <ContentTemplate>
                                    <table width="100%">
                                        <tr id="trFechas" runat="Server">
                                            <td style="width: 5%">
                                                &nbsp;
                                            </td>
                                            <td style="width: 35%" align="right">
                                                Fecha pago :
                                            </td>
                                            <td id="Td2" style="width: 55%" class="TDLeft" runat="server">
                                                <asp:TextBox ID="txtFecDesde" runat="server" Width="80px" MaxLength="10" ValidationGroup="MKE"
                                                    Style="text-align: center">
                                                </asp:TextBox>
                                                <rjs:PopCalendar ID="pcalFecDesde" runat="server" Control="txtFecDesde" Move="True"
                                                    Separator="/" Shadow="True" />
                                                &nbsp;&nbsp;-&nbsp;&nbsp;
                                                <asp:TextBox ID="txtFecHasta" runat="server" Width="80px" MaxLength="10" ValidationGroup="MKE"
                                                    Style="text-align: center">
                                                </asp:TextBox>
                                                <rjs:PopCalendar ID="pcalFecHasta" runat="server" Control="txtFecHasta" Move="True"
                                                    Separator="/" Shadow="True" />
                                            </td>
                                            <td style="width: 5%">
                                                &nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td class="TDCenter" colspan="4">
                            <asp:UpdatePanel ID="updFechaCarga" runat="server">
                                <ContentTemplate>
                                    <table width="100%">
                                        <tr id="trFecCArga" runat="Server">
                                            <td style="width: 5%">
                                                &nbsp;
                                            </td>
                                            <td style="width: 35%" align="right">
                                                Fecha de carga :
                                            </td>
                                            <td id="Td1" style="width: 55%" class="TDLeft" runat="server">
                                                <asp:TextBox ID="txtFecCarga" runat="server" Width="80px" MaxLength="10" ValidationGroup="MKE"
                                                    Style="text-align: center">
                                                </asp:TextBox>
                                                <rjs:PopCalendar ID="pcalFecCarga" runat="server" Control="txtFecCarga" Move="True"
                                                    Separator="/" Shadow="True" />
                                            </td>
                                            <td style="width: 5%">
                                                &nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 5%">
                            &nbsp;
                        </td>
                        <td style="width: 35%" align="right">
                            Entidad Recaudadora :
                        </td>
                        <td style="width: 55%" class="TDLeft">
                            <asp:UpdatePanel ID="UpdEntidad" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlEntidad" runat="server" CssClass="ArialFrm" Width="220px"
                                        DataTextField="descripcion" DataValueField="codigo">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td style="width: 5%">
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="TDCenter" style="height: 30px" align="center" colspan="2">
                <asp:UpdatePanel ID="updBotonera" runat="server">
                    <ContentTemplate>
                        <table width="100%">
                            <tr>
                                <td align="center">
                                    <asp:Button ID="btnAccProcesar" runat="server" CausesValidation="False" CssClass="Boton"
                                        Text="Procesar" UseSubmitBehavior="False" Width="79px" OnClientClick="Procesando()" />
                                    &nbsp;
                                    <asp:Button ID="btnExportar" runat="server" Width="79px" CssClass="Boton" Text="Exportar" OnClientClick="ExportarPagina()">
                                    </asp:Button>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="TDCenter" align="left" colspan="2">
            </td>
        </tr>
        <tr id="trGrillaConciliacion">
            <td class="TDCenter" colspan="2" align="center">
                <asp:UpdatePanel ID="updGrillaConciliacion" runat="server">
                    <ContentTemplate>
                        <table width="100%" align="center">
                            <tr id="trGrilla" runat="server" align="center">
                                <td class="TDCenter" colspan="2" align="center">
                                    <div style="overflow:auto; height:135px; width: 900px">
                                        <asp:GridView ID="gvConciliacion" runat="server" AutoGenerateColumns="False" CaptionAlign="Left"
                                            BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" BackColor="White"
                                            CellPadding="1" GridLines="Vertical" AllowPaging="True" Width="400px">
                                            <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                                            <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                                            </RowStyle>
                                            <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                                            <PagerTemplate>
                                            </PagerTemplate>
                                            <Columns>
                                                <asp:BoundField DataField="telefono" HeaderText="Telefono"></asp:BoundField>
                                                <asp:BoundField DataField="MONTOTOTALPPV" HeaderText="Importe"></asp:BoundField>
                                                <asp:BoundField DataField="FECHATRANSACCION" HeaderText="Fec. Pago"></asp:BoundField>
                                                <asp:BoundField DataField="estado" HeaderText="Estado"></asp:BoundField>
                                                <asp:BoundField DataField="TRACE" HeaderText="Trace" />
                                                <asp:BoundField DataField="CANAL" HeaderText="Canal" />
                                                <asp:BoundField DataField="PRODUCTO" HeaderText="Producto"></asp:BoundField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <div id="divpager" runat="server" style="text-align: center;"> <%--nhuaringa CAmbio--%>
                                        <pag:PagerGridView ID="PagerGrid3" runat="server" />
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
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

	<cc1:ModalPopupExtender 
        ID="modalProcesando" runat="server" TargetControlID="pnlProcesando"
		BackgroundCssClass="modalBackground" PopupControlID="pnlProcesando">
    </cc1:ModalPopupExtender>
    <asp:HiddenField ID="hddValidacion" runat="server" />
</asp:Content>
