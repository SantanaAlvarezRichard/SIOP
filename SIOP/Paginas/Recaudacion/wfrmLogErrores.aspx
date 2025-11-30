<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="wfrmLogErrores.aspx.vb" Inherits="SIOP.wfrmLogErrores" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag"  %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl" TagPrefix="rjs" %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="server">

<script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>

    <style type="text/css">
        .hidencol
        {
            display:none;
        }
        </style>

<script language="javascript" type="text/javascript">
    function limpiar() {
        var par = document.getElementById("<%= lblMensaje.ClientID %>");
        par.value = "";
    }
</script>

</asp:Content>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>

<table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="myHeader" align="center">
                LOG DE ERRORES
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
        </tr>
        <tr>
            <td style="padding-left: 0px; " align="center">
                 <asp:UpdatePanel ID="upMenu" runat="server">
                    <ContentTemplate>
                        <table class="Arial10B" style="padding-left: 0px; width: 870px;" cellspacing="0" 
                            cellpadding="0" border="0">
                                <tr style="height:30px">
                                    <td class="TDLeft" align="center">Cod. Proceso:&nbsp;</td>
                                    <td class="TDLeft" align="center">
                                        <asp:TextBox ID="txtCodProceso" runat="server" Width="165px"></asp:TextBox>
                                    </td>
                                    <td class="TDLeft" align="center">Tipo Log:</td>
                                    <td class="TDLeft" align="center">
                                        <asp:DropDownList ID="ddlTipoLog" runat="server" Width="188px">
                                        </asp:DropDownList>
                                    </td>
                                    <td class="TDLeft" align="center">Servicio:</td>
                                    <td class="TDLeft" align="center">
                                        <asp:DropDownList ID="ddlServicio" runat="server" Width="188px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr style="height:30px">
                                    <td class="TDLeft" align="center">Desc. Log Proceso:</td>   
                                    <td class="TDLeft" align="center">
                                        <asp:TextBox ID="txtDescLog" runat="server" Width="165px"></asp:TextBox>
                                    </td>
                                    <td class="TDLeft" align="center">Proceso Etapa:</td>
                                    <td class="TDLeft" align="center">
                                        <asp:DropDownList ID="ddlEtapaProc" runat="server" Width="188px">
                                        </asp:DropDownList>
                                    </td>
                                    <td class="TDLeft" align="center">Fuente:</td>
                                    <td class="TDLeft" align="center">
                                        <asp:DropDownList ID="ddlFuenteError" runat="server" Width="188px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr style="height:30px">
                                    <td class="TDLeft" align="center">Fec. Desde:</td>
                                    <td class="TDLeft" align="center">
                                        <asp:TextBox ID="txtFecDesde" runat="server" Width="165px"></asp:TextBox>
                                        <rjs:PopCalendar ID="PopCalendar2" runat="server" Control="txtFecDesde" 
                                            Separator="/" />
                                    </td>
                                    <td class="TDLeft" align="center">Fec. Hasta:</td>
                                    <td class="TDLeft" align="center">
                                        <asp:TextBox ID="txtFecHasta" runat="server" Width="165px"></asp:TextBox>
                                        <rjs:PopCalendar ID="PopCalendar1" runat="server" Control="txtFecHasta" 
                                            Separator="/" />
                                    </td>
                                    <td class="TDLeft" align="center">&nbsp;</td>
                                   
                                </tr>
                             </table>
                             
                        </ContentTemplate>
                        <Triggers>
                        </Triggers>
                 </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td align="center">
                <table class="Arial10B" style="padding-left: 0px; height: 10px;" 
                    cellspacing="0" cellpadding="0" width="100%" border="0">
                    <tr>
                        <td class="TDCenter" align="center" colspan="6">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <br />
                                    <asp:Button ID="btnBuscar" CssClass="Boton" runat="server" Text="Buscar" Width="100px" />
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="btnLimpiar" OnClientClick="limpiar()" CssClass="Boton" runat="server" Text="Limpiar" Width="100px" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="TDLeft" align="left">
                <asp:UpdatePanel ID="up1" runat="server" UpdateMode="Always">
                    <ContentTemplate>
                        <table class="Arial10B" cellspacing="0" cellpadding="0" border="0">
                            <tr>
                                <td align="center">
                                    <table cellpadding="0" cellspacing="0" align="center" 
                                        style="width: 100%; height: 7px;">
                                        <tr>
                                            <td  class="TDLeft">
                                                <asp:Label ID="lblMensaje" runat="server" Width="818px"></asp:Label>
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
        <tr>
            <td class="TDCenter" colspan="4" style="height: 300px;">
            
                <asp:UpdatePanel ID="up8" runat="server" ScrollBars="None"
                            HorizontalAlign="Center" Height="300px">
                    <ContentTemplate>
                    <div style="overflow-x:auto; overflow-y:auto; height:250px; width:920px; border-bottom:1px solid black;" >
                        <div class="panelTablaReg" style="width:100%;" >
                        <asp:GridView ID="dgListaLog" runat="server" AutoGenerateColumns="False" 
                            CaptionAlign="Left" BorderColor="#C9DFFD" BorderStyle="None" 
                            BorderWidth="1px" BackColor="White"
                            CellPadding="1" GridLines="Vertical" AllowPaging="True" Width="100%" 
                            PageSize="10" PagerSettings-Visible="false">
                            <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                            <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                            </RowStyle>
                            <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                            <Columns>
                                <asp:BoundField HeaderText="Cod. Proceso" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" 
                                    DataField="ID_PROCESO" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                <asp:BoundField HeaderText="Desc. Proceso" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" 
                                    DataField="DESC_PROC" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                <asp:BoundField HeaderText="Fec. Proceso" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" 
                                    DataField="FEC_PROC" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                <asp:BoundField HeaderText="Estado Proceso" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" 
                                    DataField="EST_PROC" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                <asp:BoundField HeaderText="Descripción Log" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" 
                                    DataField="DESC_LOG" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                <asp:BoundField HeaderText="Tipo Log" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" 
                                    DataField="TIPO_LOG" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                <asp:BoundField HeaderText="Fec. Registro" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" 
                                    DataField="FECHA_REG" ItemStyle-Font-Size="X-Small"/>
                                <asp:BoundField HeaderText="Etapa" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" 
                                    DataField="ETAPA" ItemStyle-Font-Size="X-Small"/>
                                <asp:BoundField HeaderText="Servicio" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" 
                                    DataField="SERVICIO" ItemStyle-Font-Size="X-Small"/>
                                <asp:BoundField HeaderText="Fuente Error" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" 
                                    DataField="FUENTE_ERROR" ItemStyle-Font-Size="X-Small"/>
                            </Columns>                            
                           
                        </asp:GridView>
                        </div><!--  fin div panelTablaReg-->
                </div>
                <div style="text-align:center; height:auto;">
                <pag:PagerGridView ID="PagerGridErrores" runat="server" />
            </div>
                    </ContentTemplate>
                  </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="TDLeft" colspan="2" style="height: 40px;">
                <asp:UpdateProgress ID="UpdateProgress1" runat="server" DisplayAfter="0">
                    <ProgressTemplate>
                        <div id="processMessage">
                            <img src="../../images/loading.gif" alt="" title="" />Procesando...</div>
                    </ProgressTemplate>
                </asp:UpdateProgress>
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

</asp:Content>
