<%@ Page Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" Inherits="SIOP.wfrmNuevoRegistroPago" Codebehind="wfrmNuevoRegistroPago.aspx.vb" %>

<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
    TagPrefix="rjs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
    
    <style type="text/css">
        .style1
        {
            width: 35%;
            height: 22px;
        }
        .style2
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            vertical-align: middle;
            width: 15%;
            height: 22px;
        }
        .style3
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            vertical-align: middle;
            width: 50%;
            height: 22px;
        }
    </style>
    
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

    <script language="javascript" type="text/javascript">

        var ModalProgress = '<%= modalProcesando.ClientID %>';

//        document.onkeydown = function (evt) { return (evt ? evt.which : event.keyCode) != 13; }

        function Grabar() {
            var par, rpt, control;
            var controlflag;
            par = document.getElementById("<%= hddValidacion.ClientID %>");
            par.value = "1";
            //            ModalProgress = null;
            controlflag = "<%= flagOAC_aspx %>";
            for (i = 0; i < document.forms[0].length; i++) {
                doc = document.forms[0].elements[i];
                if (doc.type == "text") {
                    if (doc.value == "") {
                        rpt = "1";
                    }
                    else {
                        rpt = "";
                    }
                    if (controlflag == 0) {
                        if (rpt == "1") {
                            control = doc.id;
                            control = control.substring(12);
                            switch (control) {
                                case "txtCodCliente":
                                    par = document.getElementById("<%= txtCodCliente.ClientID %>");
                                    par.focus();
                                    return alert("Ingrese el código del cliente");
                                case "txtRazonSocial":
                                    par = document.getElementById("<%= txtCodCliente.ClientID %>");
                                    par.focus();
                                    return alert("Ingrese la razón social");
                                case "txtFacAsociada":
                                    par = document.getElementById("<%= txtFacAsociada.ClientID %>");
                                    par.focus();
                                    return alert("Ingrese la factura claro asociada");
                                case "txtCtaContable":
                                    par = document.getElementById("<%= txtCtaContable.ClientID %>");
                                    par.focus();
                                    return alert("Ingrese la cuenta contable");
                                case "txtBanco":
                                    par = document.getElementById("<%= txtBanco.ClientID %>");
                                    par.focus();
                                    return alert("Ingrese la referencia de pago");
                                case "txtFecDesde":
                                    par = document.getElementById("<%= txtFecDesde.ClientID %>");
                                    par.focus();
                                    return alert("Ingrese la fecha de pago");
                                case "txtMonto":
                                    par = document.getElementById("<%= txtMonto.ClientID %>");
                                    par.focus();
                                    return alert("Ingrese el monto");
                            }
                        }
                    }
                    else {
                        if (rpt == "1") {
                            control = doc.id;
                            control = control.substring(12);
                            switch (control) {
                                case "txtCodCliente":
                                    par = document.getElementById("<%= txtCodCliente.ClientID %>");
                                    par.focus();
                                    return alert("Ingrese el código del cliente");
                                case "txtRazonSocial":
                                    par = document.getElementById("<%= txtCodCliente.ClientID %>");
                                    par.focus();
                                    return alert("Ingrese la razón social");
                                case "txtTransaccion":
                                    par = document.getElementById("<%= txtTransaccion.ClientID %>");
                                    par.focus();
                                    return alert("Ingrese la factura LDI");
                                case "txtFecDesde":
                                    par = document.getElementById("<%= txtFecDesde.ClientID %>");
                                    par.focus();
                                    return alert("Ingrese la fecha de pago");
                                case "txtMonto":
                                    par = document.getElementById("<%= txtMonto.ClientID %>");
                                    par.focus();
                                    return alert("Ingrese el monto");
                            }
                        }
                    }
                    
                }
            }




            control = document.getElementById("<%= txtMonto.ClientID %>");

            if (isNaN(control.value)) {
                control.focus();
                return alert("El monto ingresa es incorrecto");
            }

            var txt;

            control = document.getElementById("<%= txtTransaccion.ClientID %>");

            if (control.value == null) {
                txt = "";
            }
            if (controlflag == 0) {
                if (control.value == "") {
                    txt = "¿Seguro desea grabar, se generara un número de referencia automaticamente?";
                } else {
                    txt = "¿Seguro desea grabar?";
                }

            }
            else {
                txt = "¿Seguro desea grabar?";
            }
            
            if (confirm(txt)) {
                par.value = "0";
            }

        }

//        function Limpiar() {

//            for (i = 0; i < document.forms[0].length; i++) {
//                doc = document.forms[0].elements[i];
//                if (doc.type == "text") {
//                    doc.value = "";
//                } 
//            }

//        }

        function lTrim(sStr) {
            while (sStr.charAt(0) == " ")
                sStr = sStr.substr(1, sStr.length - 1);
            return sStr;
        }

        function rTrim(sStr) {
            while (sStr.charAt(sStr.length - 1) == " ")
                sStr = sStr.substr(0, sStr.length - 1);
            return sStr;
        }

        function allTrim(sStr) {
            return rTrim(lTrim(sStr));
        }



        

    </script>
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>
    <script type="text/javascript" src="../../Scripts/jsUpdateProgress.js"></script>	
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>

        <asp:UpdatePanel ID="upnlFormulario" runat="server">
            <ContentTemplate>
    <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
        width="100%" border="0">
        <tr>
            <td style="width: 50%;" class="myHeader" align="center" colspan="3">
                NUEVO REGISTRO DE PAGO</td>
        </tr>
        <tr>
            <td colspan="3" class="TDRight">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td class="style1">
                &nbsp;
            </td>
            <td class="style2">
                Código del Cliente :
            </td>
            <td class="style3">
                        <asp:TextBox 
                            ID="txtCodCliente" runat="server" Width="200px" MaxLength="40" 
                            AutoPostBack="True">
                        </asp:TextBox>
                        <cc1:FilteredTextBoxExtender 
                            ID="fltCodCliente" runat="server"
                            TargetControlID="txtCodCliente"
                            FilterType="Numbers,Custom"
                            ValidChars=".">
                        </cc1:FilteredTextBoxExtender>
            </td>
        </tr>
        <tr>
            <td style="width: 33%;">
                &nbsp;
            </td>
            <td style="width: 17%;" class="TDLeft">
                Razón Social :&nbsp;
            </td>
            <td style="width: 50%;" class="TDLeft">
                <asp:TextBox 
                    ID="txtRazonSocial" runat="server" Width="300px" ReadOnly="True"></asp:TextBox>         
            </td>
        </tr>
        <tr>
                    <td style="width: 35%;">
                        &nbsp;
                    </td>
                    <td class="TDLeft" style="width: 15%;">
                        Factura Claro Asociada :
                    </td>
                    <td style="width: 50%;" class="TDLeft">
                <asp:TextBox 
                    ID="txtFacAsociada" runat="server" Width="200px" MaxLength="30"></asp:TextBox>
                <cc1:FilteredTextBoxExtender 
                                ID="fltFacAsociada" runat="server"
                                TargetControlID="txtFacAsociada"
                                FilterType="Numbers,Custom"
                                ValidChars="Tt-">
                </cc1:FilteredTextBoxExtender>
                <asp:Label ID="lblEjmFacAsociada" Text="Ejem : T001-0115844771" runat="server"></asp:Label> 
                
            </td>
                    
                </tr>
                <tr id="trCtaCont" runat="server">
                    <td style="width: 35%;">
                        &nbsp;
                    </td>
                    <td class="TDLeft" style="width: 15%;">
                        <asp:Label ID="lblCuentaContable" text="Cuenta Contable :" runat="server"></asp:Label>
                    </td>
                    <td class="TDLeft" style="width: 50%;">
                        <asp:TextBox ID="txtCtaContable" runat="server" MaxLength="20" Width="200px"></asp:TextBox>
                    </td>
                </tr>
        <tr>
            <td style="width: 35%;">
                &nbsp;
            </td>
            <td style="width: 15%;" class="TDLeft">
                <asp:Label ID="lblFacturaLDI" Text="Factura LDI :" runat="server"></asp:Label>
                
            </td>
            <td class="TDLeft" style="width: 50%;">
                        <asp:TextBox ID="txtTransaccion" runat="server" MaxLength="20" Width="200px"></asp:TextBox>
                        <asp:Label ID="lblEjmFacturaLDI" Text="Ejem : 8500035966" runat="server"></asp:Label>
                    </td>
            </tr>
                
                
                <%--<tr>
            <td style="width: 35%;">
                &nbsp;
            </td>
            <td style="width: 15%;" class="TDLeft">
                Cuenta Contable :
            </td>
            <td style="width: 50%;" class="TDLeft">
                <asp:TextBox 
                    ID="txtCtaContable" runat="server" Width="160px" MaxLength="20"></asp:TextBox>
            </td>
        </tr>--%>
                <tr id="trTipoFuente" runat="server">
                    <td style="width: 35%;">
                        &nbsp;
                    </td>
                    <td class="TDLeft" style="width: 15%;">
                        <asp:Label ID="lblTipoFuente" text="Canal de Recaudo :" runat="server"></asp:Label>
                    </td>
                    <td class="TDLeft" style="width: 50%;">
                        <asp:DropDownList ID="ddlFuente" runat="server" AutoPostBack="true" 
                            CssClass="ArialFrm" Height="25px" Width="210px">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr id="trEntidad" runat="server" visible="false">
                    <td style="width: 35%;">
                        &nbsp;
                    </td>
                    <td class="TDLeft" style="width: 15%;">
                        <asp:Label ID="lblEntidad" text="Entidad Recaudadora :" runat="server"></asp:Label>
                    </td>
                    <td class="TDLeft" style="width: 50%;">
                        <asp:DropDownList ID="ddlEntidad" runat="server" AutoPostBack="true" 
                            CssClass="ArialFrm" Height="25px" Width="210px">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr id="trCac" runat="server" visible="false">
                    <td style="width: 35%;">
                        &nbsp;
                    </td>
                    <td class="TDLeft" style="width: 15%;">
                        <asp:Label ID="lblCac" text="Centro de Atencion al Cliente:" runat="server"></asp:Label>
                    </td>
                    <td class="TDLeft" style="width: 50%;">
                        <asp:DropDownList ID="ddlCac" runat="server" AutoPostBack="true" 
                            CssClass="ArialFrm" Height="25px" Width="210px">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr  id="trMedioPago" runat="server">
                    <td style="width: 35%;">
                        &nbsp;
                    </td>
                    <td class="TDLeft" style="width: 15%;">
                        <asp:Label ID="lblMedioPago" text="Medio de pago:" runat="server"></asp:Label>
                    </td>
                    <td class="TDLeft" style="width: 50%;">
                        <asp:DropDownList ID="ddlMedioPago" runat="server" AutoPostBack="true" 
                            CssClass="ArialFrm" Height="25px" Width="210px">
                        </asp:DropDownList>
                    </td>
                </tr>
                <caption>
                    <tr>
                        <td style="width: 35%;">
                            &nbsp;
                        </td>
                        <td class="TDLeft" style="width: 15%;">
                            Referencia de pago :
                        </td>
                        <td class="TDLeft" style="width: 50%;">
                            <asp:TextBox ID="txtBanco" runat="server" MaxLength="50" Width="160px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 35%;">
                            &nbsp;
                        </td>
                        <td class="TDLeft" style="width: 15%;">
                            Fecha Pago :
                        </td>
                        <td class="TDLeft" style="width: 50%;">
                            <asp:TextBox ID="txtFecDesde" runat="server" MaxLength="10" 
                                style="text-align:left" Width="80px">
                </asp:TextBox>
                            <rjs:PopCalendar ID="pcalFecDesde" runat="server" Control="txtFecDesde" 
                                Move="True" Separator="/" Shadow="True" />
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 35%;">
                            &nbsp;
                        </td>
                        <td class="TDLeft" style="width: 15%;">
                            Monto S/ :
                        </td>
                        <td class="TDLeft" style="width: 50%;">
                            <asp:TextBox ID="txtMonto" runat="server" MaxLength="10" Width="80px"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="fltMonto" runat="server" 
                                FilterType="Numbers,Custom" TargetControlID="txtMonto" ValidChars=".">
                            </cc1:FilteredTextBoxExtender>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td class="TDCenter" colspan="3">
                            <asp:Button ID="btnLimpiar" runat="server"  
                                CssClass="Boton"  Text="Limpiar" 
                                Width="79px" />
                            &nbsp;
                            <asp:Button ID="btnGrabar" runat="server" CausesValidation="False" 
                                CssClass="Boton" OnClientClick="Grabar()" Text="Grabar" 
                                UseSubmitBehavior="False" Width="79px" />
                            &nbsp;
                            <asp:Button ID="btnRegresar" runat="server" CausesValidation="False" 
                                CssClass="Boton" PostBackUrl="~/Paginas/Cobillng/wfrmPagosLDI.aspx" 
                                Text="Regresar" UseSubmitBehavior="False" Visible="false" Width="79px" />
                        </td>
                    </tr>
                </caption>
            </caption>
    </table>
                </ContentTemplate>
        </asp:UpdatePanel>  

            <asp:Panel ID="pnlProcesando" runat="server" CssClass="updateProgress">
			    <asp:UpdateProgress ID="prsProcesando" DisplayAfter="0" runat="server">
				    <ProgressTemplate>
				        <div class="TDLeft" style="position: relative; top: 30%; text-align: center;">
				            <img src="../../images/loading.gif" style="vertical-align: middle" alt="Processing" />
				            Procesando ...
				        </div>
				    </ProgressTemplate>
			    </asp:UpdateProgress>
	        </asp:Panel>

	        <cc1:ModalPopupExtender 
                ID="modalProcesando" runat="server" TargetControlID="pnlProcesando"
		        BackgroundCssClass="modalBackground" PopupControlID="pnlProcesando">
            </cc1:ModalPopupExtender>

                <asp:HiddenField ID="hddValidacion" runat="server" />
                <asp:Label ID="lblCodigo" runat="server" Text="" Visible="False"></asp:Label>
                <asp:Label ID="lblFecDesde" runat="server" Text="" Visible="False"></asp:Label>
                <asp:Label ID="lblFecHasta" runat="server" Text="" Visible="False"></asp:Label>
                <asp:Label ID="lblIdCliente" runat="server" Text="" Visible="False"></asp:Label>
</asp:Content>
