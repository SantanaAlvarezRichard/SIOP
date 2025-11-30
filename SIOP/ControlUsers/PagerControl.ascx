<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="PagerControl.ascx.vb" Inherits="SIOP.PagerControl" %>
    <table style="width:100%;">
        <tr>
            <td class="TDTexto">
              
                <asp:Panel  
                    ID="pnlPagBody" runat="server" Width="100%" Height="35px"
                    CssClass="MyDataGridPager">
 
                    <table width="100%" class="TDTexto">
                                                            <tr>
                                                                <td align="left" style="width:65%">
                                                                    <asp:Panel ID="pnlBuscador" runat="server" Width="100%">
                                                                        <table>
                                                                            <tr>
                                                                                <td>
                                                                                    <asp:Label ID="lblCambiar" runat="server" Text="Cambiar de Página :" />
                                                                                </td>
                                                                                <td>
                                                                                    <asp:ImageButton ID="btnFirst" runat="server" ImageUrl="~/images/resultset_first.png" ToolTip="Primera página" CommandName="First"  />
                                                                                    <asp:ImageButton ID="btnPrevious" runat="server" ImageUrl="~/images/resultset_previous.png"  ToolTip="Página anterior" CommandName="Previous"  />
                                                                                    <asp:ImageButton ID="btnNext" runat="server" ImageUrl="~/images/resultset_next.png"  ToolTip="Página siguiente" CommandName="Next" />
                                                                                    <asp:ImageButton ID="btnLast" runat="server" ImageUrl="~/images/resultset_last.png" ToolTip="Última página" CommandName="Last" />    
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;    
                                                                                </td>

                                                                                <td>
                                                                                    <asp:Label ID="lblPagina" runat="server" Text="Página :" />
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList 
                                                                                        ID="ddlPagina" runat="server" 
                                                                                        CssClass="ArialFrm" Width="40px" AutoPostBack="True" 
                                                                                        style="text-align:center;" >
                                                                                    </asp:DropDownList>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp; 
                                                                                </td>
                                                                                <td>
                                                                                    <asp:Label ID="lblPagerSize" runat="server" Text="Tamaño de página :" />
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList 
                                                                                        ID="ddlPagerSize" style="text-align:center" 
                                                                                        runat="server" CssClass="ArialFrm" Width="40px" AutoPostBack="True">
                                                                                    </asp:DropDownList>     
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>  
                                                                </td>
                                                                <td align="right" valign="middle" style="width:35%" >
                                                                    Página
                                                                    <asp:Label ID="lblNroPagina" runat="server" Text="0"></asp:Label>
                                                                    &nbsp;de&nbsp;
                                                                    <asp:Label ID="lblTotalPagina" runat="server" Text="0"></asp:Label>
                                                                    ,&nbsp;items&nbsp;
                                                                    <asp:Label ID="lblItemInicio" runat="server" Text="0"></asp:Label>
                                                                    &nbsp;a&nbsp;
                                                                    <asp:Label ID="lblItemFinal" runat="server" Text="0"></asp:Label>
                                                                    &nbsp;de&nbsp;
                                                                    <asp:Label ID="lblItemTotal" runat="server" Text="0"></asp:Label>
                                                                </td>
                                                            </tr>
                    </table>                  
         
                </asp:Panel>
                              
            </td>
        </tr>
    </table>