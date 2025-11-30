<%@ Page Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" Inherits="SIOP.wfrmTPI"
    CodeBehind="wfrmTPI.aspx.vb" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag"  %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
    TagPrefix="rjs" %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">

<script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>

    <style type="text/css">
        .style6
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            vertical-align: middle;
            height: 158px;
        }
        .hidencol
        {
            display:none;
        }
        .style7
        {
            height: 100px;
            width: 267px;
        }
        .style8
        {
            width: 379px;
            height: 19px;
        }
        .style9
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            vertical-align: middle;
            width: 379px;
        }
        .style10
        {
            width: 379px;
            height: 16px;
        }
        .style11
        {
            border: 1px solid #95b7f3;
            FONT-WEIGHT: bold;
            FONT-SIZE: 7.5pt; /*   10pt; */;
            COLOR: #003399;
            FONT-FAMILY: Verdana;
            TEXT-DECORATION: none;
            BACKGROUND-IMAGE: url('../../images/toolgrad.gif');
            BACKGROUND-REPEAT: repeat-x;
            BACKGROUND-COLOR: #9ebff6;
            height: 14px;
        }
        .style12
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            vertical-align: middle;
            height: 60px;
        }
    </style>

</asp:Content>

<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    
    <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="style11" align="center" >
                Reporte TPI
            </td>
        </tr>
         <tr>
            <td class="style12" style="padding-left: 0px; " align="center" valign="middle">
                 <asp:UpdatePanel ID="upMenu" runat="server">
                    <ContentTemplate>
                        <table style="height: 40px;" cellspacing="0" cellpadding="0" border="0" width="100%">
                                <tr>
                                    <td align="center" valign="middle" style="border:1px solid #95b7f3;">
                                        <table cellspacing="0" cellpadding="0" border="0" width="50%">
											<tr>
											<td align="right" nowrap="true">Tipo de busqueda :&nbsp;</td>
											<td>
												<asp:DropDownList ID="ddlTipoBusqueda" runat="server" Width="140px" CssClass="ArialFrm"></asp:DropDownList>
											</td>
											<td>&nbsp;</td>
											<td align="right" class="style10">Desde :&nbsp;</td>
											<td nowrap="true">
												<asp:TextBox ID="txtFecInicio" runat="server" Width="80px" Font-size="X-Small"></asp:TextBox><asp:RequiredFieldValidator ID="rfvFecInicio" runat="server" ControlToValidate="txtFecInicio"
													ErrorMessage="*" ForeColor="Red" Font-Bold="True" Font-Size="Medium"></asp:RequiredFieldValidator><rjs:PopCalendar ID="PopCalendar1" runat="server" Control="txtFecInicio" Separator="/" AutoPostBack="True" />
										   </td>
										   <td>&nbsp;</td>
										   <td align="right" class="style10">Hasta :&nbsp;</td>
										   <td nowrap="true">
												<asp:TextBox ID="txtFecFin" runat="server" Width="80px" Font-size="X-Small"></asp:TextBox><asp:RequiredFieldValidator ID="rfvFecFin" runat="server" ControlToValidate="txtFecFin"
													ErrorMessage="*" ForeColor="Red" Font-Bold="True" Font-Size="Medium"></asp:RequiredFieldValidator><rjs:PopCalendar ID="PopCalendar2" runat="server" Control="txtFecFin" Separator="/" AutoPostBack="True" />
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
            <td class="TDCenter" align="center">
                <asp:UpdatePanel ID="upBotones" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnBuscar" runat="server" Width="69px" CssClass="Boton" Text="Buscar"
                            Enabled="False" ></asp:Button>
                            &nbsp;&nbsp;&nbsp; 
                        
                        </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnBuscar" />
                    </Triggers>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="TDLeft" align="left">
                <asp:UpdatePanel ID="up1" runat="server" UpdateMode="Always">
                    <ContentTemplate>
                        <table class="Arial10B" width="100%" cellspacing="0" cellpadding="0" border="0">
                            <tr>
                                <td align="center">
                                <asp:Label ForeColor="Red" runat="server" ID="lblMensajeAnulacion" Width="100%"></asp:Label>
                                </td>
                            </tr>                       
                            <tr>
                                <td align="center">
                                <asp:Label ForeColor="Red" runat="server" ID="lblMensaje" Width="100%"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td style="height: 240px;" align="center">
                <asp:Panel ID="panelGrilla" runat="server" ScrollBars="NONE" HorizontalAlign="Center" Visible="false" Height="240px">
						<asp:UpdatePanel ID="up8" runat="server" UpdateMode="Conditional" >
								<ContentTemplate>
                                    <div style="width:100%;">
					                    <div style="overflow-x:scroll; overflow-y:scroll; height:186px; width:850px; border-bottom:1px solid black; margin: 0 auto;" >
                                                        <div class="panelTablaReg" style="width:100%; " >
										<asp:GridView ID="dgLista" runat="server" AutoGenerateColumns="false" CaptionAlign="Left"
											BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" BackColor="White" 
											CellPadding="1" GridLines="Vertical" AllowPaging="true" Width="95%" ShowFooter="False" PagerSettings-Visible="false">
											<AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
											<RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
											</RowStyle>
											<HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
											<Columns>
                                                                <asp:BoundField HeaderText="IDCON" HeaderStyle-BackColor="#b8dbfe" DataField="IDCOR" ItemStyle-Font-Size="X-Small" ItemStyle-Wrap="false"></asp:BoundField>
												                                <asp:BoundField HeaderText="SERIE RECIBO GENERAL" HeaderStyle-BackColor="#b8dbfe" DataField="SERSUT" ItemStyle-Font-Size="X-Small" ItemStyle-Wrap="false"></asp:BoundField>
												                                <asp:BoundField HeaderText="CORRELATIVO RECIBO GENERAL" HeaderStyle-BackColor="#b8dbfe" DataField="NRODOCUMENTO" ItemStyle-Font-Size="X-Small" ItemStyle-Wrap="false"></asp:BoundField>
												                                <asp:BoundField HeaderText="RECIBO HRE" HeaderStyle-BackColor="#b8dbfe" DataField="RECIBO" ItemStyle-Font-Size="X-Small" ItemStyle-Wrap="false"></asp:BoundField>
												                                <asp:BoundField HeaderText="FECHA EMISION" HeaderStyle-BackColor="#b8dbfe" DataField="xFechaEmision" ItemStyle-Font-Size="X-Small" ItemStyle-Wrap="false"></asp:BoundField>
												                                <asp:BoundField HeaderText="IMPORTE PAGO" HeaderStyle-BackColor="#b8dbfe" DataField="MONTO" ItemStyle-Font-Size="X-Small" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right"></asp:BoundField>
                                                                                <asp:BoundField HeaderText="FECHA PAGO" HeaderStyle-BackColor="#b8dbfe" DataField="FecPago" ItemStyle-Font-Size="X-Small" ItemStyle-Wrap="false" ></asp:BoundField>
											</Columns>
										</asp:GridView>
									</div><!--  fin div panelTablaReg-->
									</div>
                                        <div style="height:auto; margin: 0 auto; width: 850px;">
										<pag:PagerGridView ID="PagerGridErrores" runat="server" />
									</div>
                                    </div>
								</ContentTemplate>
								 <Triggers>
									<asp:PostBackTrigger ControlID="dgLista" />
									<asp:PostBackTrigger ControlID="btnProcesar" />
								</Triggers>
						</asp:UpdatePanel>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:UpdatePanel ID="upBotones2" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnProcesar" runat="server" Width="100px" CssClass="Boton" Text="Exportar"
                            Enabled="False" TargetControlID="btnProcesar"></asp:Button>&nbsp;&nbsp;&nbsp; 
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnProcesar" />
                    </Triggers>
                </asp:UpdatePanel>
            </td>
        </tr> 
    </table>
</asp:Content>