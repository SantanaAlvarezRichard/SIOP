<%@ Page Language="vb" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="wfrmReporteOAC.aspx.vb" Inherits="SIOP.wfrmReporteOAC" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register assembly="RJS.Web.WebControl.PopCalendar.Net.2010" namespace="RJS.Web.WebControl" tagprefix="rjs" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag"  %>


<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <script language="javascript" type="text/javascript">

        var ModalProgress;

        function PostBackCombo() {
            ModalProgress = '<%= modalProcesando.ClientID %>';
        }


        function compararFechas(fecha, fecha2) {
            var xMonth = fecha.substring(3, 5);
            var xDay = fecha.substring(0, 2);
            var xYear = fecha.substring(6, 10);
            var yMonth = fecha2.substring(3, 5);
            var yDay = fecha2.substring(0, 2);
            var yYear = fecha2.substring(6, 10);
            if (xYear > yYear) {
                return (true)
            }
            else {
                if (xYear == yYear) {
                    if (xMonth > yMonth) {
                        return (true)
                    }
                    else {
                        if (xMonth == yMonth) {
                            if (xDay > yDay)
                                return (true);
                            else
                                return (false);
                        }
                        else
                            return (false);
                    }
                }
                else
                    return (false);
            }
        }

        function Busqueda() {

            var par;
            var Etapa, Estado, Opcion, FechaInicio, FechaFin;

            par = document.getElementById("<%= hddValidacion.ClientID %>");
            par.value = "0";
            ModalProgress = null;

            FechaInicio = document.getElementById('<%=txtFecDesde.ClientID %>');
            FechaFin = document.getElementById('<%=txtFecHasta.ClientID %>');

            if (compararFechas(FechaInicio.value, FechaFin.value)) {
                return alert("La fecha de inicio no puede ser mayor que la fecha final");
            }

            ModalProgress = '<%= modalProcesando.ClientID %>';
            par.value = "BUSCAR";
        }


        function ExportarPagina() {

            var par;
            var par = document.getElementById("<%= hddValidacion.ClientID %>");
            par.value = "0";
            ModalProgress = null;

            var grilla;
            var grilla = document.getElementById("<%= gvFinanciamiento.ClientID %>");

            if (grilla == null) {
                return alert("No existen registros para exportar");
            }

            ModalProgress = '<%= modalProcesando.ClientID %>';
            par.value = "EXPORTAR";

        }

        function Limpiar() {

            var par;
            var par = document.getElementById("<%= hddValidacion.ClientID %>");
            par.value = "0";
            ModalProgress = '<%= modalProcesando.ClientID %>';
        }


        function TipoFormato(Tipo) {
            var chkFormatoExcel;
            var chkFormatoCsv;

            var chkFormatoExcel = document.getElementById("<%= Checkbox1.ClientID %>");
            var chkFormatoCsv = document.getElementById("<%= Checkbox2.ClientID %>");

            if (Tipo == 1) {
                chkFormatoExcel.checked = true;
                chkFormatoCsv.checked = false;
            }

            else {
                chkFormatoExcel.checked = false;
                chkFormatoCsv.checked = true;
            }
        }

        function Habilitar() {

            var _ddlTipoBloqueo;
            var _ddlEtapa;

            ModalProgress = '<%= modalProcesando.ClientID %>';
        }

    </script>
    <script language="javascript" type="text/javascript" src="../../../Scripts/General.js"></script>
    <script type="text/javascript" src="../../../Scripts/jsUpdateProgress.js"></script>
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>

    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="myHeader" align="center" colspan="2">
                REPORTE DE FINANCIAMIENTOS OAC</td>
        </tr>
        <tr>
            <td colspan="2">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td align="center"  colspan="2">
                <asp:UpdatePanel ID="upnlFiltro" runat="server" UpdateMode="Always" de>
                    <ContentTemplate>
                        <table class="Arial10B" cellspacing="0" cellpadding="0">
                            <tr>
                                <td class="TDRight" style="width: 20%">
                                    &nbsp; Cuenta :&nbsp;&nbsp; </td>

                                  <td class="TDLeft" style="width: 30%">
                                      <asp:TextBox ID="txtCtaCliente" runat="server" style="text-align: Center" MaxLength="25" Width="203px"></asp:TextBox>
                                </td>
                                   <td class="TDRight" style="width: 20%">Fecha de Registro:&nbsp;&nbsp;</td>
                                        
                                

                                <td class="TDLeft" style="width: 30%">

                                    <asp:TextBox ID="txtFecDesde" runat="server" AutoPostBack="false" 
                                        MaxLength="10" style="text-align:center" Width="80px"></asp:TextBox>

                                   <cc1:MaskedEditExtender ID="txtFecDesde_MaskedEditExtender" runat="server"
                                        TargetControlID="txtFecDesde" Mask="99/99/9999"
                                        MessageValidatorTip="true" MaskType="Date"
                                        ErrorTooltipEnabled="True" UserDateFormat="DayMonthYear">
                                    </cc1:MaskedEditExtender>
                                    <rjs:PopCalendar ID="PopCalendar1" runat="server" Control="txtFecDesde" Move="true" Separator="/" Shadow="true" />
                                    &nbsp;-&nbsp;
                                    <asp:TextBox 
                                        ID="txtFecHasta" runat="server" Width="80px" 
                                        AutoPostBack="false" MaxLength="10" 
                                        style="text-align:center"></asp:TextBox>
                                   <cc1:MaskedEditExtender ID="txtFecHasta_MaskedEditExtender" runat="server"
                                        TargetControlID="txtFecHasta" Mask="99/99/9999"
                                        MessageValidatorTip="true" MaskType="Date"
                                        ErrorTooltipEnabled="True" UserDateFormat="DayMonthYear">
                                    </cc1:MaskedEditExtender>
                                    <rjs:PopCalendar ID="PopCalendar2" runat="server" Control="txtFecHasta" Move="true" Separator="/" Shadow="true" />

                                </td>

                            </tr>
                            

                            <tr>
                                   <td class="TDRight" style="width: 20%">
                                        &nbsp; Estado :&nbsp;&nbsp; </td>

                              
                                    <td class="TDLeft" style="width: 30%">
                                        <asp:DropDownList ID="ddlEstado" runat="server" CssClass="ArialFrm" 
                                            DataTextField="DES_PARAMETRO_DET" DataValueField="COD_PARAMETRO_DET" 
                                            Height="24px" Width="210px">
                                            <asp:ListItem>TODOS</asp:ListItem>
                                            <asp:ListItem>REGISTRADO</asp:ListItem>
                                            <asp:ListItem>VIGENTE</asp:ListItem>
                                            <asp:ListItem>NO VIGENTE</asp:ListItem>
                                            <asp:ListItem>ANULADO</asp:ListItem>
                                            <asp:ListItem>ANULADO X FALTA PAGO</asp:ListItem>
                                        </asp:DropDownList>
                                </td>

                                <td class="TDRight" style="width: 20%">   </td>
                                
                                <td class="TDLeft" style="width: 30%">


                                </td>
                            </tr>

                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <asp:UpdatePanel ID="upnlBotonera" runat="server">
                    <ContentTemplate>
                        <table class="TDCenter" style="height: 38px; width: 29%;" align="center">
                                <tr>
                                        <td align="right">
                                            <asp:Button 
                                                ID="btnBuscar" runat="server" Text="Buscar" Width="79px"  
                                                CssClass="Boton" CausesValidation="False" UseSubmitBehavior="False" OnClientClick="Busqueda()">
                                            </asp:Button>
                                        </td>
                                        <td style="width:79px">
                                            <asp:Button 
                                                ID="btnExportar" runat="server" Width="79px" CssClass="Boton" 
                                                Text="Exportar" CausesValidation="False" UseSubmitBehavior="False" OnClientClick="ExportarPagina()">
                                            </asp:Button>
                                        </td>
                                        <td align="left">
                                            <asp:Button 
                                                ID="btnLimpiar" runat="server" Width="79px"  OnClientClick="Limpiar()"
                                                CssClass="Boton" Text="Limpiar" CausesValidation="False" 
                                                UseSubmitBehavior="False">
                                            </asp:Button>
                                         
                                        </td>

                                          <td>
                                          </td>
                                          <td>
                                          </td>


                                        <td>

                                          <input id="Checkbox1"  runat="server" type="checkbox"  onclick="TipoFormato(1);" checked="checked"/>
                                          <td class="TDLeft" style="width: 10%">
                                             Excel
                                           </td>
                                        </td>

                                           <td>
                                            <input id="Checkbox2" runat="server" onclick="TipoFormato(2);" type="checkbox" />
                                            <td class="TDLeft" style="width: 10%">
                                             CSV
                                           </td>
                                           </td>
                                 </tr>

                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>        
        <tr>
            <td align="center" >
                <asp:UpdatePanel ID="upnlGrilla" runat="server">
                    <ContentTemplate>
                        <div style="overflow:auto; height:250px; Width:798px">
                                <asp:GridView ID="gvFinanciamiento" runat="server" 
                                    AutoGenerateColumns="False" CaptionAlign="Left" BorderColor="#C9DFFD" 
                                    BorderStyle="None" BorderWidth="1px" BackColor="White" 
                                    CellPadding="1" GridLines="Vertical" Width="2234px" AllowPaging="True" 
                                    style="margin-right: 0px">
                                    <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                                    <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                                    </RowStyle>

                                     <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                                    <PagerTemplate></PagerTemplate>
                                        <Columns>
                                               <asp:TemplateField HeaderText="Nro" >
                                                    <ItemTemplate>                                
                                                    <asp:Label ID="item" runat="server" Width="20px" text="<%# container.dataitemindex + 1 %>"> </asp:Label>
                                                    </ItemTemplate>
                                                 </asp:TemplateField> 

                                               <asp:BoundField DataField="FIN_ID"
                                                   HeaderText="Id financiamiento">
                                             
                                                </asp:BoundField>
                                                
                                               <asp:BoundField DataField="CLI_CUE"
                                                   HeaderText="Cuenta" >
                                              
                                                </asp:BoundField>

                                                <asp:BoundField DataField="CLI_NOM"
                                                   HeaderText="Cliente" >
                                          
                                                </asp:BoundField>

                                                <asp:BoundField DataField="CIC_ACT"
                                                   HeaderText="Ciclo">
                                             
                                                </asp:BoundField>


                                             

                                                <asp:BoundField DataField="MON_FIN_ACT" 
                                                   HeaderText="Monto Financiado" DataFormatString="{0:F2}" >
                                            
                                                </asp:BoundField>

                                                    <asp:BoundField DataField="CUO_PRO_INI" 
                                                   HeaderText="Cuota Programada">
                                                
                                                </asp:BoundField>


                                                <asp:BoundField DataField="VAL_CUO_ACT"
                                                   HeaderText="Valor Cuota" DataFormatString="{0:F2}">
                                               
                                                </asp:BoundField>

                                                    <asp:BoundField DataField="CUO_CAN_ACT"  
                                                   HeaderText="Cuotas Canceladas" >
                                                <ItemStyle HorizontalAlign="Center" Width="40px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="TIP_SER" 
                                                   HeaderText="Tipo Regla" >
                                                </asp:BoundField>

                                                <asp:BoundField DataField="EST" 
                                                   HeaderText="Estado Financiamento" >
                                                </asp:BoundField>

                                                <asp:BoundField DataField="usuario" 
                                                   HeaderText="Usuario Registro" >
                                                </asp:BoundField>

                                                <asp:BoundField DataField="FEC_REG" 
                                                   HeaderText="Fecha Registro" >
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="FEC_ULT_MOD" HeaderText="Fecha Emisión" 
                                                       DataFormatString="{0:d}">
                                                </asp:BoundField>

                                                  <asp:BoundField DataField="SIOPTV_USUA_ANUL" 
                                                   HeaderText="Usuario que anulo" >
                                                </asp:BoundField>
                                                  <asp:BoundField DataField="SIOPTV_FECHA_ANUL" 
                                                   HeaderText="Fecha de anulacion" >
                                                </asp:BoundField>
                                                  <asp:BoundField DataField="SIOPTV_TIPO_ANUL" 
                                                   HeaderText="Anulacion" >
                                                </asp:BoundField>
                                                  <asp:BoundField DataField="SIOPTTN_CANTIDAD_ANUL" 
                                                   HeaderText="Cantidad" >
                                                </asp:BoundField>

                                        </Columns>
                                </asp:GridView>
                        </div>
                        <div >
                            <pag:PagerGridView ID="PagerGrid" runat="server" />    
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>

    <asp:Panel ID="pnlProcesando" runat="server" CssClass="updateProgress">
			<asp:UpdateProgress ID="prsProcesando" DisplayAfter="0" runat="server">
				<ProgressTemplate>
				    <div class="TDLeft" style="position: relative; top: 30%; text-align: center;">
				        <img src="../../../images/loading.gif" style="vertical-align: middle" alt="Processing" />
				        Procesando ...
				    </div>
                    
				</ProgressTemplate>
			</asp:UpdateProgress>
	</asp:Panel>

    <cc1:ModalPopupExtender 
        ID="modalProcesando" runat="server" TargetControlID="pnlProcesando"
		BackgroundCssClass="modalBackground" PopupControlID="pnlProcesando">
    </cc1:ModalPopupExtender>

    <asp:HiddenField ID="hddValidacion" runat="server"  />

</asp:Content>
