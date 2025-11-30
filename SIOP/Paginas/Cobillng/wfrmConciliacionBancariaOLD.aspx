<%@ Page Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" Inherits="SIOP.wfrmConciliacionBancariaOLD" Codebehind="wfrmConciliacionBancariaOLD.aspx.vb" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag"  %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl" TagPrefix="rjs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>


<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
    
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js">
    </script>
<script type="text/javascript" src="../../Scripts/jsUpdateProgress.js"></script>

<script language="javascript" type="text/javascript">

    var ModalProgress;

    function Limpiar() {

        var par;
        var par = document.getElementById("<%= hddValidacion.ClientID %>");
        par.value = "0";
        ModalProgress = '<%= modalProcesando.ClientID %>';
    }

    function ExportarPagina() {

        var par;
        var par = document.getElementById("<%= hddValidacion.ClientID %>");
        par.value = "0";
        ModalProgress = null;

        var grilla;
        var grilla = document.getElementById("<%= gvConciliacionBancariaOLD.ClientID %>");

        if (grilla == null) {
            return alert("No existen registros para exportar");
        }

        ModalProgress = '<%= modalProcesando.ClientID %>';
        par.value = "2";

    }

    function Busqueda() {

        var par;
        var caja;

        par = document.getElementById("<%= hddValidacion.ClientID %>");
        par.value = "0";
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
        par.value = "1";
    }

</script>

    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>

    <asp:UpdatePanel ID="upnlFormulario" runat="server" >
        <ContentTemplate>
            <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0" width="100%" border="0">
                <tr>
                    <td class="myHeader" align="center" colspan="2">
                        REPORTE DE PAGOS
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
                                <td style="width: 5%">
                                    &nbsp;
                                </td>
                                <td style="width: 15%" class="TDLeft">
                                    Operador LDI :
                                </td>
                                <td style="width: 30%" class="TDLeft">
                                    <asp:DropDownList ID="ddlOperadorLDI" Width="160px" CssClass="ArialFrm" runat="server" 
                                        Height="22px" DataTextField="nombreOperadorLdi" 
                                        DataValueField="OperadorLdi">
                                    </asp:DropDownList>
                                </td>
                                <td style="width: 15%" class="TDLeft">
                                    Código Cliente :
                                </td>
                                <td style="width: 30%"  class="TDLeft">
                                    <asp:TextBox ID="txtCodCliente" runat="server" Width="180px" MaxLength="30"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender 
                                    ID="fltCodCliente" runat="server"
                                    TargetControlID="txtCodCliente"
                                    FilterType="Numbers,Custom"
                                    BehaviorID="fltBuscar" ValidChars="." >
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td style="width: 5%">
                                    &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 5%">
                                    &nbsp;
                                </td>
                                <td style="width: 15%" class="TDLeft">
                                    Cuenta Contable : 
                                </td>
                                <td style="width: 30%">
                                    <asp:TextBox ID="txtCtaCorriente" runat="server" Width="160px" MaxLength="40"></asp:TextBox>
                                    &nbsp;
                                    <asp:regularExpressionValidator ID="RevSoloNumeros"
                                    validationExpression="[0-9.]*"
                                    controlToValidate="txtCtaCorriente"
                                    errorMessage="Solo Números y puntos" Display="Dynamic"
                                    runat="server" ForeColor="Red" Font-Bold="False"/>                 
                                </td>
                                <td style="width: 15%" class="TDLeft">
                                   Ciclo :
                                </td>
                                <td style="width: 30%">
                                    <asp:DropDownList ID="ddlciclo" Width="60px" CssClass="ArialFrm" runat="server" 
                                         DataTextField="descripcion" DataValueField="ciclo">
                                    </asp:DropDownList>
                                </td>
                                <td style="width: 5%">
                                    &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 5%">
                                    &nbsp;
                                </td>
                                <td style="width: 15%" class="TDLeft">
                                    Fecha de Registro(Pagos) : 
                                </td>
                                <td style="width: 30%">
                            
                                    <asp:TextBox ID="txtFecDesde" runat="server" Width="80px" MaxLength="10" 
                                        ValidationGroup="MKE" style="text-align:center">
                                    </asp:TextBox>

                                    <rjs:PopCalendar ID="pcalFecDesde" runat="server" Control="txtFecDesde" 
                                        Move="True" Separator="/" Shadow="True"/>

                                    &nbsp;&nbsp;-&nbsp;&nbsp;
                            
                                    <asp:TextBox ID="txtFecHasta" runat="server" Width="80px" MaxLength="10" 
                                        ValidationGroup="MKE" style="text-align:center">
                                    </asp:TextBox> 

                                    <rjs:PopCalendar ID="pcalFecHasta" runat="server" Control="txtFecHasta" 
                                        Move="True" Separator="/" Shadow="True" />

                                </td>
                                <td style="width: 15%" class="TDLeft">
                                   Extorno :
                                </td>
                                <td style="width: 30%">
                                    <asp:DropDownList ID="ddlExtorno" Width="60px" CssClass="ArialFrm" 
                                        runat="server">
                                        <asp:ListItem>Si</asp:ListItem>
                                        <asp:ListItem>No</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td style="width: 5%">
                                    &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td colspan="6">
                                    &nbsp;
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td class="TDCenter" style="height: 30px" align="center" colspan="2">
                        <table width="100%">
                            <tr>
                                <td align="right">
                                <asp:Button 
                                    ID="btnBuscar" runat="server" Width="79px" CssClass="Boton" Text="Buscar"
                                    CausesValidation="False" UseSubmitBehavior="False"  OnClientClick="Busqueda()" >
                                </asp:Button>
                                </td>
                                <td style="width:79px">
                                    <asp:UpdatePanel ID="upnlExportar" runat="server" UpdateMode="Always">
                                        <ContentTemplate>
                                            <asp:Button 
                                                ID="btnExportar" runat="server" Width="79px" CssClass="Boton" Text="Exportar"
                                                OnClientClick="ExportarPagina()" CausesValidation="False" UseSubmitBehavior="False">
                                            </asp:Button>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td align="left">
                                    <asp:Button 
                                        ID="btnLimpiar" runat="server" Width="79px" CssClass="Boton" 
                                        Text="Limpiar" CausesValidation="False" 
                                        UseSubmitBehavior="False" OnClientClick="Limpiar()">
                                    </asp:Button>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>

        <tr>
            <td class="TDCenter" align="left" colspan="2">
                
            </td>
        </tr>

        <tr>
            <td class="TDCenter" colspan="2">
                <div style="overflow:auto; height:300px; width: 950px">
                                    <asp:GridView ID="gvConciliacionBancariaOLD" runat="server" AutoGenerateColumns="False"
                                        CaptionAlign="Left" BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px"
                                        BackColor="White" CellPadding="1" GridLines="Vertical" AllowPaging="True" 
                                        Width="2000px">
                                        <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                                        <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                                        </RowStyle>
                                        <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                                        <PagerTemplate></PagerTemplate>
                                        <Columns>
                                            <asp:BoundField HeaderText="Nro" DataField="item"></asp:BoundField>
                                            <asp:BoundField HeaderText="Código Cliente" DataField="codigoCuenta"></asp:BoundField>
                                            <asp:BoundField HeaderText="IdCliente" DataField="codigo"></asp:BoundField>
                                            <asp:BoundField HeaderText="Nombre Cliente" DataField="nombres">
                                                <ItemStyle HorizontalAlign="Left" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Fecha Registro Pago" DataField="fechaRegistro">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Fecha Pago" DataField="fechaPago">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Cuenta Contable" DataField="cuentaContable" />
                                            <asp:BoundField HeaderText="Importe Pago" DataField="importePago" DataFormatString="{0:F2}">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Id Pago" DataField="nroReciboOld">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Nro Referencia" DataField="idTransaccion">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Nro Factura LDI" DataField="nroFacturaExternaLdi"></asp:BoundField>
                                            <asp:BoundField HeaderText="Operador LDI" DataField="nombreOperadorLdi"></asp:BoundField>
                                            <asp:BoundField HeaderText="Descripción de Pago" DataField="nombreBanco">
                                                <ItemStyle HorizontalAlign="Left" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Ciclo" DataField="cicloFacturacion"></asp:BoundField>
                                            <asp:BoundField HeaderText="Tipo Pago" DataField="status"></asp:BoundField>
                                        </Columns>
                                    </asp:GridView>
                </div>
                <div style="text-align:center">  
                    <pag:PagerGridView ID="PagerGrid" runat="server" />    
                </div>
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

    <asp:HiddenField ID="hddValidacion" runat="server" />

</asp:Content>