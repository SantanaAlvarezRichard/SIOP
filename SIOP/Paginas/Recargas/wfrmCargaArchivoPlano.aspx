<%@ Page Language="vb" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="wfrmCargaArchivoPlano.aspx.vb"
    Inherits="SIOP.wfrmCargaArchivoPlano" AspCompat="true" %>

<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
    TagPrefix="rjs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag" %>
<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .style1
        {
            height: 18px;
        }
    </style>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js">
    </script>
    <script type="text/javascript" src="../../Scripts/jsUpdateProgress.js"></script>
    <script language="javascript" type="text/javascript">

        var ModalProgress;

        //        function PostBackCombo() {
        //            ModalProgress = '<%= modalProcesando.ClientID %>';
        //        }

//        function progressBoton() {
//            var tag = document.getElementById('prsProcesando');
//            var parentTag = tag.parentNode;
//            parentTag.style.display = 'block';
//            parentTag.style.visibility = 'visible';
        //        }

        function procesando() {

            document.getElementById('<%= btnProcesar.ClientID %>').value = "Procesando...";
            document.getElementById('<%= btnProcesar.ClientID %>').disabled = true;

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
    <table style="padding-right: 0px; padding-left: 0px" cellspacing="0" cellpadding="0"
                        width="100%" border="0">

        <tr>
            <td class="myHeader" align="center" colspan="2">
                CARGA DE ARCHIVOS PLANOS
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
                <table class="Arial10B" style="padding-left: 8px" cellspacing="0" cellpadding="0"
                    width="100%" border="0">
                    <tr>
                        <td class="TDCenter" colspan="4">
                            <asp:UpdatePanel ID="updFechas" runat="server">
                                <ContentTemplate>
                                    <table width="100%">
                                        <tr id="trFechas" runat="Server">
                                            <td style="width: 15%">
                                                &nbsp;
                                            </td>
                                            <td id="Td2" style="width: 70%" class="TDCenter" runat="server" colspan="2">
                                                Fecha : &nbsp;
                                                <asp:TextBox ID="txtFecDesde" runat="server" Width="80px" MaxLength="10" ValidationGroup="MKE"
                                                    Style="text-align: center">
                                                </asp:TextBox>
                                                <rjs:PopCalendar ID="pcalFecDesde" runat="server" Control="txtFecDesde" Move="True"
                                                    Separator="/" Shadow="True" />
                                            </td>
                                            <td style="width: 15%">
                                                &nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr id="trFileInterbank" runat="server">
                        <td style="width: 15%">
                            &nbsp;
                        </td>
                        <td style="width: 70%" class="TDCenter" colspan="2">
                            <asp:Repeater ID="rptfile" runat="server">
                                <HeaderTemplate>
                                    <table align="center">
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tr>
                                        <td colspan="2">
                                            <hr />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left">
                                            <asp:Label runat="server" ID="LBLRPT" Font-Size="Small"></asp:Label>
                                            <asp:HiddenField ID="rptidentidad" runat="server" />
                                        </td>
                                        <td>
                                            <asp:Repeater ID="rpt2" runat="server" OnItemDataBound="rpt2_ItemDataBound">
                                                <ItemTemplate>
                                                    <table width="100%" border="0">
                                                        <tr>
                                                            <td align="right" style="width:270px">
                                                                <asp:Label runat="server" ID="LBLNOM" Font-Bold="false"></asp:Label>
                                                            </td>
                                                            <td>
                                                    <asp:HiddenField ID="rptidarchivo" runat="server" />
                                                                &nbsp;
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2">
                                                                <input id="file" type="file"  size="40" runat="server" /><br />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <FooterTemplate>
                                        <tr>
                                            <td colspan="2">
                                                <hr />
                                            </td>
                                        </tr>
                                    </table>
                                </FooterTemplate>
                            </asp:Repeater>
                        </td>
                        <td style="width: 15%">
                            &nbsp;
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
                <table width="100%">
                        
                    <tr>
                        <td align="center">
                            <asp:Button ID="btnProcesar" runat="server" CausesValidation="False" CssClass="Boton"
                                Text="Procesar" UseSubmitBehavior="False" Width="79px" OnClientClick="procesando()" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="TDCenter" align="left" colspan="2">
            </td>
        </tr>


           
                    </table>
                </div>
            </td>
        </tr>


    </table>
    <asp:Panel ID="pnlProcesando" runat="server">
			<asp:UpdateProgress ID="prsProcesando" DisplayAfter="0" runat="server">
				<ProgressTemplate>
				    <div class="TDLeft" style="position: relative; top: 30%; text-align: center">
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
