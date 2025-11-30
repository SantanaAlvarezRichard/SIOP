<%@ Page Language="vb" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="wfrmAccionesMasivas.aspx.vb"
    Inherits="SIOP.wfrmAccionesMasivas" AspCompat="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
    TagPrefix="rjs" %>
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

        function cargando() {
            var esperando = document.getElementById("espere");
            var boton = document.getElementById("MainContent_btnBuscar");

            esperando.style.visibility = "visible";
        } 
        //nhuaringa AccCobranza
        function procesando() {
            var combo;
            var file;
            combo = document.getElementById('<%=ddlTipoAccion.ClientID %>');
            caso = combo.value;
            if (caso == 1 || caso == 2 || caso == 3 || caso == 4) {
                try {
                    file = document.getElementById('<%=fileMasivo.ClientID %>');

                    if (file.value == null) {                      
                        par.value = "0";
                        alert("Debe seleccionar un archivo.");
                        return false;
        }

                    if (file.value == "") {                      
                        par.value = "0";
                        alert("Debe seleccionar un archivo.");
                        return false;
                    }
                }
                catch (err) {

                }
            document.getElementById('<%= btnAccProcesar.ClientID %>').value = "Procesando...";
            document.getElementById('<%= btnAccProcesar.ClientID %>').disabled = true;
            document.getElementById('<%= btnNuevaAcc.ClientID %>').disabled = true;
            }

        }

        function trFileVisible(a) {

            if (a == "true") {
                document.getElementById("<%=trFile.ClientID%>").style.display = "block";
            }
            else {
                document.getElementById("<%=trFile.ClientID%>").style.display = "none";
            }
        }

    </script>
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
        width="100%" border="0">
        <tr>
            <td class="myHeader" align="center" colspan="2">
                ACCIONES MASIVAS
            </td>
        </tr>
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
                        <td style="width: 5%">
                            &nbsp;
                        </td>
                        <td style="width: 40%" align="right">
                            Tipo Accion :
                        </td>
                        <td style="width: 50%" class="TDLeft" runat="server">
                            <asp:UpdatePanel ID="UpdTipoAccion" runat="server" ChildrenAsTriggers="true">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlTipoAccion" runat="server" CssClass="ArialFrm" Width="220px"
                                        DataTextField="TipoAccion" DataValueField="TipoAccionId" AutoPostBack="True"
                                        onchange="procesando()">
                                    </asp:DropDownList>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="ddlTipoAccion" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td style="width: 5%">
                            &nbsp;
                        </td>
                    </tr>
                    <tr id="trFile" runat="server">
                        <td style="width: 5%">
                            &nbsp;
                        </td>
                        <td style="width: 40%" align="right">
                            Adjuntar archivo :
                        </td>
                        <td style="width: 50%" class="TDLeft" runat="server">
                            <input id="fileMasivo" type="file" runat="server" />
                        </td>
                        <td style="width: 5%">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6">
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="TDCenter" colspan="2">
                <asp:UpdatePanel ID="updGrilla" runat="server">
                    <ContentTemplate>
                        <table width="100%" align="center">
                            <tr id="trGrilla" runat="server">
                                <td class="TDCenter" colspan="2">
                                    <div style="overflow: auto; height: 150px; width: 420px; border-style: ridge; border-width: 1px;
                                        border-color: darkblue">
                                        <asp:GridView ID="gvSegmento" runat="server" AutoGenerateColumns="False" CaptionAlign="Left"
                                            BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" BackColor="White"
                                            CellPadding="1" GridLines="Vertical" AllowPaging="True" Width="400px" PageSize="100">
                                            <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                                            <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                                            </RowStyle>
                                            <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                                            <PagerTemplate>
                                            </PagerTemplate>
                                            <Columns>
                                                <asp:BoundField HeaderText="Codigo" DataField="CodSegmento"></asp:BoundField>
                                                <asp:BoundField HeaderText="Segmento" DataField="nombres"></asp:BoundField>
                                                <asp:TemplateField ItemStyle-Width="10px" HeaderText="Todo">
                                                    <HeaderTemplate>
                                                        <asp:CheckBox ID="chkMarcar" Checked="false" onclick="javascript:seleccionarTodo(this);"
                                                            ToolTip="Seleccionar Todo/Deseleccionar Todo" AutoPostBack="false" runat="server"
                                                            Text="" TextAlign="Right"></asp:CheckBox>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="CheckBoxSelected" runat="server" />
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Left" />
                                                    <ItemStyle Width="10px" HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="TDCenter" style="height: 30px" align="center" colspan="2">
                <table width="100%">
                    <tr>
                        <td align="right">
                            <asp:Button ID="btnAccProcesar" runat="server" CausesValidation="False" CssClass="Boton"
                                Text="Procesar" UseSubmitBehavior="False" Width="79px" OnClientClick="procesando()" />
                        </td>
                        <td align="left">
                            <asp:Button ID="btnNuevaAcc" runat="server" Width="79px" CssClass="Boton" Text="Nueva Acc.">
                            </asp:Button>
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
    <asp:Panel ID="pnlProcesando" runat="server">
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
