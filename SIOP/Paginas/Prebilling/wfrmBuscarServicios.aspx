<%@ Page Language="VB" AutoEventWireup="false" Inherits="SIOP.Paginas_Prebilling_wfrmBuscarServicios" Codebehind="wfrmBuscarServicios.aspx.vb" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <link href="../../Styles/General.css" type="text/css" rel="Stylesheet" />
    <style type="text/css">
        
        #tblGeneradoLineasDetalle
        {
            width: 100%;
        }
        #tblGeneradoLineas
        {
            width: 99%;
        }
        
        .style3
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
        }
        .style5
        {
            width: 724px;
        }
        #form1
        {
            width: 473px;
            height: 211px;
        }
        .style6
        {
            width: 724px;
            height: 35px;
        }
    </style>
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>
    <script language="javascript" type="text/javascript">
        /*deshabilita la seleccion del cursor*/
        window.onload = function () { document.onselectstart = function () { return false; } }

        /*bloqueo clic derecho*/
        document.oncontextmenu = function () { return false }

        function Cerrar() {
            window.close();
        }

        function seleccionarTodo(chk) {
            var xState = chk.checked;
            var theBox = chk;
            var nombre = "chkMarcar_";
            var idBox;
            elm = theBox.form.elements;
            for (i = 0; i < elm.length; i++) {
                if (elm[i].type == "checkbox" && elm[i].id != theBox.id) {
                    idBox = elm[i].id;
                    var index = idBox.indexOf(nombre);
                    if (elm[i].checked != xState)
                        elm[i].click();
                }
            }
        }


        function validarSeleccion() {
            var prb = document.getElementsByTagName('input');
            var cant = prb.length;
            var flag = false;
            for (i=0; i<cant; i++){
                if (prb[i].type=='checkbox' && prb[i].id != 'dgLista_chkMarcar') {
                    if (prb[i].checked) {
                        flag = true;
                    }
                }
            }

            return flag;
        }

        function seleccionarItem() {

        }

        function aceptar() {
            if (validarSeleccion() == false) {
                alert('Debe Seleccionar al menos un Servicio');
                return false;
            }
            document.getElementById('hidAccion').value = 'A';
            form1.submit();           
        }

        function RTrim(String) {
            var i = 0;
            var j = String.length - 1;

            if (String == null)
                return (false);

            for (j = String.length - 1; j >= 0; j--) {
                if (String.substr(j, 1) != ' ' &&
			        String.substr(j, 1) != '\t')
                    break;
            }

            if (i <= j)
                return (String.substr(i, (j + 1) - i));
            else
                return ('');
        }

        function LTrim(String) {
            var i = 0;
            var j = String.length - 1;
            if (String == null)
                return (false);
            for (i = 0; i < String.length; i++) {
                if (String.substr(i, 1) != ' ' &&
		                String.substr(i, 1) != '\t')
                    break;
            }
            if (i <= j)
                return (String.substr(i, (j + 1) - i));
            else
                return ('');
        }
        
        function inicio() {
            if (RTrim(LTrim(document.getElementById('hidAccion').value)) == 'OK_CLOSE') {
                document.getElementById('hidAccion').value = 'C';
                form1.submit(); 
                return;
            }
            var msg = RTrim(LTrim(document.getElementById('hidMsg').value));
            if (msg != '') alert(msg);
        }

    </script>
</head>
<body onload="inicio();">
    <form id="form1" runat="server">
    <div>
        <table cellspacing="0" cellpadding="0" border="0" style="width: 99%">
				<tr>
					<td>
						<table id="tblGeneradoLineas" cellspacing="1" cellpadding="0">
							<tr>
								<td class="myHeader" height="15" align="center">SERVICIOS</td>
							</tr>
							<tr id="trGenerador">
								<td class="style5">
									<table class="style3" id="tblGeneradoLineasDetalle" cellspacing="1" 
                                        cellpadding="0" border="0">
										<tr>
                                           <td><input id="hidAccion" style="WIDTH: 8px; HEIGHT: 22px" type="hidden" size="1" name="hidAccion" runat="server" />
                                                <input id="hidMsg" style="WIDTH: 5px; HEIGHT: 22px" type="hidden" size="1" name="hidMsg" runat="server" />
                                                <input id="hidListaSeleccionado" style="WIDTH: 5px; HEIGHT: 22px" type="hidden" size="1" name="hidListaSeleccionado" runat="server" />
                                                         <asp:datagrid id="dgLista" runat="server" Width="100%" 
                                                   AutoGenerateColumns="False" >
																<Columns>														
																	<asp:TemplateColumn HeaderText="Codigo">
																		<HeaderStyle HorizontalAlign="Center" CssClass="TablaTitulos"></HeaderStyle>
																		<ItemStyle HorizontalAlign="left"></ItemStyle>
																		<ItemTemplate>
																			<asp:Label ID="hidServiciosId" cssclass="TablaFilas" Runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO")%>'>
																			</asp:Label>
																		</ItemTemplate>
																	</asp:TemplateColumn>
																	<asp:TemplateColumn HeaderText="Descripcion">
																		<HeaderStyle HorizontalAlign="Center" CssClass="TablaTitulos"></HeaderStyle>
																		<ItemStyle HorizontalAlign="left"></ItemStyle>
																		<ItemTemplate>
																			<asp:Label ID="lblServiciosDes" cssclass="TablaFilas" Runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%>'>
																			</asp:Label>
																		</ItemTemplate>
																	</asp:TemplateColumn>
                                                                    <asp:TemplateColumn HeaderText="">
																		<HeaderStyle Wrap="False" HorizontalAlign="Center" Width="10px" CssClass="TablaTitulos"></HeaderStyle>
																		<ItemStyle HorizontalAlign="Center"></ItemStyle>
																		<HeaderTemplate>
																			<asp:CheckBox id="chkMarcar" onclick="javascript:seleccionarTodo(this);" ToolTip="Seleccionar Todo/Deseleccionar Todo"
																				AutoPostBack="false" Runat="server" Text="" TextAlign="Right"></asp:CheckBox>
																		</HeaderTemplate>
																		<ItemTemplate>
																			<asp:Label ID="lblMarcar" Runat="server"></asp:Label>
																		</ItemTemplate>
																	</asp:TemplateColumn>                                                                   
																</Columns>
															</asp:datagrid>
											</td>
										</tr>
									</table>
							</tr>
                             <tr>
                                <td class="style6"><asp:label id="lblMensaje" runat="server" CssClass="style3" ForeColor="Red"></asp:label></td>
                            </tr>
                            <tr>
                                <td>
                                    <br />
                                </td>
                            </tr>
							<tr>
								<td align="center" class="style5">
                                    <input id="Seleccionar" style="WIDTH: 126px; CURSOR: hand; HEIGHT: 19px"
									type="button" value="Seleccionar" name="Seleccionar" class="Boton" runat="server" onclick="aceptar()" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <input id="btnCerrar" style="WIDTH: 126px; CURSOR: hand; HEIGHT: 19px" runat="server"
                                    type="button" value="Cerrar" name="btnCerrar" class="Boton" onclick="Cerrar()" />
                                </td>
							</tr>                           
						</table>
					</td>
				</tr>
			</table>
    </div>
    </form>
</body>
</html>