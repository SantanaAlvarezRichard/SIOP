<%@ Page Language="vb" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="wfrmConsultar_ClientesPortados.aspx.vb"
    Inherits="SIOP.wfrmConsultar_ClientesPortados" %>
    
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
    TagPrefix="rjs" %>
<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>
    <script type="text/javascript" src="../../Scripts/jquery/jquery-1.7.2.min.js"></script>
    <script type="text/javascript" src="../../Scripts/jquery/jquery.validate.min.js"></script>
    <script type="text/javascript" src="../../Scripts/paginas/wfrmReporteSaldosAFavor.aspx.js"></script>
    <script type="text/javascript">

        function eventoSoloNumeros() {
            var key = window.event.keyCode;
            if (key < 48 || key > 57)
            { window.event.keyCode = 0; }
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
            postBackElement = args.get_postBackElement();
            if (postBackElement.id == '<%=btnBuscar.ClientID %>') {
                $find(ModalProgress).show();
            }

        }

        function endReq(sender, args) {
            // ocultar popup de progreso
            $find(ModalProgress).hide();
        }

        function ChangeAllChecks(chk) {
         
         ChangeAllChecks(chk);

                }
            
         function ChangeAllChecks(chk) {
             var tabla = document.getElementById('<%=dgClientesPort.ClientID %>');


             celdas = tabla.cells;
             for (i = 0; i <= celdas.length - 1; i++) {
                 if (celdas[i].firstChild.type == "checkbox" && celdas[i].firstChild.checked != chk.checked) {

 
                     celdas[i].firstChild.click();
                 
                     
                 }
             }
         }

         function f_MostrarResultados() {

             $("#RowResultados").css({ 'display': 'inline' });

         }

         function f_OcultarResultados() {

             $("#RowResultados").css({ 'display': 'none' });

         }

 
        var ModalProgress = '<%=modalProcesando.ClientID %>';
    </script>
    <style type="text/css">
        .tbl_detalle
        {
            width: 100%;
            background: #fffaf6;
            border: 1px solid #ccc;
            font-family: Calibri;
            font-weight: bold;
            border-collapse: collapse;
        }
        
        .tbl_detalle th
        {
            padding: 4px 0 4px 0;
        }
        
        .tbl_detalle td
        {
            font-size: 10px;
            padding: 3px 0 3px 0;
            font-weight: bold;
            color: #444;
        }
        
        .GridPager a, .GridPager span
        {
            display: block;
            height: 15px;
            width: 15px;
            font-weight: bold;
            text-align: center;
            text-decoration: none;
        }
        .GridPager a
        {
            background-color: #f5f5f5;
            color: #969696;
            border: 1px solid #969696;
        }
        .GridPager span
        {
            background-color: #A1DCF2;
            color: #000;
            border: 1px solid #3AC0F2;
        }
        legend
        {
            font-size: 11px;
            color: #333;
            font-family: arial;
            text-decoration: none;
            font-weight: bold;
        }
        .contenedor
        {
            border: 1px solid #ccc;
            background: #f1f0ee;
            width: 1024px;
            padding: 0px;
            text-align: left;
            margin: 0 auto;
        }
    </style>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true" EnablePageMethods="true">
    </asp:ScriptManager>
     <asp:Literal ID="ltrmensaje" runat="server"></asp:Literal>
    <div class="contenedor" style="padding: 0px;">
        <asp:UpdatePanel ID="upConsultar" runat="server" UpdateMode="Always">
            <ContentTemplate>
                <table id="table-main" style="width: 100%;">
                    <tr>
                        <td colspan="14">
                            <table id="table-title" class="myHeader TituloConsulta" style="width: 100%; text-align: center;
                                padding: 5px 0px 5px 0px;">
                                <tr>
                                    <td>
                                        Clientes Portados
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 5px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 5%;">
                        </td>
                        <td colspan="4" style="width: 30%; text-align: center;">
                            <table>
                                <tr>
                                    <td>
                                        <fieldset>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td style="width: 100px; text-align: right" class="Arial10B">
                                                        Linea:
                                                    </td>
                                                    <td style="text-align: left;">
                                                        <asp:TextBox ID="txtLinea" CssClass="clsInputEnableB"  onkeypress="eventoSoloNumeros()"
                                                            runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <fieldset>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td style="width: 100px; text-align: center;" class="Arial10B">
                                                        Tipo Doc:
                                                    </td>
                                                    <td style="width: 100px; text-align: center;">
                                                        <asp:DropDownList ID="ddlTipoDocIdentidad" CssClass="clsInputEnableB" runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:TextBox ID="txtNumDocIdentidad" CssClass="clsInputEnableB" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <fieldset>
                                            <legend>Fecha Portabilidad:</legend>
                                            <table>
                                                <tr>
                                                    <td style="width: 100px; text-align: right" class="Arial10B">
                                                        Desde:
                                                    </td>
                                                    <td style="text-align: left;">
                                                        <asp:TextBox ID="txtDesde" CssClass="clsInputEnableB" runat="server"></asp:TextBox>
                                                    </td>
                                                    <td>
                                                        <rjs:PopCalendar ID="PopCalendar1" runat="server" Control="txtDesde" Separator="/"
                                                            AutoPostBack="True" />
                                                    </td>
                                                    <td style="width: 100px; text-align: right" class="Arial10B">
                                                        Hasta:
                                                    </td>
                                                    <td style="text-align: left;">
                                                        <asp:TextBox ID="txtHasta" CssClass="clsInputEnableB" runat="server"></asp:TextBox>
                                                    </td>
                                                    <td>
                                                        <rjs:PopCalendar ID="PopCalendar2" runat="server" Control="txtHasta" Separator="/"
                                                            AutoPostBack="True" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td colspan="4" style="width: 30%;">
                            <table style="width: 100%; text-align: center;">
                                <tr>
                                    <td colspan="2">
                                        <fieldset>
                                            <table style="width: 100%; text-align: center;">
                                                <tr>
                                                    <td style="width: 100px; text-align: right" class="Arial10B">
                                                        Operador:
                                                    </td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlTipoOperador" CssClass="clsInputEnableB" runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <fieldset style="padding: 12px 0px 12px 0px;">
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkSinServActivos" runat="server" />
                                                    </td>
                                                    <td style="width: 160px; text-align: left" class="Arial10B">
                                                        Sin Servicios Activos
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkSinReclamos" runat="server" />
                                                    </td>
                                                    <td style="width: 160px; text-align: left" class="Arial10B">
                                                        Sin Reclamos
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                    <td>
                                        <fieldset style="padding: 12px 0px 12px 0px;">
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkPortIn" runat="server" />
                                                    </td>
                                                    <td style="width: 100px; text-align: left" class="Arial10B">
                                                        Port IN
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkPortOut" runat="server" />
                                                    </td>
                                                    <td style="width: 100px; text-align: left" class="Arial10B">
                                                        Port Out
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td colspan="4" style="width: 30%;">
                            <table style="width: 100%; text-align: center;">
                                <tr>
                                    <td style="width: 100%; text-align: center;">
                                        <fieldset>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center;" class="Arial10B">
                                                        Gestionado Entre:
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtMin" Width="30" CssClass="clsInputEnableB" 
                                                            runat="server" onkeypress="eventoSoloNumeros()"></asp:TextBox>
                                                    </td>
                                                    <td style="text-align: center" class="Arial10B">
                                                        y
                                                    </td>
                                                    <td style="text-align: left;">
                                                        <asp:TextBox ID="txtMax" Width="30"  CssClass="clsInputEnableB"
                                                            runat="server" onkeypress="eventoSoloNumeros()"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <fieldset>
                                            <table style="width: 100%; text-align: center;">
                                                <tr>
                                                    <td style="text-align: right;" class="Arial10B">
                                                        Tipo de Estado:
                                                    </td>
                                                    <td style="text-align: left;">
                                                        <asp:DropDownList ID="ddlTipoEstado" Style="width: 100px;" runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <fieldset>
                                            <table style="width: 100%; text-align: center;">
                                                <tr>
                                                    <td style="text-align: right" class="Arial10B">
                                                        Deuda Mayor a:
                                                    </td>
                                                    <td style="text-align: left;">
                                                        <asp:TextBox ID="txtDeuda" CssClass="clsInputEnableB" onkeypress="eventoSoloNumeros()"  runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td style="width: 5%;">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="14">
                            <table style="width: 100%; text-align: center;">
                                <tr>
                                    <td style="width: 50%; text-align: right;">
                                        <asp:Button ID="btnBuscar" Text="Buscar" Width="80" CssClass="Boton" runat="server" OnClientClick="javascript:EjecutarPopupProgress();"/>
                                    </td>
                                    <td style="width: 50%; text-align: left;">
                                        <asp:Button ID="btnExportar" Text="Exportar" Width="80" CssClass="Boton" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="14">
                            <table style="width: 100%; text-align: center;">
                                <tr>
                                    <td>
                                        <table style="width: 100%; text-align: center;">
                                            <tr>
                                                <td>
                                                    <asp:GridView ID="dgClientesPort" CssClass="tbl_detalle" runat="server" DataKeyNames="CustomerId,TipoDocumentoIden,TipoPort" 
                                                        AutoGenerateColumns="false" BorderColor="#C9DFFD"  Width="100%">
                                                        <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                                                        <RowStyle Font-Size="9px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                                                        </RowStyle>
                                                        <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                                                        <Columns>
                                                            <asp:BoundField ItemStyle-HorizontalAlign="Center" Visible="false" HeaderText="CustomerId" DataField="CustomerId">
                                                            </asp:BoundField>
                                                            <asp:BoundField ItemStyle-HorizontalAlign="Center" Visible="false" HeaderText="TipoDocId" DataField="TipoDocumentoIden">
                                                            </asp:BoundField>
                                                            <asp:BoundField ItemStyle-HorizontalAlign="Center" Visible="false" HeaderText="Tipo Portabilidad" DataField="TipoPort">
                                                            </asp:BoundField>
                                                            <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Nombre Cliente" DataField="Cliente">
                                                            </asp:BoundField>
                                                            <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Tipo Doc. Ident" DataField="TipoDocumentoDesc">
                                                            </asp:BoundField>
                                                            <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Numero Doc. Ident" DataField="NroDocumentoIden">
                                                            </asp:BoundField>
                                                            <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Linea" DataField="NroLinea">
                                                            </asp:BoundField>
                                                            <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Nro Recibo" DataField="Recibo">
                                                            </asp:BoundField>
                                                            <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Importe Deuda" DataField="Deuda">
                                                            </asp:BoundField>
                                                            <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Fecha Port." DataField="FechaPortabilidad">
                                                            </asp:BoundField>
                                                            <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Fecha Des.Linea" DataField="FechaDesacLinea">
                                                            </asp:BoundField>
                                                        
                                                            <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Estado" DataField="EstadoDesc">
                                                            </asp:BoundField>
                                                            <asp:TemplateField HeaderStyle-Width="10%" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="#999999">
                                                                <HeaderTemplate>
                                                                    Eliminar
                                                                    <asp:CheckBox ID="chkEliminarAll" onClick="ChangeAllChecks(this)" runat="server" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkEliminarRow" runat="server" Enabled='<%# Convert.ToBoolean(Convert.ToInt32(IIF(DataBinder.Eval(Container.DataItem , "Estado").Equals("0"),0,1)))%>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>                                                       
                                                        <EmptyDataTemplate>
                                                            <strong>
                                                                <asp:Label ID="Label21" Style="color: Red; font-size: 12px; text-align: center; width: 100%;
                                                                    font-family: Calibri;" runat="server" Text="No se encontraron Registros." />
                                                            </strong>
                                                        </EmptyDataTemplate>
                                                    </asp:GridView>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr id="RowResultados" style="display: none;">
                                    <td>
                                     <asp:UpdatePanel ID="up_Opciones" runat="server" UpdateMode="Always">
                                        <ContentTemplate>
                                        <table style="width: 100%; text-align: center;">
                                            <tr>
                                                <td style="width: 50%; text-align: right;">
                                                    <asp:Button ID="btnEliminar" CssClass="Boton" Width="80" Text="Eliminar" runat="server" />
                                                </td>
                                                <td style="width: 50%; text-align: left;">
                                                    <asp:Button ID="btnSalir" CssClass="Boton" Width="80" Text="Salir" runat="server" />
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
                </table>
                 <table style="width: 100%;">
        <tr>
            <td>
                <asp:Panel ID="pnlProcesando" runat="server" CssClass="updateProgressCONC">
                    <asp:UpdateProgress ID="uProgressPagos" DisplayAfter="0" runat="server">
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
            </td>
        </tr>
    </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

</asp:Content>
