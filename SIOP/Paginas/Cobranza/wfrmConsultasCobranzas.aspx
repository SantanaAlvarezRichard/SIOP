<%@ Page Language="vb" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="wfrmConsultasCobranzas.aspx.vb"
    Inherits="SIOP.wfrmConsultasCobranzas" AspCompat="true" %>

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

        function cargando() {

            var esperando = document.getElementById("espere");
            var boton = document.getElementById("MainContent_btnBuscar");
            esperando.style.visibility = "visible";

        }

        function procesando() {

            document.getElementById('<%= btnAccProcesar.ClientID %>').value = "Procesando...";
            document.getElementById('<%= btnAccProcesar.ClientID %>').disabled = true;
            document.getElementById('<%= btnNuevaAcc.ClientID %>').disabled = true;

        }

        function ValidaProcesar() {


            var combo;
            combo = document.getElementById('<%=ddlTipoConsulta.ClientID %>');
            caso = combo.value;
            if (caso == 7) {

                var par;
                var Dias;
                var hdesc;
                var Pos;
                var Pos1;
                var fecdesde;
                var fechasta;
                var file;

                par = document.getElementById("<%= hddValidacion.ClientID %>");
                Dias = document.getElementById("<%= hddDias.ClientID %>");
                hdesc = document.getElementById("<%= hddFormatoEsc.ClientID %>");

                par.value = "1";

                ModalProgress = null;

                fecdesde = document.getElementById('<%=txtFecDesde.ClientID %>');
                file = document.getElementById('<%=fileMasivo.ClientID %>');


                if (caso == 0) {
                    par.value = "0"
                    alert("Debe elegir un tipo de consulta");
                    return false;
                }

                if (file.value == null) {
                    par.value = "0";
                    alert("El archivo seleccionado debe tener el nombre " + hdesc.value.toString());
                    return false;
                }

                if (file.value == "") {
                    par.value = "0";
                    alert("El archivo seleccionado debe tener el nombre " + hdesc.value.toString());
                    return false;
                }

                Pos = file.value.toString().lastIndexOf(".");
                if (file.value.toString().substring(Pos, Pos + 4) != ".txt") {
                    par.value = "0";
                    alert("Se debe seleccionar un archivo de carga plano.");
                    return false;
                }

                Pos1 = file.value.toString().lastIndexOf("\\");
                if  (!(file.value.toString().substring(Pos1 + 1, Pos).toString() + ".txt" === hdesc.value.toString())) {
                    par.value = "0";
                    alert("El archivo seleccionado debe tener el nombre " + hdesc.value.toString());
                    return false;
                }

                if (fecdesde.value == null) {
                    par.value = "0";
                    alert("Ingrese la fecha inicio");
                    return false;
                }

                if (fecdesde.value == "") {
                    par.value = "0";
                    alert("Ingrese la fecha inicio");
                    return false;
                }

                fechasta = document.getElementById('<%=txtFecHasta.ClientID %>');

                if (fechasta.value == null) {
                    par.value = "0";
                    alert("Ingrese la fecha final");
                    return false;
                }

                if (fechasta.value == "") {
                    par.value = "0";
                    alert("Ingrese la fecha final");
                    return false;
                }

                if (daysBetween(fechasta.value, fecdesde.value) < 0) {
                    par.value = "0";
                    alert("La fecha de inicio debe ser menor o igual a la fecha final");
                    return false;
                }

                if (daysBetween(fechasta.value, fecdesde.value) > Dias.value) {
                    par.value = "0";
                    alert("El rango máximo de días entre las fechas es: " + Dias.value);
                    return false;
                }



                document.getElementById('<%= btnAccProcesar.ClientID %>').value = "Procesando...";
                document.getElementById('<%= btnAccProcesar.ClientID %>').disabled = true;
                document.getElementById('<%= btnNuevaAcc.ClientID %>').disabled = true;

                if (par.value == "0") {
                    return false;
                }
                else {
                    return true;
                }

            } else if (caso == 0) {
                alert("Debe elegir un tipo de consulta");
                return false;
            } else {
                document.getElementById('<%= btnAccProcesar.ClientID %>').value = "Procesando...";
                document.getElementById('<%= btnAccProcesar.ClientID %>').disabled = true;
                document.getElementById('<%= btnNuevaAcc.ClientID %>').disabled = true;
                return true;
            }

           

        }

        function daysBetween(date1, date2) {
            if (date1.indexOf("-") != -1) {
                date1 = date1.split("-");
            }
            else if (date1.indexOf("/") != -1)
            { date1 = date1.split("/"); }
            else { return 0; }

            if (date2.indexOf("-") != -1)
            { date2 = date2.split("-"); }
            else if (date2.indexOf("/") != -1)
            { date2 = date2.split("/"); }
            else { return 0; }

            if (parseInt(date1[0], 10) >= 1000)
            { var sDate = new Date(date1[0] + "/" + date1[1] + "/" + date1[2]); }
            else if (parseInt(date1[2], 10) >= 1000)
            { var sDate = new Date(date1[2] + "/" + date1[1] + "/" + date1[0]); }
            else { return 0; }
            if (parseInt(date2[0], 10) >= 1000)
            { var eDate = new Date(date2[0] + "/" + date2[1] + "/" + date2[2]); }
            else if (parseInt(date2[2], 10) >= 1000)
            { var eDate = new Date(date2[2] + "/" + date2[1] + "/" + date2[0]); }
            else { return 0; }
            var one_day = 1000 * 60 * 60 * 24;
//            var daysApart = Math.abs(Math.ceil((sDate.getTime() - eDate.getTime()) / one_day));
            var daysApart = Math.ceil((sDate.getTime() - eDate.getTime()) / one_day);
            return daysApart;
        }


        function trFileVisible(a) {

            if (a == "true") {
                document.getElementById("<%=trFile.ClientID%>").style.display = "block";
            }
            else {
                document.getElementById("<%=trFile.ClientID%>").style.display = "none";
            }
        }

        function eventoSoloNumeros() {
            var key = window.event.keyCode;
            if (key < 48 || key > 57)
            { window.event.keyCode = 0; }
        }


    </script>
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
        width="100%" border="0">
        <tr>
            <td class="myHeader" align="center" colspan="2">
                CONSULTA COBRANZAS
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
                            Tipo Consulta :
                        </td>
                        <td style="width: 50%" class="TDLeft">
                            <asp:UpdatePanel ID="UpdTipoConsulta" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlTipoConsulta" runat="server" CssClass="ArialFrm" Width="220px"
                                        DataTextField="TipoAccion" DataValueField="TipoAccionId" AutoPostBack="True"
                                        onchange="procesando()">
                                    </asp:DropDownList>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="ddlTipoConsulta" />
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
                        <td id="Td1" style="width: 50%" class="TDLeft" runat="server">
                            <input id="fileMasivo" type="file" runat="server" />
                        </td>
                        <td style="width: 5%">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td class="TDCenter" colspan="4">
                            <asp:UpdatePanel ID="updCliente" runat="server">
                                <ContentTemplate>
                                    <table width="100%">
                                        <tr id="trCliente" runat="Server">
                                            <td style="width: 5%">
                                                &nbsp;
                                            </td>
                                            <td style="width: 40%" align="right">
                                                Tipo de cliente :
                                            </td>
                                            <td id="Td3" style="width: 50%" class="TDLeft" runat="server">
                                                <asp:DropDownList ID="ddlTipoCliente" Width="220px" CssClass="ArialFrm" runat="server"
                                                    Height="22px" DataTextField="TipoCliente" DataValueField="IdTipoCliente">
                                                    <asp:ListItem Value="0">[Seleccione]</asp:ListItem>
                                                    <asp:ListItem Value="1">Cliente de voz</asp:ListItem>
                                                    <asp:ListItem Value="2">Cliente de datos</asp:ListItem>
                                                    <asp:ListItem Value="3">Ambos</asp:ListItem>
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
                    <tr>
                        <td class="TDCenter" colspan="4">
                            <asp:UpdatePanel ID="updFechas" runat="server">
                                <ContentTemplate>
                                    <table width="100%">
                                        <tr id="trFechas" runat="Server">
                                            <td style="width: 5%">
                                                &nbsp;
                                            </td>
                                            <td style="width: 40%" align="right">
                                                Fecha :
                                            </td>
                                            <td id="Td2" style="width: 50%" class="TDLeft" runat="server">
                                                <asp:TextBox ID="txtFecDesde" runat="server" Width="80px" MaxLength="10" ValidationGroup="MKE"
                                                    Style="text-align: center" ReadOnly="True"></asp:TextBox>
                                                <rjs:PopCalendar ID="pcalFecDesde" runat="server" Control="txtFecDesde" Move="True"
                                                    Separator="/" Shadow="True" />
                                                &nbsp;&nbsp;-&nbsp;&nbsp;
                                                <asp:TextBox ID="txtFecHasta" runat="server" Width="80px" MaxLength="10" ValidationGroup="MKE"
                                                    Style="text-align: center" ReadOnly="True"></asp:TextBox>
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
                    <tr>
                        <td class="TDCenter" colspan="4">
                            <asp:UpdatePanel ID="updDiasSaldo" runat="server">
                                <ContentTemplate>
                                    <table width="100%">
                                        <tr id="trDiasSaldo" runat="Server">
                                            <td style="width: 5%">
                                                &nbsp;
                                            </td>
                                            <td style="width: 40%" align="right">
                                                Dias Vencidos:
                                            </td>
                                            <td style="width: 50%" class="TDLeft" runat="server">
                                                <asp:TextBox ID="txtDias" runat="server" Width="80px" onkeypress="eventoSoloNumeros()"
                                                    MaxLength="10" ValidationGroup="MKE" Style="text-align: center">
                                                </asp:TextBox>
                                                &nbsp;&nbsp; Saldo Doc: &nbsp;&nbsp;
                                                <asp:TextBox ID="txtSaldo" runat="server" Width="80px" onkeypress="eventoSoloNumeros()"
                                                    MaxLength="10" ValidationGroup="MKE" Style="text-align: center">
                                                </asp:TextBox>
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
                <asp:UpdatePanel ID="updGrillaCampana" runat="server">
                    <ContentTemplate>
                        <table width="100%" align="center">
                            <tr id="trGrilla" runat="server">
                                <td class="TDCenter" colspan="2">
                                    <div style="overflow: auto; height: 150px; width: 420px; border-style: ridge; border-width: 1px;
                                        border-color: darkblue">
                                        <asp:GridView ID="gvCampana" runat="server" AutoGenerateColumns="False" CaptionAlign="Left"
                                            BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" BackColor="White"
                                            CellPadding="1" GridLines="Vertical" AllowPaging="True" Width="400px" PageSize="100">
                                            <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                                            <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                                            </RowStyle>
                                            <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                                            <PagerTemplate>
                                            </PagerTemplate>
                                            <Columns>
                                                <asp:BoundField HeaderText="Campaña" DataField="campana"></asp:BoundField>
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
            <td class="TDCenter" colspan="2">
                <asp:UpdatePanel ID="updGrilla" runat="server">
                    <ContentTemplate>
                        <table width="100%" align="center">
                            <tr id="trGrillasegm" runat="server">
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
            <td class="TDCenter" align="left" colspan="2">
            </td>
        </tr>
        <tr>
            <td class="TDCenter" style="height: 30px" align="center" colspan="2">
                <table width="100%">
                    <tr>
                        <td align="right">
                            <asp:Button ID="btnAccProcesar" runat="server" Text="Procesar" CssClass="Boton" UseSubmitBehavior="false"
                                OnClientClick="if(!ValidaProcesar()) return;"></asp:Button>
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
    <asp:HiddenField ID="hddDias" runat="server" />
    <asp:HiddenField ID="hddFormatoEsc" runat="server" />
</asp:Content>
