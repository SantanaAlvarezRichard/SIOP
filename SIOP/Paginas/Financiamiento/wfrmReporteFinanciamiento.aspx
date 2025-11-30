
<%--<%@ Page Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" Inherits="SIOP.wfrmReportePagoLDIOtroOperador" Codebehind="wfrmReportePagoLDIOtroOperador.aspx.vb" %>--%>

<%@ Page Language="vb" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="wfrmReporteFinanciamiento.aspx.vb" Inherits="SIOP.wfrmReporteFinanciamiento" %>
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
            Etapa = document.getElementById('<%=ddlEtapa.ClientID %>');
            Estado = document.getElementById('<%=ddlEstado.ClientID %>');
          
            

//            if (Etapa.value == "") {
//                return alert("Debe elegir una etapa");
//            }


//            if (Estado.value == "") {
//                return alert("Debe elegir una estado");
//            }



//           if (FechaInicio.value == null || FechaInicio.value == "") {
//                return alert("Ingrese la fecha inicio");
//            }

//            if (FechaFin.value == null || FechaFin.value == "") {
//                return alert("Ingrese la fecha final");
//            }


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

            var _ddlEtapa = document.getElementById("<%= ddlEtapa.ClientID %>");
            var _ddlTipoBloqueo = document.getElementById("<%= ddlTipoBloqueo.ClientID %>");

            ModalProgress = '<%= modalProcesando.ClientID %>';
//            if (_ddlEtapa.value == 4) {
//                alert(_ddlEtapa.value);
//                _ddlTipoBloqueo.visible = false;
//            }
//            else {
//                _ddlTipoBloqueo.enabled = false;
//            }
        }

    </script>
    <script language="javascript" type="text/javascript" src="../../../Scripts/General.js"></script>
    <script type="text/javascript" src="../../../Scripts/jsUpdateProgress.js"></script>
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>

    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="myHeader" align="center" colspan="2">
                REPORTE DE FINANCIAMIENTOS</td>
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
                                   <td class="TDRight" style="width: 20%">Fecha :&nbsp;&nbsp;</td>
                                        
                                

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
                                    &nbsp; Criterio :&nbsp;&nbsp; </td>
                               

                                <td class="TDLeft" style="width: 30%">

                                     <%--onclick="PostBackCombo()"--%>

                                    <asp:DropDownList ID="ddlEtapa" runat="server" AutoPostBack="True" 
                                        CssClass="ArialFrm" DataTextField="DES_PARAMETRO_DET" 
                                        DataValueField="COD_PARAMETRO_DET" Height="24px" onclick="Habilitar();" 
                                        Width="210px">
                                    </asp:DropDownList>

                                </td>
                                <td class="TDRight" style="width: 20%">
                                    &nbsp;&nbsp;&nbsp; Tipo Desbloqueo :&nbsp;&nbsp;
                                </td>
                                <td class="TDLeft" style="width: 30%">
                                    <asp:DropDownList ID="ddlTipoBloqueo" runat="server" 
                                        AppendDataBoundItems="True" CssClass="ArialFrm" 
                                        DataTextField="DES_PARAMETRO_DET" DataValueField="COD_PARAMETRO_DET" 
                                        Height="24px" Width="210px">
                                    </asp:DropDownList>
                                    <%--<asp:DropDownList ID="ddlEstadoFinan" runat="server" 
                                        AppendDataBoundItems="True" CssClass="ArialFrm" 
                                        DataTextField="DES_PARAMETRO_DET" DataValueField="COD_PARAMETRO_DET" Height="20px" 
                                        Width="178px">
                                    </asp:DropDownList>--%>
                                </td>
                            </tr>

                            <tr>
                                   <td class="TDRight" style="width: 20%">
                                        &nbsp; Estado :&nbsp;&nbsp; </td>

                              
                                    <td class="TDLeft" style="width: 30%">
                                        <asp:DropDownList ID="ddlEstado" runat="server" CssClass="ArialFrm" 
                                            DataTextField="DES_PARAMETRO_DET" DataValueField="COD_PARAMETRO_DET" 
                                            Height="24px" Width="210px">
                                        </asp:DropDownList>
                                </td>

                                <td class="TDRight" style="width: 20%">  Vigencia :&nbsp;&nbsp; </td>
                                
                                <td class="TDLeft" style="width: 30%">
                                 <asp:DropDownList ID="ddlEstadoFinan" runat="server" 
                                        AppendDataBoundItems="True" CssClass="ArialFrm" 
                                        DataTextField="DES_PARAMETRO_DET" DataValueField="COD_PARAMETRO_DET" Height="24px" 
                                        Width="210px">
                                    </asp:DropDownList>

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
                        <div style="overflow:auto; height:400px; Width:798px">
                                <asp:GridView ID="gvFinanciamiento" runat="server" 
                                    AutoGenerateColumns="False" CaptionAlign="Left" BorderColor="#C9DFFD" 
                                    BorderStyle="None" BorderWidth="1px" BackColor="White" AllowSorting="True"
                                    CellPadding="1" GridLines="Vertical" Width="2234px" AllowPaging="True" 
                                    Height="400px" style="margin-right: 0px">
                                    <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                                    <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                                    </RowStyle>

                                    <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                                    <PagerTemplate></PagerTemplate>
                                        <Columns>
                                               <asp:TemplateField HeaderText="Nro" AccessibleHeaderText="Nro" >
                                                    <ItemTemplate>                                
                                                    <asp:Label ID="item" runat="server" Width="20px" text="<%# container.dataitemindex + 1 %>"> </asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" Width= "10px" />
                                                 </asp:TemplateField> 
                                                  
                                           

                                               <asp:BoundField DataField="FIN_ID"    AccessibleHeaderText="SIOPTN_FIN_ID"  HeaderText="Id financiamiento" SortExpression="FIN_ID">
                                                    <ItemStyle HorizontalAlign="Center" Width= "50px"  />
                                                </asp:BoundField>
                                                
                                               <asp:BoundField DataField="CLI_ID"  AccessibleHeaderText="SIOPTN_CLI_ID" HeaderText="Id cliente" SortExpression="CLI_ID">
                                                    <ItemStyle HorizontalAlign="Center" Width= "50px" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="CLI_CUE" AccessibleHeaderText="SIOPTV_CLI_CUE" HeaderText="Cuenta">
                                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="CLI_NOM" AccessibleHeaderText="SIOPTV_CLI_NOM"  HeaderText="Cliente" SortExpression="CLI_NOM">
                                                <ItemStyle HorizontalAlign="Left" Width="100px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="CIC_ACT" AccessibleHeaderText="SIOPTV_CIC_ACT" HeaderText="Ciclo" >
                                                <ItemStyle HorizontalAlign="Left" Width="20px"/>
                                                </asp:BoundField>

                                               <%-- <asp:BoundField DataField="EST_CUE_ACT" HeaderText="Estado Cuenta">
                                                <ItemStyle HorizontalAlign="Left" Width="20px"/>
                                                </asp:BoundField>--%>


                                                   <asp:TemplateField HeaderText="Estado Cuenta" AccessibleHeaderText="SIOPTN_EST_CUE_ACT">
                                                  <ItemTemplate>
                                                    <asp:Label ID="EST_CUE_ACT" runat="server" Text='<%# Bind("EST_CUE_ACT") %>'></asp:Label>
                                                 </ItemTemplate>
                                                       <ItemStyle Width="20px" HorizontalAlign="Center" />
                                                </asp:TemplateField>


                                                <asp:BoundField DataField="FEC_ULT_MOD" HeaderText="Fecha Modificación" 
                                                   DataFormatString="{0:d}">
                                                <ItemStyle HorizontalAlign="Center" Width="20px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="MON_FIN_ACT" AccessibleHeaderText="SIOPTN_MON_FIN_ACT" HeaderText="Monto Financiado" DataFormatString="{0:F2}" >
                                                    <ItemStyle HorizontalAlign="Right" Width="100px"  />
                                                </asp:BoundField>

                                                <%--<asp:BoundField DataField="COS_FIN_ACT" HeaderText="Costo Financiado" />--%>
                                             
                                                <asp:BoundField DataField="CUO_PRO_ACT" AccessibleHeaderText="SIOPTN_CUO_PRO_ACT" HeaderText="Cuota Programada">
                                                    <ItemStyle HorizontalAlign="Center" Width="10px"/>
                                                </asp:BoundField>


                                                <asp:BoundField DataField="CUO_DES_ACT" AccessibleHeaderText="SIOPTN_CUO_DES_ACT" HeaderText="Cuotas Desbloqueo" >
                                                    <ItemStyle HorizontalAlign="Center" Width="10px"/>
                                                </asp:BoundField>


                                                <asp:BoundField DataField="VAL_CUO_ACT" AccessibleHeaderText="SIOPTN_VAL_CUO_ACT"  HeaderText="Valor Cuota" DataFormatString="{0:F2}">
                                                    <ItemStyle HorizontalAlign="Right" Width="100px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="CUO_CAN_ACT" AccessibleHeaderText= "SIOPTN_CUO_CAN_ACT" HeaderText="Cuotas Canceladas">
                                                <ItemStyle HorizontalAlign="Center" Width="10px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="DOC_REF_ACT" AccessibleHeaderText="SIOPTV_DOC_REF_ACT"  HeaderText="Doc. Referencia">
                                                <ItemStyle HorizontalAlign="Center" Width="100px"/>
                                                </asp:BoundField>
                                                

                                                <asp:BoundField DataField="NUM_CLARIFY" AccessibleHeaderText="SIOPTV_NUM_CLARIFY" HeaderText="Nro. Clarify">
                                                <ItemStyle HorizontalAlign="Center" Width="100px"/>
                                                </asp:BoundField>
                                                

                                                <asp:BoundField DataField="TIP_DES"  AccessibleHeaderText="SIOPTV_TIP_DES" HeaderText="Tipo Desbloqueo">
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>

                                            
                                                <asp:BoundField DataField="ETA" AccessibleHeaderText="SIOPTV_ETA" HeaderText="Etapa" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="EST_ETA" AccessibleHeaderText="SIOPTV_EST_ETA" HeaderText="Estado Etapa" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="EST" AccessibleHeaderText="SIOPTV_EST" HeaderText="Estado Financiamento" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>


                                                   <%-- CAMPOS AUMENTADOS  --%>
                                             <%--   <asp:BoundField DataField="SIOPTV_TIP_SER" AccessibleHeaderText="SIOPTV_TIP_SER" HeaderText="Tipo Servicio" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>


                                                <asp:BoundField DataField="SIOPTV_CIC_INI" AccessibleHeaderText="SIOPTV_CIC_INI" HeaderText="Ciclo Inicio" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="SIOPTN_EST_CUE_INI" AccessibleHeaderText="SIOPTN_EST_CUE_INI" HeaderText="Estado Cuenta" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="SIOPTN_MON_FIN_INI" AccessibleHeaderText="SIOPTN_MON_FIN_INI" HeaderText="Monto Final" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="SIOPTN_COS_FIN_INI" AccessibleHeaderText="SIOPTN_COS_FIN_INI" HeaderText="Costo financiamiento" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>


                                                 <asp:BoundField DataField="SIOPTN_CUO_PRO_INI" AccessibleHeaderText="SIOPTN_CUO_PRO_INI" HeaderText="Cuota prog. Ini." >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="SIOPTN_CUO_DES_INI" AccessibleHeaderText="SIOPTN_CUO_DES_INI" HeaderText="Cuota1" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="SIOPTN_VAL_CUO_INI" AccessibleHeaderText="SIOPTN_VAL_CUO_INI" HeaderText="Valor Cuota Inicial" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="SIOPTN_COS_FIN_ACT" AccessibleHeaderText="SIOPTN_COS_FIN_ACT" HeaderText="Costo financiamiento Act." >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="SIOPTD_FEC_REG" AccessibleHeaderText="SIOPTD_FEC_REG" HeaderText="Fecha Registro" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="SIOPTD_FEC_ENV_AJU" AccessibleHeaderText="SIOPTD_FEC_ENV_AJU" HeaderText="Fecha Envio Ajuste" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="SIOPTV_FEC_BLO" AccessibleHeaderText="SIOPTV_FEC_BLO" HeaderText="Fecha Bloqueo" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>
       

                                                <asp:BoundField DataField="SIOPTD_FEC_ENV_CUO_REA" AccessibleHeaderText="SIOPTD_FEC_ENV_CUO_REA" HeaderText="Fecha Envio Cuota Real" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>
       
                                                <asp:BoundField DataField="SIOPTV_EST_ENV_CUO" AccessibleHeaderText="SIOPTV_EST_ENV_CUO" HeaderText="Estado Envio Cuota" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>
       
                                                <asp:BoundField DataField="SIOPTV_FEC_ENV_CUO_ACT" AccessibleHeaderText="SIOPTV_FEC_ENV_CUO_ACT" HeaderText="Fecha Envio Actualizada" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="SIOPTD_FEC_ULT_MOD_PRO" AccessibleHeaderText="SIOPTD_FEC_ULT_MOD_PRO" HeaderText="Fecha Modificación" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>


                                                <asp:BoundField DataField="SIOPTD_FEC_DES" AccessibleHeaderText="SIOPTD_FEC_DES" HeaderText="Fecha Desbloqueo" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="SIOPTD_FEC_CIE" AccessibleHeaderText="SIOPTD_FEC_CIE" HeaderText="Fecha Cierre" >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>

                                                <asp:BoundField DataField="SIOPTV_OBS" AccessibleHeaderText="SIOPTV_OBS" HeaderText="Obs." >
                                                <ItemStyle HorizontalAlign="Center" Width="50px"/>
                                                </asp:BoundField>--%>
       
                                                   <%--    
                                                  SIOPTV_EST_BLO         VARCHAR2(2),
                                                  SIOPTV_EST_AJU         VARCHAR2(--%>
                                              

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
