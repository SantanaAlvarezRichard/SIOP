<%@ Page Language="vb" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="SIOP_BIP_ReglasFinanciamiento.aspx.vb" Inherits="SIOP.SIOP_BIP_ReglasFinanciamiento" validateRequest="false" enableEventValidation="false" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register assembly="RJS.Web.WebControl.PopCalendar.Net.2010" namespace="RJS.Web.WebControl" tagprefix="rjs" %>
<%@ OutputCache Location="None" VaryByParam="None" %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">

    <style type="text/css">

        .style250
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
    </style>

    
	
    <script type="text/javascript">
	    /* No permite que la pagina regrese Atras */
	    if (window.history) {
	        function noBack() { window.history.forward() }
	        noBack();
	        window.onload = noBack;
	        window.onpageshow = function (evt) { if (evt.persisted) noBack() }
	        window.onunload = function () { void (0) }
	    }        	
	</script>
    
    <script type="text/javascript">
        /*bloqueo clic derecho*/
        document.oncontextmenu = function () { return false }

        document.onkeydown = function () {
            if (window.event && window.event.keyCode == 122) {
                window.event.keyCode = 505;
            }
            if (window.event && window.event.keyCode == 505) {
                return false;
            }
            var pressedKey = String.fromCharCode(event.keyCode).toLowerCase();
            if (event.ctrlKey && (pressedKey == "a" || pressedKey == "u" || pressedKey == "n")) { 
                event.returnValue = false;
            }
        }
        
        function f_PulsarEnter(e) {
	        tecla=(document.all) ? e.keyCode : e.which;
          if(tecla==13) return false;
        } 
	    
        /*Visualizar Regla de Financiamiento*/
        function f_VerReglasFin(nId, sServicio, sTipo_Cli, dMonto_Min_Finan, nMax_Cuotas, nCuota_Min_Inicial, nCosto_Finan, sRegla)
	    {

	        document.getElementById("MainContent_txtidReglasFinanciamiento").value = nId;
	        document.getElementById("MainContent_ddlServicios").value = sServicio;
	        document.getElementById("MainContent_ddlTipo_Cli").value = sTipo_Cli;
	        document.getElementById("MainContent_txtMonto_Min_Finan.Text").value = dMonto_Min_Finan;
	        document.getElementById("MainContent_ddlMax_Cuotas").value = nMax_Cuotas;
	        document.getElementById("MainContent_txtCuota_Min_Inicial.Text").value = nCuota_Min_Inicial;
	        document.getElementById("MainContent_txtCosto_Finan.Text").value = nCosto_Finan;
	        document.getElementById("MainContent_ddlRegla").value = sRegla;
	        document.forms["Form1"].submit();
	    }
	
        /*Validar Caracteres*/	
	    function f_ValidarCaracteres(e) { 
		    tecla = (document.all) ? e.keyCode : e.which;
		    if (tecla==8) return true; 
		    if (tecla==45) return true; 
		    if (tecla==95) return true;
		    patron =/[A-Za-z0-9ñÑáéíóú\s]/; 
		    te = String.fromCharCode(tecla);
		    return patron.test(te);
	    }

	    function ValidaSoloNumeros() {
	        if ((event.keyCode != 46  && event.keyCode < 48) || (event.keyCode > 57))
	            event.returnValue = false;
	    }
        //PROY-40018
	    function ValidaSoloNumerosReglas(f) {
	        if ((event.keyCode != 46 && event.keyCode < 48) || (event.keyCode > 57))
	            
	            document.getElementById("MainContent_"+f).value = 0;
	    }

        /*Validar Caracteres 2*/
        function f_ValidarCaracteres2(e) { 
		    tecla = (document.all) ? e.keyCode : e.which;
		    if (tecla==8) return true; 
		    if (tecla==45) return true; 
		    if (tecla==95) return true;
            if (tecla==44) return true; 
		    if (tecla==59) return true;  
            if (tecla==46) return true; 
		    if (tecla==58) return true; 
		    patron =/[A-Za-z0-9\s]/; 
		    te = String.fromCharCode(tecla);
		    return patron.test(te);
	    }
      
        /*Boton Guardar*/
	    function Grabar_onclick() {

	        var formulario = document.getElementById("MainContent_hiFormulario").value;

	        if (formulario == 1) {  //Si es formulario de reglas de financiamiento
	            var cuot = document.getElementById("MainContent_txtCuota_Min_Inicial").value;
                var mon = parseFloat(document.getElementById("MainContent_txtMonto_Min_Finan").value);
                var monMax = parseFloat(document.getElementById("MainContent_txtMonto_Max_Finan").value); 
               
	            if (isNaN(cuot)) {
	                document.getElementById("MainContent_txtCuota_Min_Inicial").focus();
	                alert("Cuota minima debe ser numerica");
	                return;
	            }
	            else {
//                    if (cuot <= 0) {
//                        document.getElementById("MainContent_txtCuota_Min_Inicial").focus();
//                        alert("Cuota minima debe ser mayor a 0");
//                        return;
//                    }
	            }


	            if (isNaN(cuot)) {
	                document.getElementById("MainContent_txtMonto_Min_Finan").focus();
	                alert("Monto minimo debe ser numerico");
	                return;
	            }
	            else {
	                if (mon <= 0) {
	                    document.getElementById("MainContent_txtMonto_Min_Finan").focus();
	                    alert("Monto minimo debe ser mayor a 0");
	                    return;
	                }
                   
                    if (monMax < mon) {
                        document.getElementById("MainContent_txtMonto_Max_Finan").focus();
                        alert("Monto maximo no debe ser menor al Monto minimo");
                        return;
                    }
	            }
	        }
	        else { 
                //Si es formulario de Mantenimiento de Parámetros
	            var valor = document.getElementById("MainContent_txtCosto_Finan").value;
	            if (valor == null || valor == "") {
	                alert("Debe ingresar un valor para el parámetro.");
	                return;
                }
            }
	        document.getElementById("MainContent_hidAccion").value = "GUARDAR";
	        document.forms["Form1"].submit();
        }

        function alltrim(sString) {
            while (sString.substring(0, 1) == ' ') {
                sString = sString.substring(1, sString.length);
            }
            while (sString.substring(sString.length - 1, sString.length) == ' ') {
                sString = sString.substring(0, sString.length - 1);
            }
            return sString;
        }

        /*Boton Actualizar*/
        function Actualizar_onclick() {            
            document.getElementById("MainContent_hidAccion").value = "GUARDAR";
            document.forms["Form1"].submit();
        }

        /*Boton Buscar*/	
        function Buscar_onclick(){
            document.getElementById("MainContent_hidAccion").value = "BUSCAR";
            document.forms["Form1"].submit();
        }


        /*Boton Editar*/
        function Editar_onclick(fel) {
            document.getElementById("MainContent_hidAccion").value = "EDITAR";
            document.forms["Form1"].submit();
        }

        /*Boton Cancelar*/
        function Cancelar_onclick() {
            document.getElementById("MainContent_hidAccion").value = "CANCELAR";
            document.forms["Form1"].submit();
        }
        
        /*Boton Salirr*/
        function Salir_onclick() {
            document.getElementById("MainContent_hidAccion").value = "SALIR";
            document.forms["Form1"].submit();
        }

        /*Boton Nuevo*/
        function Nuevo_onclick() {
            
            document.getElementById("MainContent_hidAccion").value = "NUEVO";
            document.forms["Form1"].submit();
        }
    </script>
    <style type="text/css">
        .ContenidoCentral
        {
            margin-right: 21px;
        }
        .style1
        {
            width: 20%;
        }
        .clsInputEnable
        {
            margin-right: 0px;
        }
        .style251
        {
            width: 4%;
        }
        .style253
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            
        }
        .Boton
{
	border: 1px solid #95b7f3;
    font-weight: bold;
	font-size: 10px;
	cursor: hand;
	color: #003399;
	font-family: Verdana;
	background-color: white;
	text-align: center;
	TEXT-DECORATION: none;
	BACKGROUND-REPEAT: repeat-x;
	background-color: #e9f2fe;
    }
.Boton
{
	    border: 1px solid #95b7f3;
            font-weight: bold;
	        font-size: 10px;
	        cursor: hand;
	        color: #003399;
	        font-family: Verdana;
	        background-color: white;
	        text-align: center;
	        TEXT-DECORATION: none;
	        BACKGROUND-REPEAT: repeat-x;
	/*background-color: #e9f2fe;*/
	BACKGROUND-IMAGE: url('../../../images/toolgrad.gif');
        }
        .style266
        {
            width: 268435488px;
        }
        .style277
        {
        }
        .style280
        {
            width: 8px;
        }
        .style283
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
            height: 1px;
        }
        .style284
        {
            height: 1px;
        }
        .style285
        {
            height: 21px;
        }
        .style287
        {
            width: 787px;
            height: 25px;
        }
        .style288
        {
            height: 25px;
        }
        .style289
        {
            width: 397px;
        }
        .style290
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: right;
            width: 397px;
        }
        .style291
        {
            width: 192px;
        }
        .style292
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            width: 192px;
        }
        </style>

</asp:Content>

<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
        <input style="width: 20px;" type="hidden" size="1" name="hiFormulario" id="hiFormulario" runat="server" /> 
        <input style="width: 20px;" type="hidden" size="1" name="hidAccion" id="hidAccion" runat="server" /> 
						
			<fieldset>       
                 <asp:Panel ID="PnlParam" runat="server" Width="100%" Visible="false" 
                        Height="133px" style="margin-bottom: 0px" border="0" BorderColor="White" 
                        BorderStyle="None" BorderWidth="0px" HorizontalAlign="Center">                
				<table cellspacing="1" cellpadding="2" align="center" border="0" 
                    style="height: 38px; width: 100%" >
                    <tr>
					<td class="style250" colspan="8" align="center" width="100%">
                        <center>
                            <asp:ScriptManager ID="ScriptManager1" runat="server">
                            </asp:ScriptManager>
                            PARAMETROS GENERALES</center>
                        </td>	
                        </tr>
                  <tr>
                        <td class="style277">
                            <asp:TextBox ID="txtidparamfinanciamiento" runat="server" BackColor="White" 
                                CssClass="clsInputEnable" Height="26px" MaxLength="50" 
                                onkeypress="return f_ValidarCaracteres(event)" tabIndex="1" Visible="False" 
                                Width="16px"></asp:TextBox>
                        </td>
                        <td class="style253">
                            Descripcion :</td>
                        <td>OAC</td>
                        <td class="style1">
                            <asp:TextBox ID="ddlPlazo_Pago" runat="server" BackColor="#FFFF99" Enabled="false"
                                CssClass="clsInputEnable" Height="26px" MaxLength="50" 
                                onkeypress="return f_ValidarCaracteres(event)" tabIndex="1" Width="461px"></asp:TextBox>
                        </td>
                        <td class="style280">
                            &nbsp;</td>
                        <td class="style253">
                            &nbsp;</td>
                        <td class="style266">
                            &nbsp;</td>
                        <td class="style251">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td class="style277">
                            &nbsp;</td>
                        <td class="style253">
                            Valor Parametro :</td>
                        <td class="style1">
                            <asp:TextBox ID="txtCosto_Finan" runat="server" BackColor="#FFFF99" 
                                CssClass="clsInputEnable" Height="26px" MaxLength="6" 
                                onkeypress="return f_ValidarCaracteres(event)" tabIndex="1" Width="63px"></asp:TextBox>
                            
                        </td>
                        <td align ="left">
                            <asp:Label ID="lblTipoValor" runat="server" Height="26px" Width="82px"></asp:Label>
                        </td>
                        <td class="style280">
                            &nbsp;</td>
                        <td class="style253">
                            &nbsp;</td>
                        <td class="style266">
                            &nbsp;</td>
                        <td class="style251">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td class="style277">
                            &nbsp;</td>
                        <td class="style253">
                            Activo : </td>
                        <td class="style1" colspan="2">
                            <asp:CheckBox ID="chkEstado" runat="server" />
                        </td>
                        <td class="style280">
                            &nbsp;</td>
                        <td class="style253">
                            &nbsp;</td>
                        <td class="style266">
                            &nbsp;</td>
                        <td class="style251">
                            &nbsp;</td>
                    </tr>
                        </table>
                             </asp:Panel>
                    <asp:Panel ID="Panel1" runat="server" Width="100%" Visible="false" 
                        Height="350px" style="margin-bottom: 0px" border="0" BorderColor="White" 
                        BorderStyle="None" BorderWidth="0px" HorizontalAlign="Center">

				<table cellspacing="1" cellpadding="2" align="center" border="0" 
                    style="height: 174px; width: 100%" >
                    <tr>
                        <td class="style250" align="center" colspan="7" width="100%">
                            <center>
                                ADMINISTRACIÓN DE REGLAS DE FINANCIAMIENTO</center></td>
                    </tr>
                    <tr>
                        <td class="style291">
                            &nbsp;</td>
                        <td class="style253">
                            &nbsp;</td>
                        <td class="style1">
                            &nbsp;</td>
                        <td class="style280">
                            &nbsp;</td>
                        <td class="style253">
                            &nbsp;</td>
                        <td class="style266">
                            <asp:TextBox ID="txtopt" runat="server" BackColor="#FFFF99" 
                                CssClass="clsInputEnable" Height="26px" MaxLength="2" 
                                onkeypress="return f_ValidarCaracteres(event)" tabIndex="1" Visible="False" 
                                Width="61px"></asp:TextBox>
                        </td>
                        <td class="style251">
                            &nbsp;</td>
                    </tr>
					<tr>
						<td class="style292" align="left" >Tipo Producto :</td>
						<td class="style1" >
                            <asp:dropdownlist id="ddlServicios" tabIndex="3" runat="server" Height="30px" Width="168px" Enabled="false">
                                <asp:ListItem Value="Movil Masivo">Movil Masivo</asp:ListItem>
                                <asp:ListItem Value="Movil Corporativo">Movil Corporativo</asp:ListItem>
                                <asp:ListItem Value="Fijo Masivo">Fijo Masivo</asp:ListItem>
                                <asp:ListItem Value="Fijo Corporativo">Fijo Corporativo</asp:ListItem>
                            </asp:dropdownlist>
                        </td>
                        <td class="style277">
                            <asp:TextBox ID="txtProID" runat="server" CssClass="clsInputEnable" 
                                Height="22px" MaxLength="50" onkeypress="return f_ValidarCaracteres2(event)" 
                                tabIndex="2" Visible="False" Width="24px"></asp:TextBox>
                        </td>
                        
					</tr>
					<tr>
                        <td class="style292" style="width:16%">
                            Monto Minimo de Financiamiento :
                        </td>
                        <td class="style1">
                            <asp:textBox ID="txtMonto_Min_Finan" runat="server" BackColor="#FFFF99" 
                                MaxLength="8" style="text-align: Right" Width="53px" Height="26px">0.00</asp:textBox>
                           <cc1:FilteredTextBoxExtender 
                            ID="fltMontMin" runat="server"
                            TargetControlID="txtMonto_Min_Finan"
                            FilterType="Numbers,Custom"
                            ValidChars=".">
                           </cc1:FilteredTextBoxExtender>
                            Soles
                            
                        </td>
        
                        <td class="style253">
                            Monto Maximo de Financiamiento :
                                <asp:textBox ID="txtMonto_Max_Finan" runat="server" BackColor="#FFFF99" 
                                MaxLength="8"  style="text-align: Right" Width="62px" Height="26px">0.00</asp:textBox>
                                <cc1:FilteredTextBoxExtender 
                            ID="FilteredTextBoxExtender1" runat="server"
                            TargetControlID="txtMonto_Max_Finan"
                            FilterType="Numbers,Custom"
                            ValidChars=".">
                           </cc1:FilteredTextBoxExtender>
                        </td>
                        <td align="left">
                            Soles
                        </td>
                                       
                    </tr>
					<tr>
						
						<td class="style253">Nro maximo de cuotas :</td>
						<td class="style1">                         
                                   <asp:DropDownList ID="ddlMax_Cuotas" runat="server" Height="16px" tabIndex="3" 
                                       Width="46px">
                                       <asp:ListItem Value="1"></asp:ListItem>
                                       <asp:ListItem Value="2"></asp:ListItem>
                                       <asp:ListItem Value="3"></asp:ListItem>
                                       <asp:ListItem Value="4"></asp:ListItem>
                                       <asp:ListItem Value="5"></asp:ListItem>
                                       <asp:ListItem Value="6"></asp:ListItem>
                                       <asp:ListItem Value="7"></asp:ListItem>
                                       <asp:ListItem Value="8"></asp:ListItem>
                                       <asp:ListItem Value="9"></asp:ListItem>
                                       <asp:ListItem Value="10"></asp:ListItem>
                                       <asp:ListItem Value="11"></asp:ListItem>
                                       <asp:ListItem Value="12"></asp:ListItem>
                                       <asp:ListItem Value="13"></asp:ListItem>
                                       <asp:ListItem Value="14"></asp:ListItem>
                                       <asp:ListItem Value="15"></asp:ListItem>
                                       <asp:ListItem Value="16"></asp:ListItem>
                                       <asp:ListItem Value="17"></asp:ListItem>
                                       <asp:ListItem Value="18"></asp:ListItem>
                                   </asp:DropDownList>
                                </td>
						<td class="style280">
                            &nbsp;</td>
						<td class="style253">&nbsp;</td>
						<td class="style266">
                            &nbsp;</td>
						<td class="style251">&nbsp;</td>
                        <td class="style291">
                            <asp:TextBox ID="txtIdReglasFinanciamiento" runat="server" BackColor="White" 
                                CssClass="clsInputEnable" Height="26px" MaxLength="50" 
                                onkeypress="return f_ValidarCaracteres(event)" tabIndex="1" Visible="False" 
                                Width="16px"></asp:TextBox>
                        </td>
					</tr>
                    <tr>
                        <td class="style292" align="left">Cuota Minima Inicial :</td>
						<td class="style1">
                            <asp:textbox style="text-align: Right"  id="txtCuota_Min_Inicial" 
                                runat="server"
								Width="53px" Height="26px" MaxLength="2" BackColor="#FFFF99">0</asp:textbox>
                            %</td>
                            <cc1:FilteredTextBoxExtender 
                            ID="FilteredTextBoxExtender2" runat="server"
                            TargetControlID="txtCuota_Min_Inicial"
                            FilterType="Numbers,Custom"
                            ValidChars=".">
                           </cc1:FilteredTextBoxExtender>
						<td class="style251">&nbsp;</td>
					</tr>
                    <tr>
						<td class="style253">Activo :</td>
						<td class="style1">                         
                            <asp:CheckBox ID="chkReglas" runat="server" />           
                        </td>
                        
						<td class="style280">
                            &nbsp;</td>
						<td class="style253">&nbsp;</td>
						<td class="style266">
                            &nbsp;</td>
						<td class="style251">&nbsp;</td>
					</tr>
					<tr>
                                             
                        <td class="style253">
                            Regla :
                        </td>
                        <td class="style266">
                            <asp:DropDownList ID="ddlRegla" runat="server" Height="30px" tabIndex="3" Width="46px">
                                <asp:ListItem Value="G"></asp:ListItem>
                                <asp:ListItem Value="E"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="style251">
                            &nbsp;</td>
                            <td class="style291">
                            <asp:DropDownList ID="ddlTipo_Cli" runat="server" Height="16px" tabIndex="3" 
                                Visible="False" Width="16px">
                                <asp:ListItem Value="Masivo"></asp:ListItem>
                                <asp:ListItem Value="Corporativo"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
					<tr>
						<td class="style292" align="left" >Estado Financiamiento :</td>
						<td class="style1" >
                            <asp:dropdownlist id="ddlEstado_Fin" tabIndex="4" runat="server" Height="30px" Width="168px">
                                <asp:ListItem Value="Activo">Activo</asp:ListItem>
                                <asp:ListItem Value="Corte Parcial">Corte Parcial</asp:ListItem>
                                <asp:ListItem Value="Desactivo">Desactivo</asp:ListItem>
                                
                            </asp:dropdownlist>
                        </td>
                        <td class="style277">
                            <asp:TextBox ID="TextBox10" runat="server" CssClass="clsInputEnable" 
                                Height="22px" MaxLength="50" onkeypress="return f_ValidarCaracteres2(event)" 
                                tabIndex="2" Visible="False" Width="24px"></asp:TextBox>
                        </td>
                        
					</tr>

                    


					<tr>
						<td class="style285" align="center" colspan="7">
                            <br />
                            <asp:Label ID="lblMensaje" runat="server" CssClass="lblRespuesta" Text=""></asp:Label>
                        </td>
					</tr>
				
                    <tr>
						<td colspan="7">
                        </td>						
					</tr>
					</table>
                
                    </asp:Panel>
                               
			</fieldset>
			<br/>
            
			<fieldset>
            <asp:Panel ID="pnlBoton" runat="server" Width="100%" Visible="false" 
                    BorderStyle="None" BorderColor="White" >   
                    		<table cellspacing="0" cellpadding="0" align="center" border="0" 
                    style="height: 57px; width: 100%; margin-right: 0px;"  >
							<tr>
						<td class="style277"></td>						
						<td align="center">
                            <asp:TextBox ID="TextBox8" runat="server" BackColor="White" 
                                CssClass="clsInputEnable" Height="26px" MaxLength="10" 
                                style="text-align: Right" tabIndex="1" Visible="False" Width="97px"></asp:TextBox>
                        </td>
                        <td align="left" >
                            <input id="btnGrabar" runat="server" class="Boton" 
                                onclick="Grabar_onclick();" type="button" value="Grabar" />
                            &nbsp;&nbsp;
                            <input id="btnUpdate" runat="server" class="Boton" 
                                onclick="Actualizar_onclick();" type="button" value="Grabar" />
                            &nbsp; &nbsp;&nbsp;
                            <input id="btnCancelar" runat="server" class="Boton" 
                                onclick="Cancelar_onclick();" type="button" value="Cancelar" />
                        </td>
					</tr>
                    </table>
                    </asp:Panel>

            <asp:Panel ID="PnlListaParam" runat="server" Width="100%" Visible="true" 
                    BorderStyle="None" BorderWidth="0px">

				<table cellspacing="0" cellpadding="0" align="center" border="0" style="height: 157px; width: 60%; margin-right: 0px;"  >

					<tr>
                    <td colspan="3" class="style283" align="center" width="100%"><center>Lista de PARAMETROS 
                        GENERALES</center></td>				
										
					</tr>
					<tr>
						<td align="center" valign="middle" colspan="3">

                        <table border="0" align="center" cellpadding="0" cellspacing="0" style="width: 100%">
                            <tr>
                        <td align="center" colspan="3" class="style1" align="center" style="width: 100%">

                         <asp:GridView ID="gvParamFinanciamiento" runat="server" AutoGenerateColumns="False" 
                              BackColor="White" BorderColor="#C9DFFD" BorderStyle="Solid" BorderWidth="1px" 
                                CellPadding="1" GridLines="Vertical" CssClass="MyDataGridHeader"
                                style="position: relative; top: 0px; left: 0px; width: 100%;" 
                                ShowHeaderWhenEmpty="True" EmptyDataText=" " AllowPaging="True"
                              TabIndex="8" DataKeyNames="COD_PARAMETRO,DES_PARAMETRO,VAL_PARAMETRO"
                              HeaderStyle-CssClass="MyDataGridHeader"
                              PagerStyle-HorizontalAlign="Center"
                              PagerStyle-VerticalAlign="Middle"
                              AlternatingRowStyle-BackColor="#F7F7F7"
                              SelectedRowStyle-BackColor="#D1DDF1"
                              SelectedRowStyle-ForeColor="#333333"
                              SelectedRowStyle-Font-Bold="true" Font-Size="Small" Height="36px" 
                                ForeColor="#333333" ShowFooter="True">

<AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
 <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />

 <EmptyDataRowStyle ForeColor="Red" />
                               <HeaderStyle CssClass="MyDataGridHeader" /> 
                               <Columns>

                                  <asp:BoundField DataField="COD_PARAMETRO" HeaderText="ID"
                                       HeaderStyle-Font-Size="8" 
                                       HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="40px">
<HeaderStyle HorizontalAlign="Center" Width="70px" BorderStyle="Double" CssClass="style250" Font-Underline="False" 
                                       ForeColor="#0066FF" Font-Size="8pt"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                  </asp:BoundField>

                                  <asp:BoundField DataField="DES_PARAMETRO" HeaderText="DESCRIPCION PARAMETRO"
                                       ReadOnly="True" HeaderStyle-Font-Size="8" 
                                       HeaderStyle-HorizontalAlign="Left" >   
<HeaderStyle HorizontalAlign="Left" CssClass="style250" ForeColor="#0066FF" Font-Size="8pt"></HeaderStyle>
                                  <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                  </asp:BoundField>

                                  <asp:BoundField DataField="VAL_PARAMETRO" 
                                       HeaderText="VALOR PARAMETRO" HeaderStyle-Font-Size="8"
                                       HeaderStyle-Width="150px" 
                                       HeaderStyle-HorizontalAlign="Center" ReadOnly="True" 
                                       DataFormatString="{0:F2}">       
<HeaderStyle HorizontalAlign="Center" Width="150px" CssClass="style250" ForeColor="#0066FF"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                  </asp:BoundField>
                                   
                                   <asp:BoundField DataField="Estado" HeaderText="ESTADO" HeaderStyle-Font-Size="8"
                                       HeaderStyle-Width="50px" 
                                       HeaderStyle-HorizontalAlign="Center" ReadOnly="True" >
                                       <HeaderStyle HorizontalAlign="Center" Width="50px" CssClass="style250" ForeColor="#0066FF"></HeaderStyle>
                                   </asp:BoundField>
                                   
                                   <asp:ButtonField ButtonType="Image" CommandName="Editar" 
                                       ImageUrl="~/images/EDITAR.gif" Text="Editar">
                                   <HeaderStyle CssClass="style250" />
                                   <ItemStyle HorizontalAlign="Center" Width="70px" VerticalAlign="Middle" />
                                   </asp:ButtonField>

                                   <asp:TemplateField visible=false>
                                       <ItemTemplate>
                                           <asp:ImageButton ID="DeleteProv" runat="server" CausesValidation="false" 
                                               CommandName="Delete" ImageUrl="~/images/Eliminar.gif" 
                                               OnClientClick="return confirm('¿Está seguro de eliminar Parametro seleccionada?');" 
                                               ToolTip="Eliminar" />
                                       </ItemTemplate>
                                       <HeaderStyle CssClass="style250" />
                                       <ItemStyle HorizontalAlign="Center" Width="50px" />
                                   </asp:TemplateField>

                                   <asp:TemplateField HeaderText="No" Visible="False">
                                       <ItemTemplate>
                                           <asp:ImageButton ID="ImageButton1" runat="server" CommandName="" ImageUrl="" 
                                               ToolTip="" />
                                       </ItemTemplate>
                                   </asp:TemplateField>
                             
                                </Columns>
<FooterStyle BackColor="#5D7B9D" Font-Bold="True" Font-Size="Smaller" ForeColor="White"></FooterStyle>

<PagerStyle HorizontalAlign="Center" VerticalAlign="Middle" Font-Size="Smaller" BackColor="#284775" 
                                   ForeColor="White"></PagerStyle>

<SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333"></SelectedRowStyle>
                               <SortedAscendingCellStyle BackColor="#E9E7E2" />
                               <SortedAscendingHeaderStyle BackColor="#506C8C" />
                               <SortedDescendingCellStyle BackColor="#FFFDF8" />
                               <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                            </asp:GridView> 

                        </td>
					        </tr>
                        </table>

                        </td>     
                    </tr>
                    <tr>
                        <td colspan="3" style="visibility:hidden">
                            <asp:TextBox ID="TextBox1" runat="server" BackColor="White" BorderColor="White" 
                                BorderStyle="Dotted" ForeColor="White" ReadOnly="True" Width="24px"></asp:TextBox>
                            <asp:TextBox ID="TextBox2" runat="server" BackColor="White" 
                                BorderColor="White" BorderStyle="Dotted" ForeColor="White" ReadOnly="True" 
                                Width="24px"></asp:TextBox>
                            <asp:TextBox ID="TextBox3" runat="server" BackColor="White" 
                                BorderColor="White" BorderStyle="Dotted" ForeColor="White" ReadOnly="True" 
                                Width="34px"></asp:TextBox>
                            <asp:TextBox ID="TextBox4" runat="server" BackColor="White" 
                                BorderColor="White" BorderStyle="Dotted" ForeColor="White" ReadOnly="True" 
                                Width="24px"></asp:TextBox>
                            <asp:TextBox ID="TextBox5" runat="server" BackColor="White" 
                                BorderColor="White" BorderStyle="Dotted" ForeColor="White" ReadOnly="True" 
                                Width="16px"></asp:TextBox>
                            <asp:TextBox ID="TextBox6" runat="server" BackColor="White" 
                                BorderColor="White" BorderStyle="Dotted" ForeColor="White" ReadOnly="True" 
                                Width="16px"></asp:TextBox>
                            <asp:TextBox ID="TextBox7" runat="server" BackColor="White" 
                                BorderColor="White" BorderStyle="Dotted" ForeColor="White" ReadOnly="True" 
                                Width="24px"></asp:TextBox>
                        </td>
                    </tr>
                    </table>
                </asp:Panel>
            <asp:Panel ID="Panel2" runat="server" Width="100%" Visible="true" 
                    BorderStyle="None" BorderWidth="0px">                
            
				<table cellspacing="0" cellpadding="0" align="center" border="0" 
                    style="height: 157px; width: 80%; margin-right: 0px;"  >

					<tr>
                    <td class="style250" align="center" width="100%">
                    <center>Lista de Items de Reglas de Financiamiento</center>
                    </td>
						
					</tr>
					<tr>
						<td align="center" valign="middle"  >
                        <table border="0" align="center" cellpadding="0" cellspacing="0" style="width: 100%">
                        <tr>
                        <td align="center" class="style1" align="center" style="width: 100%">
                        <center>
                         <asp:GridView ID="gvReglasFinanciamiento" runat="server" AutoGenerateColumns="False" 
                              BackColor="White" BorderColor="#C9DFFD" BorderStyle="Solid" BorderWidth="1px" 
                                CellPadding="1" GridLines="Vertical" CssClass="MyDataGridHeader"
                                style="position: relative; top: 0px; left: 0px; width: 100%;" 
                                ShowHeaderWhenEmpty="True" EmptyDataText=" " AllowPaging="True"
                              TabIndex="10" DataKeyNames="IDREGLASFINANCIAMIENTO,SERVICIOS,ESTADO_SERVICIOS_DESEADO,MONTO_MIN_FINAN,MONTO_MAX_FINAN,MAX_CUOTAS,CUOTA_MIN_INICIAL,COSTO_FINAN,REGLA,USUARIO,PLAZO_PAGO,APLICA_CONDO"
                              HeaderStyle-CssClass="MyDataGridHeader"
                              PagerStyle-CssClass="HeaderCentral"
                              PagerStyle-HorizontalAlign="Center"
                              PagerStyle-VerticalAlign="Middle"
                              FooterStyle-CssClass="HeaderCentral"
                              AlternatingRowStyle-BackColor="#F7F7F7"
                              SelectedRowStyle-BackColor="#D1DDF1"
                              SelectedRowStyle-ForeColor="#333333"
                              SelectedRowStyle-Font-Bold="true" Font-Size="Small" Height="36px" 
                                ForeColor="#333333" ShowFooter="True">        
                                                     
<AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
 <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
 <EmptyDataRowStyle ForeColor="Red" />

                               <HeaderStyle CssClass="MyDataGridHeader" /> 
                               <Columns>

                                  <asp:BoundField DataField="IDREGLASFINANCIAMIENTO" HeaderText="ID"
                                       HeaderStyle-Font-Size="8" 
                                       HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="50px">
<HeaderStyle HorizontalAlign="Center" Width="50px" BorderStyle="Double" CssClass="style250" Font-Underline="False" 
                                       ForeColor="#0066FF" Font-Size="8pt"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                  </asp:BoundField>

                                  <asp:BoundField DataField="SERVICIOS" HeaderText="TIPO"
                                       ReadOnly="True" HeaderStyle-Font-Size="8" 
                                       HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="180px">   
<HeaderStyle HorizontalAlign="Center" Width="180px" CssClass="style250" ForeColor="#0066FF"></HeaderStyle>
                                  <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                  </asp:BoundField>

                                  
                                  <asp:BoundField DataField="ESTADO_SERVICIOS_DESEADO" HeaderText="ESTADO DE SERVICIO DESEADO"
                                       ReadOnly="True" HeaderStyle-Font-Size="8" 
                                       HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="180px">   
<HeaderStyle HorizontalAlign="Center" Width="250px" CssClass="style250" ForeColor="#0066FF"></HeaderStyle>
                                  <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                  </asp:BoundField>
                                  

                                  <asp:BoundField DataField="MONTO_MIN_FINAN" 
                                       HeaderText="MONTO MINIMO FINANCIAMIENTO" HeaderStyle-Font-Size="8"
                                       HeaderStyle-Width="300px" 
                                       HeaderStyle-HorizontalAlign="Center" ReadOnly="True" 
                                       DataFormatString="{0:F2}">       
<HeaderStyle HorizontalAlign="Center" Width="150px" CssClass="style250" ForeColor="#0066FF" Font-Size="8pt"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                  </asp:BoundField>

                                  
                                  <asp:BoundField DataField="MONTO_MAX_FINAN" 
                                       HeaderText="MONTO MAXIMO FINANCIAMIENTO" HeaderStyle-Font-Size="8"
                                       HeaderStyle-Width="300px" 
                                       HeaderStyle-HorizontalAlign="Center" ReadOnly="True" 
                                       DataFormatString="{0:F2}">       
<HeaderStyle HorizontalAlign="Center" Width="150px" CssClass="style250" ForeColor="#0066FF" Font-Size="8pt"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                  </asp:BoundField>
                                  

                                   <asp:BoundField HeaderText="% CUOTA MINIMA" HeaderStyle-Font-Size="8" 
                                       HeaderStyle-HorizontalAlign="Center" ReadOnly="True" 
                                       DataField="CUOTA_MIN_INICIAL" 
                                       DataFormatString="{0:F2}" HeaderStyle-Width="200px">
<HeaderStyle HorizontalAlign="Center" Width="150px" CssClass="style250" ForeColor="#0066FF"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                  </asp:BoundField>

<asp:BoundField DataField="MAX_CUOTAS" 
                                       HeaderText="NRO MAXIMO DE CUOTAS" HeaderStyle-Font-Size="8"
                                       HeaderStyle-HorizontalAlign="Center" ReadOnly="True">                                   
<HeaderStyle HorizontalAlign="Center" Width="200px" CssClass="style250" ForeColor="#0066FF"></HeaderStyle>
                                   <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                   </asp:BoundField>

                                   <asp:BoundField HeaderText="MODALIDAD" HeaderStyle-Font-Size="8"
                                       HeaderStyle-HorizontalAlign="Center" 
                                       DataField="REGLA" >
<HeaderStyle CssClass="style250" ForeColor="#0066FF" HorizontalAlign="Center" ></HeaderStyle>
<ItemStyle HorizontalAlign="Center"></ItemStyle>
                                   </asp:BoundField>

                                   
                                   <asp:BoundField DataField="Estado" HeaderText="ESTADO SERVICIO" HeaderStyle-Font-Size="8"
                                       HeaderStyle-HorizontalAlign="Center" >
                                    <HeaderStyle Width="100px" CssClass="style250" ForeColor="#0066FF" HorizontalAlign="Center" ></HeaderStyle>
<ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:BoundField>
                                    

                                   <asp:ButtonField ButtonType="Image" CommandName="Editar" 
                                       ImageUrl="~/images/EDITAR.gif" Text="Editar">
                                   <HeaderStyle CssClass="style250" />
                                   </asp:ButtonField>

                                   <asp:ButtonField ButtonType="Image" CommandName="Delete" 
                                       ImageUrl="~/images/Eliminar.gif" Text="Eliminar" >
                                   <HeaderStyle CssClass="style250" />
                                   </asp:ButtonField>

                                  <asp:TemplateField Visible="false">
                                       <ItemTemplate>
                                           <asp:ImageButton ID="DeleteReg" runat="server" CausesValidation="false" 
                                               CommandName="Delete" ImageUrl="~/images/Eliminar.gif" 
                                               OnClientClick="return confirm('¿Está seguro de eliminar Regla de Financiamiento seleccionada?');" 
                                               ToolTip="Eliminar" />
                                       </ItemTemplate>
                                       <HeaderStyle CssClass="style250" />
                                       <ItemStyle HorizontalAlign="Center" Width="50px" />
                                   </asp:TemplateField>

                                   <asp:TemplateField HeaderText="No" Visible="False">
                                       <ItemTemplate>
                                           <asp:ImageButton ID="ImageButton1" runat="server" 
                                               CommandName="" ImageUrl="" 
                                               ToolTip="" />
                                       </ItemTemplate>
                                   </asp:TemplateField>
                                </Columns>

<FooterStyle CssClass="HeaderCentral" BackColor="#5D7B9D" Font-Bold="True" ForeColor="White"></FooterStyle>
<PagerStyle HorizontalAlign="Center" VerticalAlign="Middle" CssClass="HeaderCentral" BackColor="#284775" 
                                   ForeColor="White"></PagerStyle>

<SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333"></SelectedRowStyle>
                               <SortedAscendingCellStyle BackColor="#E9E7E2" />
                               <SortedAscendingHeaderStyle BackColor="#506C8C" />
                               <SortedDescendingCellStyle BackColor="#FFFDF8" />
                               <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                            </asp:GridView> 
                        </center>                                     
                        </td>
					</tr>
                        </table>
                        </td>
                    <tr>
                        <td></td>
                        </tr>
                        
                          
						  
                          
                            <caption>
                                <asp:Label ID="lblRespuesta" runat="server" CssClass="lblRespuesta"></asp:Label>
                            </caption>
                    </tr>

                    </table>
                    </asp:Panel>


                    <asp:Panel ID="PnlBotonBajo" runat="server" Width="100%" Visible="true" 
                    Height="58px" >
                    <table cellspacing="0" cellpadding="0" align="center" border="0" 
                    style="height: 58px; width: 60%; margin-right: 0px;"  >
                    <tr>
                    <td align="center" width="100%">
                    
                            <table>
                            <tr>
                                                                                   
                                <td align="center" class="lblTexto" colspan="3">
                                    &nbsp;
                                    <input id="Button1" type="button" onclick="Nuevo_onclick();" runat="server" 
                                                value="Nuevo" class="Boton" />
                                    <input id="btnSalir" type="button" onclick="Salir_onclick();" runat="server" 
                                                value="Salir" class="Boton" />
                                    &nbsp; &nbsp; &nbsp; &nbsp;
                                </td>
                        
                            </tr>
                 
                            <tr>
                                <td align="left" class="style288">
                                    <asp:Label ID="lbl01" runat="server" Visible="False" Width="137px">Número de Registros:</asp:Label>
                                    <asp:Label ID="lblNR" runat="server" Visible="False" Width="31px"></asp:Label>
                                </td>
                                <td align="left" class="style288">
                                    <table align="center" border="0" cellpadding="0" cellspacing="0" 
                                        style="width: 100%">
                                        <tr>
                                            <td align="center" class="lblTexto">
                                                <asp:Label ID="lbl5" runat="server" Visible="False" Width="40px">Página</asp:Label>
                                                <asp:Label ID="lblPI0" runat="server" Visible="False" Width="12px"></asp:Label>
                                                <asp:Label ID="lbl6" runat="server" Visible="False" Width="5px">de</asp:Label>
                                                <asp:Label ID="lblPF0" runat="server" Visible="False" Width="12px"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td align="left" class="style287">
                                    <asp:Label ID="lbl04" runat="server" Visible="False" Width="118px">Total de Registros:</asp:Label>
                                    <asp:Label ID="lblTR" runat="server" Visible="False" Width="15px"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3" style="visibility:hidden">
                                    <asp:TextBox ID="txtIdVer" runat="server" BackColor="White" BorderColor="White" 
                                        BorderStyle="Dotted" ForeColor="White" ReadOnly="True" Width="24px"></asp:TextBox>
                                    <asp:TextBox ID="txtIdReglasFinanciamiento2" runat="server" BackColor="White" 
                                        BorderColor="White" BorderStyle="Dotted" ForeColor="White" ReadOnly="True" 
                                        Width="24px"></asp:TextBox>
                                    <asp:TextBox ID="txtEstado" runat="server" BackColor="White" 
                                        BorderColor="White" BorderStyle="Dotted" ForeColor="White" ReadOnly="True" 
                                        Width="34px"></asp:TextBox>
                                    <asp:TextBox ID="txtColumnaOrdenamiento" runat="server" BackColor="White" 
                                        BorderColor="White" BorderStyle="Dotted" ForeColor="White" ReadOnly="True" 
                                        Width="24px"></asp:TextBox>
                                    <asp:TextBox ID="txtIndicePagina" runat="server" BackColor="White" 
                                        BorderColor="White" BorderStyle="Dotted" ForeColor="White" ReadOnly="True" 
                                        Width="16px"></asp:TextBox>
                                    <asp:TextBox ID="txtCriterioOrdenamiento" runat="server" BackColor="White" 
                                        BorderColor="White" BorderStyle="Dotted" ForeColor="White" ReadOnly="True" 
                                        Width="16px"></asp:TextBox>
                                    <asp:TextBox ID="txtBandera" runat="server" BackColor="White" 
                                        BorderColor="White" BorderStyle="Dotted" ForeColor="White" ReadOnly="True" 
                                        Width="24px"></asp:TextBox>
                                </td>
                            </tr>
                            </table>

                    </td>
                    </tr>
                    </table>

                    
                </asp:Panel>
                
                

			</fieldset>
		
		

 </asp:Content>

