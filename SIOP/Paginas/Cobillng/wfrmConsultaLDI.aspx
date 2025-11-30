<%@ Page Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" Inherits="SIOP.wfrmConsultaLDI" Codebehind="wfrmConsultaLDI.aspx.vb" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag"  %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server"> 
</asp:Content>

<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <script language="javascript" type="text/javascript">

        var ModalProgress;

        function ExportarFactura() {

            var par;
            var par = document.getElementById("<%= hddValidacion.ClientID %>");
            par.value = "1";
            ModalProgress = null;

            var grilla;
            var grilla = document.getElementById("<%= gvFacturas.ClientID %>");

            if (grilla == null) {
                return alert("No existen facturas para exportar");
            }

            ModalProgress = '<%= modalProcesando.ClientID %>';
            par.value = "0";

        }

        function ExportarPagos() {

            var par;
            var par = document.getElementById("<%= hddValidacion.ClientID %>");
            par.value = "1";
            ModalProgress = null;

            var grilla;
            var grilla = document.getElementById("<%= gvPagos.ClientID %>");

            if (grilla == null) {
                return alert("No existen pagos para exportar");
            }

            ModalProgress = '<%= modalProcesando.ClientID %>';
            par.value = "0";

        }

    </script>

    <script type="text/javascript" src="../../Scripts/jsUpdateProgress.js"></script>	
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    
    <asp:UpdatePanel ID="upnlFormulario" runat="server">
        <ContentTemplate>
         <table style="padding-right: 8px; padding-left: 8px; height:100%" cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="myHeader" align="center" colspan="3">
                CONSULTA DE ESTADO DE CUENTA LDI
            </td>
        </tr>
        <tr>
            <td colspan="3">
                &nbsp;
            </td>
        </tr>

        <tr>
            <td style="width:5%">
                &nbsp;
            </td>
            <td style="width:20%" class="TDLeft">
                Código del cliente :&nbsp;
            </td>
            <td style="width: 75%" class="TDLeft">                            
                <asp:Label ID="lblCodcliente" runat="server"></asp:Label>
                
            </td>
        </tr>
        <tr>
            <td style="width:5%">
                &nbsp;
            </td>
            <td style="width:20%" class="TDLeft">
                Nombre / Razón Social :&nbsp;
            </td>
            <td style="width: 75%" class="TDLeft">                            
                <asp:Label ID="lblRazSocial" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="3" style="height:20px">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td class="TDCenter" colspan="3">
                        <asp:Label ID="lblMsgErrorFactura" Visible="false" runat="server" Text="¡ No se encontrarón Facturas !"></asp:Label>
                        
                        <div style="overflow:auto; height:150px; width: 950px">
                        <asp:GridView ID="gvFacturas" runat="server" AutoGenerateColumns="False" CaptionAlign="Left"
                            PageSize="5" BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" BackColor="White"
                            CellPadding="1" GridLines="Vertical" Width="1500px" 
                            Caption="<font size='3'>FACTURAS<font>">
                            <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                            <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                            </RowStyle>
                            <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                            <Columns>
                                <asp:BoundField HeaderText="Nro" DataField="item"></asp:BoundField>
                                <asp:BoundField HeaderText="Detalle" DataField="detalle"></asp:BoundField>
                                <asp:BoundField HeaderText="Factura Claro Asociada" DataField="nroFacturaClaro"></asp:BoundField>
                                <asp:BoundField HeaderText="Factura LDI" DataField="nroFacturaExternaLdi"></asp:BoundField>
                                <asp:BoundField HeaderText="Operador Larga Distancia" 
                                    DataField="OperadorLdi"></asp:BoundField>
                                <asp:BoundField HeaderText="Fecha Registro" DataField="fechaRegistro"></asp:BoundField>
                                <asp:BoundField HeaderText="Fecha Emisión" DataField="fechaEmision"></asp:BoundField>
                                <asp:BoundField HeaderText="Fecha Vencimiento" DataField="fechaVencimiento"></asp:BoundField>
                                <asp:BoundField HeaderText="Monto Facturado" DataField="montoFacturado" DataFormatString="{0:F2}"></asp:BoundField>
                                <asp:BoundField HeaderText="Monto no Exigible" DataField="montoNoExigible" DataFormatString="{0:F2}"></asp:BoundField>
                                <asp:BoundField HeaderText="Importe Pendiente" DataField="importePendiente" DataFormatString="{0:F2}"></asp:BoundField>
                                <asp:BoundField HeaderText="Transferido para cobranza" DataField="transferido"></asp:BoundField>
                            </Columns>
                        </asp:GridView>
                        </div>
                 
                        <asp:Panel ID="pnlFactura" runat="server" Visible="false">
                            <table width="100%">
                                <tr>
                                    <td align="right" style="height:40px">
                                        <table style="height:32px;" border="1px" width="200px">
                                            <tr>
                                                <td style="width:100px" class="TDCenter">
                                                    Total Vigente 
                                                </td>
                                                <td align="center" style="width:100px" class="TDCenter">
                                                    <asp:Label ID="lblTotalFactura" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td style="width:100px">
                                        &nbsp;   
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <table width="100%" style="height: 30px">
                            <tr>
                                <td align="right">
                                    <asp:UpdatePanel ID="upnlExportar1" runat="server" UpdateMode="Always">
                                        <ContentTemplate>
                                            <asp:Button 
                                                ID="btnExportarFactura" runat="server" Width="79px" 
                                                CssClass="Boton" Text="Exportar" OnClientClick="ExportarFactura()" 
                                                UseSubmitBehavior="False" CausesValidation="False">
                                            </asp:Button>    
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td align="left">
                                <asp:Button 
                                    ID="btnRegresar1" runat="server" Width="79px" 
                                    CssClass="Boton" Text="Regresar" UseSubmitBehavior="False" CausesValidation="False" 
                                    PostBackUrl="~/Paginas/Cobillng/wfrmEstadoCuenta.aspx">
                                </asp:Button>
                                </td>
                            </tr>
                        </table>
                        <asp:Label ID="lblMsgErrorPago" Visible="false" runat="server" Text="¡ No se encontrarón Pagos !"></asp:Label>
                        <div style="overflow:auto; height: 150px; width:950px ">
                        <asp:GridView ID="gvPagos" runat="server" AutoGenerateColumns="False" CaptionAlign="Left"
                            PageSize="5" BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" BackColor="White"
                            CellPadding="1" GridLines="Vertical" Width="1500px" 
                            Caption="<font size='3'>PAGOS<font>">
                            <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                            <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                            </RowStyle>
                            <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                            <Columns>
                                <asp:BoundField HeaderText="Nro" DataField="item"></asp:BoundField>
                                <asp:BoundField HeaderText="Detalle" DataField="detalle"></asp:BoundField>
                                <asp:BoundField HeaderText="Factura Claro Asociada" DataField="nroFacturaClaro"></asp:BoundField>
                                <asp:BoundField HeaderText="Factura LDI" DataField="nroFacturaExternaLdi"></asp:BoundField>
                                <asp:BoundField HeaderText="Nro Referencia de Pago" DataField="nroReciboOld"></asp:BoundField>
                                <asp:BoundField HeaderText="Operador Larga Distancia" DataField="OperadorLdi"></asp:BoundField>
                                <asp:BoundField HeaderText="Fecha Registro" DataField="fechaRegistro" />
                                <asp:BoundField HeaderText="Fecha Pago" DataField="fechaPago" />
                                <asp:BoundField HeaderText="Descripción de pago" DataField="nombreBanco" />
                                <asp:BoundField HeaderText="Importe Pago" DataField="importePendiente" DataFormatString="{0:F2}"></asp:BoundField>
                            </Columns>
                        </asp:GridView>
                        </div>
                        <asp:Panel ID="pnlPago" runat="server" Visible="false">
                            <table width="100%">
                                <tr>
                                    <td align="right" style="height:40px">
                                        <table style="height:32px" border="1px" width="200px">
                                            <tr>
                                                <td style="width:100px" class="TDCenter">
                                                    Total Vigente 
                                                </td>
                                                <td align="center" style="width:100px" class="TDCenter">
                                                    <asp:Label ID="lblTotalPago" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td style="width:100px">
                                        &nbsp;   
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <table width="100%" style="height: 30px">
                            <tr>
                                <td align="right">
                                    <asp:UpdatePanel ID="upnlExportar2" runat="server" UpdateMode="Always">
                                        <ContentTemplate>
                                            <asp:Button 
                                                ID="btnExportarPago" runat="server" Width="79px" 
                                                CssClass="Boton" Text="Exportar" OnClientClick="ExportarPagos()" 
                                                UseSubmitBehavior="False" CausesValidation="False">
                                            </asp:Button> 
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td align="left">
                                   <asp:Button ID="btnRegresar2" runat="server" Width="79px" 
                                        CssClass="Boton" Text="Regresar" UseSubmitBehavior="False" 
                                        CausesValidation="False" 
                                        PostBackUrl="~/Paginas/Cobillng/wfrmEstadoCuenta.aspx">
                                    </asp:Button>   
                                </td>
                            </tr>
                        </table>
                        
            </td>
        </tr>
    </table>
        </ContentTemplate>
    </asp:UpdatePanel> 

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
    
    <asp:HiddenField 
        ID="hddValidacion" runat="server" />
    <asp:Label 
        ID="lblTipo" runat="server" Visible="False">
    </asp:Label>
    <asp:Label ID="lblNroTelefono" runat="server" Visible="False">
    </asp:Label>
                <asp:Label ID="lblIdCliente" runat="server" Visible="False"></asp:Label>
                
            </asp:Content>
