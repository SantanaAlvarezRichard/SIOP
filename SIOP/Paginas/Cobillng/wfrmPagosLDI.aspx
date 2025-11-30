<%@ Page Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" Inherits="SIOP.wfrmPagosLDI" Codebehind="wfrmPagosLDI.aspx.vb" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag"  %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
    TagPrefix="rjs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
    </asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

<script language="javascript" type="text/javascript">

    var ModalProgress;

    function Limpiar() {

        var par;
        var par = document.getElementById("<%= hddValidacion.ClientID %>");
        par.value = "0";
        ModalProgress = '<%= modalProcesando.ClientID %>';
    }

    function Busqueda() {

        var par;
        var caja;

        par = document.getElementById("<%= hddValidacion.ClientID %>");
        par.value = "1";
        ModalProgress = null;

        caja = document.getElementById('<%=txtCodigo.ClientID %>');
        if (caja.value == null) {
            return alert("Ingrese el código del cliente");
        }

        if (caja.value == "") {
            return alert("Ingrese el código del cliente");
        }

        caja = document.getElementById('<%=txtFecDesde.ClientID %>');

        if (caja.value == null) {
            return alert("Ingrese la fecha inicio");
        }

        if (caja.value == "") {
            return alert("Ingrese la fecha inicio");
        }

        caja = document.getElementById('<%=txtFecHasta.ClientID %>');

        if (caja.value == null) {
            return alert("Ingrese la fecha final");
        }

        if (caja.value == "") {
            return alert("Ingrese la fecha final");
        }

        ModalProgress = '<%= modalProcesando.ClientID %>';
        par.value = "0";
    }

    function ExportarPagina() {

        var par;
        var par = document.getElementById("<%= hddValidacion.ClientID %>");
        par.value = "1";
        ModalProgress = null;

        var grilla;
        var grilla = document.getElementById("<%= gvPagosLDI.ClientID %>");

        if (grilla == null) {
            return alert("No existen registros para exportar");
        }

        if (confirm("¿Seguro desea eliminar el PAGO - OLD ?")) {
            ModalProgress = '<%= modalProcesando.ClientID %>';
            par.value = "0";
        }

    }

    function Eliminar() {

        var par;

        par = document.getElementById("<%= hddValidacion.ClientID %>");
        par.value = "1";
        ModalProgress = null;

        var grilla;
        var grilla = document.getElementById("<%= gvPagosLDI.ClientID %>");

        if (grilla == null) {
            return alert("No existen registros para eliminar");
        }

        if (confirm("¿Seguro desea eliminar el pago?")) {
            ModalProgress = '<%= modalProcesando.ClientID %>';
            par.value = "OK";
        }

    }




</script>
<script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>
    <script type="text/javascript" src="../../Scripts/jsUpdateProgress.js"></script>	
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>

    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="myHeader" align="center">
                ANULACIÓN DE PAGOS
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
        </tr>
        <tr>
            <td class="TDLeft" style="padding-left: 0px; height: 56px">
                <table class="Arial10B" style="padding-left: 8px" cellspacing="0" cellpadding="0"
                    width="100%" border="0">
                    <tr>
                        <td style="width: 100%; text-align: center;" class="TDCenter">
                            <asp:UpdatePanel ID="upnlFiltro" runat="server">
                                <ContentTemplate>
                                    Código del Cliente :
                                    <asp:TextBox ID="txtCodigo" runat="server" Width="200px" 
                                        MaxLength="30"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender 
                                    ID="fltCodCliente" runat="server"
                                    TargetControlID="txtCodigo"
                                    FilterType="Numbers,Custom"
                                    BehaviorID="fltBuscar" ValidChars="." >
                                    </cc1:FilteredTextBoxExtender>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    Fecha de Registro : 
                                    <asp:TextBox 
                                        ID="txtFecDesde" runat="server" Width="80px" MaxLength="10" style="text-align:center" > 
                                    </asp:TextBox>
                                    <rjs:PopCalendar 
                                        ID="pcalFecDesde" runat="server" Control="txtFecDesde" 
                                        Move="True" Separator="/" Shadow="True"/>
                                    &nbsp;&nbsp; - &nbsp;&nbsp;
                                    <asp:TextBox ID="txtFecHasta" runat="server" Width="80px" 
                                        MaxLength="10" style="text-align:center"></asp:TextBox>
                                    <rjs:PopCalendar ID="pcalFecHasta" runat="server" Control="txtFecHasta" Move="True" Separator="/" Shadow="True" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="TDCenter" style="height: 37px" align="center">
                <asp:UpdatePanel ID="upnlBotonera" runat="server">
                    <ContentTemplate>
                        <asp:Button 
                            ID="btnBuscar" runat="server" Width="79px" CssClass="Boton" Text="Buscar" 
                            OnClientClick="Busqueda()" CausesValidation="False" UseSubmitBehavior="False">
                        </asp:Button>
                        &nbsp;
                        <asp:Button ID="btnLimpiar" runat="server" Width="79px" CssClass="Boton" 
                            Text="Limpiar" CausesValidation="False" UseSubmitBehavior="False" OnClientClick="Limpiar()">
                        </asp:Button>
                        
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="TDCenter">
                <asp:UpdatePanel ID="upnlResultado" runat="server">
                    <ContentTemplate>
                        <table width="100%">
                            <tr>
                                <td style="width:100%" align="center">
                                        <asp:Panel ID="pnlCabezera" runat="server" Width="100%" Visible="False">
                                        <br />
                                        <div style="width: 950px">
                                            <table class="Arial10B" id="tblDatos" width="100%">
                                            <tr>
                                                <td style="width: 3%;">
                                                    &nbsp;
                                                </td>
                                                <td class="TDLeft" style="width: 10%; text-align: left;">
                                                    Razón Social : 
                                                </td>
                                                <td class="TDLeft" style="width: 87%; text-align: left;" >
                                                    <asp:Label ID="lblRazSocial" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 3%;">
                                                    &nbsp;
                                                </td>
                                                <td class="TDLeft" style="width: 10%; text-align: left;">
                                                    Ciclo : 
                                                </td>
                                                <td class="TDLeft" style="width: 87%; text-align: left;">
                                                    <asp:Label ID="lblCiclo" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                        </div>
                                    </asp:Panel>
                                    <br />
                                    <div style="overflow:auto; height:300px; width: 950px">
                                        <asp:GridView ID="gvPagosLDI" runat="server" 
                                            AutoGenerateColumns="False" CaptionAlign="Left" 
                                            BorderColor="#C9DFFD" BorderStyle="None" 
                                            BorderWidth="1px" BackColor="White"
                                            CellPadding="1" GridLines="Vertical"  Width="1500px">
                                            <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                                            <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                                            </RowStyle>
                                            <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                                            <PagerTemplate />
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:ImageButton 
                                                            ID="btnEliminar" runat="server" ImageUrl="~/images/eliminar.gif" 
                                                            CommandName="Delete" OnClientClick="Eliminar()" />
                                                    </ItemTemplate>
                                                    <ItemStyle Width="30px" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Codigo" Visible="false" >
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblcodigo" runat="server" Text='<%# Bind("codigo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Factura Claro Asociada">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblnroFacturaClaro" runat="server" Text='<%# Bind("nroFacturaClaro") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nro Factura LDI">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblnroFacturaExternaLdi" runat="server" Text='<%# Bind("nroFacturaExternaLdi") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Id Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblnroReciboOld" runat="server" Text='<%# Bind("nroReciboOld") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nro Referencia">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblidTransaccion" runat="server" Text='<%# Bind("idTransaccion") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Operador LDI">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblnombreOperadorLdi" runat="server" Text='<%# Bind("nombreOperadorLdi") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción de Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblnombreBanco" runat="server" Text='<%# Bind("nombreBanco") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:BoundField 
                                                    HeaderText="Fecha Registro Pago" DataField="fechaRegistro">
                                                 </asp:BoundField>

                                                <asp:TemplateField HeaderText="Fecha Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblfechaPago" runat="server" Text='<%# Bind("fechaPago") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
               
                                                <asp:BoundField DataField="importePago" HeaderText="Importe Pagado S/" DataFormatString="{0:F2}" />
                                                <asp:TemplateField HeaderText="Estado">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEstado" runat="server" Visible="false" Text='<%# Bind("estado") %>'></asp:Label>
                                                        <asp:Label ID="lblStatus" runat="server" Text='<%# Bind("status") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>    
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