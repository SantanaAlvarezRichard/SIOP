<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="wfrmModificarEstado_OAC.aspx.vb" Inherits="SIOP.wfrmModificarEstado_OAC" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>MODIFICAR ESTADO</title>
    <link href="../../Styles/General.css" type="text/css" rel="Stylesheet" />
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>
        
    <script language="javascript">
        /*bloqueo clic derecho*/
        document.oncontextmenu = function () { return false }

    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:Literal runat="server" ID="mensaje"></asp:Literal>
        <table>
            <tr>
                    <td class="myHeader" >
                        REACTIVAR REGISTROS EN ESTADO EN REVISION
                    </td>
                </tr>
            <tr>
                <td>
                    
                    <asp:GridView ID="gvRegistros" runat="server"
                        AutoGenerateColumns="False" BackColor="White" BorderColor="#C9DFFD" 
                        BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                        GridLines="Vertical" Width="100%" ShowHeaderWhenEmpty="True"   
                        EmptyDataText=" " >
                        <AlternatingRowStyle BackColor="#E2F0FE" />
                        <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                        <EmptyDataRowStyle ForeColor="Red" />
                        <HeaderStyle CssClass="MyDataGridHeader" />
                                            
                        <Columns>
                        
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkselect" runat="server" EnableTheming="false" />
                                </ItemTemplate>
                                <HeaderStyle Width="25px" />
                                <ItemStyle Width="25px" HorizontalAlign="Center"/>
                            </asp:TemplateField>

                            <asp:BoundField DataField="SIOPTN_FINAN_ID" HeaderText="Id Financiamiento" >
                            <HeaderStyle Width="120px" HorizontalAlign="Center" />
                            <ItemStyle Width="120px" HorizontalAlign="Center"/>
                            </asp:BoundField>

                            <asp:BoundField DataField="SIOPTV_NUME_DOC" HeaderText="Num Documento" >
                            <HeaderStyle Width="120px" HorizontalAlign="Center" />
                            <ItemStyle Width="120px" HorizontalAlign="Center"/>
                            </asp:BoundField>

                            <asp:BoundField DataField="SIOPTV_ID_CLIEN" HeaderText="Num Cuenta" >
                            <HeaderStyle Width="120px" HorizontalAlign="Center" />
                            <ItemStyle Width="120px" HorizontalAlign="Center"/>
                            </asp:BoundField>

                            <asp:BoundField DataField="SIOPTV_CLIENTE" HeaderText="Nom Cliente" >
                            <HeaderStyle Width="200px" HorizontalAlign="Center" />
                            <ItemStyle Width="200px" HorizontalAlign="Center"/>
                            </asp:BoundField>

                            <asp:BoundField DataField="SIOPTD_FECH_REG" HeaderText="Fecha Registro" DataFormatString="{0:d}" >
                            <HeaderStyle Width="50px" HorizontalAlign="Center" />
                            <ItemStyle Width="50px" HorizontalAlign="Center" />
                            </asp:BoundField>


                        </Columns>
                    </asp:GridView> 
                   
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Button ID="btnActualizar" Text="Actualizar" runat="server" CssClass="Boton" />

                </td>
            </tr>
        </table>

    </form>
</body>
</html>
