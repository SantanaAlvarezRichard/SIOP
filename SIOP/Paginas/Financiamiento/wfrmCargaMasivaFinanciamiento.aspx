<%@ Page Language="vb" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="wfrmCargaMasivaFinanciamiento.aspx.vb"
    Inherits="SIOP.wfrmCargaMasivaFinanciamiento" AspCompat="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
    TagPrefix="rjs" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag" %>
<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .style2
        {
            width: 215px;
        }
        .style4
        {
            width: 18%;
        }
        .style5
        {
            font-size: 11px;
            color: navy;
            font-family: Arial;
            text-decoration: none;
            font-weight: bold;
            text-align: left;
            vertical-align: middle;
            width: 24%;
        }
        .style6
        {
            width: 121px;
        }
        .style7
        {
            width: 8%;
        }
        .style8
        {
            width: 84%;
        }
        .BotonMenu
        {
            border-right: #95b7f3 1px solid;
            border-top: #95b7f3 1px solid;
            font-weight: bold;
            font-size: 14px;
            margin: 4px 2px;
            border-left: #95b7f3 1px solid;
            cursor: hand;
            color: #003399;
            border-bottom: #95b7f3 1px solid;
            font-family: Verdana;
            background-color: white;
            text-align: center;
            text-decoration: none;
            background-repeat: repeat-x; /*background-color: #e9f2fe;*/
            border-color: #95b7f3;
            border-radius: 50%:
        }
    </style>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js">
    </script>
    <script type="text/javascript" src="../../Scripts/jsUpdateProgress.js"></script>
    <script language="javascript" type="text/javascript">

    </script>
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
        width="100%" border="0">
        <tr>
            <td align="center">
            </td>
            <td align="left">
                <div class="separar">
                    &nbsp;</div>
                <fieldset class="fieldsetTabla">
                    <asp:Button ID="Button1" runat="server" Text="Carga Masiva" CssClass="BotonMenu" />
                    <asp:Button ID="Button2" runat="server" Text="Consulta" CssClass="BotonMenu" />
                    <hr color="#003399" width="100%"/>
                    <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">
                        <asp:View ID="View1" runat="server">
                            <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
                                width="100%" border="0">
                                <tr>
                                    <td class="myHeader" align="center" colspan="2">
                                        CARGA MASIVA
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
                                                    Adjuntar archivo cabecera :
                                                </td>
                                                <td id="Td1" style="width: 50%" class="TDLeft" runat="server">
                                                    <input id="fileMasivoCab" type="file" runat="server" />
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
                                                    Adjuntar archivo detalle :
                                                </td>
                                                <td id="Td2" style="width: 50%" class="TDLeft" runat="server">
                                                    <input id="fileMasivoDet" type="file" runat="server" />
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
                                                            &nbsp;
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
                                                        Text="Procesar" UseSubmitBehavior="False" Width="79px" />
                                                </td>
                                                <td align="left">
                                                    <asp:Button ID="btnLimpiar" runat="server" Width="79px" CssClass="Boton" Text="Limpiar">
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
                        </asp:View>
                        <asp:View ID="View2" runat="server">
                            <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
                                width="100%" border="0" class="Arial10B">
                                <tr>
                                    <td class="myHeader" align="center" colspan="5">
                                        BUSQUEDA
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="5">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td class="style2">
                                    </td>
                                    <td align="center" class="style4">
                                        Ingresar CustomerId:&nbsp;&nbsp;&nbsp;
                                    </td>
                                    <td id="Td3" class="style5" runat="server">
                                        <asp:TextBox ID="txtCustomerId" runat="server" Width="94%" Font-Size="10px" MaxLength="100"
                                            TabIndex="3" />
                                        <asp:RegularExpressionValidator ID="RevSoloNumeros" ValidationExpression="[0-9]*"
                                            ControlToValidate="txtCustomerId" ErrorMessage="Ingresar solo Números" Display="Dynamic"
                                            runat="server" ForeColor="Red" Font-Bold="False" />
                                    </td>
                                    <td class="style6">
                                        <asp:Button ID="btnBuscar_v1" runat="server" class="Boton" Height="23px" Text="Buscar"
                                            Width="100%" TabIndex="5" />
                                    </td>
                                    <td class="style2">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="TDCenter" align="left" colspan="5">
                                        <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
                                            width="100%" border="0" class="Arial10B">
                                            <tr>
                                                <td colspan="5">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center" class="style7">
                                                </td>
                                                <td align="center" colspan="3" class="style8">
                                                    <fieldset class="fieldsetTabla">
                                                        <legend>Resultado de la búsqueda Cabecera</legend>
                                                        <div class="separar">
                                                            &nbsp;</div>
                                                        <div id="idTabla" runat="server" class="panelTabla-4">
                                                            <div style="overflow-x: hidden; overflow-y: auto; height: 80px; width: 100%;">
                                                                <div class="panelTablaReg-4">
                                                                    <asp:GridView ID="gvListaFinanciamientoCabecera" runat="server" AutoGenerateColumns="False"
                                                                        BackColor="White" BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px"
                                                                        CaptionAlign="Left" CellPadding="1" GridLines="Vertical" Width="91%" AllowSorting="True"
                                                                        TabIndex="1" PageSize="1" Height="16px">
                                                                        <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                                                        <HeaderStyle CssClass="MyDataGridHeader" />
                                                                        <Columns>
                                                                            <asp:BoundField HeaderText="Tipo Documento" DataField="tipoDocCliente">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="50px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Nro. Documento" DataField="nroDocCliente">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="105px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Mon. Deuda" DataField="montoDeuda">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="190px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Cuota Inicial" DataField="cuotaInicial">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="105px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Monto Financiar" DataField="montoFinanciar">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="130px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Total Cuotas" DataField="totalCuotas">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="130px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Valor Cuota" DataField="valorCuota">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="130px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Cuota Desbloqueo" DataField="cuotaDesbloqueo">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="130px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Usuario" DataField="createdBy">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="130px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Correo" DataField="correoCliente">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="130px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Est. Proceso" DataField="estado">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="130px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Fec. Registro" DataField="creacionDate">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="130px" />
                                                                            </asp:BoundField>
                                                                        </Columns>
                                                                        <EmptyDataTemplate>
                                                                            <em>No existe información a mostrar.</em>
                                                                        </EmptyDataTemplate>
                                                                        <PagerStyle CssClass="pagerStyle" />
                                                                        <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                                                        <SelectedRowStyle BackColor="#009999" ForeColor="#CCFF99" />
                                                                    </asp:GridView>
                                                                </div>
                                                                <!--  fin div panelTablaReg  -->
                                                            </div>
                                                            <!-- fin overflow -->
                                                        </div>
                                                        <!--  fin div panelTabla  -->
                                                        <div class="separar">
                                                            &nbsp;</div>
                                                    </fieldset>
                                                </td>
                                                <td align="center" width="10%">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="5">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="TDCenter" align="left" colspan="5">
                                        <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
                                            width="100%" border="0" class="Arial10B">
                                            <tr>
                                                <td colspan="5">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center" class="style7">
                                                </td>
                                                <td align="center" colspan="3" class="style8">
                                                    <fieldset class="fieldsetTabla">
                                                        <legend>Resultado de la búsqueda Detalle</legend>
                                                        <div class="separar">
                                                            &nbsp;</div>
                                                        <div id="Div1" runat="server" class="panelTabla-4">
                                                            <div style="overflow-x: hidden; overflow-y: auto; height: 180px; width: 100%;">
                                                                <div class="panelTablaReg-4">
                                                                    <asp:GridView ID="gvListaFinanciamientoDetalle" runat="server" AutoGenerateColumns="False"
                                                                        BackColor="White" BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px"
                                                                        CaptionAlign="Left" CellPadding="1" GridLines="Vertical" Width="100%" AllowSorting="True"
                                                                        TabIndex="6" PageSize="10">
                                                                        <AlternatingRowStyle BackColor="#E2F0FE" />
                                                                        <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                                                        <HeaderStyle CssClass="MyDataGridHeader" />
                                                                        <Columns>
                                                                            <asp:BoundField HeaderText="Nro. Recibo" DataField="nroDocumento">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="50px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Fec. Emisión" DataField="emision">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="100px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Fec. Vencimiento" DataField="vencimiento">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="100px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Moneda" DataField="moneda">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="100px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Monto Facturado" DataField="montoFac">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="100px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Saldo" DataField="saldo">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="100px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Reclamo" DataField="reclamo">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="130px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Tipo Producto" DataField="tipoProducto">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="150px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Familia" DataField="familia">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="130px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Monto Financiar" DataField="montoFinanciar">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="100px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="Tipo Documento" DataField="tipoDocumento">
                                                                                <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="100px" />
                                                                            </asp:BoundField>
                                                                        </Columns>
                                                                        <EmptyDataTemplate>
                                                                            <em>No existe información a mostrar.</em>
                                                                        </EmptyDataTemplate>
                                                                        <PagerStyle CssClass="pagerStyle" />
                                                                        <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                                                        <SelectedRowStyle BackColor="#009999" ForeColor="#CCFF99" />
                                                                    </asp:GridView>
                                                                </div>
                                                                <!--  fin div panelTablaReg  -->
                                                            </div>
                                                            <!-- fin overflow -->
                                                        </div>
                                                        <!--  fin div panelTabla  -->
                                                        <div class="separar">
                                                            &nbsp;</div>
                                                    </fieldset>
                                                </td>
                                                <td align="center" width="10%">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="5">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="5">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </asp:View>
                    </asp:MultiView>
                </fieldset>
                <div class="separar">
                    &nbsp;</div>
            </td>
            <td align="center">
            </td>
        </tr>
    </table>
</asp:Content>
