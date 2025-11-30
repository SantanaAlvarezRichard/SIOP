<%@ Page Language="vb" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="wfrmMant_Alt_Solucion.aspx.vb" Inherits="SIOP.wfrmMant_Alt_Solucion" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register assembly="RJS.Web.WebControl.PopCalendar.Net.2010" namespace="RJS.Web.WebControl" tagprefix="rjs" %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">

    <style type="text/css">
        .style227
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: right;
            width: 350px;
        }
        
        
               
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
        /*bloqueo clic derecho*/
        document.oncontextmenu = function () { return false }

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
	        document.getElementById("MainContent_txtServicios").value = sServicio;
	        document.getElementById("MainContent_ddlTipo_Cli").value = sTipo_Cli;
	        document.getElementById("MainContent_txtMonto_Min_Finan.Text").value = dMonto_Min_Finan;
	        document.getElementById("MainContent_ddlMax_Cuotas").value = nMax_Cuotas;
	        document.getElementById("MainContent_txtCuota_Min_Inicial.Text").value = nCuota_Min_Inicial;
	        document.getElementById("MainContent_txtCosto_Finan.Text").value = nCosto_Finan;
	        document.getElementById("MainContent_ddlRegla").value = sRegla;
		    document.forms["FormProveedor"].submit();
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
	        var f = document.getElementById("MainContent_txtServicios").value;
	        var mon = document.getElementById("MainContent_txtMonto_Min_Finan").value;

	        if (isNaN(mon)) {
	            document.getElementById("MainContent_txtMonto_Min_Finan").focus();
	            alert("Monto debe ser numerico");
	            return;
	        }
	        else {
	            if (mon <= 0) {
	                document.getElementById("MainContent_txtMonto_Min_Finan").focus();
	                alert("Monto debe ser mayor a 0");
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
        function Actualizar_onclick(){
            var f = document.getElementById("MainContent_txtServicios").value;
            var mon = document.getElementById("MainContent_txtMonto_Min_Finan").value;
             if ( alltrim(f) == "") {                 
            alert("Por favor elija una alternativa");
            return;
            }        
        if (mon <= 0) {
            document.getElementById("MainContent_txtMonto_Min_Finan").focus();
            alert("Monto debe ser mayor a 0");
            return;
        }
		
        	document.forms["FormProveedor"].hidAccion.value = "GUARDAR";        							
			document.forms["FormProveedor"].submit();
        }

        /*Boton Buscar*/	
        function Buscar_onclick(){
            document.getElementById("MainContent_hidAccion").value = "BUSCAR";          							
			document.forms["Form1"].submit();
            /*document.forms["FormContrato"].hidAccion.value = ""; 	*/
        }

        /*Boton Cancelar*/	
        function Cancelar_onclick(){
            document.getElementById("MainContent_hidAccion").value = "CANCELAR";           							
			document.forms["Form1"].submit();
            /*document.forms["FormContrato"].hidAccion.value = ""; */	
        }
        
        /*Boton Salirr*/
        function Salir_onclick() {
            document.getElementById("MainContent_hidAccion").value = "SALIR";
            document.forms["Form1"].submit();
            /*document.forms["FormContrato"].hidAccion.value = ""; */
        }

        /*Boton Anadir*/
        function Anadir_onclick() {

            var mon = document.getElementById("MainContent_txtMonto_Min_Finan").value;
            var mon1 = document.getElementById("MainContent_txtMes_Ini").value;
            var mon2 = document.getElementById("MainContent_txtMes_Fin").value;
            var peso = document.getElementById("MainContent_txtPeso").value;


            if (isNaN(mon)) {
                document.getElementById("MainContent_txtMonto_Min_Finan").focus();
                alert("Monto debe ser numerico");
                return;
            }
            else {
                if (mon <= 0) {
                    document.getElementById("MainContent_txtMonto_Min_Finan").focus();
                    alert("Monto debe ser mayor a 0");
                    return;
                }            
            }

            if (isNaN(mon1)) {
                document.getElementById("MainContent_txtMes_Ini").focus();
                alert("Mes inicial debe ser numerico");
                return;
            }
            else {
                if (mon1 <= 0) {
                    document.getElementById("MainContent_txtMes_Ini").focus();
                    alert("Mes inicial debe ser mayor a 0");
                    return;
                }
            }

            if (isNaN(mon2)) {
                document.getElementById("MainContent_txtMes_Fin").focus();
                alert("Mes final debe ser numerico");
                return;
            }
            else {
                if (mon2 <= 0) {
                    document.getElementById("MainContent_txtMes_Fin").focus();
                    alert("Mes final debe ser mayor a 0");
                    return;
                }
            }

            if (isNaN(peso)) {
                document.getElementById("MainContent_txtPeso").focus();
                alert("El peso debe ser numerico");
                return;
            }
            else {
                if (peso <= 0) {
                    document.getElementById("MainContent_txtPeso").focus();
                    alert("El peso debe ser mayor a 0");
                    return;
                }
            }

            document.getElementById("MainContent_hidAccion").value = "ANADIR";
            document.forms["Form1"].submit();
        }

        function Anadirdec_onclick() {

            var mon = document.getElementById("MainContent_txtMonto_Min_FinanDec").value;
            var mon1 = document.getElementById("MainContent_txtPos_Ini").value;
            var mon2 = document.getElementById("MainContent_txtPos_Fin").value;
            var descuento = document.getElementById("MainContent_txtDescuento").value;
            var max_cuotas = document.getElementById("MainContent_txtMax_CuotasDec").value;

            if (isNaN(mon)) {
                document.getElementById("MainContent_txtMonto_Min_FinanDec").focus();
                alert("El porcentaje de la cuota inicial debe ser numerico");
                return;
            }
            else {
                if (mon <= 0) {
                    document.getElementById("MainContent_txtMonto_Min_FinanDec").focus();
                    alert("El porcentaje de la cuota inicial debe ser mayor a 0");
                    return;
                }
            }

            if (isNaN(mon1)) {
                document.getElementById("MainContent_txtPos_Ini").focus();
                alert("Valor inicial debe ser numerico");
                return;
            }
            else {
                if (mon1 <= 0) {
                    document.getElementById("MainContent_txtPos_Ini").focus();
                    alert("Valor inicial debe ser mayor a 0");
                    return;
                }
            }

            if (isNaN(mon2)) {
                document.getElementById("MainContent_txtPos_Fin").focus();
                alert("Valor final debe ser numerico");
                return;
            }
            else {
                if (mon2 <= 0) {
                    document.getElementById("MainContent_txtPos_Fin").focus();
                    alert("Valor final debe ser mayor a 0");
                    return;
                }
            }

            if (isNaN(descuento)) {
                document.getElementById("MainContent_txtDescuento").focus();
                alert("El descuento debe ser numerico");
                return;
            }
            else { 
                if (descuento <= 0) {
                    document.getElementById("MainContent_txtDescuento").focus();
                    alert("El descuento debe ser mayor a 0");
                    return;
                }
            }

            if (isNaN(max_cuotas)) {
                document.getElementById("MainContent_txtMax_CuotasDec").focus();
                alert("El maximo de cuotas debe ser numerico");
                return;
            }
            else {
                if (max_cuotas <= 0) {
                    document.getElementById("MainContent_txtMax_CuotasDec").focus();
                    alert("El maximo de cuotas debe ser mayor a 0");
                    return;
                }
            }

            document.getElementById("MainContent_hidAccion").value = "ANADIRDEC";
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
            width: 85px;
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
            text-align: right;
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
        .style291
        {
            height: 185px;
        }
        .style297
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: right;
            width: 8%;
        }
        .style299
        {
            width: 8%;
        }
        .style307
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: right;
            width: 165px;
        }
        .style310
        {
        }
        .style312
        {
        }
        .style316
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: right;
            width: 14%;
        }
        .style317
        {
            width: 96%;
        }
        .style318
        {
            width: 173px;
        }
        .style319
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: right;
            }
        .style320
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: right;
            height: 185px;
        }
        .style322
        {
            width: 51px;
            height: 185px;
        }
        .style323
        {
            width: 53px;
        }
        .style326
        {
            width: 3px;
        }
        .style327
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: right;
            width: 195px;
        }
        .style328
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: right;
            width: 119px;
        }
        .style329
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: right;
            width: 213px;
        }
        .style330
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: right;
            width: 48px;
        }
        .style331
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: right;
            height: 18px;
        }
        </style>


</asp:Content>


<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

        <input style="width: 20px;" type="hidden" size="1" name="hidAccion" id="hidAccion" runat="server" /> 
          <input style="width: 20px;" type="hidden" size="1" name="hidAccion" id="txtopt" runat="server" /> 
			<table cellspacing="0" cellpadding="0" width="100%" align="center" border="0">
				<tr>
					<td>
						<div align="center" class="titulo" 
                            style="font-family: 'Times New Roman', Times, serif" ></div>
					</td>
				</tr>
							
			</table>				
			
			<br/>
			           <asp:Label ID="Label1" runat="server"></asp:Label>
			           <asp:Label ID="lblregisdet" runat="server"></asp:Label>
			<br/>
			<fieldset>
                            <asp:Panel ID="Panel1" runat="server" Width="100%" Visible="false" 
                        Height="133px" style="margin-bottom: 0px" border="0" BorderColor="White" 
                        BorderStyle="None" BorderWidth="0px">                
				<table cellspacing="1" cellpadding="2" align="center" border="0" 
                    style="height: 286px; width: 85%">
                    <tr>
					<td class="style250" colspan="10" align="center"><center>ADMINISTRACIÓN 
                        DE REGLAS DE FINANCIAMIENTO DE ROAMING</center></td>				
				</tr>	
					<tr> 
						<td class="style291" colspan="3">
                            <table class="style317">
                                <tr>
                                    <td class="style319" colspan="3">
                                        Alternativa :</td>
                                    <td>
                                        <asp:TextBox id="txtServicios" runat="server" 
                                            style="margin-left: 0px" Width="470px" Enabled="false"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="style319">
                                        Prioridad :</td>
                                    <td colspan="3">
                                        <asp:TextBox ID="txtMonto_Min_Finan" runat="server" BackColor="#FFFF99" 
                                            MaxLength="7" style="text-align: Right" Width="103px">0.00</asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="style323">
                                        <asp:TextBox ID="txtIdReglasFin_Roaming" runat="server" BackColor="White" 
                                            CssClass="clsInputEnable" Height="26px" MaxLength="50" 
                                            onkeypress="return f_ValidarCaracteres(event)" tabIndex="1" Visible="False" 
                                            Width="16px"></asp:TextBox>
                                        <asp:TextBox ID="txtIdReglasFin_RoamingDet" runat="server" BackColor="White" 
                                            CssClass="clsInputEnable" Height="26px" MaxLength="50" 
                                            onkeypress="return f_ValidarCaracteres(event)" tabIndex="1" Visible="False" 
                                            Width="16px"></asp:TextBox>
                                        <asp:TextBox ID="txtIdReglasFin_DecisionDet" runat="server" BackColor="White" 
                                            CssClass="clsInputEnable" Height="26px" MaxLength="50" 
                                            onkeypress="return f_ValidarCaracteres(event)" tabIndex="1" Visible="False" 
                                            Width="16px"></asp:TextBox>
                                    </td>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        &nbsp;</td>
                                </tr>
                            </table>
                            
						<td colspan="6" class="style320" align="left">
                            <asp:Panel ID="PnlRoaDet" runat="server" Height="179px">
                                <table class="style317">
                                    <tr>
                                        <td class="style318">
                                            &nbsp;</td>
                                        <td>
                                            &nbsp;</td>
                                        <td>
                                            &nbsp;</td>
                                        <td>
                                            &nbsp;</td>
                                        <td>
                                            &nbsp;</td>
                                        <td>
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td class="style319">
                                            Cantidad de Bloqueos<br /> hace 6 meses :</td>
                                        <td class="style319">De&nbsp;
                            <asp:textbox onkeypress="return f_ValidarCaracteres(event)" id="txtMes_Ini" 
                                tabIndex="1" runat="server"
								CssClass="clsInputEnable" Width="31px" MaxLength="3" Height="26px" BackColor="#FFFF99"></asp:textbox>
                            </td><td class="style319"> A
                            <asp:TextBox ID="txtMes_Fin" runat="server" BackColor="#FFFF99" 
                                CssClass="clsInputEnable" Height="26px" MaxLength="3" 
                                onkeypress="return f_ValidarCaracteres(event)" tabIndex="1" Width="32px"></asp:TextBox></td>
                                        <td class="style319">Peso :</td>
                                        <td class="style319">
                                            <asp:TextBox ID="txtPeso" runat="server" BackColor="#FFFF99" 
                                CssClass="clsInputEnable" Height="26px" MaxLength="2" 
                                onkeypress="return f_ValidarCaracteres(event)" tabIndex="1" Width="40px"></asp:TextBox></td>
                                        <td style="width:80px"></td>
                                    </tr>
                                    <tr>
                                        <td>&nbsp
                                            </td>
                                        <td colspan="5" align="left">
                                        <input id="btnAnadir" runat="server" class="Boton" 
                                onclick="Anadir_onclick();" type="button" value="Modificar"/>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="style319" colspan="6" align="left">
                                            <asp:GridView ID="gvReglasFin_RoamingDetR" runat="server" AllowPaging="True" 
                                                AllowSorting="False" AlternatingRowStyle-BackColor="#F7F7F7" 
                                                AutoGenerateColumns="False" BackColor="White" BorderColor="#C9DFFD" 
                                                BorderStyle="Solid" BorderWidth="1px" CellPadding="1" ClientIDMode="AutoID" 
                                                CssClass="MyDataGridHeader" 
                                                DataKeyNames="IDREGLASFIN_ROAMINGDET,MES_INI,MES_FIN,PESO,ESTADO" 
                                                EmptyDataText=" " Font-Size="Small" FooterStyle-CssClass="HeaderCentral" 
                                                ForeColor="#333333" GridLines="Vertical" 
                                                HeaderStyle-CssClass="MyDataGridHeader" Height="36px" 
                                                PagerStyle-CssClass="HeaderCentral" PagerStyle-HorizontalAlign="Center" 
                                                PagerStyle-VerticalAlign="Middle" PageSize="7" 
                                                SelectedRowStyle-BackColor="#D1DDF1" SelectedRowStyle-Font-Bold="true" 
                                                SelectedRowStyle-ForeColor="#333333" ShowFooter="True" 
                                                ShowHeaderWhenEmpty="True" 
                                                style="position: relative; top: 0px; left: -89px; width: 349px;" TabIndex="8" 
                                                ViewStateMode="Enabled">
                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" 
                                                    ForeColor="#4A3C8C" />
                                                <EmptyDataRowStyle ForeColor="Red" />
                                                <HeaderStyle CssClass="MyDataGridHeader" />
                                                <Columns>

                                                    <asp:BoundField DataField="IDREGLASFIN_ROAMINGDET" HeaderStyle-Font-Size="8" 
                                                        HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="50px" HeaderText="ID">
                                                    <HeaderStyle BorderStyle="Double" CssClass="style250" Font-Underline="False" 
                                                        ForeColor="#0066FF" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle HorizontalAlign="Center" Width="50px" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="MES_INI" HeaderStyle-Font-Size="8" 
                                                        HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="300px" 
                                                        HeaderText="DESDE" ReadOnly="True">
                                                    <HeaderStyle CssClass="style250" ForeColor="#0066FF" HorizontalAlign="Center" 
                                                        VerticalAlign="Middle" />
                                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" Width="50px" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="MES_FIN" HeaderText="HASTA">
                                                    <HeaderStyle CssClass="style250" HorizontalAlign="Right" 
                                                        VerticalAlign="Middle" />
                                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="PESO" DataFormatString="{0:F0}" 
                                                        HeaderStyle-Font-Size="8" HeaderStyle-HorizontalAlign="Center" 
                                                        HeaderStyle-Width="150px" HeaderText="PESO" ReadOnly="True">
                                                    <HeaderStyle CssClass="style250" ForeColor="#0066FF" HorizontalAlign="Center" 
                                                        VerticalAlign="Middle" Width="150px" />
                                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                                                    </asp:BoundField>

                                                    <asp:ButtonField ButtonType="Image" CommandName="EditarDet" 
                                                        ImageUrl="~/images/EDITAR.gif" Text="Editar">
                                                    <HeaderStyle CssClass="style250" />
                                                    </asp:ButtonField>
                                             
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="DeleteProv2" runat="server" CausesValidation="false" 
                                                                CommandName="Delete" ImageUrl="~/images/Eliminar.gif" 
                                                                OnClientClick="return confirm('¿Está seguro de eliminar Regla de Roaming seleccionada?');" 
                                                                ToolTip="Eliminar" />
                                                        </ItemTemplate>
                                                        <HeaderStyle CssClass="style250" />
                                                        <ItemStyle HorizontalAlign="Center" Width="50px" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="No" Visible="False">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="ImageButton4" runat="server" CommandName="" ImageUrl="" 
                                                                ToolTip="" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <FooterStyle BackColor="#5D7B9D" CssClass="HeaderCentral" Font-Bold="True" 
                                                    ForeColor="White" />
                                                <PagerStyle BackColor="#284775" CssClass="HeaderCentral" ForeColor="White" 
                                                    HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
					</tr>
					<tr>
						<td class="style312">
                            &nbsp;</td>
						<td class="style297">
                            &nbsp;</td>
						<td>
                            &nbsp;</td>
						<td class="style310">
                            &nbsp;</td>
						<td class="style253">&nbsp;</td>
						<td class="style307">
                        </td>
						<td class="style316">&nbsp;</td>
					    <td class="style251">
                            
                        </td>
                        <td class="style251">
                            
                        </td>
                        <td class="style251">
                            &nbsp;</td>
					</tr>
				
                
				
					
                    </table>
                    </asp:Panel>
              
                    <asp:Panel ID="PnlSol" runat="server" Visible="true" Width="1107px">
                                <table class="style317">
                                    <tr>
                                  	<td class="style250" colspan="8" align="center"><center>TABLA DE DECISION</center></td>
                                    </tr>
                                    <tr>
                                        <td class="style327">
                                            &nbsp;</td>
                                        <td class="style253" colspan="3">
                                            &nbsp;</td>
                                        <td class="style316">
                                            &nbsp;</td>
                                        <td>
                                            &nbsp;</td>
                                        <td class="style326">
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td class="style327">
                                            Rango de Decision : </td>
                                        <td class="style328">
                                            De&nbsp;&nbsp;<asp:TextBox ID="txtPos_Ini" runat="server" BackColor="#FFFF99" 
                                                CssClass="clsInputEnable" Height="26px" MaxLength="3" 
                                                onkeypress="return f_ValidarCaracteres(event)" tabIndex="1" Width="40px"></asp:TextBox>
                                            &nbsp;A
                                            <asp:TextBox ID="txtPos_Fin" runat="server" BackColor="#FFFF99" 
                                                CssClass="clsInputEnable" Height="26px" MaxLength="3" 
                                                onkeypress="return f_ValidarCaracteres(event)" tabIndex="1" Width="39px"></asp:TextBox>
                                        </td>
                                        <td class="style330">
                                            &nbsp;</td>
                                        <td class="style329">
                                            &nbsp;</td>
                                        <td class="style316">
                                            Descuento :</td>
                                        <td>
                                            <asp:TextBox ID="txtDescuento" runat="server" BackColor="#FFFF99" 
                                                CssClass="clsInputEnable" Height="26px" MaxLength="2" 
                                                onkeypress="return f_ValidarCaracteres(event)" tabIndex="1" Width="40px"></asp:TextBox>
                                        </td>
                                        <td class="style326">
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td class="style327">
                                            Nro. Cuotas Maximas :</td>
                                        <td colspan="3">
                                            <asp:TextBox ID="txtMax_CuotasDec" runat="server" BackColor="#FFFF99" 
                                                CssClass="clsInputEnable" Height="26px" MaxLength="2" 
                                                onkeypress="return f_ValidarCaracteres(event)" tabIndex="1" Width="41px"></asp:TextBox>
                                        </td>
                                        <td class="style316">
                                            % Cuota Inicial Minima :</td>
                                        <td>
                                            <asp:TextBox ID="txtMonto_Min_FinanDec" runat="server" BackColor="#FFFF99" 
                                                CssClass="clsInputEnable" Height="26px" MaxLength="2" 
                                                onkeypress="return f_ValidarCaracteres(event)" tabIndex="1" Width="40px"></asp:TextBox>
                                        </td>
                                        <td>
                                            <input id="btnAnadir2" runat="server" class="Boton" 
                                onclick="Anadirdec_onclick();" type="button" value="Modificar"/>
                                        </td>
                                        <td>
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td colspan="6">
                                            &nbsp;</td>
                                        <td colspan="2">
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td align="center" colspan="8">
                                            <asp:GridView ID="gvReglasFin_RoamingDecR" runat="server" AllowPaging="True" 
                                                AllowSorting="False" AlternatingRowStyle-BackColor="#F7F7F7" 
                                                AutoGenerateColumns="False" BackColor="White" BorderColor="#C9DFFD" 
                                                BorderStyle="Solid" BorderWidth="1px" CellPadding="1" ClientIDMode="AutoID" 
                                                CssClass="MyDataGridHeader" 
                                                DataKeyNames="IDREGLASFIN_DECISIONDET,POS_INI,POS_FIN,DESCUENTO,MAX_CUOTAS,CUOTA_MIN_INICIAL" 
                                                EmptyDataText=" " Font-Size="Small" FooterStyle-CssClass="HeaderCentral" 
                                                ForeColor="#333333" GridLines="Vertical" 
                                                HeaderStyle-CssClass="MyDataGridHeader" Height="36px" 
                                                PagerStyle-CssClass="HeaderCentral" PagerStyle-HorizontalAlign="Center" 
                                                PagerStyle-VerticalAlign="Middle" PageSize="7" 
                                                SelectedRowStyle-BackColor="#D1DDF1" SelectedRowStyle-Font-Bold="true" 
                                                SelectedRowStyle-ForeColor="#333333" ShowFooter="True" 
                                                ShowHeaderWhenEmpty="True" 
                                                style="position: relative; top: 0px; left: 0px; width: 435px;" TabIndex="8" 
                                                ViewStateMode="Enabled">
                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" 
                                                    ForeColor="#4A3C8C" />
                                                <EmptyDataRowStyle ForeColor="Red" />
                                                <HeaderStyle CssClass="MyDataGridHeader" />
                                                <Columns>
                                                    <asp:BoundField DataField="IDREGLASFIN_DECISIONDET" HeaderStyle-Font-Size="8" 
                                                        HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="50px" HeaderText="ID">
                                                    <HeaderStyle BorderStyle="Double" CssClass="style250" Font-Underline="False" 
                                                        ForeColor="#0066FF" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle HorizontalAlign="Center" Width="50px" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="POS_INI" HeaderStyle-Font-Size="8" 
                                                        HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="300px" 
                                                        HeaderText="DESDE" ReadOnly="True">
                                                    <HeaderStyle CssClass="style250" ForeColor="#0066FF" HorizontalAlign="Center" 
                                                        VerticalAlign="Middle" />
                                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" Width="50px" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="POS_FIN" HeaderText="HASTA">
                                                    <HeaderStyle CssClass="style250" Font-Size="8pt" ForeColor="#0066FF" 
                                                        HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="DESCUENTO" DataFormatString="{0:F0}" 
                                                        HeaderStyle-Font-Size="8" HeaderStyle-HorizontalAlign="Center" 
                                                        HeaderStyle-Width="150px" HeaderText="DESCUENTO" ReadOnly="True">
                                                    <HeaderStyle CssClass="style250" ForeColor="#0066FF" HorizontalAlign="Center" 
                                                        VerticalAlign="Middle" Width="150px" />
                                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="MAX_CUOTAS" HeaderText="NRO MAXIMO DE CUOTAS">
                                                    <HeaderStyle CssClass="style250" Font-Size="8pt" ForeColor="#0066FF" />
                                                    <ItemStyle Width="100px" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="CUOTA_MIN_INICIAL" HeaderText="% CUOTA MINIMA">
                                                    <HeaderStyle CssClass="style250" Font-Size="8pt" ForeColor="#0066FF" 
                                                        HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="50px" />
                                                    </asp:BoundField>

                                                    <asp:ButtonField ButtonType="Image" CommandName="EditarDec" 
                                                        ImageUrl="~/images/EDITAR.gif" Text="Editar">
                                                    <HeaderStyle CssClass="style250" />
                                                    </asp:ButtonField>
                                                   
                                                    <asp:TemplateField HeaderText="No" Visible="False">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="ImageButton6" runat="server" CommandName="" ImageUrl="" 
                                                                ToolTip="" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <FooterStyle BackColor="#5D7B9D" CssClass="HeaderCentral" Font-Bold="True" 
                                                    ForeColor="White" />
                                                <PagerStyle BackColor="#284775" CssClass="HeaderCentral" ForeColor="White" 
                                                    HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                                  <asp:Panel ID="PnlBoton" runat="server" Visible="true" Width="1107px">
                    <table width="100%">
                    <tr>
                        <td class="style312">
                            &nbsp;</td>
                    </tr>
					<tr>
                        <td class="style310" align="center">
                            <input id="btnGrabar" runat="server" class="Boton" 
                                onclick="Grabar_onclick();" type="button" value="Grabar" />
                       
                            <input id="btnUpdate" runat="server" class="Boton" 
                                onclick="Actualizar_onclick();" type="button" value="Grabar" />
                       
                            <input id="btnCancelar" runat="server" class="Boton" 
                                onclick="Cancelar_onclick();" type="button" value="Cancelar" />
                        </td>
                    </tr>
                    <tr>
                        <td class="style312" >
                            <asp:TextBox ID="txtMonto_Min_Finan4" runat="server" BackColor="White" 
                                CssClass="clsInputEnable" Height="26px" MaxLength="10" 
                                style="text-align: Right" tabIndex="1" Visible="False" Width="16px"></asp:TextBox>
                        </td>
                    </tr>
					<tr>
                        <td  align="center">
                            
                            <br />
                            <asp:Label ID="lblMensaje" runat="server" CssClass="lblRespuesta" Text=""></asp:Label>
                            
                        </td>
                    </tr>
					</table>                
                    </asp:Panel>
            <asp:Panel ID="Panel2" runat="server" Width="732px" Visible="true" 
                    BorderStyle="None" BorderWidth="0px">                
				<table cellspacing="0" cellpadding="0" align="center" border="0" 
                    style="height: 157px; width: 100%; margin-right: 0px;"  >

					<tr>
                    <td class="style250" align="center" width="100%"><center>Lista de Items de Reglas de 
                        Financiamiento de Roaming</center></td>				
						<td align="center"><br />
                         </td>					
					</tr>
					<tr>
						
                        <td align="center" width="100%">

                         <asp:GridView ID="gvReglasFin_RoamingR" runat="server" AutoGenerateColumns="False" 
                              BackColor="White" BorderColor="#C9DFFD" BorderStyle="Solid" BorderWidth="1px" 
                                CellPadding="1" GridLines="Vertical" CssClass="MyDataGridHeader" Width="100%"
                                style="position: relative; top: 0px; left: 0px;" 
                                ShowHeaderWhenEmpty="True" EmptyDataText=" "
                              AllowSorting="False" AllowPaging="True"
                              TabIndex="8" DataKeyNames="IDREGLASFIN_ROAMING,ALTERNATIVA,PRIORIDAD,ESTADO"
                              HeaderStyle-CssClass="MyDataGridHeader"
                              PagerStyle-CssClass="HeaderCentral"
                              PagerStyle-HorizontalAlign="Center"
                              PagerStyle-VerticalAlign="Middle"
                              FooterStyle-CssClass="HeaderCentral"
                              AlternatingRowStyle-BackColor="#F7F7F7"
                              SelectedRowStyle-BackColor="#D1DDF1"
                              SelectedRowStyle-ForeColor="#333333"
                              SelectedRowStyle-Font-Bold="true" Font-Size="Small" Height="36px" 
                                ForeColor="#333333" PageSize="20" ShowFooter="True">                             
<AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
 <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
 <EmptyDataRowStyle ForeColor="Red" />
                               <HeaderStyle CssClass="MyDataGridHeader" /> 
                               <Columns>
                                  <asp:BoundField DataField="IDREGLASFIN_ROAMING" HeaderText="ID" HeaderStyle-Font-Size="8"
                                       HeaderStyle-Width="50px" 
                                       HeaderStyle-HorizontalAlign="Center">
<HeaderStyle HorizontalAlign="Center" Width="50px" BorderStyle="Double" CssClass="style250" Font-Underline="False" 
                                       ForeColor="#0066FF"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="Center" Width="50px"></ItemStyle>
                                  </asp:BoundField>

                                  <asp:BoundField DataField="ALTERNATIVA" HeaderText="ALTERNATIVA" HeaderStyle-Font-Size="8"
                                       HeaderStyle-Width="550px" 
                                       HeaderStyle-HorizontalAlign="Center" ReadOnly="True">   
<HeaderStyle HorizontalAlign="Center" CssClass="style250" ForeColor="#0066FF"></HeaderStyle>
                                  <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                  </asp:BoundField>

                                  <asp:BoundField DataField="PRIORIDAD" HeaderText="PRIORIDAD" HeaderStyle-Font-Size="8"
                                       HeaderStyle-HorizontalAlign="Center" ReadOnly="True" 
                                       DataFormatString="{0:F0}">       
<HeaderStyle HorizontalAlign="Center" CssClass="style250" ForeColor="#0066FF"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
                                  </asp:BoundField>

                                  <asp:BoundField DataField="ESTADO" 
                                       HeaderText="ESTADO" HeaderStyle-Font-Size="8"
                                       HeaderStyle-Width="150px" 
                                       HeaderStyle-HorizontalAlign="Center">                                   
<HeaderStyle CssClass="style250" ForeColor="#0066FF"></HeaderStyle>
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
                                  </asp:BoundField>

                                   <asp:ButtonField  CommandName="Editar" ImageUrl="~/images/EDITAR.gif" 
                                       Text="Editar" ButtonType="Image"  >                               
                                   <HeaderStyle CssClass="style250" />
                                   </asp:ButtonField>


                                   <asp:TemplateField Visible="false">                                     
                                       <ItemTemplate>
                                           <asp:ImageButton ID="DeleteProv" runat="server" CausesValidation="false" 
                                               CommandName="Delete" ImageUrl="~/images/Eliminar.gif" 
                                               OnClientClick="return confirm('¿Está seguro de eliminar Regla de Financiamiento seleccionada?');" 
                                               ToolTip="Eliminar" />
                                       </ItemTemplate>
                                       <HeaderStyle CssClass="style250" />
                                       <ItemStyle HorizontalAlign="Center" Width="50px" />
                                   </asp:TemplateField>
                                   <asp:TemplateField HeaderText="No" Visible="False">
                                       <ItemTemplate>
                                           <asp:ImageButton ID="ImageButton1"  runat="server" CommandName="" 
                                               ImageUrl=""  ToolTip="" />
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
                        </td>
					</tr>
                       

					<tr>
						<td>
                        <caption>
                                <asp:Label ID="lblRespuesta" runat="server" CssClass="lblRespuesta"></asp:Label>
                            </caption>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" class="lblTexto" width="100%" >
                            &nbsp;
                            <input id="btnSalirR" type="button" onclick="Salir_onclick();" runat="server" 
                                        value="Salir" class="Boton" />
                            &nbsp; &nbsp; &nbsp; &nbsp;
                        </td>
                    </tr>
                    <tr style="visibility:hidden">
                        <td align="left" class="lblTexto">
                            <asp:Label ID="lbl01" runat="server" Visible="False" Width="137px">Número de Registros:</asp:Label>
                            <asp:Label ID="lblNR" runat="server" Visible="False" Width="31px"></asp:Label>

                            <table align="center" border="0" cellpadding="0" cellspacing="0" 
                                style="width: 99%">
                                <tr>
                                    <td align="center" class="lblTexto">
                                        <asp:Label ID="lbl5" runat="server" Visible="False" Width="40px">Página</asp:Label>
                                        <asp:Label ID="lblPI0" runat="server" Visible="False" Width="12px"></asp:Label>
                                        <asp:Label ID="lbl6" runat="server" Visible="False" Width="5px">de</asp:Label>
                                        <asp:Label ID="lblPF0" runat="server" Visible="False" Width="12px"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                            <asp:Label ID="lbl04" runat="server" Visible="False" Width="118px">Total de Registros:</asp:Label>
                            <asp:Label ID="lblTR" runat="server" Visible="False" Width="15px"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="visibility:hidden">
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
                </asp:Panel>
			</fieldset>
</asp:Content>