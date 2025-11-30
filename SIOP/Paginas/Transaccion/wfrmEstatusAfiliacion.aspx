<%@ Page Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" Inherits="SIOP.wfrmEstatusAfiliacion"
    CodeBehind="wfrmEstatusAfiliacion.aspx.vb" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
    TagPrefix="rjs" %>
<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
        width="100%" border="0">
        <tr>
            <td class="myHeader" align="center" colspan="2">
                ESTATUS DE AFILIACION
            </td>
        </tr>
        <tr>
            <td colspan="2">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td class="TDLeft" style="padding-left: 0px; height: 56px" colspan="2">
                <%--<asp:UpdatePanel ID="UpdatePanel1" runatt="server">
                    <ContentTemplate>--%>
                        <table class="Arial10B" style="padding-left: 8px" cellspacing="0" cellpadding="0"
                            width="100%" border="0">
                            <tr>
                                <td class="TDCenter" align="center">
                                    Tipo:
                                </td>
                                <td class="TDCenter" align="center">
                                    <asp:DropDownList ID="ddlTipoCuenta" Width="100px" CssClass="ArialFrm" runat="server"
                                        Height="25px" AutoPostBack="true">
                                    </asp:DropDownList>
                                    &nbsp;
                                </td>
                                <td class="TDCenter" align="center">
                                    Entidad:
                                </td>
                                <td class="TDCenter" align="center">
                                    <asp:DropDownList ID="ddlEntidad" Width="100px" CssClass="ArialFrm" runat="server"
                                        Height="25px">
                                    </asp:DropDownList>
                                </td>
                                <td class="TDCenter" align="center">
                                    Desde:
                                </td>
                                <td class="TDCenter" align="center">
                                    <asp:TextBox ID="txtFecDesde" runat="server" Width="80px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvFecDesde" runat="server" ControlToValidate="txtFecDesde"
                                        ErrorMessage="*" ForeColor="Red" Font-Bold="True" Font-Size="Medium"></asp:RequiredFieldValidator>
                                    <rjs:PopCalendar ID="PopCalendar1" runat="server" Control="txtFecDesde" Separator="/" />
                                </td>
                                <td class="TDCenter" align="center">
                                    Hasta:
                                </td>
                                <td class="TDCenter" align="center">
                                    <asp:TextBox ID="txtFecHasta" runat="server" Width="80px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvFecHasta" runat="server" ControlToValidate="txtFecHasta"
                                        ErrorMessage="*" ForeColor="Red" Font-Bold="True" Font-Size="Medium"></asp:RequiredFieldValidator>
                                    <rjs:PopCalendar ID="PopCalendar2" runat="server" Control="txtFecHasta" Separator="/" />
                                </td>
                                <td class="TDCenter" align="center">
                                    Estado:
                                </td>
                                <td class="TDCenter" align="center">
                                    <asp:DropDownList ID="ddlEstado" Width="100px" CssClass="ArialFrm" runat="server"
                                        Height="25px">
                                    </asp:DropDownList>
                                </td>
                                <td class="TDCenter" align="center">
                                    Ciclo:
                                </td>
                                <td class="TDCenter" align="center">
                                    <asp:DropDownList ID="ddlCiclo" Width="75px" CssClass="ArialFrm" runat="server" Height="25px">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                        </table>
                  <%--  </ContentTemplate>
                </asp:UpdatePanel>--%>
            </td>
        </tr>
        <tr>
            <td class="TDCenter" style="height: 30px" align="center" colspan="2">
                <%--<asp:UpdatePanel ID="panelBotonera" runatt="server">
                    <ContentTemplate>--%>
                        <asp:Button ID="btnBuscar" runat="server" Width="69px" CssClass="Boton" Text="Buscar">
                        </asp:Button>&nbsp;
                        <asp:Button ID="btnExportar" runat="server" Width="69px" CssClass="Boton" Text="Exportar"
                            Visible="False"></asp:Button><%--</ContentTemplate>
                </asp:UpdatePanel>--%>
            </td>
        </tr>
        <%--<asp:BoundField HeaderText="Apellido Contacto" DataField="ApeCont_DebitoLDI"></asp:BoundField>--%><%--<asp:BoundField HeaderText="ID Cliente" DataField="IdCliente_DebitoLDI"></asp:BoundField>--%><%--<asp:BoundField HeaderText="Apellido Contacto" DataField="ApeCont_DebitoLDI"></asp:BoundField>--%>
        <tr>
            <td class="TDCenter" align="left" colspan="2">
               <%-- <asp:UpdatePanel ID="up1" runatt="server" UpdateMode="Always">
                    <ContentTemplate>--%>
                        <table class="Arial10B" width="100%" cellspacing="0" cellpadding="0" border="0">
                            <tr>
                                <td align="center">
                                    <table width="90%" cellpadding="0" cellspacing="0" align="center">
                                        <tr>
                                            <td align="center" colspan="2" style="height: 40px;">
                                                <%--<asp:UpdateProgress ID="UpdateProgress1" runatt="server" DisplayAfter="0">
                                                    <ProgressTemplate>
                                                        <div id="processMessage">
                                                            <img src="../../images/loading.gif" alt="" title="" />Procesando...</div>
                                                    </ProgressTemplate>
                                                </asp:UpdateProgress>--%>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                   <%-- </ContentTemplate>
                </asp:UpdatePanel>--%>
            </td>
        </tr>
        <tr>
            <td class="TDCenter" colspan="2">
                <%--<asp:UpdatePanel ID="up8" runatt="server" UpdateMode="Conditional">
                    <ContentTemplate>--%>
                    <center>
                        <asp:Panel ID="panelGrilla" runat="server" Width="800px" ScrollBars="Horizontal"
                            Visible="False" HorizontalAlign="Center">
                            <asp:GridView ID="dgLista" runat="server" AutoGenerateColumns="False" CaptionAlign="Left"
                                BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" BackColor="White"
                                CellPadding="1" GridLines="Vertical" AllowPaging="True" Height="100%" ShowFooter="True">
                                <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                                <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                                </RowStyle>
                                <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                                <Columns>
                                    <asp:BoundField HeaderText="ID Cliente" DataField="IDCLIENTE">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Código" DataField="CODIGO">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Ciclo" DataField="CICLO">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Nombre de Cliente" DataField="NOMBRE_CLIENTE">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Nombre de Contacto" DataField="NOMBRE_CONTACTO">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Apellido de Contacto" DataField="APELLIDO_CONTACTO">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Dirección" DataField="DIRECCION">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Telf. Contacto1" DataField="TELEFONO_CONTACTO1">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Telf. Contacto2" DataField="TELEFONO_CONTACTO2">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Tipo de Cliente" DataField="TIPO_CLIENTE">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Fecha de Solicitud" DataField="FECHA_SOLICITUD">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Entidad" DataField="ENTIDAD">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Moneda" DataField="MONEDA">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Tipo de Cuenta" DataField="TIPO_CUENTA">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Número de Cuenta" DataField="NUMERO_CUENTA">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Nombre del Titular" DataField="NOMBRE_TITULAR">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="DNI del Titular" DataField="DNI_TITULAR">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Vencimiento" DataField="FECHA_VENCIMIENTO">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Monto Max. Debito" DataField="MONTO_MAXIMO">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Estado" DataField="ESTADO">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Motivo de Rechazo" DataField="MOTIVO_RECHAZO">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Fecha de Rechazo" DataField="FECHA_RECHAZO">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Fecha de Aprobado" DataField="FECHA_APROBADO">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Segmento" DataField="SEGMENTO">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Teléfono" DataField="TELEFONO">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Factura" DataField="FACTURA">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Deuda" DataField="DEUDA">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Num. de Reclamo" DataField="CODIGO_CASO">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Monto Disputa" DataField="MONTO_DISPUTA">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Punto de Venta" DataField="PUNTO_VENTA">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Consultor" DataField="CONSULTOR">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Ult. Usuario" DataField="USUARIO">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Origen" DataField="ORIGEN">
                                        <HeaderStyle Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                </Columns>
                                <PagerTemplate>
                                    <table width="100%">
                                        <tr>
                                            <td class="TDLeft" style="width: 70%">
                                                <asp:Panel ID="Panel1" runat="server" Width="100%">
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                Cambiar de Página :
                                                            </td>
                                                            <td>
                                                                <asp:ImageButton ID="btnFirst" runat="server" ImageUrl="~/images/resultset_first.png"
                                                                    ToolTip="Primera página" CommandName="First" />
                                                                <asp:ImageButton ID="btnPrevious" runat="server" ImageUrl="~/images/resultset_previous.png"
                                                                    ToolTip="Página anterior" CommandName="Previous" />
                                                                <asp:ImageButton ID="btnNext" runat="server" ImageUrl="~/images/resultset_next.png"
                                                                    ToolTip="Página siguiente" CommandName="Next" />
                                                                <asp:ImageButton ID="btnLast" runat="server" ImageUrl="~/images/resultset_last.png"
                                                                    ToolTip="Última página" CommandName="Last" />
                                                            </td>
                                                            <td>
                                                                &nbsp; &nbsp;
                                                            </td>
                                                            <td>
                                                                Página :
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtIr" runat="server" Style="text-align: center">
                                                                </asp:TextBox>
                                                                <cc1:FilteredTextBoxExtender ID="fltIr" runat="server" FilterType="Numbers" TargetControlID="txtIr">
                                                                </cc1:FilteredTextBoxExtender>
                                                            </td>
                                                            <td>
                                                                <asp:Button ID="btnIr" runat="server" Text="Ir" Width="22" CssClass="Boton" CommandName="Ir" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:Panel>
                                            </td>
                                            <td align="right" class="TDTexto" valign="middle" style="width: 30%">
                                                Página
                                                <asp:Label ID="lblNroPagina" runat="server" Text="0"></asp:Label>
                                                &nbsp;de&nbsp;
                                                <asp:Label ID="lblTotalPagina" runat="server" Text="0"></asp:Label>
                                                ,&nbsp;items&nbsp;
                                                <asp:Label ID="lblItemInicio" runat="server" Text="0"></asp:Label>
                                                a&nbsp;
                                                <asp:Label ID="lblItemFinal" runat="server" Text="0"></asp:Label>
                                                &nbsp;de&nbsp;
                                                <asp:Label ID="lblItemTotal" runat="server" Text="0"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </PagerTemplate>
                                <PagerStyle CssClass="MyDataGridPager" />
                            </asp:GridView>
                        </asp:Panel></center>
                    <%--</ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnBuscar" EventName="Click" />
                    </Triggers>
                </asp:UpdatePanel>--%>
            </td>
        </tr>
        <tr>
            <td class="TDLeft">
                &nbsp;
            </td>
            <td class="TDRight">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td class="TDCenter" colspan="2">
                &nbsp;
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hidMsg" runat="server" />
    <asp:HiddenField ID="hidNombreArchivo" runat="server" />
</asp:Content>
