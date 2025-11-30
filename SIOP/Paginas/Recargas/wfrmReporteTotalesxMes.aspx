<%@ Page Language="vb" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="wfrmReporteTotalesxMes.aspx.vb"
    Inherits="SIOP.wfrmReporteTotalesxMes" %>

<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
    TagPrefix="rjs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag" %>
<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js">
    </script>
    <script type="text/javascript" src="../../Scripts/jsUpdateProgress.js"></script>
    <script language="javascript" type="text/javascript">
        var ModalProgress;

        function PostBackCombo() {
            ModalProgress = '<%= modalProcesando.ClientID %>';
        }

        function seleccionarTodo(chk) {
            var xState = chk.checked;
            var theBox = chk;
            var nombre = "chkMarcar_";
            var idBox;
            elm = theBox.form.elements;
            for (i = 0; i < elm.length; i++) {
                if (elm[i].type == "checkbox" && elm[i].id != theBox.id) {
                    idBox = elm[i].id;
                    var index = idBox.indexOf(nombre);
                    if (elm[i].checked != xState)
                        elm[i].click();
                }
            }
        }
      
    </script>
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
        width="100%" border="0">
        <tr>
            <td class="myHeader" align="center" colspan="2">
                REPORTE DE PAGOS TOTALES
            </td>
        </tr>
        <tr>
            <td colspan="2">
                &nbsp;
            </td>
        </tr>
        <tr id="trRangoFechas" runat="Server">
            <td class="TDLeft" style="padding-left: 0px; height: 56px" colspan="2">
                <table class="Arial10B" style="padding-left: 8px" cellspacing="0" cellpadding="0"
                    width="100%" border="0">
                    <tr>
                        <td class="TDCenter" colspan="4">
                            <asp:UpdatePanel ID="updFechas" runat="server">
                                <ContentTemplate>
                                    <table width="100%">
                                        <tr id="trFechas" runat="Server">
                                            <td style="width: 5%">
                                                &nbsp;
                                            </td>
                                            <td style="width: 30%" align="right">
                                                Fecha de Pago :
                                            </td>
                                            <td id="Td2" style="width: 50%" class="TDLeft" runat="server">
                                                <asp:TextBox ID="txtFecDesde" runat="server" Width="80px" MaxLength="10" ValidationGroup="MKE"
                                                    Style="text-align: center">
                                                </asp:TextBox>
                                                <rjs:PopCalendar ID="pcalFecDesde" runat="server" Control="txtFecDesde" Move="True"
                                                    Separator="/" Shadow="True" />
                                                &nbsp;&nbsp;-&nbsp;&nbsp;
                                                <asp:TextBox ID="txtFecHasta" runat="server" Width="80px" MaxLength="10" ValidationGroup="MKE"
                                                    Style="text-align: center">
                                                </asp:TextBox>
                                                <rjs:PopCalendar ID="pcalFecHasta" runat="server" Control="txtFecHasta" Move="True"
                                                    Separator="/" Shadow="True" />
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
            <td class="TDCenter" align="left" colspan="2">
            </td>
        </tr>
        <tr>
            <td class="TDCenter" style="height: 30px" align="center" colspan="2">
                <asp:UpdatePanel ID="updBotonera" runat="server">
                    <ContentTemplate>
                        <table width="100%">
                            <tr>
                                <td align="center">
                                    <asp:Button ID="btnExportar" runat="server" Width="79px" CssClass="Boton" Text="Exportar">
                                    </asp:Button>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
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
    <asp:HiddenField ID="hddValidacion" runat="server" />
</asp:Content>
