<%@ Page Language="vb" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="wfrmReporteSaldosAFavor.aspx.vb"
    Inherits="SIOP.wfrmReporteSaldosAFavor" %>

<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
    TagPrefix="rjs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag" %>
<%@ Register Src="~/ControlUsers/MultiCheckComboVB.ascx" TagName="MultiCheckComboVB"
    TagPrefix="uc1" %>
<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
    <link href="../../Styles/ReportControlConcil.css" rel="stylesheet" type="text/css" />
    <link href="../../Styles/paginas/wfrmReporteSaldosAFavor.aspx.css" rel="stylesheet"
        type="text/css" />
    <link href="../../Styles/jquery.timepicker.css" rel="stylesheet" type="text/css" />
    <script src="../../Scripts/json2.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>
    <script type="text/javascript" src="../../Scripts/jquery/jquery-1.7.2.min.js"></script>
    <script type="text/javascript" src="../../Scripts/jquery/jquery.validate.min.js"></script>
    <script type="text/javascript" src="../../Scripts/jquery/moment.js"></script>
    <script type="text/javascript" src="../../Scripts/jquery/jquery.timepicker.js"></script>
    <script type="text/javascript" src="../../Scripts/paginas/wfrmReporteSaldosAFavor.aspx.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {

            /********* INICIALIZA LOS TIMETICKER ***********/
            $('#' + '<%=txtTimePagoInicio.ClientID %>').timepicker({ 'timeFormat': 'h:i A' });
            $('#imgHorIni').on('click', function () {
                $('#' + '<%=txtTimePagoInicio.ClientID %>').timepicker('show');
            });

            $('#' + '<%=txtTimePagoFin.ClientID %>').timepicker({ 'timeFormat': 'h:i A' });
            $('#imgHorFin').on('click', function () {
                $('#' + '<%=txtTimePagoFin.ClientID %>').timepicker('show');
            });

            $('#' + '<%=txtHorIniEnv.ClientID %>').timepicker({ 'timeFormat': 'h:i A' });
            $('#imgPHorIni').on('click', function () {
                $('#' + '<%=txtHorIniEnv.ClientID %>').timepicker('show');
            });

            $('#' + '<%=txtHorFinEnv.ClientID %>').timepicker({ 'timeFormat': 'h:i A' });
            $('#imgPHorFin').on('click', function () {
                $('#' + '<%=txtHorFinEnv.ClientID %>').timepicker('show');
            });
            /********* FIN INICIALIZA LOS TIMETICKER ***********/

            /*************************************************************************************
            Descripcion : Permite enviar los parámetros de la Consulta para ser registrados en Base de Datos.
            Autor		: Gary Velásquez
            Fecha/hora	: 07/01/2015
            Empresa		: COSAPI SOFT S.A.
            *************************************************************************************/
            $('#btnGenerarConsulta').click(function (e) {

                var strData = new Object();
                strData.tipoPago = document.getElementById('<%=ddlPTipoPago.ClientID %>').value;
                strData.pagoInicio = document.getElementById('<%=txtPFecPagoInicio.ClientID %>').value.length == 0 ? "" : document.getElementById('<%=txtPFecPagoInicio.ClientID %>').value;
                strData.horIniEnv = document.getElementById('<%=txtHorIniEnv.ClientID %>').value.length == 0 ? "" : document.getElementById('<%=txtHorIniEnv.ClientID %>').value;
                strData.pagoFin = document.getElementById('<%=txtPFecPagoFin.ClientID %>').value.length == 0 ? "" : document.getElementById('<%=txtPFecPagoFin.ClientID %>').value; ;
                strData.horFinEnv = document.getElementById('<%=txtHorFinEnv.ClientID %>').value.length == 0 ? "" : document.getElementById('<%=txtHorFinEnv.ClientID %>').value; ;

                strData.moneda = document.getElementById('<%=ddlPMoneda.ClientID %>').value;
                strData.monedaDesc = $('#' + '<%=ddlPMoneda.ClientID %>' + ' option:selected').text();
                strData.origen = document.getElementById('<%=ddlPOrigen.ClientID %>').value;
                strData.origenDesc = $('#' + '<%=ddlPOrigen.ClientID %>' + ' option:selected').text();

                strData.idnPago = document.getElementById('<%=txtPIdnPago.ClientID %>').value.length == 0 ? "" : document.getElementById('<%=txtPIdnPago.ClientID %>').value;
                strData.entidades = document.getElementById('MainContent_MultiCheckComboVBP_hidVal').value.length == 0 ? "" : document.getElementById('MainContent_MultiCheckComboVBP_hidVal').value;
                strData.entidadesDesc = document.getElementById('MainContent_MultiCheckComboVBP_txtCombo').value.length == 0 ? "" : document.getElementById('MainContent_MultiCheckComboVBP_txtCombo').value;

                strData.estdoc = document.getElementById('<%=ddlPEstDoc.ClientID %>').value;
                strData.estdocDesc = "";
                if (document.getElementById('<%=ddlPEstDoc.ClientID %>').value == "-1") {
                    for (var i = 1; i < document.getElementById('<%=ddlPEstDoc.ClientID %>').length; i++) {
                        if (i == document.getElementById('<%=ddlPEstDoc.ClientID %>').length - 1) {
                            strData.estdocDesc = strData.estdocDesc + document.getElementById('<%=ddlPEstDoc.ClientID %>')[i].innerText;
                        } else {
                            strData.estdocDesc = strData.estdocDesc + document.getElementById('<%=ddlPEstDoc.ClientID %>')[i].innerText + ", ";
                        }


                    }
                } else {
                    strData.estdocDesc = ($('#' + '<%=ddlPEstDoc.ClientID %>' + ' option:selected').text()).toString();
                }


                //strData.estdocDesc = "Hola";
                // alert(strData.estDocDesc);

                var ran1 = document.getElementById('<%=txtPFecPagoFin.ClientID %>').value;
                var ran2 = document.getElementById('<%=txtPFecPagoInicio.ClientID %>').value;

                if (fc_ValidaRango7diasFecha(ran1, ran2)) {
                    // instantiate and executes the ajax
                    try {
                        $.ajax({
                            type: "post",
                            url: 'wfrmReporteSaldosAFavor.aspx/WMGrabarConsulta',
                            data: JSON.stringify(strData),
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            async: false,
                            cache: false,
                            success: function (data) {
                                //Limpia Campos para un nuevo registro de consulta

                                clearCamposFormularioPopupConsulta()
                                //En caso se procese satisfactoriamente la consulta, se refreca la pàgina para ver los cambios.
                                window.location.href = window.location;
                            }
                    , error: function (xhr, status, error) {
                        alert('error' + xhr.responseText);
                    }
                        });

                    } catch (e) {
                        alert(e.message);
                    }


                } else {
                    alert("Las fechas ingresadas no tienen el rango menor a 1 semana ó el Rango Inicial es mayor que el Final.");
                }
            });

            $('#' + '<%=btnNuevo.ClientID %>').click(function (e) {
                clearCamposFormularioBusqueda()
            });

            // ------------------------------------------------------------------
            // Funciones de Limpieza de campos
            // ------------------------------------------------------------------
            function clearCamposFormularioBusqueda() {//funcion encargada de limpiar los input  
                $('#' + '<%=ddlTipoPago.ClientID %>').val('-1');
                $('#' + '<%=ddlTipoPago.ClientID %>').trigger('change');
                $('#' + '<%=ddlMoneda.ClientID %>').val('-1');
                $('#' + '<%=ddlMoneda.ClientID %>').trigger('change');
                $('#' + '<%=ddlEstado.ClientID %>').val('-1');
                $('#' + '<%=ddlEstado.ClientID %>').trigger('change');
                $('#' + '<%=ddlOrigen.ClientID %>').val('-1');
                $('#' + '<%=ddlOrigen.ClientID %>').trigger('change');
                $('#' + '<%=ddlEstDoc.ClientID %>').val('-1');
                $('#' + '<%=ddlEstDoc.ClientID %>').trigger('change');

                $('#' + '<%=txtFecPagoInicio.ClientID %>').val('');
                $('#' + '<%=txtTimePagoInicio.ClientID %>').val('');
                $('#' + '<%=txtFecPagoFin.ClientID %>').val('');
                $('#' + '<%=txtTimePagoFin.ClientID %>').val('');
                $('#' + '<%=txtIdnPago.ClientID %>').val('');
                $('#MainContent_MultiCheckComboVB1_txtCombo').val('');
                $('#MainContent_MultiCheckComboVB1_hidVal').val('');
            }

            function clearCamposFormularioPopupConsulta() {//funcion encargada de limpiar los input  
                $('#' + '<%=ddlPMoneda.ClientID %>').val('-1');
                $('#' + '<%=ddlPMoneda.ClientID %>').trigger('change');
                $('#' + '<%=ddlPOrigen.ClientID %>').val('-1');
                $('#' + '<%=ddlPOrigen.ClientID %>').trigger('change');
                $('#' + '<%=ddlPEstDoc.ClientID %>').val('-1');
                $('#' + '<%=ddlPEstDoc.ClientID %>').trigger('change');
                $('#' + '<%=txtPIdnPago.ClientID %>').val('');

                $('#MainContent_MultiCheckComboVBP_txtCombo').val('');
                $('#MainContent_MultiCheckComboVBP_hidVal').val('');
            }
        });
    </script>
    <style type="text/css">
        .style14
        {
            width: 390px;
        }
        .style15
        {
            width: 390px;
            height: 16px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" CombineScripts="false">
    </asp:ToolkitScriptManager>
    <!-- TABLA  -->
    <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
        width="100%" border="0">
        <tr>
            <td class="style11" align="center">
                B&uacute;squeda de Solicitudes de Reporte de Pagos
            </td>
        </tr>
        <tr>
            <td class="style12" style="padding-left: 0px;" align="center">
                <asp:UpdatePanel ID="upMenu" runat="server">
                    <ContentTemplate>
                        <table id="FormularioBusqueda" style="padding-left: 0px; height: 90px;" cellspacing="0"
                            cellpadding="0" border="0">
                            <tr>
                                <td align="center" valign="top" style="border: 1px solid #95b7f3; width: 100%;" class="style10">
                                    <table style="margin-right: 0px; margin-top: 12px; width: 100%; margin-bottom: 0px;">
                                        <tr>
                                            <td align="right" class="style10">
                                                Elije una tipo de b&uacute;squeda:
                                            </td>
                                            <td class="style10" align="center">
                                                <asp:DropDownList ID="ddlTipoPago" Width="120px" CssClass="ArialFrm" runat="server"
                                                    Height="25px" AutoPostBack="False">
                                                    <asp:ListItem Value="-1" Selected="True">:. Todos :.</asp:ListItem>
                                                    <asp:ListItem Value="1">Fecha Pago</asp:ListItem>
                                                    <asp:ListItem Value="2">Fecha Reg. Pago</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td align="right" class="style10">
                                                Fecha Desde:
                                            </td>
                                            <td class="style14" align="center">
                                                <asp:TextBox ID="txtFecPagoInicio" runat="server" Width="122px"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvFecInicio" runat="server" ControlToValidate="txtFecPagoInicio"
                                                    ErrorMessage="*" ForeColor="Red" Font-Bold="True" Font-Size="Medium"></asp:RequiredFieldValidator>
                                                <rjs:PopCalendar ID="PopCalendar1" runat="server" Control="txtFecPagoInicio" Separator="/"
                                                    AutoPostBack="False" />
                                            </td>
                                            <td class="style10 clsAnchoTime" align="left">
                                                <asp:TextBox ID="txtTimePagoInicio" Text="12:00 AM" class="cz-form-content-input-timer"
                                                    MaxLength="10" runat="server"> </asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtTimePagoInicio"
                                                    ErrorMessage="*" ForeColor="Red" Font-Bold="True" Font-Size="Medium"></asp:RequiredFieldValidator>
                                                <div class="cz-form-content-input-timer-visible">
                                                    <div class="cz-form-content-input-calendar-visible-button">
                                                        <img alt="<>" id="imgHorIni" name="imgHorIni" class="form-input-date-image" style="margin-top: 1px;
                                                            padding: 1px; position: absolute; z-index: 2;" src="../../images/timer.png" />
                                                    </div>
                                                </div>
                                            </td>
                                            <td align="right" class="style10">
                                                Fecha Hasta:
                                            </td>
                                            <td class="style10 clsAnchoDate" align="center">
                                                <asp:TextBox ID="txtFecPagoFin" runat="server" Width="122px"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtFecPagoFin"
                                                    ErrorMessage="*" ForeColor="Red" Font-Bold="True" Font-Size="Medium"></asp:RequiredFieldValidator>
                                                <rjs:PopCalendar ID="PopCalendar2" runat="server" Control="txtFecPagoFin" Separator="/"
                                                    AutoPostBack="False" />
                                            </td>
                                            <td class="style10 clsAnchoTime" align="left">
                                                <asp:TextBox ID="txtTimePagoFin" class="cz-form-content-input-timer" Text="12:00 AM"
                                                    MaxLength="12" runat="server"> </asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtTimePagoFin"
                                                    ErrorMessage="*" ForeColor="Red" Font-Bold="True" Font-Size="Medium"></asp:RequiredFieldValidator>
                                                <div class="cz-form-content-input-timer-visible">
                                                    <div class="cz-form-content-input-calendar-visible-button">
                                                        <img alt="<>" id="imgHorFin" name="imgHorFin" class="form-input-date-image" style="margin-top: 1px;
                                                            padding: 1px; position: absolute; z-index: 2;" src="../../images/timer.png" />
                                                    </div>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style10" align="right">
                                                Moneda :&nbsp;
                                            </td>
                                            <td class="style10" align="center">
                                                <asp:DropDownList ID="ddlMoneda" Width="120px" CssClass="ArialFrm" runat="server"
                                                    Height="25px" AutoPostBack="false">
                                                </asp:DropDownList>
                                            </td>
                                            <td class="style10" align="right">
                                                Origen :&nbsp;
                                            </td>
                                            <td class="style15" align="center">
                                                <asp:DropDownList ID="ddlOrigen" Width="120px" CssClass="ArialFrm" runat="server"
                                                    Height="25px" AutoPostBack="false">
                                                </asp:DropDownList>
                                            </td>
                                            <td align="right" class="style10">
                                                Nro. identificaci&oacute;n Pago :&nbsp;
                                            </td>
                                            <td class="style13" align="right">
                                                <asp:TextBox ID="txtIdnPago" runat="server" Width="120px"></asp:TextBox>
                                            </td>
                                            <td align="right" class="style10">
                                                Entidad :&nbsp;
                                            </td>
                                            <td class="style10" align="left">
                                                <uc1:MultiCheckComboVB ID="MultiCheckComboVB1" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right" class="style10">
                                                Estado :&nbsp;
                                            </td>
                                            <td align="center" class="style10">
                                                <asp:DropDownList ID="ddlEstado" Width="120px" CssClass="ArialFrm" runat="server"
                                                    Height="25px" AutoPostBack="false">
                                                </asp:DropDownList>
                                            </td>
                                            <td class="style10" align="right">
                                                Estado Doc.:&nbsp;
                                            </td>
                                            <td class="style15" align="center">
                                                <asp:DropDownList ID="ddlEstDoc" Width="140px" CssClass="ArialFrm" runat="server"
                                                    Height="25px" AutoPostBack="false">
                                                </asp:DropDownList>
                                            </td>
                                            <td colspan="6" style="margin: 10px;">
                                                &nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="6" style="margin: 10px;">
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <div id="MainContent_button">
                    <div style="clear: both;">
                    </div>
                    <asp:Button ID="btnConsultar" runat="server" Width="110px" CssClass="searchBoton marginTop2"
                        Text="Consulta" Enabled="true"></asp:Button>
                    <asp:Button ID="Button1" runat="server" Width="110px" CssClass="searchBoton marginTop2"
                        Text="Generar Reporte" Enabled="true" OnClientClick="onShowPopup2(this); return false;">
                    </asp:Button>
                    <asp:Button ID="btnNuevo" runat="server" Width="110px" CssClass="searchBoton marginTop2"
                        Text="Nueva Consulta" Enabled="true" OnClientClick="return false;"></asp:Button>
                </div>
            </td>
        </tr>
        <tr>
            <td class="TDLeft" align="left">
                <asp:UpdatePanel ID="up1" runat="server" UpdateMode="Always">
                    <ContentTemplate>
                        <table class="Arial10B" width="100%" cellspacing="0" cellpadding="0" border="0">
                            <tr>
                                <td align="left">
                                    <asp:Label ForeColor="Red" runat="server" ID="lblMensajeAnulacion" Width="600px"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left">
                                    <asp:Label ForeColor="Red" runat="server" ID="lblMensaje" Width="600px"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="TDCenter" style="height: 300px;">
                <asp:Panel ID="panelGrilla" runat="server" ScrollBars="None" HorizontalAlign="Center"
                    Visible="false" Height="300px">
                    <asp:UpdatePanel ID="up8" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div style="overflow-x: auto; overflow-y: auto; height: 300px; width: 100%; border-bottom: 1px solid black;">
                                <div class="panelTablaReg" style="width: 100%;">
                                    <asp:GridView ID="dgLista" runat="server" AutoGenerateColumns="false" CaptionAlign="Left"
                                        BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" BackColor="White"
                                        CellPadding="1" GridLines="Vertical" AllowPaging="True" Width="100%" ShowFooter="false"
                                        PagerSettings-Visible="false">
                                        <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                                        <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                                        </RowStyle>
                                        <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                                        <Columns>
                                            <asp:BoundField HeaderText="Ident." HeaderStyle-BackColor="#b8dbfe" DataField="RSFID"
                                                HeaderStyle-Wrap="false" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Fec. Regitro" HeaderStyle-BackColor="#b8dbfe" DataField="RSFFecRegitro"
                                                HeaderStyle-Wrap="false" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Fec. Pago Inicial" HeaderStyle-BackColor="#b8dbfe" DataField="RSFFecPagoIni"
                                                HeaderStyle-Wrap="false" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Fec. Pago Final" HeaderStyle-BackColor="#b8dbfe" DataField="RSFFecPagoFin"
                                                HeaderStyle-Wrap="false" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Fec. Reg. Pago Inicial" HeaderStyle-BackColor="#b8dbfe"
                                                DataField="RSFFecRegPagoIni" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"
                                                ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                            <asp:BoundField HeaderText="Fec. Reg. Pago Final" HeaderStyle-BackColor="#b8dbfe"
                                                DataField="RSFFecRegPagoFin" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"
                                                ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                            <asp:BoundField HeaderText="Usuario" HeaderStyle-BackColor="#b8dbfe" DataField="RSFUsuario"
                                                HeaderStyle-Wrap="false" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Entidad" HeaderStyle-BackColor="#b8dbfe" DataField="RSFEntidad"
                                                ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                            <asp:BoundField HeaderText="Moneda" HeaderStyle-BackColor="#b8dbfe" DataField="RSFMoneda"
                                                HeaderStyle-Wrap="false" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Origen" HeaderStyle-BackColor="#b8dbfe" DataField="RSFOrigen"
                                                HeaderStyle-Wrap="false" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Idn. Pago" HeaderStyle-BackColor="#b8dbfe" DataField="RSFIdnPago"
                                                HeaderStyle-Wrap="false" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Estado" HeaderStyle-BackColor="#b8dbfe" DataField="RSFEstado"
                                                HeaderStyle-Wrap="false" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Est. Doc." HeaderStyle-BackColor="#b8dbfe" DataField="RSFEstDocDesc"
                                                ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Operaciones">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="hfIdConsulta" runat="server" Value='<%# Bind("RSFID") %>' />
                                                    <asp:ImageButton ID="imgBtnEliminar" ImageUrl="~/images/eliminar.gif" TabIndex="7"
                                                        AlternateText='<%# Bind("RSFID") %>' CssClass="btnEliminar" ToolTip="Eliminar Consulta"
                                                        runat="server" OnClientClick="onShowPopup(this); return false;" />
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <!--  fin div panelTablaReg-->
                            </div>
                            <div style="width: 100%;">
                                <pag:PagerGridView ID="PagerGridErrores" runat="server" />
                            </div>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="dgLista" />
                            <%--  <asp:AsyncPostBackTrigger ControlID="btnConsultar" EventName="Click" />   --%>
                        </Triggers>
                    </asp:UpdatePanel>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
        </tr>
    </table>
    <!-- FIN TABLA  -->
    <input id="hddOpcion" type="hidden" runat="server" />
    <asp:HiddenField ID="HiddenFieldIndexGrilla" runat="server" Value="0" />
    <asp:HiddenField ID="HiddenFieldIdServicio" runat="server" Value="" />
    <!-- POPUP CONFIRMACION *****************************************************************-->
    <div id="pnlSeleccionarArchivo" class="CajaDialogo-1" style="display: none;">
        <h3 style="margin: 10px;">
            ¿Est&aacute; seguro que desea Eliminar la Consulta?</h3>
        <div class="filaPanel">
            <div class="textoControl estiloTexto textoCab">
                Es Código es:</div>
            <div class="textoControl estiloTexto textoDet">
                <span class="lblShowID"></span>
            </div>
        </div>
        <div class="filaBotonesPopup">
            <div class="textoControl textoCab">
            </div>
            <div class="controlBtnFiltro btnSiNo">
                <button type="button" id="btnSignin" onclick="onOk();">
                    Si</button>
            </div>
            <div class="controlImg" style="width: 20px;">
            </div>
            <div class="controlBtnFiltro btnSiNo">
                <button type="button" id="btnNo_popup">
                    No</button>
            </div>
        </div>
        <asp:ModalPopupExtender ID="mpeSeleccion" runat="server" TargetControlID="HiddenFieldIndexGrilla"
            PopupControlID="pnlSeleccionarArchivo" BackgroundCssClass="FondoAplicacion" Enabled="false" />
        <div class="separar">
        </div>
    </div>
    <!-- fin POPUP PROCESO DE AJUSTE -->
    <!-- ********************************************************************************************-->
    <!-- inicio POPUP GENRAR REPORTE -->
    <div id="pnlGenerarReporte" class="popup_Container" style="display: none;">
        <div class="style11" id="PopupHeader">
            <div class="TitlebarLeft">
                Generaci&oacute;n de Consulta para el Reporte de Aplicaciones Saldos a Favor</div>
            <div class="TitlebarRight">
            </div>
        </div>
        <table class="style12" style="padding-left: 0px; width: 890px; height: 150px;" cellspacing="0"
            cellpadding="0" border="0">
            <tr>
                <td align="center" valign="top" style="border: 1px solid #95b7f3; width: 100%;" class="style10">
                    <fieldset>
                        <table style="margin-right: 0px; margin-top: 12px; width: 100%; margin-bottom: 0px;">
                            <tr>
                                <td align="right" class="style10">
                                    Elije una tipo de b&uacute;squeda:
                                </td>
                                <td class="style10" align="center">
                                    <asp:DropDownList ID="ddlPTipoPago" Width="120px" CssClass="ArialFrm" runat="server"
                                        Height="25px" AutoPostBack="false">
                                        <asp:ListItem Value="1" Selected="True">Fecha Pago</asp:ListItem>
                                        <asp:ListItem Value="2">Fecha Reg. Pago</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td align="right" class="style10">
                                    Fecha Desde:
                                </td>
                                <td class="style10 clsAnchoDate" align="center">
                                    <asp:TextBox ID="txtPFecPagoInicio" runat="server" Width="122px" Text="" ReadOnly="True"
                                        onkeypress="javascript:fc_Slash(this.id, '/');" onblur="javascript:fc_ValidaFechaOnblur(this.id);"></asp:TextBox>
                                    <rjs:PopCalendar ID="PopCalendar3" runat="server" Control="txtPFecPagoInicio" Separator="/"
                                        AutoPostBack="false" />
                                </td>
                                <td class="style10 clsAnchoTime" align="left">
                                    <asp:TextBox ID="txtHorIniEnv" Text="12:00 AM" class="cz-form-content-input-timer"
                                        MaxLength="10" onblur="javascript:fc_ValidaHoraOnblur(this.id);" runat="server">
                                    </asp:TextBox>
                                    <div class="cz-form-content-input-timer-visible">
                                        <div class="cz-form-content-input-calendar-visible-button">
                                            <img alt="<>" id="imgPHorIni" name="imgPHorIni" class="form-input-date-image" style="margin-top: 1px;
                                                padding: 1px; position: absolute; z-index: 2;" src="../../images/timer.png" />
                                        </div>
                                    </div>
                                </td>
                                <td align="right" class="style10">
                                    Fecha Hasta:
                                </td>
                                <td class="style10 clsAnchoDate" align="center">
                                    <asp:TextBox ID="txtPFecPagoFin" runat="server" Width="122px" Text="" ReadOnly="True"
                                        onkeypress="javascript:fc_Slash(this.id, '/');" onblur="javascript:fc_ValidaFechaOnblur(this.id);"></asp:TextBox>
                                    <rjs:PopCalendar ID="PopCalendar4" runat="server" Control="txtPFecPagoFin" Separator="/"
                                        AutoPostBack="false" />
                                </td>
                                <td class="style10 clsAnchoTime" align="left">
                                    <asp:TextBox ID="txtHorFinEnv" class="cz-form-content-input-timer" Text="12:00 AM"
                                        MaxLength="12" onblur="javascript:fc_ValidaHoraOnblur(this.id);" runat="server">                                          
                                    </asp:TextBox>
                                    <div class="cz-form-content-input-timer-visible">
                                        <div class="cz-form-content-input-calendar-visible-button">
                                            <img alt="<>" id="imgPHorFin" name="imgPHorFin" class="form-input-date-image" style="margin-top: 1px;
                                                padding: 1px; position: absolute; z-index: 2;" src="../../images/timer.png" />
                                        </div>
                                    </div>
                                </td>
                                <td class="style10" align="right">
                                    Moneda :&nbsp;
                                </td>
                                <td class="style10" align="center">
                                    <asp:DropDownList ID="ddlPMoneda" Width="120px" CssClass="ArialFrm" runat="server"
                                        Height="25px" AutoPostBack="false">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td class="style10" align="right">
                                    Origen :&nbsp;
                                </td>
                                <td class="style10" align="center">
                                    <asp:DropDownList ID="ddlPOrigen" Width="120px" CssClass="ArialFrm" runat="server"
                                        Height="25px" AutoPostBack="false">
                                    </asp:DropDownList>
                                </td>
                                <td class="style10" align="right">
                                    Estado Doc. :&nbsp;
                                </td>
                                <td class="style10" align="center">
                                    <asp:DropDownList ID="ddlPEstDoc" Width="140px" CssClass="ArialFrm" runat="server"
                                        Height="25px" AutoPostBack="false">
                                    </asp:DropDownList>
                                </td>
                                <td align="right" class="style10">
                                    Nro. identificaci&oacute;n Pago :&nbsp;
                                </td>
                                <td class="style13" align="right">
                                    <asp:TextBox ID="txtPIdnPago" runat="server" Width="120px"></asp:TextBox>
                                </td>
                                <td align="right" class="style10">
                                    Entidad :&nbsp;
                                </td>
                                <td class="style10" align="left">
                                    <uc1:MultiCheckComboVB ID="MultiCheckComboVBP" CssClass="c" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="6" style="margin: 10px;">
                                    <div id="e_msg" class="ui-corner-all ui-state-error ui-helper-hidden" style="margin-top: 2px;
                                        background-image: none; display: none;">
                                        <h3 style="color: #ff3300;">
                                            Por favor validar los siguientes campos</h3>
                                        <ol id="msg_list">
                                        </ol>
                                        <div class="clear">
                                        </div>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                    <div style="margin: 8px; text-align: right;">
                        <button type="button" id="btnGenerarConsulta" class="searchBoton">
                            Generar</button>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <button type="button" id="btnCancelarConsulta" class="searchBoton">
                            Cancelar</button>
                    </div>
                </td>
            </tr>
        </table>
    </div>
    <!-- fin POPUP GENERAR REPORTE -->
    <div>
        <asp:LinkButton ID="lnkDummy" runat="server"></asp:LinkButton>
        <asp:ModalPopupExtender ID="ModalPopupExtender2" BehaviorID="mpe" runat="server"
            PopupControlID="pnlSeleccionarArchivo" TargetControlID="lnkDummy" DropShadow="true"
            BackgroundCssClass="modalBackground" CancelControlID="btnNo_popup" PopupDragHandleControlID="pnlSeleccionarArchivo"
            OnOkScript="onOk()">
        </asp:ModalPopupExtender>
    </div>
    <!-- Modal Popup Extender "Generar Reporte"  -->
    <div>
        <asp:LinkButton ID="lnkDummyForPopup" runat="server"></asp:LinkButton>
        <asp:ModalPopupExtender ID="ModalPopupExtender3" BehaviorID="mpe2" runat="server"
            PopupControlID="pnlGenerarReporte" TargetControlID="lnkDummyForPopup" DropShadow="true"
            BackgroundCssClass="ModalPopupBG" PopupDragHandleControlID="PopupHeader" X="-1"
            Y="100">
        </asp:ModalPopupExtender>
    </div>
</asp:Content>
