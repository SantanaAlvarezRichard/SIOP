<%@ Page Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" Inherits="SIOP.wfrmEstadoCuenta" Codebehind="wfrmEstadoCuenta.aspx.vb" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag"  %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">

 <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>

</asp:Content>


<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
<style type="text/css">
    .lblMsgPosition{
        position:relative;
        top:50px;
     }
</style>

<script language="javascript" type="text/javascript">

    //document.onkeydown = function (evt) { return (evt ? evt.which : event.keyCode) != 13; }
    var ModalProgress = '<%= modalProcesando.ClientID %>';

    function ExportarPagina() {

        var par;
        var par = document.getElementById("<%= hddValidacion.ClientID %>");
        par.value = "0";
        ModalProgress = '<%= modalProcesando.ClientID %>';

    }

    function EnterTextBox() {

        if (event.which || event.keyCode)
        {
            if ((event.which == 13) || (event.keyCode == 13)) 
            {
                document.getElementById("<%= btnBuscar.ClientID %>").click(); 
                return false;
            }
        }
        else
        {
            return true 
        };
        
    }


    function Busqueda() {

            var par;
            var caja;
            var combo;
            var caso;

            ModalProgress = null;
            par = document.getElementById("<%= hddValidacion.ClientID %>");
            par.value = "1";

            caja = document.getElementById('<%=txtNroTelefono.ClientID %>');
            combo = document.getElementById('<%=ddlTipoBusqueda.ClientID %>');

            caso = combo.value;

            if (caso == 1) {
                if (caja.value == null) {
                    return alert("Ingrese el telefono");
                }

                if (caja.value == "") {
                    return alert("Ingrese el telefono");
                }
            }

            if (caso == 2) { 
            }

            if (caja.value == null && caso == 2) {
                return alert("Ingrese el código");
            }

            if (caja.value == "" && caso == 2) {
                return alert("Ingrese el código");

            }

            ModalProgress = '<%= modalProcesando.ClientID %>';
            par.value = "0";

        }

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

   
    <script type="text/javascript" src="../../Scripts/jsUpdateProgress.js">
    </script>

    <httpRuntime executionTimeout="100000" />	

    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true" AsyncPostBackTimeout="10000">
    </asp:ScriptManager>

    <asp:UpdatePanel ID="upnlFormulario" runat="server" >
        <ContentTemplate>   
            <table cellspacing="0" cellpadding="0" width="100%" border="0">
                <tr>
                    <td class="myHeader" align="center" colspan="2">
                        ESTADO DE CUENTA LDI
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td class="TDLeft"style="height: 56px" colspan="2">
                        <table class="Arial10B" cellspacing="0" cellpadding="0" width="100%">
                    <tr>
                        <td class="TDLeftRight">
                                    Busqueda Por  :&nbsp;&nbsp;
                                    <asp:DropDownList ID="ddlTipoBusqueda" CssClass="ArialFrm" runat="server"
                                        Height="22px" AutoPostBack="True">
                                        <asp:ListItem Value="1">Telefono</asp:ListItem>
                                        <asp:ListItem Value="2">Cod.Cliente</asp:ListItem>
                                        <asp:ListItem Value="3">Cod.Alt.Cliente</asp:ListItem>
                                    </asp:DropDownList>
                                    &nbsp;&nbsp;
                                    <asp:TextBox 
                                        ID="txtNroTelefono" runat="server" Width="90px"
                                        MaxLength="40">
                                    </asp:TextBox>
                                    <cc1:FilteredTextBoxExtender 
                                        ID="fltBuscar" runat="server"
                                        TargetControlID="txtNroTelefono"
                                        FilterType="Numbers,Custom"
                                        ValidChars="." BehaviorID="fltBuscar" >
                                    </cc1:FilteredTextBoxExtender>
                                    <cc1:MaskedEditExtender ID="maskPhone"  
                                        runat="server"  
                                        ClearMaskOnLostFocus="false" 
                                        AutoComplete="false"  
                                        Mask="999999999"  
                                        InputDirection="LeftToRight" 
                                        TargetControlID="txtInvisible" PromptCharacter=""> 
                                    </cc1:MaskedEditExtender> 
                                    <asp:Button 
                                        ID="btnBuscar" runat="server" Text="Buscar" Width="79px" 
                                        CssClass="Boton" UseSubmitBehavior="False" 
                                        OnClientClick="Busqueda()" CausesValidation="False"/>
                                    <asp:TextBox 
                                        ID="txtInvisible" runat="server" Visible="False" Width="10px">
                                    </asp:TextBox>
                                    
                        </td>
                    </tr>
                    <tr>
                        <td class="TDLeft" align="left" colspan="2" style="height:20px">
 
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Panel ID="pnlCabezera" runat="server" Visible="False">
                                <table  class="Arial10B" width="950px" id="tblDatos"> 
                                            <tr>
                                                <td class="TDLeft">
                                                    Cod. Cliente:
                                                </td>
                                                <td class="TDLeft">
                                                    <asp:Label ID="lblIdCliente" runat="server"></asp:Label>
                                                </td>
                                                <td class="TDLeft">Razón Social:</td>
                                                <td class="TDLeft" colspan="5" class="style3" style="font-weight: normal">
                                                    <asp:Label ID="lblRazSocial" 
                                                        runat="server">
                                                    </asp:Label>
                                                </td>
                                                
                                            </tr>                            
                                            <tr>
                                                <td style="width: 10%;" class="TDLeft">Cod. Alterno:</td>
                                                <td style="width: 30%; font-weight: normal;" class="TDLeft"  ><asp:Label ID="lblCodCliente" runat="server"></asp:Label></td>
                                                <td style="width: 10%" class="TDLeft">Activación:</td>
                                                <td style="width: 10%; font-weight: normal;" class="TDLeft"><asp:Label ID="lblActivacion" runat="server" 
                                                        ViewStateMode="Enabled"></asp:Label></td>
                                                <td style="width: 18%" class="TDLeft">Límite de Crédito:</td>
                                                <td style="width: 7%; font-weight: normal;"  class="TDLeft"><asp:Label ID="lblLimCred" runat="server"></asp:Label></td>
                                                <td style="width: 8%"  class="TDLeft">Act:</td>
                                                <td style="width: 7%; font-weight: normal;"  class="TDLeft"><asp:Label ID="lblAct" runat="server"></asp:Label></td>
                                            </tr>          
                                            <tr>
                                                <td style="width: 10%;" class="TDLeft">Tipo de Cliente:</td>
                                                <td style="width: 30%; font-weight: normal;" class="TDLeft"><asp:Label ID="lblTipoCliente" runat="server"></asp:Label></td>
                                                <td style="width: 10%" class="TDLeft">Estado:</td>
                                                <td style="width: 10%; font-weight: normal;" class="TDLeft"><asp:Label ID="lblEstado" runat="server"></asp:Label></td>
                                                <td style="width: 18%" class="TDLeft">Credit Score:</td>
                                                <td style="width: 7%; font-weight: normal;"  class="TDLeft"><asp:Label ID="lblCredScore" runat="server"></asp:Label></td>
                                                <td style="width: 8%"  class="TDLeft">Susp:</td>
                                                <td style="width: 7%; font-weight: normal;"  class="TDLeft"><asp:Label ID="lblSusp" runat="server"></asp:Label></td>
                                            </tr>          
                                            <tr>
                                                <td style="width: 10%;" class="TDLeft">Ciclo:</td>
                                                <td style="width: 30%; font-weight: normal;" class="TDLeft"><asp:Label ID="lblCiclo" runat="server"></asp:Label></td>
                                                <td style="width: 10%" class="TDLeft">Tipo pago:</td>
                                                <td style="width: 10%; font-weight: normal;" class="TDLeft"><asp:Label ID="lblTipoPago" runat="server"></asp:Label></td>
                                                <td style="width: 18%" class="TDLeft">Saldo Actual:</td>
                                                <td style="width: 7%; font-weight: normal;"  class="TDLeft"><asp:Label ID="lblSalFin" runat="server"></asp:Label></td>
                                                <td style="width: 8%"  class="TDLeft">Des:</td>
                                                <td style="width: 7%; font-weight: normal;"  class="TDLeft"><asp:Label ID="lblDes" runat="server"></asp:Label></td>
                                            </tr>          
                                            <tr>
                                                <td style="width: 10%;" class="TDLeft">Ubigeo:</td>
                                                <td style="width: 30%; font-weight: normal;" class="TDLeft"><asp:Label ID="lblProvincia" runat="server"></asp:Label></td>
                                                <td style="width: 10%" class="TDTexto"></td>
                                                <td style="width: 10%" class="TDLeft"></td>
                                                <td style="width: 18%" class="TDTexto"></td>
                                                <td style="width: 7%"  class="TDLeft"></td>
                                                <td style="width: 8%"  class="TDTexto"></td>
                                                <td style="width: 7%"  class="TDLeft"></td>
                                            </tr>
                                            <tr>
                                            <%--<td colspan="8" align="center">
                                                                <asp:Button ID="Button1" runat="server" 
                                                                    Width="180px" CssClass="Boton" Text="Mostrar estado de cuenta LDI" 
                                                                    CausesValidation="False" UseSubmitBehavior="False"> 
                                                                    PostBackUrl="~/Paginas/Cobillng/wfrmConsultaLDI.aspx"
                                                                </asp:Button>  
                                                            </td>--%>
                                            </tr>
                                            <tr>
                                                <td colspan="8" class="TDCenter">
                                                    <asp:Label 
                                                        ID="lblMsgErrorDetalle" runat="server" Visible="False"
                                                        Text="¡   No se encontraron Registros de Facturas y/o Pagos ... !" />
                                                </td>  
                                            </tr>     
                                        </table>
                            </asp:Panel>
                            <asp:Panel ID="pnlDetalle" runat="server" Visible="False">
                                <table width="100%">
                                <tr id="trPanelLDI" runat="server">
                        <td class="TDCenter" colspan="3">
                        <div>
                            <asp:Label ID="lblMsgErrorFactura" Visible="false" runat="server" Text="¡ No se encontraron Facturas !" CssClass="lblMsgPosition"></asp:Label>
                        </div>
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
                 
                        <table width="80%">
                            <tr>
                                <td align="left">
                                    <table width="100%" style="height: 30px">
                                        <tr>
                                            <td align="center">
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
                                        </tr>
                                    </table>                            
                                </td>
                                <td align="right">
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
                                </td>
                            </tr>
                        </table>

                        <div>
                            <asp:Label ID="lblMsgErrorPago" Visible="false" runat="server" Text="¡ No se encontraron Pagos !" CssClass="lblMsgPosition"></asp:Label>
                        </div>
                        <div style="overflow:auto; height: 150px; width:950px">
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
                        <table width="80%">
                            <tr>
                                <td align="left">
                                    <table width="100%" style="height: 30px">
                                        <tr>
                                            <td align="center">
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
                                
                                        </tr>
                                    </table>
                                </td>

                                <td align="right">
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
                                </td>

                                    
                        
                        
            </td>
        </tr>
                                            <tr id="trPanelBSCS" runat="server">
                                                <td class="TDCenter" colspan="2">
                                                    <div style="overflow:auto; height:210px;">
                                                        <asp:GridView ID="gvEstadoCuenta" runat="server" AllowPaging="True" 
                                                            AutoGenerateColumns="False" BackColor="White" BorderColor="#C9DFFD" 
                                                            BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                                            GridLines="Vertical" Width="99%" AllowSorting="true">
                                                            <AlternatingRowStyle BackColor="#E2F0FE" />
                                                            <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" 
                                                                ForeColor="#4A3C8C" />
                                                            <HeaderStyle CssClass="MyDataGridHeader" />
                                                            <PagerTemplate></PagerTemplate> 
                                                            <Columns>
                                                                <asp:BoundField DataField="item" HeaderText="Nro" SortExpression="item" />
                                                                <asp:BoundField DataField="tipoDoc" HeaderText="Detalle" SortExpression="tipoDoc"/>
                                                                <asp:BoundField DataField="numeroDoc" HeaderText="Documento" />
                                                                <asp:BoundField DataField="descripcionPago" HeaderText="Descripcion de Pago" />
                                                                <asp:BoundField DataField="fechaRegistro" HeaderText="Fecha Registro" SortExpression="fechaRegistro"/>
                                                                <asp:BoundField DataField="fechaEmision" HeaderText="Fecha Emisión" SortExpression="fechaEmision"/>
                                                                <asp:BoundField DataField="fechaVencimiento" HeaderText="Fecha Venc." />
                                                                <asp:BoundField DataField="importePendiente" HeaderText="Cargos" DataFormatString="{0:F2}"/>
                                                                <asp:BoundField DataField="abono" HeaderText="Abonos" DataFormatString="{0:F2}" />
                                                                <asp:BoundField DataField="saldo" HeaderText="Saldo" DataFormatString="{0:F2}" />
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                    <br />
                                                    <table width="100%">
                                                        <tr>
                                                            <td align="center">
                                                                <pag:PagerGridView ID="PagerGrid" runat="server" />  
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                            <td align="right" style="height:32px">
                                                                 <asp:UpdatePanel ID="upnlExportar" runat="server" UpdateMode="Always">
                                                                     <ContentTemplate> 
                                                                        <asp:Button ID="btnExportar" runat="server" Width="140px" 
                                                                            CssClass="Boton" Text="Exportar" OnClientClick="ExportarPagina()" 
                                                                            UseSubmitBehavior="False" CausesValidation="False" Visible="false">
                                                                        </asp:Button>
                                                                     </ContentTemplate>
                                                                 </asp:UpdatePanel> 
                                                            </td>
                                                            <td align="left">
                                                                <asp:Button ID="btnEstadoCuentaLDI" runat="server" 
                                                                    Width="140px" CssClass="Boton" Text="Estado de cuenta LDI" 
                                                                    CausesValidation="False" UseSubmitBehavior="False" 
                                                                    PostBackUrl="~/Paginas/Cobillng/wfrmConsultaLDI.aspx" Visible="false">
                                                                </asp:Button>  
                                                            </td>
                                            </tr>
                                        </table>
                            </asp:Panel>         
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

    <asp:HiddenField ID="hddValidacion" runat="server" />

    
    </asp:Content>
