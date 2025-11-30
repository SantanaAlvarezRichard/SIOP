<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="wfrmReporteIngresoAnulacion.aspx.vb" Inherits="SIOP.wfrmReporteIngresoAnulacion" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl" TagPrefix="rjs" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag"  %>
<%@ Import Namespace="Claro.SIOP.Entidades" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="../../Scripts/General.js" type="text/javascript"></script>
    <link href="../../Styles/General.css" rel="stylesheet" type="text/css" />
    <link href="../../Styles/Reproc.css" rel="stylesheet" type="text/css" />
    <link href="../../Styles/ReportControlConcil.css" rel="stylesheet" type="text/css" />
    <script src="../../Scripts/jquery/jquery-1.7.2.min.js" type="text/javascript"></script>

    <style type="text/css">
        .hiddenButton
        {
            display:none;
        }
        .style1
        {
            height: 23px;
        }
		#MainContent_btnProcesar_v1
        {
            border: 1px solid #95b7f3 !important;
            font-weight: bold !important;
            font-size: 10px !important;
            color: #003399 !important;
            font-family: Verdana !important;
            background-color: #e9f2fe !important;
            text-align: center !important;
            TEXT-DECORATION: none !important;
            BACKGROUND-REPEAT: repeat-x !important;
            BACKGROUND-IMAGE: url(../../images/toolgrad.gif) !important;           
        }
    </style>

    <script type="text/javascript">

        var ModalProgress = '<%=ModalProgress.ClientID %>';

        var P_EXPORTAR = 0;
        var P_OPERACION = '';
        var P_TIPOPROCESO = '';
        var P_FECHA = '';
        var P_LOTE = '';
        var P_ENTIDAD = '';
        var P_TIPOPAGO = '';

        $(document).ready(function () {
            initializeEvent();
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(initializeEvent);
        });

        function initializeEvent() {

            $("[id*=chkSelectAll]").live("click", function () {
                var chkHeader = $(this);
                var grid = $(this).closest("table");
                $("input[type=checkbox]", grid).each(function () {
                    if (chkHeader.is(":checked")) {
                        $(this).attr("checked", "checked");
                        $("td", $(this).closest("tr")).addClass("selected");
                        $('#MainContent_btnProcesar_v1').disabled = false;
                    } else {
                        $(this).removeAttr("checked");
                        $("td", $(this).closest("tr")).removeClass("selected");
                        $('#MainContent_btnProcesar_v1').disabled = true;
                    }
                });
            });

            $("[id*=chkSelect]").live("click", function () {
                var chkHeader = $(this);
                //                alert('seleccionado');
                var cont = 0;

                var grid = $(this).closest("table");
                $("input[type=checkbox]", grid).each(function () {
                    if ($(this).is(":checked")) {
                        cont = cont + 1;
                    }
                });

                if (cont > 0) {
                    $('#MainContent_btnProcesar_v1').prop('disabled', false);
                } else {
                    $('#MainContent_btnProcesar_v1').prop('disabled', true);
                }

            });

            $('#MainContent_txtFechaPago').change(function () {
                var value = $(this).val().trim().toUpperCase();
                if (P_FECHA == value) {
                    P_EXPORTAR = 0;
                } else {
                    P_EXPORTAR = 1;
                }
       
                $('#MainContent_btnProcesar_v1').prop('disabled', true);
            });
            $('#MainContent_ddlOperacion_v1').change(function () {
                var value = $(this).val().trim().toUpperCase();
                if (P_OPERACION == value) {
                    P_EXPORTAR = 0;
                } else {
                    P_EXPORTAR = 1;
                }
              
                $('#MainContent_btnProcesar_v1').prop('disabled', true);
            });
            $('#MainContent_ddlLote_v1').change(function () {
                var value = $(this).val().trim().toUpperCase();
                if (P_LOTE == value) {
                    P_EXPORTAR = 0;
                } else {
                    P_EXPORTAR = 1;
                }
               
                $('#MainContent_btnProcesar_v1').prop('disabled', true);
            });
            $('#MainContent_ddlTipoProceso_v1').change(function () {
                var value = $(this).val().trim().toUpperCase();
                if (P_TIPOPROCESO == value) {
                    P_EXPORTAR = 0;
                } else {
                    P_EXPORTAR = 1;
                }
                
                $('#MainContent_btnProcesar_v1').prop('disabled', true);
            });
            $('#MainContent_ddlEntidad_v1').change(function () {
                var value = $(this).val().trim().toUpperCase();
                if (P_ENTIDAD == value) {
                    P_EXPORTAR = 0;
                } else {
                    P_EXPORTAR = 1;
                }
                
                $('#MainContent_btnProcesar_v1').prop('disabled', true);
            });
            $('#MainContent_ddlTipoPago_v1').change(function () {
                var value = $(this).val().trim().toUpperCase();
                if (P_TIPOPAGO == value) {
                    P_EXPORTAR = 0;
                } else {
                    P_EXPORTAR = 1;
                }
                
                $('#MainContent_btnProcesar_v1').prop('disabled', true);
            });

            $('#MainContent_btnGenerar_v1').click(function () {

                P_OPERACION = String($('#MainContent_ddlOperacion_v1').val()).trim().toUpperCase();
                P_FECHA = String($('#MainContent_txtFechaPago').val()).trim().toUpperCase();
                P_LOTE = String($('#MainContent_ddlLote_v1').val()).trim().toUpperCase();
                P_ENTIDAD = String($('#MainContent_ddlEntidad_v1').val()).trim().toUpperCase();
                P_TIPOPAGO = String($('#MainContent_ddlTipoPago_v1').val()).trim().toUpperCase();
                P_TIPOPROCESO = String($('#MainContent_ddlTipoProceso_v1').val()).trim().toUpperCase();
                P_EXPORTAR = 0;
                $('#MainContent_btnProcesar_v1').prop('disabled', true);

            });

        }

        function validaExportar() {
            if (!ValidaGrilla()) {
                return false;
            }
            if (P_EXPORTAR == 1) {
                var msg = 'Los criterios de búsqueda han sido modificados, por favor presionar Buscar.';
                alert(msg);
                return false;
            }
            return true;
        }

        function f_cambioFecha() {
            if ($("#<%=txtFechaPago.ClientID %>").val().length == 10) {
                Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginReq);
                $("#<%=btnBuscarXFecha.ClientID %>").click();
                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endReq);
            }
            $("#<%=ddlTipoProceso_v1.ClientID %>").html("");
            $("#<%=ddlTipoProceso_v1.ClientID %>").attr("disabled", "disabled");
            $("#<%=ddlEntidad_v1.ClientID %>").html("");
            $("#<%=ddlEntidad_v1.ClientID %>").attr("disabled", "disabled");
            $("#<%=ddlTipoPago_v1.ClientID %>").html("");
            $("#<%=ddlTipoPago_v1.ClientID %>").attr("disabled", "disabled");
            $("#<%=gvReporteIngreAnul.ClientID %>").html("");
            $("#<%=btnProcesar_v1 %>").attr("disabled", "disabled");
        }

        function f_limpiarDatos() {
            var ddlOperacion = document.getElementById('<%=ddlOperacion_v1.ClientID %>');
            if (ddlOperacion.value == "") {
                $("#<%=ddlTipoProceso_v1.ClientID %>").html("");
                $("#<%=ddlTipoProceso_v1.ClientID %>").attr("disabled", "disabled");
                $("#<%=ddlLote_v1.ClientID %>").html("");
                $("#<%=ddlLote_v1.ClientID %>").attr("disabled", "disabled");
                $("#<%=ddlEntidad_v1.ClientID %>").html("");
                $("#<%=ddlEntidad_v1.ClientID %>").attr("disabled", "disabled");
                $("#<%=ddlTipoPago_v1.ClientID %>").html("");
                $("#<%=ddlTipoPago_v1.ClientID %>").attr("disabled", "disabled");
                $("#<%=gvReporteIngreAnul.ClientID %>").html("");
            }
            else {
                $("#<%=ddlTipoProceso_v1.ClientID %>").html("");
                $("#<%=ddlTipoProceso_v1.ClientID %>").attr("disabled", "disabled");
                $("#<%=ddlLote_v1.ClientID %>").html("");
                $("#<%=ddlEntidad_v1.ClientID %>").html("");
                $("#<%=ddlEntidad_v1.ClientID %>").attr("disabled", "disabled");
                $("#<%=ddlTipoPago_v1.ClientID %>").html("");
                $("#<%=ddlTipoPago_v1.ClientID %>").attr("disabled", "disabled");
                $("#<%=gvReporteIngreAnul.ClientID %>").html("");
                if ($("#<%=txtFechaPago.ClientID %>").val().length == 10) {
                    f_cambioFecha();
                }
            }
            $("#<%=btnProcesar_v1 %>").attr("disabled", "disabled");
        }

        function f_limpiar() {
            $("#<%=txtFechaPago.ClientID %>").text = "";
            $("#<%=ddlLote_v1.ClientID %>").html("");
            $("#<%=ddlLote_v1.ClientID %>").attr("disabled", "disabled");
            $("#<%=ddlTipoProceso_v1.ClientID %>").html("");
            $("#<%=ddlTipoProceso_v1.ClientID %>").attr("disabled", "disabled");
            $("#<%=ddlEntidad_v1.ClientID %>").html("");
            $("#<%=ddlEntidad_v1.ClientID %>").attr("disabled", "disabled");
            $("#<%=ddlTipoPago_v1.ClientID %>").html("");
            $("#<%=ddlTipoPago_v1.ClientID %>").attr("disabled", "disabled");
            $("#<%=gvReporteIngreAnul.ClientID %>").html("");

            var txtFecha = document.getElementById('<%=txtFechaPago.ClientID %>');
            var ddlOperacion = document.getElementById('<%=ddlOperacion_v1.ClientID %>');
            txtFecha.value = "";
            ddlOperacion.value = "";

            $("#<%=btnProcesar_v1 %>").attr("disabled", "disabled");
        }

        function f_ValidaSeleccion() {
            var ddlOperacion = document.getElementById('<%=ddlOperacion_v1.ClientID %>');
            var txtFechaPago = document.getElementById('<%=txtFechaPago.ClientID %>');
            var ddlLote = document.getElementById('<%=ddlLote_v1.ClientID %>');
            var ddlTipoProceso = document.getElementById('<%=ddlTipoProceso_v1.ClientID %>');
            var ddlEntidad = document.getElementById('<%=ddlEntidad_v1.ClientID %>');
            var ddlTipoPago = document.getElementById('<%=ddlTipoPago_v1.ClientID %>');

            if (ddlOperacion.value == "") {
                alert("Seleccione Operación.");
                return false;
            }

            if (txtFechaPago.value == "") {
                alert("Ingrese Fecha de Pago.");
                return false;
            }

            if (ddlLote.value == "") {
                alert("Seleccione un Lote válido.");
                return false;
            }

            if (ddlTipoProceso.value == "") {
                alert("Seleccione un Tipo de proceso válido.");
                return false;
            }

            if (ddlEntidad.value == "") {
                alert("Seleccione Entidad.");
                return false;
            }

            if (ddlTipoPago.value == "") {
                alert("Seleccione Tipo Pago.");
                return false;
            }

            return true;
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

        function ValidaGrilla() {

            var filas;
            var cantidad;
            cantidad = 0;
            filas = document.getElementById('<%=gvReporteIngreAnul.ClientID %>')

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

        function mensaje() {
            var boton = document.getElementById('<%=btnTrigger.ClientID %>');
            boton.click();
        }
        // nueva funcion MAQUINO
        function ValidaLogin(v_opcion) {

            var P_OPERACION = String($('#MainContent_ddlOperacion_v1').val()).trim().toUpperCase();
            var gConstKeyProcesoExtorno = '<%=ConfigurationManager.AppSettings("gConstKeyProcesoExtorno").ToString()%>';

            if (P_OPERACION == gConstKeyProcesoExtorno) {
                var opcion = v_opcion;
                var pag = '1';
                
                var url = '../../Soporte/SIOP_Validar.aspx?pag=';
                alert("No tiene autorización para realizar esta operación.");
                url = url + pag + '&opcion=' + opcion
                window.showModalDialog(url, '', 'dialogWidth:282px;dialogHeight:130px;Menubar=no;Status=no;Titlebar=no;Toolbar=no;Location=no');
                return
            } else {
                return false
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="smIngreAnul" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    <div class="container-4">
        <div class="myHeader" style="text-align:center;">REPORTE DE INGRESOS Y ANULACIONES</div>
        <div class="separar"></div>
        <fieldset>
            <legend>Reporte de Ingresos y anulaciones</legend>
            <table style="height:100%;width:100%;">
                <tr>
                    <td colspan="7"></td>
                </tr>
                <tr>
                    <td></td>
                    <td class="textoControl estiloTexto" style="width: 15%;">
                        Operación:
                    </td>
                    <td class="controlTXT-corto">
                        <asp:UpdatePanel ID="updOperacion" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlOperacion_v1" runat="server" Width="100%" TabIndex="9" Font-Size="10px"
                                    onchange="javascript:f_limpiarDatos();" />
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnLimpiar_v1" EventName="Click" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                    <td></td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td style="width: 15%;"></td>
                    <td class="textoControl estiloTexto" style="width: 15%;">
                        Fecha de Proceso:
                    </td>
                    <td class="controlTXT">
                        <asp:TextBox ID="txtFechaPago" runat="server" Width="115px" Font-Size="10px" onchange="javascript:f_cambioFecha();" ></asp:TextBox>
                        <asp:Button ID="btnBuscarXFecha" runat="server" ValidationGroup="v1" CssClass="hiddenButton" />
                        <rjs:PopCalendar ID="PopCalendarConciliacion_TabConsulta" runat="server" ClientIDMode="Static"
                            Control="txtFechaPago" Move="False" Separator="/" Shadow="True" ControlFocusOnError="True"
                            ShowErrorMessage="False" ToolTip="Seleccionar Fecha de Pago" />
                        <asp:MaskedEditExtender ID="MaskedEditExtenderFecha" runat="server" TargetControlID="txtFechaPago"
                            Mask="99/99/9999" MaskType="Date" Enabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder=""
                            CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder=""
                            CultureTimePlaceholder="">
                        </asp:MaskedEditExtender>
                    </td>
                    <td></td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td></td>
                    <td class="textoControl estiloTexto" style="width: 15%;">
                        Lote:
                    </td>
                    <td class="controlTXT-corto">
                        <asp:UpdatePanel ID="updLote" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlLote_v1" runat="server" Width="100%" TabIndex="9" Font-Size="10px"
                                    AutoPostBack="true" Enabled="false" onchange="javascript:OcultarPopupProgress();" />
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnBuscarXFecha" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnLimpiar_v1" EventName="Click" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                    <td></td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td></td>
                    <td class="textoControl estiloTexto" style="width: 15%;">
                        Tipo Proceso:
                    </td>
                    <td class="controlTXT">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlTipoProceso_v1" runat="server" Width="100%" 
                                    TabIndex="9" Font-Size="10px"
                                    AutoPostBack="true" Enabled="false" 
                                    onchange="javascript:OcultarPopupProgress();" />
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlLote_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="btnLimpiar_v1" EventName="Click" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                    <td></td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td style="width: 15%;"></td>
                    <td class="textoControl estiloTexto" style="width: 15%;">
                        Entidad:
                    </td>
                    <td class="controlTXT">
                        <asp:UpdatePanel ID="updEntidad" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlEntidad_v1" runat="server" Width="100%" TabIndex="9" Font-Size="10px"
                                    AutoPostBack="true" Enabled="false" onchange="javascript:OcultarPopupProgress();" />
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlLote_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlTipoProceso_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="btnLimpiar_v1" EventName="Click" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                    <td></td>
                    <td></td>
                    <td style="width: 15%;"></td>
                </tr>
                <tr>
                    <td style="width: 15%;"></td>
                    <td class="textoControl estiloTexto" style="width: 15%;">
                        Tipo Pago:
                    </td>
                    <td class="controlTXT">
                        <asp:UpdatePanel ID="updTipoPago" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlTipoPago_v1" runat="server" Width="100%" TabIndex="9" Font-Size="10px"
                                    AutoPostBack="true" Enabled="false" onchange="javascript:OcultarPopupProgress();" />
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlLote_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlTipoProceso_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlEntidad_v1" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="btnLimpiar_v1" EventName="Click" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                    <td></td>
                    <td></td>
                    <td style="width: 15%;"></td>
                </tr>
                <tr>
                    <td colspan="6" class="style1">
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td colspan="2" style="text-align: center;">
                        <asp:updatepanel runat="server">
                        </asp:updatepanel>
                       
                        <asp:Button ID="btnProcesar_v1" runat="server" class="Boton" Height="23px" Text="Procesar"
                            Enabled="False" Width="110px" TabIndex="6" /> 
                        <asp:Button ID="btnGenerar_v1" runat="server" class="Boton" Height="23px" Text="Generar"
                            Width="110px" TabIndex="3" OnClientClick="if(f_ValidaSeleccion()){javascript:EjecutarPopupProgress();}else{return false;}" />
                        <asp:Button ID="btnLimpiar_v1" runat="server" class="Boton" Height="23px" Text="Limpiar"
                            Width="110px" TabIndex="5" OnClientClick="javascript:f_limpiar();return false;" />
                        <asp:Button ID="btnExportar_v1" runat="server" class="Boton" Height="23px" Text="Exportar"
                        Width="110px" TabIndex="4" OnClientClick="if(!validaExportar()) {return false;}"  />
                    </td>
                    <td></td>
                    <td></td>
                    <td style="width: 15%;"></td>
                </tr>
                <tr>
                    <td colspan="6" class="style1"></td>
                </tr>
                <tr>
                    <td style="width: 15%;">
                    </td>
                    <td colspan="4">
                        <asp:UpdatePanel ID="upd" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:GridView ID="gvReporteIngreAnul" runat="server" ClientIDMode="Static" AllowPaging="true"
                                    AutoGenerateColumns="True" BackColor="White" BorderColor="#C9DFFD" BorderStyle="None"
                                    BorderWidth="1px" CaptionAlign="Left" CellPadding="5" PageSize="8" GridLines="Vertical"
                                    Width="100%" TabIndex="6">
                                    <AlternatingRowStyle BackColor="#E2F0FE" />
                                    <HeaderStyle BackColor="#B8DBFE" Font-Bold="True" ForeColor="#003399" Font-Names="Verdana"
                                        Font-Size="7.5pt" BorderWidth="1px" BorderColor="#95b7f3" BorderStyle="Solid"
                                        CssClass="" />
                                    <RowStyle HorizontalAlign="Center" Font-Size="X-Small" Font-Names="Arial" ForeColor="#4A3C8C" />
                                    <PagerTemplate>
                                        <div class="pieTabla SpaceFooter">
                                            <div class="textoPieTabla estiloTexto">
                                                Cambiar de Página :
                                            </div>
                                            <div class="controlPieTabla">
                                                <asp:ImageButton ID="imgBtnFirst" runat="server" CommandArgument="First" CommandName="Page"
                                                    ImageAlign="Middle" ImageUrl="~/images/resultset_first.png" ToolTip="Primera página-ImgButton"
                                                    OnClick="Go_Primera" />
                                                <asp:ImageButton ID="imgBtnPrevious" runat="server" CommandArgument="Prev" CommandName="Page"
                                                    ImageAlign="Middle" ImageUrl="~/images/resultset_previous.png" Text="" ToolTip="Página Anterior"
                                                    OnClick="Go_Atraz" />
                                                <asp:ImageButton ID="imgBtnNext" runat="server" CommandArgument="Next" CommandName="Page"
                                                    ImageAlign="Middle" ImageUrl="~/images/resultset_next.png" Text="" ToolTip="Página siguiente"
                                                    OnClick="Go_Siguiente" />
                                                <asp:ImageButton ID="imgBtnLast" runat="server" CommandArgument="Last" CommandName="Page"
                                                    ImageAlign="Middle" ImageUrl="~/images/resultset_last.png" Text="" ToolTip="Última página"
                                                    OnClick="Go_Ultimo" />
                                            </div>
                                            <div class="textoPieTabla estiloTexto" style="width: 100px; text-align: right; padding-right: 5px;">
                                                Ir a página :
                                            </div>
                                            <div class="controlPieTabla">
                                                <asp:DropDownList ID="paginasDropDownList_consulta" runat="server" OnSelectedIndexChanged="GoPage_consulta"
                                                    Style="vertical-align: middle" Width="60px" onchange="javascript:mensaje();">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="textoPieTabla estiloTexto">
                                                Cantidad de páginas :
                                            </div>
                                            <div class="controlPieTabla estiloTexto">
                                                <asp:Label ID="lblTotalNumerosPaginas_consulta" runat="server" Text="0" Width="30px"
                                                    Font-Size="Small"></asp:Label>
                                            </div>
                                        </div>
                                    </PagerTemplate>
                                    <Columns>
                                        <asp:TemplateField HeaderText="CheckAll">
                                        <HeaderTemplate>
                                           
                                        <asp:CheckBox ID="chkSelectAll" runat="server"/>
                                    
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                           <%-- <asp:HiddenField ID="hdId" runat="server" Value='<%# Eval("Teléfono") %>' />--%>
                                            <asp:HiddenField ID="hdId" runat="server" Value="" />
                                            <asp:HiddenField ID="hdImporte" runat="server" Value="0" />
                                            <asp:HiddenField ID="hdFechaPago" runat="server" Value="" />
                                            <asp:HiddenField ID="hdHoraPago" runat="server" Value="" />
                                            <asp:HiddenField ID="hdTrace" runat="server" Value="" />
                                            <asp:HiddenField ID="hdEstadoProc" runat="server" Value="" />
                                            <asp:HiddenField ID="hdDocAutorizado" runat="server" Value="" />
                                            <asp:HiddenField ID="hdMoneda" runat="server" Value="" />
                                            <asp:HiddenField ID="hdCodTransac" runat="server" Value="" />
                                            <asp:HiddenField ID="hdNumOperacion" runat="server" Value="" />
                                            <asp:CheckBox ID="chkSelect" runat="server" />
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <em>No existe información a mostrar.</em>
                                    </EmptyDataTemplate>
                                    <PagerStyle CssClass="pagerStyle" />
                                    <SelectedRowStyle BackColor="#009999" ForeColor="#CCFF99" />
                                </asp:GridView>
                                <asp:Button ID="btnTrigger" runat="server" Text="Button" Style="display: none;" OnClick="Ejecutar" />
                                </td>
                                <td style="width: 15%;">
                                </td>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnGenerar_v1" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnProcesar_v1" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnLimpiar_V1" EventName="Click" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>
        </fieldset>

        <asp:MaskedEditValidator ID="MaskedEditValidatorFecha" runat="server" ControlExtender="MaskedEditExtenderFecha"
            ControlToValidate="txtFechaPago" InvalidValueMessage="Fecha inválida" Display="None"
            EnableTheming="False" ErrorMessage="MaskedEditValidatorFecha" ValidationGroup="v1"
            SetFocusOnError="True" BackColor="White"/>
  
        <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtenderFecha" runat="server" TargetControlID="MaskedEditValidatorFecha"
            Enabled="True" />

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
</asp:Content>
