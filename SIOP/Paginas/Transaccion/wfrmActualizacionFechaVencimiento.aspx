<%@ Page Language="VB" MasterPageFile="~/Site.master" aspcompat=true AutoEventWireup="false" Inherits="SIOP.wfrmActualizacionFechaVencimiento"
    CodeBehind="wfrmActualizacionFechaVencimiento.aspx.vb" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag"  %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">

<script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>

    <style type="text/css">
        .style1
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: center;
            vertical-align: middle;
            width: 664px;
        }
    </style>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

<script language="javascript" type="text/javascript">
    //document.onkeydown = function (evt) { return (evt ? evt.which : event.keyCode) != 13; }
    var ModalProgress = '<%= modalProcesando.ClientID %>';

    function ExportarPagina() {
        var par = document.getElementById("<%= hddValidacion.ClientID %>");
        par.value = "0";
        ModalProgress = '<%= modalProcesando.ClientID %>';
    }
    function cargando() {
        var esperando = document.getElementById("espere");
        var boton = document.getElementById("MainContent_btnBuscar")

        esperando.style.visibility = "visible";

    }

</script>
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    <asp:Literal ID="ltrmensaje" runat="server"></asp:Literal>
    <table>
    <tr>
            <td class="TDCenter" colspan="2">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
        width="100%" border="0">
        <tr>
            <td class="myHeader" align="center" colspan="2">
                ACTUALIZACION MASIVA DE FECHA DE VENCIMIENTO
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
                        <td style="width: 10%" align="center">Facturador: </td>
                        <td style="width: 10%">
                            <asp:DropDownList ID="ddlservicio" runat="server" CssClass="ArialFrm" style="text-align:center;" >
                            </asp:DropDownList>
                        </td>
                        <td style="width: 10%" align="center">Tipo Proceso: </td>
                        <td>
                            <asp:DropDownList ID="ddltipoproceso" runat="server" CssClass="ArialFrm" style="text-align:center;" >
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                    <td colspan="4" style="height: 5px"></td>
                    </tr>
                    <tr>
                        <td align="center">Adjuntar archivo: </td>
                        <td colspan="3">
                            <input id="fldArchivo" style="width: 431px; height: 22px"
                                type="file" size="52" name="fldArchivo" runat="server" />                    
                            <asp:Button ID="btnBuscar" runat="server" Width="130px" CssClass="Boton" Text="Cargar y Procesar" OnClientClick="cargando();">
                            </asp:Button><div id="espere" style="visibility:hidden"><img src="../../images/loading.gif" alt="" title="" />Procesando...</div>

            </td>
        </tr>
                </table>
            </td>
        </tr>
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
    </table>

    <asp:UpdatePanel ID="upReporte" runat="server">
        <ContentTemplate>
            <asp:Panel runat="server" ID="pReporte">         
                <table>
                    <tr id="TotRegistros">
                        <td class="TDLeft">
                            <asp:Label ID="Label1" runat="server" Text="Resumen de BSCS7: "></asp:Label>
                        
                        </td>
                    </tr>
                    <tr id="TotAfiliados">
                        <td class="TDLeft">
                            <asp:Label ID="Label2" runat="server" Text="Total de registros Actualizados: "></asp:Label>
                            <asp:Label ID="lblTotProcesadosBSCS" runat="server"></asp:Label>
                        
                        </td>
                    </tr>
                    <tr id="TotDesafiliados">
                        <td class="TDLeft">
                            <asp:Label ID="Label3" runat="server" 
                                Text="Total de registros No Actualizados: "></asp:Label>
                            <asp:Label ID="lblTotNoProcesadosBSCS" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="TotNoProcesados">
                        <td class="TDLeft">
                            <asp:Label ID="Label4" runat="server" Text="Total de registros Procesados: "></asp:Label>
                            <asp:Label ID="lblTotBSCS" runat="server"></asp:Label>
                        </td>
                    </tr>                
                    </table>
                     <br />
                    <table>
                      <tr id="TotRegistrosIX">
                        <td class="TDLeft">
                            <asp:Label ID="lblTituloIX" runat="server" Text="Resumen de BSCSIX: "></asp:Label>
                        
                        </td>
                    </tr>
                    <tr id="Tr5">
                        <td class="TDLeft">
                            <asp:Label ID="lblActIX" runat="server" Text="Total de registros Actualizados: "></asp:Label>
                            <asp:Label ID="lblActualizaodsIX" runat="server"></asp:Label>
                        
                        </td>
                    </tr>
                    <tr id="Tr6">
                        <td class="TDLeft">
                            <asp:Label ID="lblNoActIX" runat="server" 
                                Text="Total de registros No Actualizados: "></asp:Label>
                            <asp:Label ID="lblNoActualizadosIX" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="Tr7">
                        <td class="TDLeft">
                            <asp:Label ID="lblProcIX" runat="server" Text="Total de registros Procesados: "></asp:Label>
                            <asp:Label ID="lblProcesadosIX" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
                <br />
                <table>
                    <tr id="Tr1">
                        <td class="TDLeft">
                            <asp:Label ID="Label5" runat="server" Text="Resumen de OAC: "></asp:Label>
                        </td>
                    </tr>
                    <tr id="Tr2">
                        <td class="TDLeft">
                            <asp:Label ID="Label6" runat="server" Text="Total de registros Actualizados: "></asp:Label>
                            <asp:Label ID="lblTotProcesadosGVNUE" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="Tr3">
                        <td class="TDLeft">
                            <asp:Label ID="Label7" runat="server" 
                                Text="Total de registros No Actualizados: "></asp:Label>
                            <asp:Label ID="lblTotNoProcesadosGVNUE" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="Tr4">
                        <td class="TDLeft">
                            <asp:Label ID="Label8" runat="server" Text="Total de registros Procesados: "></asp:Label>
                            <asp:Label ID="lblTotGVNUE" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Literal ID="ltrdescripcionsga" runat="server"></asp:Literal>
        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:UpdatePanel ID="upResumen" runat="server">
        <ContentTemplate>
            <asp:Panel runat="server" ID="pResumen" Width="100%">

            <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0" width="100%" border="0" >
                    <tr id="TituloResumen">
                        <td align="center">
                            <asp:Label ID="lblTitulo" class="style1" runat="server" Text="Registros no ingresados: "></asp:Label>
                        
                    
                <asp:GridView ID="dgErrores" runat="server" AutoGenerateColumns="false" CaptionAlign="Left"
                            PageSize="10" BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" BackColor="White"
                            CellPadding="1" GridLines="Vertical" AllowPaging="True" Width="100%">
                            <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                            <RowStyle Font-Size="9px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                            </RowStyle>
                            <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                            <PagerTemplate></PagerTemplate> 
                            <Columns>
                                <asp:BoundField HeaderText="Documento" DataField="Documento"></asp:BoundField>
                                <asp:BoundField HeaderText="Fecha de Emisión" DataField="FechaEmision"></asp:BoundField>
                                <asp:BoundField HeaderText="Customer ID" DataField="CustomerId"></asp:BoundField>
                                <asp:BoundField HeaderText="Fecha de Ampliación" DataField="FechaAmpliacion"></asp:BoundField>
                                <asp:BoundField HeaderText="Respuesta Operación" DataField="Estado_Desc"></asp:BoundField>
                            </Columns>
                        </asp:GridView>
                        
                        <pag:PagerGridView ID="PagerGridErrores" runat="server" />    
                        
                        <asp:Button ID="btnExportar" runat="server" Width="69px" CssClass="Boton" 
                                    Text="Exportar" OnClientClick="ExportarPagina()" 
                                    UseSubmitBehavior="False" CausesValidation="False">
                            </asp:Button>

                        </td>
                        </tr>
                        </table>
            </asp:Panel>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnExportar" />
            </Triggers>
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

    <asp:HiddenField ID="hidMsg" runat="server" />
    <asp:HiddenField ID="hidNombreArchivo" runat="server" />

    <asp:HiddenField ID="hddValidacion" runat="server" />

</asp:Content>
