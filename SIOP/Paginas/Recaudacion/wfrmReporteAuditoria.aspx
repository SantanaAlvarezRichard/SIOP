<%@ Page Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" Inherits="SIOP.wfrmReporteAuditoria"
    CodeBehind="wfrmReporteAuditoria.aspx.vb" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag"  %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
    TagPrefix="rjs" %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">

<script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>

    <style type="text/css">
        .hidencol
        {
            display:none;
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
    
    <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
        width="100%" border="0">
        <tr>
            <td class="style11" align="center" >
                Reporte Auditoria
            </td>
        </tr>
         <tr>
            
            <td  class="style12" style="padding-left: 0px; " align="center" >
                 <asp:UpdatePanel ID="upMenu" runat="server">
                    <ContentTemplate>

                        <table style="padding-left: 0px; width:100%; height: 39px;"  cellspacing="0" 
                            cellpadding="0" border="0">
                                <tr>
                                    
                                    
                                    <td align="center" valign="top" style="border:1px solid #95b7f3; width:100%;" 
                                        class="style10">
                                        <table style="margin-right: 0px; width:100%; margin-bottom: 0px;">
                                        <tr>
                                        <td  align="right" class="style10">Desde :</td>
                                        
                                        <td  class="style10" align="center">
                                            <asp:TextBox ID="txtFecInicio" runat="server" Width="75px"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvFecInicio" runat="server" ControlToValidate="txtFecInicio"
                                                ErrorMessage="*" ForeColor="Red" Font-Bold="True" Font-Size="Medium"></asp:RequiredFieldValidator>
                                            <rjs:PopCalendar ID="PopCalendar1" runat="server" Control="txtFecInicio" Separator="/" AutoPostBack="True" />
                                           
                                       </td>
                                       <td  align="right" class="style10">Hasta :</td>
                                       <td class="style10" align="center" >
                                            <asp:TextBox ID="txtFecFin" runat="server" Width="75px"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvFecFin" runat="server" ControlToValidate="txtFecFin"
                                                ErrorMessage="*" ForeColor="Red" Font-Bold="True" Font-Size="Medium"></asp:RequiredFieldValidator>
                                            <rjs:PopCalendar ID="PopCalendar2" runat="server" Control="txtFecFin" Separator="/" AutoPostBack="True" />
                                        </td>
                                        <td align="right" class="style10">Usuario :&nbsp;</td>
                                        <td class="style10" align="center">
                                            <asp:TextBox ID="txtUsuario" runat="server" Width="80px"></asp:TextBox>
                                        </td>
                                        <td class="style10" align="right">Filtro :&nbsp;</td>
                                        <td class="style10" align="center">
                                            <asp:DropDownList ID="ddlFiltroEstado" Width="220px" CssClass="ArialFrm" runat="server"
                                                  Height="25px" AutoPostBack="true">
                                            </asp:DropDownList>
                                        </td>
                                        <td  align="center" class="style10" >
                                            <asp:UpdatePanel ID="upBotones" runat="server">
                                                <ContentTemplate>
                                                    <asp:Button ID="btnBuscar" runat="server" Width="69px" CssClass="Boton" Text="Buscar"
                                                        Enabled="False" OnClientClick="Busqueda()"></asp:Button>
                                                        &nbsp;&nbsp;&nbsp; 
                        
                                                    </ContentTemplate>
                                                <Triggers>
                                                    <asp:PostBackTrigger ControlID="btnBuscar" />
                                                </Triggers>
                                            </asp:UpdatePanel>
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
            <td class="TDLeft" align="left">
                <asp:UpdatePanel ID="up1" runat="server" UpdateMode="Always">
                    <ContentTemplate>
                        <table class="Arial10B" width="100%" cellspacing="0" cellpadding="0" border="0">
                            <tr>
                                <td align="left">
                                <asp:Label ForeColor="Red" runat="server" ID="lblMensajeAnulacion" Width="600px"></asp:Label>
                                </td>
                            </tr>                       
                            <tr>
                                <td align="left">
                                <asp:Label ForeColor="Red" runat="server" ID="lblMensaje" Width="600px"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="TDCenter"  style="height: 300px;">
                <asp:Panel ID="panelGrilla" runat="server"  ScrollBars="None"
                            HorizontalAlign="Center" Visible="false" Height="300px">
                <asp:UpdatePanel ID="up8" runat="server" UpdateMode="Conditional" >
                    <ContentTemplate>
                    <div style="overflow-x:auto; overflow-y:auto; height:250px; width:920px; border-bottom:1px solid black;" >
                        <div class="panelTablaReg" style="width:100%;" >
                        <asp:GridView ID="dgLista" runat="server" AutoGenerateColumns="false" CaptionAlign="Left"
                            BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" BackColor="White"
                            CellPadding="1" GridLines="Vertical" AllowPaging="true" Width="100%"  ShowFooter="False" PagerSettings-Visible="false">
                            <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                            <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                            </RowStyle>
                            <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                            <Columns>
                                <asp:BoundField HeaderText="Usuario" HeaderStyle-BackColor="#b8dbfe" DataField="USUANU" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                <asp:BoundField HeaderText="Estado" HeaderStyle-BackColor="#b8dbfe" DataField="ESTADODESC" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                <asp:BoundField HeaderText="Codigo Cliente" HeaderStyle-BackColor="#b8dbfe" DataField="CODCLI" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                <asp:BoundField HeaderText="Numero Celular" HeaderStyle-BackColor="#b8dbfe" DataField="CELULAR" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                <asp:BoundField HeaderText="Cliente" HeaderStyle-BackColor="#b8dbfe" DataField="NOMCLI" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                <asp:BoundField HeaderText="Monto" HeaderStyle-BackColor="#b8dbfe" DataField="MONTO" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                <asp:BoundField HeaderText="Servicio" HeaderStyle-BackColor="#b8dbfe" DataField="DESCSERVICIO" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                <asp:BoundField HeaderText="Fecha" HeaderStyle-BackColor="#b8dbfe" DataField="FECPAGO" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                <asp:BoundField HeaderText="Canal de Recaudo" HeaderStyle-BackColor="#b8dbfe" DataField="NOMFUENTE" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                <asp:BoundField HeaderText="Mensaje" HeaderStyle-BackColor="#b8dbfe" DataField="MSGERROR" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                
                            </Columns>
                                                            
                        </asp:GridView>
                   </div><!--  fin div panelTablaReg-->
                </div>
                <div style="text-align:center; height:auto;">
                <pag:PagerGridView ID="PagerGridErrores" runat="server" />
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
            <td >&nbsp;</td>
	    </tr>
        <tr>
            <td align="center">
                <asp:UpdatePanel ID="upBotones2" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnProcesar" runat="server" Width="100px" CssClass="Boton" Text="Exportar"
                            Enabled="False" TargetControlID="btnProcesar"></asp:Button>
                            
                                &nbsp;&nbsp;&nbsp; 
                        
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnProcesar" />
               
                    </Triggers>
                </asp:UpdatePanel>
            </td>
        </tr> 
    </table>

</asp:Content>