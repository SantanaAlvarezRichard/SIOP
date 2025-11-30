<%@ Page Language="VB" AutoEventWireup="false" Inherits="SIOP.sessionOut" Codebehind="sessionOut.aspx.vb" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <title>SISTEMA DE OPERACIONES</title>
    <link href="~/Styles/General.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <br><br><br><br><br><br>
			<table borderColor="#5991bb" cellspacing="0" cellpadding="3" width="660" align="center"
				bgColor="#ffffff" border="1">
				<tr valign="middle">
					<td valign="middle">
						<table cellspacing="0" cellpadding="0" width="650" bgColor="#ffffff" border="0">
							<tr>
								<td style="PADDING-RIGHT: 10px; PADDING-LEFT: 10px; FONT-WEIGHT: bold; FONT-SIZE: 24px; PADDING-BOTTOM: 5px; COLOR: #ffffff; PADDING-TOP: 5px; FONT-FAMILY: Verdana, Arial, Helvetica"
									valign="middle" align="center" bgColor="#5991bb" colSpan="3" height="75"><span><i>Sistema de Operaciones</i></span>
								</td>
							</tr>
							<tr bgColor="#ffffff" style="height:3px">
								<td colSpan="3"><!--img height="3" width="1" border="0" alt=""--></td>
							</tr>
							<tr bgColor="#ff9900" style="height:4px">
								<td colSpan="3"><!--img height="3" width="1" border="0" alt=""--></td>
							</tr>
							<tr bgColor="#ffffff" style="height:3px">
								<td colSpan="3"><!--img height="3" width="1" alt=""--></td>
							</tr>
							<tr>
								<td class="login01" align="center" width="150"><img src="images/logos/hm_tim.gif" alt=""/><br/>
									América Móvil Peru
								</td>
								<td valign="middle" bgColor="#ffffff" height="170">
									<table cellpadding="3" width="80%" align="center" class="Arial10B">
										<tr>
											<td align="right"><font size="4">Se ha cerrado la sesión:</font></td>
										</tr>
										<tr>
											<td>&nbsp;</td>
										</tr>
										<tr>
											<td align="right">Para ingresar haga click en el siguiente enlace:<br>
												
                                <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Inicio.aspx">Inicio</asp:HyperLink></td>
										</tr>
									</table>
								</td>
								<td valign="middle" align="center"><img src="images/logos/logo_am.gif" alt=""/></td>
							</tr>
						</table>
					</td>
				</tr>
			</table>
    </div>
    </form>
</body>
</html>
