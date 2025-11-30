<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master"
    CodeBehind="wfrmConsolidadoConciliacion.aspx.vb" Inherits="SIOP.wfrmConsolidadoConciliacion"
    EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
    TagPrefix="rjs" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="../../Scripts/General.js" type="text/javascript"></script>
    <link href="../../Styles/General.css" rel="stylesheet" type="text/css" />
    <link href="../../Styles/ReportControlConcil.css" rel="stylesheet" type="text/css" />
    <script src="../../Scripts/jquery/jquery-1.7.2.min.js" type="text/javascript"></script>
    <style type="text/css">
        .hiddenButton
        {
            display: none;
        }
        .style1
        {
            height: 23px;
        }
        .valerror[style*="absolute"]
        {
            left: 40% !important;
            top: 160px !important;
        }
        .n_class
        {
           display: none !important;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="smConsolidado" runat="server">
    </asp:ScriptManager>
    <div class="container-4">
        <div class="myHeader" style="text-align: center;">
            REPORTE DE CONSOLIDADO DE CONCILIACIÓN</div>
        <div class="separar">
        </div>
        <fieldset>
            <legend>Reporte de Consolidado de Conciliación</legend>
            <table style="height: 100%; width: 100%;">
                <tr>
                    <td style="width: 15%;"></td>
                    <td class="textoControl estiloTexto" style="width: 20%;">Fecha de Proceso:</td>
                    <td class="controlTXT">
                        <asp:TextBox ID="txtFechaPago" runat="server" ClientIDMode="Static" Width="115px"
                            Font-Size="10px" onchange="f_cambioFecha();return false;" TabIndex="1"></asp:TextBox>
                        <asp:Button ID="btnBuscarXFecha" runat="server" ClientIDMode="Static" CssClass="hiddenButton" />
                        <rjs:PopCalendar ID="PopCalendarConciliacion_TabConsulta" runat="server" Control="txtFechaPago"
                            Move="True" Separator="/" Shadow="True" ControlFocusOnError="True" ShowErrorMessage="False"
                            ToolTip="Seleccionar Fecha de Pago" />
                        <asp:MaskedEditExtender ID="MaskedEditExtenderFecha" runat="server" TargetControlID="txtFechaPago"
                            Mask="99/99/9999" MaskType="Date" Enabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder=""
                            CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder=""
                            CultureTimePlaceholder="">
                        </asp:MaskedEditExtender>
                    </td>
                    <td colspan="3" style="text-align:left;">
                        
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td class="textoControl estiloTexto" style="width: 20%;">Lote:</td>
                    <td class="controlTXT-corto">
                        <asp:UpdatePanel ID="updLote" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlLote_v1" runat="server" ClientIDMode="Static" Width="100%"
                                    TabIndex="2" Font-Size="10px" AutoPostBack="true" Enabled="false" onchange="javascript:OcultarPopupProgress();" />

                            </ContentTemplate>
                            <Triggers>
								<asp:AsyncPostBackTrigger ControlID="btnBuscarXFecha" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="ddlLote_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlTipoProceso_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="btnBuscar_v1" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnLimpiar_v1" EventName="Click" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td style="width: 15%;"></td>
                    <td class="textoControl estiloTexto" style="width: 20%;">Plataforma:</td>
                    <td class="controlTXT">
                        <asp:UpdatePanel ID="updPlataforma" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlPlataforma" runat="server" ClientIDMode="Static" Width="100%" 
                                    TabIndex="4" Font-Size="10px" AutoPostBack="false">
                                </asp:DropDownList>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlLote_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlTipoProceso_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="btnBuscar_v1" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnLimpiar_v1" EventName="Click" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td style="width: 15%;"></td>
                    <td class="textoControl estiloTexto" style="width: 20%;">
                        Tipo Proceso:
                    </td>
                    <td class="controlTXT">
                        <asp:UpdatePanel ID="upTipoProceso" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlTipoProceso_v1" runat="server" ClientIDMode="Static" Width="100%"
                                    TabIndex="3" Font-Size="10px" AutoPostBack="true" Enabled="false" />

                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlLote_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlTipoProceso_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="btnBuscar_v1" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnLimpiar_v1" EventName="Click" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td class="textoControl estiloTexto" style="width: 20%;">
                        Origen de Recaudación:
                    </td>
                    <td class="controlTXT">
                        <asp:UpdatePanel ID="updEntidad" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlEntidad_v1" runat="server" ClientIDMode="Static" Width="100%"
                                    TabIndex="4" Font-Size="10px" AutoPostBack="true" Enabled="false" />
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlLote_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlTipoProceso_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="btnBuscar_v1" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnLimpiar_v1" EventName="Click" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td style="width: 15%;">
                    </td>
                    <td class="textoControl estiloTexto" style="width: 20%;">
                        Tipo Pago:
                    </td>
                    <td class="controlTXT">
                        <asp:UpdatePanel ID="updTipoPago" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlTipoPago_v1" runat="server" ClientIDMode="Static" Width="100%"
                                    TabIndex="5" Font-Size="10px" Enabled="false"  />
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlEntidad_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlLote_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlTipoProceso_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="btnBuscar_v1" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnLimpiar_v1" EventName="Click" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td style="width: 15%;">
                    </td>
                    <td class="textoControl estiloTexto" style="width: 20%;">
                        Moneda:
                    </td>
                    <td class="controlTXT-corto">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                        <asp:DropDownList ID="ddlMoneda_v1" runat="server" ClientIDMode="Static" Width="100%"
                            TabIndex="6" Font-Size="10px" />
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlLote_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlTipoProceso_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="btnBuscar_v1" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnLimpiar_v1" EventName="Click" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td colspan="6" class="style1">
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td colspan="2" style="text-align: center;">
                        <asp:Button ID="btnBuscar_v1" runat="server" class="Boton" Height="23px"
                            Text="Consultar" Width="110px" TabIndex="7" 
                            OnClientClick="javascript:EjecutarPopupProgress();" ValidationGroup="v1"/>
                        &nbsp;
						<asp:Button ID="btnLimpiar_v1" runat="server" class="Boton" Height="23px" Text="Limpiar"
                            Width="110px" TabIndex="9" />
                        &nbsp;
                        <asp:Button ID="btnExportar_v1" runat="server" class="Boton" Height="23px" Text="Exportar"
                            Width="110px" TabIndex="10"  />
                        &nbsp;
                        <button type="button" class="Boton" onclick="javascript:FN_ReporteConciliacionPagos()" tabindex="2" style="width:170px; height:23px;" >Consolidado Fecha Pago</button>
                    </td>
                    <td>
                        <div id="divBtnHojas" style="display: none;">
                            <asp:Button ID="btnHojasTrabajo" runat="server" class="Boton" Height="23px" ValidationGroup="v2" Text="Hoja de Trabajo" Width="110px" TabIndex="20"  />
                        </div>
                    </td>
                    <td>
                    </td>
                    <td style="width: 15%;">
                    </td>
                </tr>
                <tr>
                    <td colspan="6" class="style1">
                    </td>
                </tr>
                <tr>
                    <td style="width: 15%;">
                    </td>
                    <td colspan="4">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div id="divGrillaConsolidado" style="display: none;">
                                    <asp:GridView ID="gvReporteConsolidado" runat="server" ClientIDMode="Static" AutoGenerateColumns="False"
                                        BackColor="White" BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px"
                                        CaptionAlign="Left" CellPadding="1" GridLines="Vertical" Width="100%" AllowSorting="True"
                                        TabIndex="12" DataKeyNames="pCodOacEntidad,pDescripcionEntidad,pIdTipoPago,
                                            pDescripcionTipoPago,pDescripcionPlataforma,pCodOacMoneda,pNomCortoMoneda,
                                            pTotalRecaudacion,PCntRecaudacion,pTotalPlataformas,PCntPlataforma,pDiferencia,pConfirmacion,pIdLote,pFechaProceso">
                                        <AlternatingRowStyle BackColor="#E2F0FE" />
                                        <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                        <HeaderStyle CssClass="MyDataGridHeader" />
                                        <Columns>
                                            <asp:BoundField HeaderText="Origen Recaudación" DataField="pDescripcionEntidad">
                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="150px" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="TipoPago" DataField="pDescripcionTipoPago">
                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="150px" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Plataforma" DataField="pDescripcionPlataforma">
                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="100px" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Moneda" DataField="pNomCortoMoneda">
                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Total Recaudación" DataField="pTotalRecaudacion">
                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Cantidad Recaudación" DataField="PCntRecaudacion">
                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Total Plataforma" DataField="pTotalPlataformas">
                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Cantidad Plataforma" DataField="PCntPlataforma">
                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Diferencia" DataField="pDiferencia">
                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="80px" />
                                            </asp:BoundField>
                                            <asp:TemplateField HeaderText="Recaudación">
                                                <ItemTemplate>
                                                    <asp:Button ID="btnConfirmar_v1"  runat="server" class="Boton" Height="23px" Text="Confirmar"
                                                        Width="100%" TabIndex="2" OnClick="btnConfirmar_v1_Click"/>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            </asp:TemplateField>
                                        </Columns>
                                        <EmptyDataTemplate>
                                            <em>No existe información a mostrar.</em>
                                        </EmptyDataTemplate>
                                        <PagerStyle CssClass="pagerStyle" />
                                        <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                    </asp:GridView>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnBuscar_v1" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnLimpiar_v1" EventName="Click" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                    <td style="width: 15%;">
                    </td>
                </tr>
            </table>



       <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>

            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                            ErrorMessage="Ingrese Fecha de Proceso"
                            ControlToValidate="txtFechaPago" 
                            SetFocusOnError="True" 
                            ValidationGroup="v1"
                            Font-Bold="True" 
                            ForeColor="White"
                            Width="180px" 
                            Font-Size="10px" 
                            TabIndex="9" />

            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                ErrorMessage="Seleccione Lote"
                ControlToValidate="ddlLote_v1" 
                SetFocusOnError="True" 
                ValidationGroup="v1" 
                Font-Bold="True"
                ForeColor="White" 
                Width="180px" 
                Font-Size="10px" 
                TabIndex="10" 
                Display="Dynamic" />

          

         <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="server" TargetControlID="RequiredFieldValidator1"
            CssClass="ajax__validatorcallout"  HighlightCssClass="highlight" WarningIconImageUrl="~/images/warning.ico" />

         <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender2" runat="server" TargetControlID="RequiredFieldValidator2"
          CssClass="ajax__validatorcallout" HighlightCssClass="highlight" WarningIconImageUrl="~/images/warning.ico" />


        </ContentTemplate>
    </asp:UpdatePanel>


        </fieldset>

        <asp:Panel ID="pnlProcesando" runat="server" CssClass="modalPopup">
            <asp:UpdateProgress ID="updateProcesando" DisplayAfter="0" runat="server">
                <ProgressTemplate>
                    <div style="position: relative; text-align: center; width: 120px; height: 50px;">
                        <br />
                        <img alt="Procesando" src="../../images/loading.gif" style="vertical-align: middle;
                            line-height: 30px;">&nbsp;&nbsp; Procesando ...</img>
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>
        </asp:Panel>
        <asp:ModalPopupExtender ID="ModalProgress" runat="server" TargetControlID="pnlProcesando"
            BackgroundCssClass="modalBackground" PopupControlID="pnlProcesando" />
    </div>

        <asp:HiddenField ID="hdbtnBuscar" runat="server" Value="0" />

        <script type="text/javascript">

            var P_EXPORTAR = 0;
            var P_FECHA = ''
            var P_LOTE = ''
            var P_TIPOPROCESO = '';
            var P_ORIGEN = ''
            var P_TIPO = ''
            var P_MONEDA = ''

            function FN_ReporteConciliacionPagos() {
                window.location.href = 'wfrmConsolidadoPagos.aspx';
            }

            function cambioColorFecha() {
                $('#txtFechaPago').css({ 'background-color': 'white' });
                $('#ddlTipoProceso_v1').css({ 'background-color': 'white' });
            }

            $(document).ready(function () {
                initializeEvent();
                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(initializeEvent);

                $('#MainContent_btnExportar_v1').click(function (e) {
                    if (!ValidaGrilla()) {
                        return false;
                    }
                    if (P_EXPORTAR == 1) {
                        var msg = 'Los criterios de búsqueda han sido modificados, por favor presionar Consultar.';
                        alert(msg);
                        e.preventDefault();
                        return false;
                    } else {
                        var oP_FECHA = String($('#txtFechaPago').val()).trim().toUpperCase();
                        var oP_LOTE = String($('#ddlLote_v1').val()).trim().toUpperCase();
                        var oP_ORIGEN = String($('#ddlEntidad_v1').val()).trim().toUpperCase();
                        var oP_TIPO = String($('#ddlTipoPago_v1').val()).trim().toUpperCase();
                        var oP_MONEDA = String($('#ddlMoneda_v1').val()).trim().toUpperCase();
                        var oP_TIPOPROCESO = String($('#ddlTipoProceso_v1').val()).trim().toUpperCase();

                        if (oP_FECHA == P_FECHA) {
                            if (oP_LOTE == P_LOTE) {
                                if (oP_ORIGEN == P_ORIGEN) {
                                    if (oP_TIPO == P_TIPO) {
                                        if (oP_MONEDA == P_MONEDA) {
                                            if (oP_TIPOPROCESO == P_TIPOPROCESO) {
                                                return true;
                                            } else {
                                                msg = 'Los criterios de búsqueda han sido modificados, por favor presionar Buscar.';
                                                alert(msg);
                                                return false;
                                            }
                                        } else {
                                            msg = 'Los criterios de búsqueda han sido modificados, por favor presionar Buscar.';
                                            alert(msg);
                                            return false;
                                        }
                                    } else {
                                        msg = 'Los criterios de búsqueda han sido modificados, por favor presionar Buscar.';
                                        alert(msg);
                                        return false;
                                    }
                                } else {
                                    msg = 'Los criterios de búsqueda han sido modificados, por favor presionar Buscar.';
                                    alert(msg);
                                    return false;
                                }
                            } else {
                                msg = 'Los criterios de búsqueda han sido modificados, por favor presionar Buscar.';
                                alert(msg);
                                return false;
                            }
                        } else {
                            msg = 'Los criterios de búsqueda han sido modificados, por favor presionar Buscar.';
                            alert(msg);
                            return false;
                        }
                    }
                });

                $('#MainContent_btnHojasTrabajo').click(function () {
                    EjecutarPopupProgress();
                    var msg = '';
                    if ($('#txtFechaPago').val() == '' ||
                        $('#txtFechaPago').val() == undefined ||
                        $('#txtFechaPago').val() == NaN ||
                        $('#txtFechaPago').val() == null) {
                        msg = 'Debe seleccionar la fecha'
                        alert(msg);
                        $('#txtFechaPago').focus();
                        return false;
                    }
                    else if ($('#ddlLote_v1').val() == '' ||
                        $('#ddlLote_v1').val() == undefined ||
                        $('#ddlLote_v1').val() == NaN ||
                        $('#ddlLote_v1').val() == null) {
                        msg = 'Debe seleccionar el lote'
                        alert(msg);
                        $('#ddlLote_v1').focus();
                        return false;
                    } 

                    if (P_EXPORTAR == 1) {
                        msg = 'Los criterios de búsqueda han sido modificados, por favor presionar Buscar.';
                        alert(msg);
                        return false;
                    } else {
                        var oP_FECHA = String($('#txtFechaPago').val()).trim().toUpperCase();
                        var oP_LOTE = String($('#ddlLote_v1').val()).trim().toUpperCase();
                        var oP_ORIGEN = String($('#ddlEntidad_v1').val()).trim().toUpperCase();
                        var oP_TIPO = String($('#ddlTipoPago_v1').val()).trim().toUpperCase();
                        var oP_MONEDA = String($('#ddlMoneda_v1').val()).trim().toUpperCase();
                        var oP_TIPOPROCESO = String($('#ddlTipoProceso_v1').val()).trim().toUpperCase();

                        if (oP_FECHA == P_FECHA) {
                            if (oP_LOTE == P_LOTE) {
                                if (oP_ORIGEN == P_ORIGEN) {
                                    if (oP_TIPO == P_TIPO) {
                                        if (oP_MONEDA == P_MONEDA) {
                                            if (oP_TIPOPROCESO == P_TIPOPROCESO) {
                                                return true;
                                            } else {
                                                msg = 'Los criterios de búsqueda han sido modificados, por favor presionar Buscar.';
                                                alert(msg);
                                                return false;
                                            }
                                        } else {
                                            msg = 'Los criterios de búsqueda han sido modificados, por favor presionar Buscar.';
                                            alert(msg);
                                            return false;
                                        }
                                    } else {
                                        msg = 'Los criterios de búsqueda han sido modificados, por favor presionar Buscar.';
                                        alert(msg);
                                        return false;
                                    }
                                } else {
                                    msg = 'Los criterios de búsqueda han sido modificados, por favor presionar Buscar.';
                                    alert(msg);
                                    return false;
                                }
                            } else {
                                msg = 'Los criterios de búsqueda han sido modificados, por favor presionar Buscar.';
                                alert(msg);
                                return false;
                            }
                        } else {
                            msg = 'Los criterios de búsqueda han sido modificados, por favor presionar Buscar.';
                            alert(msg);
                            return false;
                        }
                    }

                });
            });

            function initializeEvent() {
                $('#txtFechaPago').keyup(function () {
                    var value = $(this).val().trim().toUpperCase();
                    if (P_FECHA == value) {
                        P_EXPORTAR = 0;
                    } else {
                        P_EXPORTAR = 1;
                    }
                });
                $('#ddlLote_v1').change(function () {
                    try {
                        var value = $(this).val().trim().toUpperCase();
                        if (P_LOTE == value) {
                            P_EXPORTAR = 0;
                        } else {
                            P_EXPORTAR = 1;
                        }

                    } catch (e) {
                        alert(e);
                    }
                });
                $('#ddlTipoProceso_v1').change(function () {
                    var value = $(this).val().trim().toUpperCase();
                    if (P_TIPOPROCESO == value) {
                        P_EXPORTAR = 0;
                    } else {
                        P_EXPORTAR = 1;
                    }
                });
                $('#ddlEntidad_v1').change(function () {
                    var value = $(this).val().trim().toUpperCase();
                    if (P_ORIGEN == value) {
                        P_EXPORTAR = 0;
                    } else {
                        P_EXPORTAR = 1;
                    }
                });
                $('#ddlTipoPago_v1').change(function () {
                    var value = $(this).val().trim().toUpperCase();
                    if (P_TIPO == value) {
                        P_EXPORTAR = 0;
                    } else {
                        P_EXPORTAR = 1;
                    }
                });
                $('#ddlMoneda_v1').change(function () {
                    var value = $(this).val().trim().toUpperCase();
                    if (P_MONEDA == value) {
                        P_EXPORTAR = 0;
                    } else {
                        P_EXPORTAR = 1;
                    }
                });
   
                $('#MainContent_btnBuscar_v1').click(function () {
                    P_FECHA = String($('#txtFechaPago').val()).trim().toUpperCase();
                    P_LOTE = String($('#ddlLote_v1').val()).trim().toUpperCase();
                    P_ORIGEN = String($('#ddlEntidad_v1').val()).trim().toUpperCase();
                    P_TIPO = String($('#ddlTipoPago_v1').val()).trim().toUpperCase();
                    P_MONEDA = String($('#ddlMoneda_v1').val()).trim().toUpperCase();
                    P_TIPOPROCESO = String($('#ddlTipoProceso_v1').val()).trim().toUpperCase();
                    P_EXPORTAR = 0;

                    if (P_FECHA == '') {
                        $('#txtFechaPago').css({ 'background-color': 'red' });
                        $('#MainContent_ValidatorCalloutExtender1_popupTable').css({ 'VISIBILITY': 'visible' });
                    }

                    var LOTE_NULL = 0;
                    if (String(P_LOTE).toUpperCase() == 'NULL') {
                        $('#ddlLote_v1').removeAttr('disabled');
                        P_LOTE = '';
                        LOTE_NULL = 1;
                    }
                    if (P_LOTE == '') {
                        $('#ddlLote_v1').css({ 'background-color': 'red' });
                        if (P_FECHA != '')
                            $('#MainContent_ValidatorCalloutExtender2_popupTable').css({ 'VISIBILITY': 'visible' });
                        if (LOTE_NULL == 1)
                            $('#ddlLote_v1').attr("disabled", "disabled");
                    }
                });

                $('#MainContent_btnLimpiar_v1').click(function () {
                    f_limpiar();
                    var P_LIMPIAR = $('#MainContent_hdbtnBuscar').val();
                    if (P_LIMPIAR == '0') {
                        $('#txtFechaPago').css({ 'background-color': 'white' });
                        $('#ddlLote_v1').css({ 'background-color': 'white' });
                        $('#ddlMoneda_v1').css({ 'background-color': 'white' });
                        $('#ddlTipoProceso_v1').css({ 'background-color': 'white' });
                        $('#MainContent_ValidatorCalloutExtender1_popupTable').css({ 'VISIBILITY': 'hidden' });
                        $('#MainContent_ValidatorCalloutExtender2_popupTable').css({ 'VISIBILITY': 'hidden' });
                        $('#MainContent_ValidatorCalloutExtender3_popupTable').css({ 'VISIBILITY': 'hidden' });
                        $('#MainContent_ValidatorCalloutExtender4_popupTable').css({ 'VISIBILITY': 'hidden' });
                        return false;
                    }
                });

            }


            var ModalProgress = '<%=ModalProgress.ClientID %>';

            function f_cambioFecha() {
                if ($("#txtFechaPago").val().length == 10) {
                    Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginReq);
                    $("#btnBuscarXFecha").click();
                    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endReq);
                }
                $("#<%=ddlTipoProceso_v1.ClientID %>").html("");
                $("#<%=ddlTipoProceso_v1.ClientID %>").attr("disabled", "disabled");
                $("#<%=ddlEntidad_v1.ClientID %>").html("");
                $("#<%=ddlEntidad_v1.ClientID %>").attr("disabled", "disabled");
                $("#<%=ddlTipoPago_v1.ClientID %>").html("");
                $("#<%=ddlTipoPago_v1.ClientID %>").attr("disabled", "disabled");
                $("#<%=ddlMoneda_v1.ClientID %>").val("");
            }

            function EjecutarPopupProgress() {
                Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginReq);
                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endReq);
            }

            function OcultarPopupProgress() {
                Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(endReq);
            }

            function beginReq(sender, args) {
                // mostrar popup de progreso
                $find(ModalProgress).show();
            }

            function endReq(sender, args) {
                // ocultar popup de progreso
                $find(ModalProgress).hide();
            }

            function f_limpiar() {
                $("#<%=txtFechaPago.ClientID %>").val("");
                $("#<%=ddlLote_v1.ClientID %>").html("");
                $("#<%=ddlTipoProceso_v1.ClientID %>").html("");
                $("#<%=ddlTipoProceso_v1.ClientID %>").attr("disabled", "disabled");
                $("#<%=ddlLote_v1.ClientID %>").attr("disabled", "disabled");
                $("#<%=ddlEntidad_v1.ClientID %>").html("");
                $("#<%=ddlEntidad_v1.ClientID %>").attr("disabled", "disabled");
                $("#<%=ddlTipoPago_v1.ClientID %>").html("");
                $("#<%=ddlTipoPago_v1.ClientID %>").attr("disabled", "disabled");
                $("#<%=ddlMoneda_v1.ClientID %>").val("");
                $("#<%=ddlPlataforma.ClientID %>").val("0");
                document.getElementById("divGrillaConsolidado").style.display = "none";
                document.getElementById("divBtnHojas").style.display = "none";
            }

            function ValidaGrilla() {

                var filas;
                var cantidad;
                cantidad = 0;
                filas = document.getElementById("<%=gvReporteConsolidado.ClientID %>")

                if (filas == null) {
                    alert("No existe información para exportar.");
                    return false;
                }

                cantidad = filas.rows.length;

                if (cantidad < 2) {
                    alert("No existe información para exportar.");
                    return false;
                }

                return true;
            }

            function MostrarBtnHojas() {
                var divHojas = document.getElementById("divBtnHojas")
                var filas;
                var cantidad;
                cantidad = 0;
                filas = document.getElementById("<%=gvReporteConsolidado.ClientID %>")
                document.getElementById("divGrillaConsolidado").style.display = "block";

                if (filas != null) {
                    cantidad = filas.rows.length;
                    if (cantidad > 1) {
                        divHojas.style.display = "block";

                    } else {
                        divHojas.style.display = "none";

                    }
                }
            }

            function BotonConfirmar(objBoton) {
                alert("Confirmación de Conciliación Existosa.");
                document.getElementsByName(objBoton.name)[0].setAttribute("disabled", "disabled");
            }

    </script>

</asp:Content>
