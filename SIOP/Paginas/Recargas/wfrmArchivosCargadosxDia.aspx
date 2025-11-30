<%@ Page Language="vb" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="wfrmArchivosCargadosxDia.aspx.vb"
    Inherits="SIOP.wfrmArchivosCargadosxDia" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag" %>
<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .myHeaderCalender
        {
            font-weight: bold;
            font-size: 13pt;
            color: #003399;
            font-family: Verdana;
            text-decoration: none;
            border-right: #95b7f3 1px solid;
            border-top: #95b7f3 1px solid;
            background-repeat: repeat-x;
            background-image: url(../../../images/toolgrad.gif);
            border-left: #95b7f3 1px solid;
            border-bottom: #95b7f3 1px solid;
            background-color: #9ebff6;
            border-color: #95b7f3;
        }
    </style>
</asp:Content>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="Server">
    <script language="javascript" type="text/javascript">

        var ModalProgress = '<%= modalProcesando.ClientID %>';

        function Anular() {
            debugger;
            if (confirm("¿yeah?")) {
                __doPostBack("Anular", "");
            }
        }

        /**********************************************************
        PROPOSITO	: Notifica Exito en grabar
        LLAMADA		: text
        **********************************************************/
        function NotificarExitoGrabarBlo() {
            alert('Transaccion exitosa. Fecha BLOQUEADA!');
        }

        function NotificarExitoGrabarDes() {
            alert('Transaccion exitosa. Fecha DESBLOQUEADA!');
        }


        /**********************************************************
        PROPOSITO	: Notifica Error en Grabar
        LLAMADA		: text
        **********************************************************/
        function NotificarErrorGrabar() {
            alert('No se pudo realizar la transaccion!');
        }

    </script>
    <script type="text/javascript" src="../../../Scripts/jsUpdateProgress.js"></script>
    <script language="javascript" type="text/javascript" src="../../../Scripts/General.js"></script>
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    <table style="padding-right: 0px; padding-left: 0px" cellspacing="0" cellpadding="0"
                        width="100%" border="0">
        <tr>
            <td class="myHeader" align="center" colspan="2">
                ARCHIVOS CARGADOS POR DIA
            </td>
        </tr>
        <%--nhuaringa Cambio--%>
        <tr>
            <td>
                <div style="overflow: auto; height: 500px; width: 100%">
                    <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
                        width="95%" border="0">
        <tr>
            <td colspan="2">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td class="TDLeft" style="padding-left: 0px; height: 56px" colspan="2">
                <table class="Arial10B" style="padding-left: 0px" cellspacing="0" cellpadding="0"
                    width="100%" border="0">
                    <tr>
                        <td class="TDCenter" colspan="4">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <table width="100%" border="0">
                                        <tr id="tr1" runat="Server">
                                                            <td class="TDCenter" style="width: 50px;">
                                                &nbsp;
                                            </td>
                                                            <td style="width: 90%" class="TDLeft">
                                                <asp:DropDownList ID="ddlMeses" runat="server" AutoPostBack="True" Width="120">
                                                    <asp:ListItem Value="01">Enero</asp:ListItem>
                                                    <asp:ListItem Value="02">Febrero</asp:ListItem>
                                                    <asp:ListItem Value="03">Marzo</asp:ListItem>
                                                    <asp:ListItem Value="04">Abril</asp:ListItem>
                                                    <asp:ListItem Value="05">Mayo</asp:ListItem>
                                                    <asp:ListItem Value="06">Junio</asp:ListItem>
                                                    <asp:ListItem Value="07">Julio</asp:ListItem>
                                                    <asp:ListItem Value="08">Agosto</asp:ListItem>
                                                    <asp:ListItem Value="09">Septiembre</asp:ListItem>
                                                    <asp:ListItem Value="10">Octubre</asp:ListItem>
                                                    <asp:ListItem Value="11">Noviembre</asp:ListItem>
                                                    <asp:ListItem Value="12">Diciembre</asp:ListItem>
                                                </asp:DropDownList>
                                                &nbsp;
                                                <asp:DropDownList ID="ddlAnio" runat="server" AutoPostBack="True" Width="80">
                                                </asp:DropDownList>
                                            </td>
                                                            <td style="width: 5%">
                                                &nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
                <td class="TDLeft" align="center" style="width: 300px">
                <asp:UpdatePanel ID="updCalendar" runat="server">
                    <ContentTemplate>
                        <table border="0" width="100%">
                            <tr>
                                <td class="TDCenter" style="width: 50px">
                                &nbsp;
                                </td>
                                <td class="TDLeft">

                                        <asp:Calendar ID="CalendarArchivos" runat="server" Height="250px" Width="250px" Font-Names="Arial"
                            ForeColor="WhiteSmoke" ShowNextPrevMonth="false">
                            <DayHeaderStyle Font-Size="10pt" ForeColor="blue" />
                            <OtherMonthDayStyle ForeColor="LightGray"></OtherMonthDayStyle>
                            <TitleStyle BackColor="Gray" ForeColor="#E8E8E8" Font-Size="13pt" Font-Bold="true"
                                Height="20px"></TitleStyle>
                            <DayStyle ForeColor="Red" Font-Bold="true"></DayStyle>
                            <SelectedDayStyle BackColor="#CCCCCC" Font-Bold="True"></SelectedDayStyle>
                        </asp:Calendar>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
                            <td class="TDLeft">
                <asp:UpdatePanel ID="updGrilla" runat="server" >
                    <ContentTemplate>
                                        <table border="0">
                            <tr id="trGrillaEntidad" runat="server">
                                                <td class="TDLeft" colspan="2">
                                                    <div style="overflow: auto; height: 250px; width: 400px">
                                        <asp:GridView ID="gvEntidad" runat="server" AutoGenerateColumns="False" CaptionAlign="Left"
                                            BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" BackColor="White"
                                                            CellPadding="1" GridLines="Vertical" AllowPaging="True" Width="400px" PageSize="50">
                                            <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                                            <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                                            </RowStyle>
                                            <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                                            <PagerTemplate>
                                            </PagerTemplate>
                                            <Columns>
                                                <asp:BoundField HeaderText="Entidad" DataField="Entidad"></asp:BoundField>
                                                <asp:BoundField HeaderText="Archivo" DataField="nomArchivo"></asp:BoundField>
                                                <asp:BoundField DataField="Estado" HeaderText="Estado" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                                    <%-- <div id="divpager" runat="server" style="text-align: center">
                                        <pag:PagerGridView ID="PagerGrid" runat="server" />
                                                    </div>--%>
                                </td>
                            </tr>
                        </table>                   
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
                            <td class="TDLeft" align="center" colspan="2">
                                <table>
                                    <tr>
                                        <td align="right" style="width: 70px">
                                            <asp:Panel ID="pnlRojo" runat="server" Width="15" Height="15" BackColor="Red">
                                            </asp:Panel>                                              
                                        </td>
                                        <td align="left" style="width: 350px">
                                            No se Cargaron Archivos
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" style="width: 70px">
                                            <asp:Panel ID="pnlAzul" runat="server" Width="16px" Height="15px" BackColor="Green">
                                            </asp:Panel>                                           
                                        </td>
                                        <td align="left" style="width: 350px">
                                             Se cargaron Archivos
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
            <td class="TDCenter" align="left" colspan="2">
            </td>
        </tr>
                        <%--nhuaringa Cambio--%>
                    </table>
                </div>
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
    <cc1:ModalPopupExtender ID="modalProcesando" runat="server" TargetControlID="pnlProcesando"
        BackgroundCssClass="modalBackground" PopupControlID="pnlProcesando">
    </cc1:ModalPopupExtender>
</asp:Content>
