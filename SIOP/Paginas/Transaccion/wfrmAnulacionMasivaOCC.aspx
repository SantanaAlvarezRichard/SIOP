<%@ Page Language="vb" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="wfrmAnulacionMasivaOCC.aspx.vb" Inherits="SIOP.wfrmAnulacionMasivaOCC" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag" %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
    
</asp:Content>

<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    
    <script language="javascript" type="text/javascript">
        var ModalProgress;
        var total_seleccionados;

        function Buscar() {
            ModalProgress = '<%= modalProcesando.ClientID %>';
        }
      
        function Procesando() {
            var grilla = document.getElementById("<%= gvOccs.ClientID %>");
            var temp = document.getElementById("<%= hfValidacion.ClientID %>");
            temp.value = "1";
            if (grilla == null) {
                return alert("No existen registros para eliminar");
            }

            var sel;
            sel = ValidarSeleccion();

            if (sel == "2") {
                return alert("Error : Debe existir registros para poder eliminar.");
            }
            if (sel == "1") {
                return alert("Error : Debe seleccionar al menos 1 registro para eliminar.");
            }
            if (sel == "3") {
                var par = document.getElementById("<%= hfMaximoEliminaciones.ClientID %>");
                return alert("Error : El tope de registros a eliminar por acción es : " + par.value + " registros.");
            }
            if (sel != "0") {
                return alert("Error : No se puede iniciar la eliminación");
            }

            //Valida si es que ingreso algun texto que jutifique la eliminaciòn
            sel = ValidarMotivoAnulacion();
            if (sel == "1") {
                return alert("Ingrese comentario para la Anulación.");
            }

            if (confirm("¿Seguro desea iniciar la eliminación?")) {
                ModalProgress = '<%= modalProcesando.ClientID %>';
                temp.value = "0";
            }
        }

        function ValidarMotivoAnulacion() {
            var textbox = document.getElementById("<%= txtComentario.ClientID %>");
            if (textbox.value.length == 0) {
                return "1";
            }
            return "0";
        }

        function ValidarSeleccion() {
            var grid = document.getElementById("<%= gvOccs.ClientID %>");
            var cell;
            total_seleccionados = 0;
            var tope;
            var par = document.getElementById("<%= hfMaximoEliminaciones.ClientID %>");
            tope = par.value;
            if (grid.rows.length > 0) {
                for (i = 1; i < grid.rows.length; i++) {
                    cell = grid.rows[i].cells[0];
                    for (j = 0; j < cell.childNodes.length; j++) {
                        if (cell.childNodes[j].type == "checkbox") {
                            if (cell.childNodes[j].checked == true) {
                                total_seleccionados = total_seleccionados + 1;
                            }
                        }
                    }
                }
                if (total_seleccionados >= 1) {
                    if (total_seleccionados <= tope) {
                        return "0"; // existe al menos un registro seleccionado
                    }
                    else {
                        return "3"; //Si lo seleccionado es mayor al tope configurado
                    }
                }
            }
            else {
                return "2"; // la grilla se encuentra vacia
            }
            return "1"; // no se selecciono ningún registro en la grilla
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

        function VerAnulaciones() {
            var url;
            var w = 1000;
            var h = 500;
            url = 'wfrmConsultaOCCAnuladas.aspx?';
            url += 'w=' + w + '&h=' + h;
            abrirVentana(url, "", w, h, 'wfrmConsultaOCCAnuladas', true);
        }

        function cancelar() {
            window.open('wfrmAnulacionMasivaOCC.aspx', '_parent', '');

        }

    </script>
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>
    <script type="text/javascript" src="../../Scripts/jsUpdateProgress.js"></script>

    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
  
    <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
        width="100%" border="0">
        <tr>
            <td class="myHeader" align="center">
                ANULACIÒN DE OCC'S
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
        </tr>
        <tr id="trBusqueda" runat="Server" visible="true">
            <td class="TDLeft" style="padding-left: 0px; height: 56px">
                <table class="Arial10B" style="padding-left: 8px" cellspacing="0" cellpadding="0"
                    width="100%" border="0">
                    <tr>
                        <td class="TDCenter" colspan="4">
                            <table width="100%">
                                <tr id="tr2" runat="Server">
                                    <td style="width: 5%">
                                        &nbsp;
                                    </td>
                                    <td style="width: 35%" align="right">
                                        Cuenta :
                                    </td>
                                    <td style="width: 55%" class="TDLeft">
                                        
                                        <asp:TextBox ID="txtCuenta" runat="server" MaxLength="24"></asp:TextBox>
                                        &nbsp;
                                        <asp:Button ID="btnBuscar" Width="79"  runat="server" Text="Buscar" 
                                        CssClass="Boton" onclientclick="Buscar()" CausesValidation="False" 
                                            UseSubmitBehavior="False" />
                                             &nbsp; &nbsp;
                                        <asp:Button ID="btnVisualizar" Width="95"  runat="server" Text="Ver Anulaciones" 
                                        CssClass="Boton" onclientclick="VerAnulaciones()" CausesValidation="False" 
                                            UseSubmitBehavior="False" />
                                    </td>
                                    <td style="width: 5%">
                                        
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                    <tr id="trCliente" runat="server" visible ="true">
                        <td class="TDCenter" colspan="4">
                            <asp:UpdatePanel ID="updFechaCarga" runat="server">
                                <ContentTemplate>
                                    <table width="100%">
                                        <tr id="trFecCArga" runat="Server">
                                            <td style="width: 5%">
                                                &nbsp;
                                            </td>
                                            <td style="width: 35%" align="right">
                                                Cliente :
                                            </td>
                                            <td id="Td1" style="width: 55%" class="TDLeft" runat="server">
                                                <asp:Label ID="txtCliente" runat="server"></asp:Label>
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

        <tr id="trGrillaConciliacion">
            <td class="TDCenter" align="center">
                <asp:UpdatePanel ID="updGrillaConciliacion" runat="server">
                    <ContentTemplate>
                        <table width="100%" align="center">
                            <tr id="trGrilla" runat="server" align="center">
                                <td class="TDCenter" colspan="2" align="center">
                                    <div style="overflow:auto; height:200px; width: 950px">
                                        <asp:GridView ID="gvOccs" runat="server" AutoGenerateColumns="False" CaptionAlign="Left"
                                            BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" BackColor="White"
                                            CellPadding="1" GridLines="Vertical" Width="900px">
                                            <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                                            <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                                            </RowStyle>
                                            <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                                            <PagerTemplate>
                                            </PagerTemplate>
                                            <Columns>
                                                <asp:TemplateField HeaderText="">
                                                    <HeaderTemplate>
														<asp:CheckBox id="chkMarcar" onclick="javascript:seleccionarTodo(this);" ToolTip="Seleccionar Todo/Deseleccionar Todo"
															AutoPostBack="false" Runat="server" Text="" TextAlign="Right"></asp:CheckBox>
													</HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="ckbsec" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="Nro_occ" HeaderText="Nro. OCC"></asp:BoundField>
                                                <asp:BoundField DataField="Fac_seleccion" HeaderText="Fact.Seleccionada"></asp:BoundField>
                                                <asp:BoundField DataField="Periodo" HeaderText="Periodo"></asp:BoundField>
                                                <asp:BoundField DataField="Importe" HeaderText="Importe"></asp:BoundField>
                                                <asp:BoundField DataField="Nombre_occ" HeaderText="Nombre OCC" >
                                                <ItemStyle HorizontalAlign="Justify" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Comentario" HeaderText="Comentario" />
                                                <asp:BoundField DataField="Fecha_ingreso" HeaderText="Fecha Ingreso" />
                                                <asp:BoundField DataField="Cta_contable" HeaderText="Cta.Contable" />
                                                <asp:BoundField DataField="Fecha_validez" HeaderText="Fecha Validez" />
                                                <asp:BoundField DataField="facturada" HeaderText="Facturada" 
                                                    SortExpression="Occ_Facturada" />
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

       
        <tr id="trPie" runat="Server" visible="true">
            <td class="TDLeft" style="padding-left: 0px; height: 56px" colspan="2">
                 <asp:UpdatePanel ID="upnlEventos" runat="server" UpdateMode="Always">
                    <ContentTemplate>
                        <table class="Arial10B" style="padding-left: 8px" cellspacing="0" cellpadding="0"
                    width="100%" border="0">
                    <tr>
                        <td class="TDCenter" colspan="4">
                            <table width="100%">
                                <tr id="trTotal" runat="Server">
                                    <td style="width: 5%">
                                        &nbsp;
                                    </td>
                                    <td style="width: 35%" align="right">
                                        Total de Occs :
                                    </td>
                                    <td style="width: 55%" class="TDLeft">
                                        <asp:Label ID="txtTotalOccs" runat="server"></asp:Label>
                                    </td>
                                    <td style="width: 5%">
                                        &nbsp;
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                    <tr>
                        <td class="TDCenter" colspan="4">
                                    <table width="100%">
                                        <tr id="trComentario" runat="Server">
                                            <td style="width: 5%">
                                                &nbsp;
                                            </td>
                                            <td style="width: 35%" align="right">
                                                Comentario :
                                            </td>
                                            <td id="Td2" style="width: 55%" class="TDLeft" runat="server">
                                                <asp:TextBox ID="txtComentario" runat="server" Width="399px" MaxLength="200" ValidationGroup="MKE"
                                                    Style="text-align: left"></asp:TextBox>
                                            </td>
                                            <td style="width: 5%">
                                                &nbsp;
                                            </td>
                                        </tr>
                                    </table>
                        </td>
                    </tr>
                </table>
                    </ContentTemplate>
                </asp:UpdatePanel>            
            </td>
        </tr>
        

        <tr id="trAcciones" runat="Server" visible="true">
            <td class="TDCenter" style="height: 30px" align="center">
                <asp:UpdatePanel ID="upnlAcciones" runat="server" UpdateMode="Always">
                    <ContentTemplate>
                        <table width="100%">
                            <tr id="trBotones" runat="server">
                                <td align="right">
                                    <asp:Button ID="btnAccAnular" runat="server" CausesValidation="False" CssClass="Boton"
                                        Text="Eliminar" UseSubmitBehavior="False" Width="79px" 
                                        OnClientClick="Procesando()" />
                                </td>
                                <td align="left">
                                    <asp:Button ID="btnCancelar" runat="server" Width="79px" CssClass="Boton" 
                                        Text="Cancelar" onclientclick="cancelar()">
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
	<cc1:ModalPopupExtender 
        ID="modalProcesando" runat="server" TargetControlID="pnlProcesando"
		BackgroundCssClass="modalBackground" PopupControlID="pnlProcesando">
    </cc1:ModalPopupExtender>

    <asp:HiddenField ID="hfMaximoEliminaciones" runat="server" />
    <asp:HiddenField ID="hfValidacion" runat="server" />
    <asp:HiddenField ID="hfRazonSocial" runat="server" />
    <asp:HiddenField ID="hfNroCuenta" runat="server" />

</asp:Content>
