<%@ Page Language="vb"  MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="wrfmReportePagosDoble.aspx.vb" Inherits="SIOP.wrfmReportePagosDoble" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
TagPrefix="rjs" %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">

<script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>
<script type="text/javascript" src="../../Scripts/jquery/jquery-1.7.2.min.js"></script>
<script type="text/javascript" src="../../Scripts/jquery/jquery.validate.min.js"></script>
<script type="text/javascript" src="../../Scripts/paginas/wfrmReporteSaldosAFavor.aspx.js"></script>


    <style type="text/css">
    .tbl_detalle { 
    width: 100%;
    background: #fffaf6;
    border: 1px solid #ccc;
    font-family: Calibri;
    font-weight:bold;
    border-collapse: collapse;
}

    .tbl_detalle th {      
        padding: 4px 0 4px 0;   
     
    }

    .tbl_detalle td 
    {
        
        font-size: 10px; 
        padding: 3px 0 3px 0;
        font-weight:bold;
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
    </style>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <script language="javascript" type="text/javascript">
    
    </script>
    <script type="text/javascript">

        var postBackElement;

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
            if (postBackElement.id == '<%=btnBuscar.ClientID %>' || postBackElement.id == '<%=btnExportar.ClientID %>') {
                $find(ModalProgress).show();
            }
            
        }

        function endReq(sender, args) {
            // ocultar popup de progreso
            $find(ModalProgress).hide();
        }

        var ModalProgress = '<%=modalProcesando.ClientID %>';
    </script>
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="uPanBusqueda" runat="server">
        <ContentTemplate>
            <table style="width: 100%; border: 1px solid #acacac;">
                <tr>
                    <td colspan="9" style="width: 100%; text-align: center; padding: 12px 0px 12px 0px;"
                        class="myHeader TituloConsulta">
                        Reporte de pagos Doble por débito automático
                    </td>
                </tr>
                  <tr>
                    <td colspan="9" style="height: 10px;">
                    </td>
                </tr>
                <tr>
                    <td style="width: 20%;">
                    </td>
                    <td style="width: 12%; text-align: right" class="Arial10B">
                        Fecha de Inicio:
                    </td>
                    <td style="width: 8%; text-align: right;">
                        <asp:TextBox ID="txtFechaInicio" onkeypress="javascript:fc_Slash(this.id, '/');"
                            onblur="javascript:fc_ValidaFechaOnblur(this.id);" runat="server" CssClass="clsInputEnableB"></asp:TextBox>
                    </td>
                    <td style="width: 5%; text-align: left;">
                        <rjs:PopCalendar ID="PopCalendar1" runat="server" Control="txtFechaInicio" Separator="/"
                            AutoPostBack="True" />
                    </td>
                    <td style="width: 12%; text-align: right" class="Arial10B">
                        Fecha de Fin:
                    </td>
                    <td style="width: 8%; text-align: right;">
                        <asp:TextBox ID="txtFechaFin" runat="server" onkeypress="javascript:fc_Slash(this.id, '/');"
                            onblur="javascript:fc_ValidaFechaOnblur(this.id);" CssClass="clsInputEnableB"></asp:TextBox>
                    </td>
                    <td style="width: 5%; text-align: left">
                        <rjs:PopCalendar ID="PopCalendar2" runat="server" Control="txtFechaFin" Separator="/"
                            AutoPostBack="True" />
                    </td>
                    <td style="width: 10%; text-align: center">
                        <asp:Button ID="btnBuscar" runat="server" Width="70px" CssClass="Boton" Text="Buscar"
                            OnClientClick="javascript:EjecutarPopupProgress();" />
                    </td>
                    <td style="width: 20%;">
                    </td>
                </tr>
                <tr>
                    <td colspan="9" style="height: 10px;">
                    </td>
                </tr>
                <tr>
                    <td style="width: 20%;">
                    </td>
                    <td colspan="7" style="width: 60%; text-align:center;" >
                        <asp:GridView ID="dgPagosDobles" CssClass="tbl_detalle" OnPageIndexChanging="dgPagosDobles_PageIndexChanging"
                            PageSize="15" runat="server" AutoGenerateColumns="false" 
                            BorderColor="#C9DFFD" AllowPaging="True" Width="100%">
                            <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                            <RowStyle Font-Size="9px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                            </RowStyle>                           
                             <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                            <Columns>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Código de Cuenta del Cliente" DataField="Cuenta"></asp:BoundField>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Fecha de Último pago realizado por débito" DataField="FechaUltimoPago">
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Importe en Soles" DataField="ImporteSoles"></asp:BoundField>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Importe en Dólares" DataField="ImporteDolares"></asp:BoundField>
                            </Columns>
                            <PagerStyle  HorizontalAlign="Right" CssClass = "GridPager" ></PagerStyle>
                                   
                       
                            <EmptyDataTemplate>
                                <strong>
                                    <asp:Label ID="Label21" Style="color: Red; font-size: 12px; text-align:center; width:100%; font-family: Calibri;"
                                        runat="server" Text="No se encontraron pagos." />
                                </strong>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </td>
                    <td style="width: 20%;">
                    </td>
                </tr>
                <tr>
                    <td colspan="9" style="height: 10px;">
                    </td>
                </tr>
                <tr>
                    <td style="width: 20%;">
                    </td>
                    <td colspan="7" style="width: 60%; text-align: center;">
                        <table style="width: 100%; text-align: center;">
                            <tr>
                                <td style="width: 45%; text-align: right">
                                    <asp:Button ID="btnSalir" runat="server" Width="70px" CssClass="Boton" Text="Salir"
                                        OnClientClick="javascript:EjecutarPopupProgress();" />
                                </td>
                                <td style="width: 10%;">
                                </td>
                                <td style="width: 45%; text-align: left">
                                <asp:Button 
                                                ID="btnExportar" runat="server" Width="79px" CssClass="Boton" Text="Exportar" OnClientClick="javascript:EjecutarPopupProgress();"
                                          />
                                     
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td style="width: 20%;">
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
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
</asp:Content>
