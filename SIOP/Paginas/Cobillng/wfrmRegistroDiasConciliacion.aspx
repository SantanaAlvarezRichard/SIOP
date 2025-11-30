<%@ Page Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" Inherits="SIOP.wfrmRegistroDiasConciliacion" Codebehind="wfrmRegistroDiasConciliacion.aspx.vb" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register assembly="RJS.Web.WebControl.PopCalendar.Net.2010" namespace="RJS.Web.WebControl" tagprefix="rjs" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag"  %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
	
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

<script language="javascript" type="text/javascript">

    var ModalProgress;

    function Limpiar() {
        ModalProgress = '<%= modalProcesando.ClientID %>';
    }

    function ExportarPagina() {

        var par;
        var par = document.getElementById("<%= hddValidacion.ClientID %>");
        par.value = "1";
        ModalProgress = null;

        var grilla;
        var grilla = document.getElementById("<%= gvDiasConciliacion.ClientID %>");

        if (grilla == null) {
            return alert("No existen registros para exportar");
        }

        ModalProgress = '<%= modalProcesando.ClientID %>';
        par.value = "EXPORTAR";
        

    }

    function Busqueda() {

        var par;
        var caja;

        par = document.getElementById("<%= hddValidacion.ClientID %>");
        par.value = "1";
        ModalProgress = null;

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
        par.value = "BUSCAR";
    }

    function GrabarConciliacion() {

        var par = document.getElementById("<%= hddValidacion.ClientID %>");
        par.value = "1";
        ModalProgress = null;

        var grilla = document.getElementById("<%= gvDiasConciliacion.ClientID %>");
        if (grilla == null) {
            return alert("No existen registros para conciliar");
        }

        var sel;
        sel = ValidarSeleccion();
        
        if (sel == "2") {
            return alert("Error : Debe tener registros para la conciliación");
        }
        if (sel == "1") {
            return alert("Error : Debe seleccionar al menos 1 fecha para la conciliación");
        }
        if (sel != "0") {
            return alert("Error : No se puede iniciar la conciliación");
        }

        if (confirm("¿Seguro desea Grabar la Conciliación?")) {
            ModalProgress = '<%= modalProcesando.ClientID %>';
            par.value = "GRABAR";
        }

    }

    function ValidarSeleccion() {
        var grid = document.getElementById("<%= gvDiasConciliacion.ClientID %>");
        var cell;

        if (grid.rows.length > 0) {
            for (i = 1; i < grid.rows.length; i++) {
                cell = grid.rows[i].cells[0];
                for (j = 0; j < cell.childNodes.length; j++) {
                    if (cell.childNodes[j].type == "checkbox") {
                        if (cell.childNodes[j].checked == true) {
                            // existen registros seleccionados
                            return "0";
                        }
                    }
                }
            }
        }
        else {
            // no existen registros
            return "2";
        }
        // no se selecciono ningun registro
        return "1";
    }



    function SelectAllCheckboxes(spanChk) {

        var oItem = spanChk.children;
        var theBox = (spanChk.type == "checkbox") ? spanChk : spanChk.children.item[0];
        xState = theBox.checked;

        elm = theBox.form.elements;
        for (i = 0; i < elm.length; i++)
            if (elm[i].type == "checkbox" && elm[i].id != theBox.id) {

                if (elm[i].checked != xState)
                    elm[i].click();

            }
    }
</script>
<script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>
    <script type="text/javascript" src="../../Scripts/jsUpdateProgress.js"></script>	
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>

            <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0" width="100%" border="0">
                <tr>
                    <td class="myHeader" align="center" colspan="2">
                        CALENDARIO DE CONCILIACIÓN - RECAUDACIÓN OLD
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td style="padding-left: 0px; height: 40px" colspan="2">
                        <asp:UpdatePanel ID="upnlFiltro" runat="server">
                            <ContentTemplate>
                                <table class="Arial10B" style="padding-left: 8px" cellspacing="0" cellpadding="0"
                                    width="100%" border="0">
                                    <tr>
                                        <td class="TDTexto" style="width:40%">
                                            Rango de Fechas:</td>
                                        <td class="TDLeft" style="width:60%">
                                            <asp:TextBox 
                                                ID="txtFecDesde" runat="server" Width="80px" style="text-align:center"> 
                                            </asp:TextBox>
                                            <rjs:PopCalendar ID="pcalFecDesde" runat="server" Control="txtFecDesde" 
                                                Move="True" Separator="/" Shadow="True"/>                                      
                                            &nbsp;&nbsp;-&nbsp;&nbsp;
                                            <asp:TextBox 
                                                ID="txtFecHasta" runat="server" Width="80px" style="text-align:center"> </asp:TextBox>
                                            <rjs:PopCalendar ID="pcalFecHasta" runat="server" Control="txtFecHasta" 
                                                Move="True" Separator="/" Shadow="True" />
                                         </td>
                                    </tr>
                                </table>                        
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="TDCenter"  colspan="2" style="height: 40px">
                        <asp:UpdatePanel ID="upnlBotonera" runat="server" UpdateMode="Always">
                            <ContentTemplate>
                                <asp:Button 
                                    ID="btnBuscar" runat="server" Width="79px" CssClass="Boton" 
                                    Text="Buscar" CausesValidation="False" UseSubmitBehavior="False"  OnClientClick="Busqueda()">
                                </asp:Button>
                                &nbsp;
                                <asp:Button 
                                    ID="btnExportar" runat="server" Width="79px" CssClass="Boton" 
                                    Text="Exportar" CausesValidation="False" UseSubmitBehavior="False" OnClientClick="ExportarPagina()">
                                </asp:Button>
                                &nbsp;
                                <asp:Button 
                                    ID="btnLimpiar" runat="server" Width="79px" CssClass="Boton" 
                                    Text="Limpiar" CausesValidation="False" UseSubmitBehavior="False" OnClientClick="Limpiar()">
                                </asp:Button>
                                &nbsp;
                                <asp:Button 
                                    ID="btnGrabar" runat="server" Width="79px" CssClass="Boton" 
                                    Text="Grabar" CausesValidation="False" UseSubmitBehavior="False" OnClientClick="GrabarConciliacion()">
                                </asp:Button>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="TDCenter" colspan="2">
                        <table width="100%">
                                    <tr>
                                        <td align="center">
                                            <table width="800px">
                                                <tr>
                                                    <td align="center">
                                                        <asp:UpdatePanel ID="upnlGrilla" runat="server">
                                                            <ContentTemplate>
                                                                <div style="overflow:auto; height:240px;">
                                                                    <asp:GridView ID="gvDiasConciliacion" runat="server" AllowPaging="True" 
                                                                        AutoGenerateColumns="False" BackColor="White" BorderColor="#C9DFFD" 
                                                                        BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                                                        GridLines="Vertical" Width="100%">
                                                                        <AlternatingRowStyle BackColor="#E2F0FE" />
                                                                        <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" 
                                                                            ForeColor="#4A3C8C" />
                                                                        <HeaderStyle CssClass="MyDataGridHeader" />
                                                                        <PagerTemplate />
                                                                        <Columns>
                                                                            <asp:TemplateField HeaderText="Selec.">
                                                                                <ItemTemplate>
                                                                                    <asp:CheckBox ID="ckbsec" runat="server" />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Nro">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblItem" runat="server" 
                                                                                        Text="<%# Container.DataItemIndex + 1 %>"></asp:Label>
                                                                                </ItemTemplate>
                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                <ItemStyle HorizontalAlign="Center" />
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Fecha de Pago">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblfechaPago" runat="server" Text='<%# Bind("fechaRegistro") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Fecha de Aprobación">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblfechaConciliacion" runat="server" Text='<%# Bind("fechaAprobacion") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Usuario">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblusuario" runat="server" Text='<%# Bind("usuario") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:BoundField DataField="montoTotal" HeaderText="Importe" DataFormatString="{0:F2}" />
                                                                            <asp:TemplateField HeaderText="Estado">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblstatus" runat="server" Text='<%# Bind("status") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                        </Columns>
                                                                    </asp:GridView>
                                                                </div>
                                                                <div style="text-align:center">  
                                                                    <pag:PagerGridView ID="PagerGrid" runat="server" />    
                                                                </div>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                        </table>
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

