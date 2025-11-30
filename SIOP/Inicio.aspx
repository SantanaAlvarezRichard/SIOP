<%@ Page Language="VB" AutoEventWireup="false" Inherits="SIOP.Inicio" Codebehind="Inicio.aspx.vb" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>SISTEMA DE OPERACIONES</title>
    <link href="~/Styles/General.css" rel="stylesheet" type="text/css" />
    <script src="~/scripts/general.js" type="text/javascript"></script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <br />
        <br />
        <br />
        <br />
        <br />
        <asp:ScriptManager ID="sm" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="up8" UpdateMode="Conditional" runat="server">
            <ContentTemplate>
                <table bordercolor="#5991bb" cellspacing="0" cellpadding="3" width="660" align="center"
                    bgcolor="#ffffff" border="1">
                    <tr valign="middle">
                        <td valign="middle">
                            <table cellspacing="0" cellpadding="0" width="650" bgcolor="#ffffff" border="0">
                                <tr>
                                    <td style="padding-right: 10px; padding-left: 10px; font-weight: bold; font-size: 24px;
                                        padding-bottom: 5px; color: #ffffff; padding-top: 5px; font-family: Verdana, Arial, Helvetica"
                                        valign="middle" align="center" bgcolor="#5991bb" colspan="3" height="75">
                                        <span><i>Sistema de Operaciones</i></span>
                                    </td>
                                </tr>
                                <tr bgcolor="#ffffff" style="height: 3px">
                                    <td colspan="3">
                                        <!--img height="3" width="1" border="0"-->
                                    </td>
                                </tr>
                                <tr bgcolor="#ff9900" style="height: 4px">
                                    <td colspan="3">
                                        <!--img height="3" width="1" border="0" -->
                                    </td>
                                </tr>
                                <tr bgcolor="#ffffff" style="height: 3px">
                                    <td colspan="3">
                                        <!--img height="3" width="1"-->
                                    </td>
                                </tr>
                                <tr>
                                    <td bgcolor="#cccccc" colspan="3">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td class="login01" align="center" width="150">
                                        <img src="images/logos/hm_tim.gif" alt="" /><br />
                                        América Móvil Peru
                                    </td>
                                    <td valign="middle" bgcolor="#ffffff" height="170">
                                        <table cellpadding="3" width="100%" align="center">
                                            <tr>
                                                <td class="login01" id="lblOficina" align="right" width="30%">
                                                    <b>Usuario:</b>
                                                </td>
                                                <td width="70%">
                                                    <p>
                                                        <asp:Label ID="lblUsuario" runat="server" CssClass="login01" Font-Bold="True"></asp:Label></p>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="login01" align="right">
                                                    <b>Area:</b>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblArea" runat="server" CssClass="login01" Font-Bold="True"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="middle" align="center">
                                        <img alt="" src="images/logos/logo_am.gif" />
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center" colspan="3">
                                        <asp:ImageButton ID="btnIngresar" runat="server" ImageUrl="~/images/imgIngresar.gif">
                                        </asp:ImageButton>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center" colspan="3">
                                        <asp:Label ID="lblSaludo" Visible="False" CssClass="Arial10B" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
                <input type="hidden" id="hidMsg" name="hidMsg" runat="server" />
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnIngresar" EventName="Click" />
            </Triggers>
        </asp:UpdatePanel>
    </div>
    </form>
</body>
</html>
