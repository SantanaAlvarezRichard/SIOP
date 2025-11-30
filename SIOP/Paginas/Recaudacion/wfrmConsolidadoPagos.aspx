<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="wfrmConsolidadoPagos.aspx.vb" Inherits="SIOP.wfrmConsolidadoPagos" EnableEventValidation="false"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl" TagPrefix="rjs" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../../Styles/General.css" rel="stylesheet" type="text/css" />
    <link href="../../Styles/ReportControlConcil.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="SMConsolidado" runat="server"></asp:ScriptManager>
    <div class="container-4">
        <div class="myHeader" style="text-align: center;">REPORTE CONSOLIDADO POR FECHA DE PAGO</div>
        <div class="separar"></div>

        <fieldset>
            <asp:UpdatePanel ID="UDP_Consolidado" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <table style="height: 100%; width: 100%;">
                        <tr>
                            <td style="width:15%;"></td>
                            <td style="width:20%;" class="textoControl estiloTexto">Fecha:</td>
                            <td class="controlTXT">
                                <asp:TextBox ID="txtFechaPago" runat="server" ClientIDMode="Static" Width="115px"
                                    Font-Size="10px" TabIndex="1"></asp:TextBox>
                                <rjs:PopCalendar ID="PopCalendarConciliacion_TabConsulta" runat="server" Control="txtFechaPago"
                                    Move="True" Separator="/" Shadow="True" ControlFocusOnError="True" ShowErrorMessage="False"
                                    ToolTip="Seleccionar Fecha de Pago" />
                                <asp:MaskedEditExtender ID="MaskedEditExtenderFecha" runat="server" TargetControlID="txtFechaPago"
                                    Mask="99/99/9999" MaskType="Date" Enabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder=""
                                    CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder=""
                                    CultureTimePlaceholder="">
                                </asp:MaskedEditExtender>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="3" style="width:95%; text-align:center;">
                                <br />
                                <asp:Button ID="btnBuscar" runat="server" class="Boton" Height="23px"
                                    Text="Consultar" OnClientClick="javascript:EjecutarPopupProgress();" Width="110px" TabIndex="7" ValidationGroup="v1"/>
                                <asp:Button ID="BtnSolicitar" runat="server" class="Boton" Height="23px"
                                    Text="Solicitar Consolidado" Width="140px" TabIndex="7" ValidationGroup="v1"/>
                                <button type="button" class="Boton" onclick="javascript:FN_Salir();" style="width:110px; height:23px;" >Salir</button>
                            </td>
                        </tr>
                    </table>
                    <br />
                    <table style="text-align:center; width:100%;">
                        <tr>
                            <td style="width:80%; text-align:center;">
                                <div id="divGrillaConsolidado">
                                    <asp:GridView ID="GV_ConsultaSolicitudes" runat="server" ClientIDMode="Static" AutoGenerateColumns="False"
                                        BackColor="White" BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px"
                                        CellPadding="1" GridLines="Vertical" Width="100%" AllowSorting="True"
                                        TabIndex="12" DataKeyNames="ID,FchReporte,Estado,Usuario,FchSolicitud">
                                        <AlternatingRowStyle BackColor="#E2F0FE" />
                                        <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                        <HeaderStyle CssClass="MyDataGridHeader" />
                                        <Columns>
                                            <asp:BoundField HeaderText="ID" DataField="ID">
                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="50px" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Fch.Reporte" DataField="FchReporte">
                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="150px" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Estado" DataField="Estado">
                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="100px" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Usuario" DataField="Usuario">
                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="100px" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Fch.Solicitud" DataField="FchSolicitud">
                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="200px" />
                                            </asp:BoundField>
                                        </Columns>
                                        <EmptyDataTemplate>
                                            <em>No existe información a mostrar.</em>
                                        </EmptyDataTemplate>
                                        <PagerStyle CssClass="pagerStyle" />
                                        <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                    </asp:GridView>
                                </div>
                            </td>
                        </tr>
                    </table>
                     <br />
                    <div class="myHeader" style="text-align: center;">REPORTE DE HOJA DE TRABAJO POR FECHA DE PAGO</div>
                    <table style="height: 100%; width: 100%;">
                        <tr>
                            <td style="width:80px" class="textoControl estiloTexto">Fecha Pago:</td>
                            <td style="width:13%">
                             <asp:TextBox ID="txtFechaP" runat="server" ClientIDMode="Static" Width="115px"
                                    Font-Size="10px" TabIndex="1"></asp:TextBox>
                                <rjs:PopCalendar ID="PopCalendarConciliacion_TabConsulta2" runat="server" Control="txtFechaP"
                                    Move="True" Separator="/" Shadow="True" ControlFocusOnError="True" ShowErrorMessage="False"
                                    ToolTip="Seleccionar Fecha de Pago" />
                                <asp:MaskedEditExtender ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaPago"
                                    Mask="99/99/9999" MaskType="Date" Enabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder=""
                                    CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder=""
                                    CultureTimePlaceholder="">
                                </asp:MaskedEditExtender>
                            </td>
                            <td style="width:80px" class="textoControl estiloTexto">Entidad:</td>
                            <td style="width:13%"><asp:DropDownList ID="dllEntidad" Width="200px" 
                                    runat="server" AutoPostBack="true" Font-Size="10px">
                                                        </asp:DropDownList></td>
                            <td style="width:80px" class="textoControl estiloTexto">Tipo Pago:</td>
                            <td style="width:13%">
                                <asp:DropDownList ID="dllTipoPago" Width="200px" 
                                    runat="server" Font-Size="10px">
                                                        </asp:DropDownList></td>
                            <td style="width:80px" class="textoControl estiloTexto">Moneda:</td>
                            <td style="width:13%">
                                <asp:DropDownList ID="dllMoneda" Width="200px" 
                                    runat="server" Font-Size="10px"></asp:DropDownList></td>
                        </tr>
                    </table>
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

                    <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="server" TargetControlID="RequiredFieldValidator1"
                        CssClass="ajax__validatorcallout"  HighlightCssClass="highlight" WarningIconImageUrl="~/images/warning.ico" />
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnBuscar" EventName="Click" />
                </Triggers>
            </asp:UpdatePanel>
            <div style="text-align:center;"><asp:Button ID="btnConsultar" runat="server" class="Boton" Height="23px"
                                    Text="Consultar" OnClientClick="javascript:EjecutarPopupProgress();" 
                                    Width="110px" TabIndex="7" /></div>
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
        <asp:ModalPopupExtender ID="ModalProgress" runat="server" TargetControlID="pnlProcesando" BackgroundCssClass="modalBackground" PopupControlID="pnlProcesando" />
    </div>

    <script src="../../Scripts/General.js" type="text/javascript"></script>
    <script src="../../Scripts/jquery/jquery-1.7.2.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        var ModalProgress = '<%=ModalProgress.ClientID %>';

        function FN_Salir() { window.location.href = 'wfrmConsolidadoConciliacion.aspx'; }

        function FN_FinalizarProceso(Mensaje) {
            alert(Mensaje);
        }

        function EjecutarPopupProgress() {
            Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginReq);
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endReq);
        }

        function beginReq(sender, args) {
            // mostrar popup de progreso
            $find(ModalProgress).show();
        }
        function endReq(sender, args) {
            // ocultar popup de progreso
            $find(ModalProgress).hide();
        }
    </script>
</asp:Content>
