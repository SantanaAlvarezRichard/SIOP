<%@ Page Language="vb" AutoEventWireup="false" Codebehind="SIOP_Validar.aspx.vb" Inherits="SIOP.SIOP_Validar" AspCompat="true" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag"  %>

<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl" TagPrefix="rjs" %>

<html xmlns="http://www.w3.org/1999/xhtml">

	<HEAD>
		<title>SIOP Autenticación</title>
        <link href="../Styles/General.css" rel="stylesheet" type="text/css" />
        <link href="../Styles/Reproc.css" rel="stylesheet" type="text/css" />
        <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>
        <script src="../Scripts/jsUpdateProgress.js" type="text/javascript"></script>
        <script src="../Scripts/jquery/jquery-1.7.2.min.js" type="text/javascript"></script>
		<base target="_self" />

		<script language="JavaScript" type="text/JavaScript">
		    window.onbeforeunload = UnLoadPage;
		    $(window).load(function () {
		        inicio();
		    })

		    function UnLoadPage() {
		        if (event.clientY < 0) {
		            FC_Cerrar();
		        }
		    }


		    function fin() {
		        FC_Cerrar();
                
		    }

		    function FC_Cerrar() {
		        var hPag = document.getElementById('hidPagina').value;		        


		        window.close();
		        return;
		    }

		    function FC_Enter(event) {
		        var nav4 = window.Event ? true : false;
		        var key = nav4 ? event.which : event.keyCode;
		        if (key == 13) FC_Validar();
		    }

		    function FC_Validar() {
		        var temp = parseFloat(document.getElementById('hidVeces').value);
		        document.getElementById('hidAccion').value = 'V';
		        document.getElementById('btnValidar').disabled = true;
		        document.getElementById('btnCancelar').disabled = true;
		        temp = temp + 1;
		        document.getElementById('hidVeces').value = temp;
		        $('#Form1').submit();
		    }

		    function inicio() {

		        document.getElementById("txtUsuario").value = "";
		        document.getElementById("txtPass").value = "";
		        document.getElementById('btnValidar').disabled = false;
		        document.getElementById('btnCancelar').disabled = false;
		        $('#hidAccion').val('');
		        return;	
		    }
		</script>
	</HEAD>
	<body  onunload="fin();">
		<form id="Form1" method="post" runat="server">
			<input id="hidAccion" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidAccion"	runat="server" /> 
            <input id="hidPagina" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidPagina"	runat="server" /> 
            <input id="hidMonto" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidMonto" runat="server" />  
            <input id="hidUnidad" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidUnidad" runat="server" /> 
            <input id="hidTipoValidacion" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidTipoValidacion" runat="server" /> 
            <input id="hidPerfiles" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidPerfiles" runat="server" /> 
            <input id="hidtipoMensaje" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidtipoMensaje" runat="server" />  
            <input id="hidOpcion" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidOpcion" runat="server" /> 
            <input id="hidDescripcionProceso" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidDescripcionProceso" runat="server" />  
            <input id="hidConcepto" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidConcepto" runat="server" /> 
            <input id="hidModalidad" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidModalidad" runat="server" /> 
            <input id="hidperfil" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidperfil" runat="server" /> 
            <input id="hidUserValidator" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidUserValidator" runat="server" /> 
            <input id="hidAccionDetEnt" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidAccionDetEnt" runat="server" /> 
            <input type="hidden" id="hidNumAttempts" name="hidNumAttempts" runat="server" value="0" /> 
			<TABLE class="Arial11BV" style="Z-INDEX: 101; LEFT: 2px; POSITION: absolute; TOP: 2px" borderColor="#336699" cellSpacing="0" cellPadding="0" width="270" border="2" id="tblContenedor">
				<tr>
					<td>
						<TABLE class="Arial11BV" borderColor="#336699" cellSpacing="0" cellPadding="0" width="100%" border="0">
							<TBODY>
								<tr>
									<td vAlign="top" align="center" bgColor="#5991bb" colSpan="3"><ASP:LABEL id="lblTitulo" runat="server" font-size="12pt" font-bold="True" forecolor="White">AUTORIZACIÓN</ASP:LABEL></td>
								</tr>
								<tr>
									<td style="HEIGHT: 10px" colSpan="3"></td>
								</tr>
								<tr>
									<td style="width: 15%;" align="right">Usuario</td>
									<td style="PADDING-LEFT: 3px; WIDTH: 10px" align="left">:</td>
									<td><asp:textbox id="txtUsuario" runat="server" CssClass="clsTxtFlat"></asp:textbox></td>
								</tr>
								<tr>
									<td style="WIDTH: 100px; HEIGHT: 20px" align="right">Contraseña</td>
									<td style="PADDING-LEFT: 3px; WIDTH: 10px" align="left">:</td>
									<td><asp:textbox id="txtPass" runat="server" CssClass="clsTxtFlat" TextMode="Password"></asp:textbox></td>
								</tr>
								<tr>
									<td style="HEIGHT: 10px" colSpan="3"></td>
								</tr>
								<tr>
									<td colSpan="3">
										<table cellSpacing="0" cellPadding="0" width="100%" border="0">
											<tr>
												<td align="right">
                                                    <input class="Boton" id="btnValidar" onmouseover="this.className='BotonResaltado';" style="WIDTH: 100px; CURSOR: hand; HEIGHT: 19px"
														onclick="FC_Validar()" onmouseout="this.className='Boton';" type="button" value="Validar" name="btnValidar"
														runat="server" />
                                                </td>
												<td style="WIDTH: 10px"></td>
												<td align="left">
                                                    <input class="Boton" id="btnCancelar" onmouseover="this.className='BotonResaltado';" style="WIDTH: 100px; CURSOR: hand; HEIGHT: 19px"
														onclick="FC_Cerrar()" onmouseout="this.className='Boton';" type="button" value="Cancelar" name="btnCancelar"
														runat="server" />
                                                </td>
											</tr>
										</table>
									</td>
								</tr>
								<tr>
									<td style="HEIGHT: 10px" colSpan="3"></td>
								</tr>
				</tr>
			</TABLE>
			<input id="hidTipoA" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidTipoA"
				runat="server" /><input id="hidMotivoA" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidMotivoA"
				runat="server" /><input id="hidTelefono" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidTelefono"
				runat="server" /><input id="hidLogin" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidLogin"
				runat="server" /><input id="hidCO" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidCO"
				runat="server" /><input id="hidVeces" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidVeces"
				runat="server" value="0" /><input id="hidPagDCM" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" value="0"
				name="hidVeces" runat="server" /><input id="hidMigracion" style="WIDTH: 10px; HEIGHT: 18px" type="hidden" size="1" name="hidMigracion"
				runat="server" value="0" /></td></tr></TBODY></TABLE></form>
	</body>
</HTML>
