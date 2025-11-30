<%@ Page Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" Inherits="SIOP.wfrmBloqueoFinanciamiento" Codebehind="wfrmBloqueoFinanciamiento.aspx.vb" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register assembly="RJS.Web.WebControl.PopCalendar.Net.2010" namespace="RJS.Web.WebControl" tagprefix="rjs" %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .style13
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            vertical-align: middle;
            width: 160px;
            height: 26px;
        }
        .style35
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            vertical-align: middle;
            width: 520px;
        }
        
        
        .style96
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: right;
            width: 290px;
        }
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
        
        
               
        .style232
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: right;
            width: 180px;
        }
        .style249
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            vertical-align: middle;
            width: 200px;
        }
    </style>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    <%--    <td class="TDLeft" rowspan="2" style="Width: 130px" colspan="2">
                                                        &nbsp;</td>--%>

<script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>
    <%--   <asp:TextBox 
                                                        ID="txtFechaOCC" runat="server" Width="120px" MaxLength="10" 
                                                        ValidationGroup="MKE" style="text-align: right"></asp:TextBox>  
                                                    <rjs:PopCalendar ID="pcalFechaOCC" runat="server" Control="txtFechaOCC" 
                                                        Move="True" Separator="/" Shadow="True"/>--%>

 <script language="javascript" type="text/javascript" id="ú">
     var ModalProgress = '<%= modalProcesando.ClientID %>';

     function MSGcuentaSinFinanciamiento() {
         var cuenta = document.getElementById("<%= txtCtaCliente.ClientID %>");
         cuenta = cuenta.value;
         var estado = document.getElementById("<%= hddValidacion.ClientID %>");


         if (confirm("La Cuenta " + cuenta + " no tiene financiamientos vigentes, \n¿Desea crear un nuevo registro de financiamiento?")) {
             estado.value = "0"; //Estado de proceso Nuevo para grabar
             __doPostBack("wIniciarNuevoFinanciamiento", "");
             return true;

         } else {
             estado.value = "-1" // boton de grabacion no hace nada
             __doPostBack("wMuestraUltimoFinanciamiento", "");
             return true;
         }
     }

     function MSGcuentaConFinanciamiento() {
         var cuenta = document.getElementById("<%= txtCtaCliente.ClientID %>");
         cuenta = cuenta.value;
         var estado = document.getElementById("<%= hddValidacion.ClientID %>");

         if (confirm("La Cuenta " + cuenta + " tiene financiamientos vigentes, \n¿Desea modificar el registro de financiamiento?")) {
             estado.value = "3"; //Estado de proceso para modificar
             __doPostBack("wHabilitaActualizaFinanciamiento", "");
             return true;

         } else {

             estado.value = "-1" // boton de grabacion no hace nada
             __doPostBack("wMuestraFinanciamientolectura", "");
             return true;
         }
     }

//     function mensajeValidaReintento() {
//         var estado = document.getElementById("<%= hddValidacion.ClientID %>");

//         if (confirm("Desea volver  a enviar el reajuste")) {
//             estado.value = "0"; //Estado de proceso para grabar nuevo
//             __doPostBack("wReActualizarFinanciamiento", "");
//             return true;

//         } else {
//             estado.value = "-1" // boton de grabacion no hace nada
//             //__doPostBack("wMuestraUltimoFinanciamiento", "");
//             return false;
//         }
//     }


     function mensajeValidaReintentoBloqueo() {
         var estado = document.getElementById("<%= hddValidacion.ClientID %>");

         if (confirm("¿Desea volver a intentar el bloqueo de todas las líneas de la cuenta?")) {
             estado.value = "0"; //Estado de proceso para grabar nuevo
             //__doPostBack("wReActualizarFinanciamiento", "");
             __doPostBack("wActualizarFinanciamientoBloqueo", "");
             //wActualizarFinanciamientoBloqueo
             return true;

         } else {
             estado.value = "-1" // boton de grabacion no hace nada
             //__doPostBack("wMuestraUltimoFinanciamiento", "");
             return false;
         }
     }


//     function ValidaEnvioCuota() {
//         var v_txtCostoFinanciamiento = document.getElementById("<%= txtCostoFinanciamiento.ClientID %>");

//         if (v_txtCostoFinanciamiento.value = 0 || v_txtCostoFinanciamiento.value == "0.00" || v_txtCostoFinanciamiento.value == "") {
//             alert("Ingrese costo de financiamiento");
//             return false;
//         }
//     }

     function mensajeValidaReintentoAjuste() {
         var estado = document.getElementById("<%= hddValidacion.ClientID %>");

         if (confirm("¿Desea volver a enviar el ajuste?")) {
             estado.value = "0"; //Estado de proceso para grabar nuevo
             __doPostBack("wActualizarFinanciamientoAjuste", "");
             return true;

         } else {
             estado.value = "-1" // boton de grabacion no hace nada
             //__doPostBack("wMuestraUltimoFinanciamiento", "");
             return false;
         }
     }


     function mensajeValidaReintentoAjustelineas() {
         var estado = document.getElementById("<%= hddValidacion.ClientID %>");

         if (confirm("¿Desea volver a enviar el ajuste?")) {
             estado.value = "0"; //Estado de proceso para grabar nuevo
             __doPostBack("wActualizarFinanciamientoAjusteLineas", "");
             return true;

         } else {
             estado.value = "-1" // boton de grabacion no hace nada
             //__doPostBack("wMuestraUltimoFinanciamiento", "");
             return false;
         }
     }


//     function mensajeValidaLineaDesactiva() {
//         //var estado = document.getElementById("<%= hddValidacion.ClientID %>");

//         if (confirm("“¿La cuenta seleccionada se encuentra activa pero no tiene líneas activas, por lo que se le dará tratamiento de cuenta inactiva")) {
//           //  estado.value = "0"; //Estado de proceso para grabar nuevo
//             __doPostBack("wRegistraFinanciamientoLineas", ""); 
//             return true;

//         } else {
//             estado.value = "-1" // boton de grabacion no hace nada
//             //__doPostBack("wMuestraUltimoFinanciamiento", "");
//             return false;
//         }
//     }


     function MensajeValidacionAjuste() {
         var cuenta = document.getElementById("<%= txtCtaCliente.ClientID %>");
         var CodError = document.getElementById("<%= HiddenCodError.ClientID %>");
         var MsgError = document.getElementById("<%= HiddenMsgError.ClientID %>");
         //alert("Error al enviar el ajuste \n\nCuenta:" + cuenta.value + "\nCodigo:" + CodError.value + "\nMensaje:" + MsgError.value);


         
         if (MsgError.value==null ||  MsgError.value=="" ){
                alert("Error al enviar el ajuste \n\nCuenta:" + cuenta.value + "\nCod:" + CodError.value);
            }
         else{

         alert("Error al enviar el ajuste \n\nCuenta:" + cuenta.value + "\nCod:" + CodError.value + " - Mensaje:" + MsgError.value);

     }
     return false;
     }


     function MensajeValidaDatosBloqueo() {
         
         var cuenta = document.getElementById("<%= txtCtaCliente.ClientID %>");
         var CodError = document.getElementById("<%= HiddenCodError.ClientID %>");
         var MsgError = document.getElementById("<%= HiddenMsgError.ClientID %>");
         //alert("Error al intentar realizar el bloqueo por financiamiento de la linea \nCuenta: " + cuenta.value + "\nCodigo: " + CodError.value + "\nMensaje: " + MsgError.value);
         alert("Error al intentar realizar el bloqueo por financiamiento de la linea \nCuenta: " + cuenta.value + "\nCod: " + CodError.value + " - Mensaje: " + MsgError.value);
         return false;
     }

     function PressEnter() {

         if (event.which || event.keyCode) {
             if ((event.which == 13) || (event.keyCode == 13)) {

                 var cuenta = document.getElementById("<%= txtCtaCliente.ClientID %>");
                 cuenta = cuenta.value;
                 if (cuenta == "") {
                     alert("Ingrese número de cuenta ");
                     return false;
                 }
                 __doPostBack("wfrmBusquedaCliente", "");
                 return true;
             }
         }
         else {
             return true
         };
     }


     function Press(evt) {
         calcularValorCuota();
     }


     function PressDesbloqueo(evt) {
         var v_Desbloqueo = document.getElementById("<%= txtNroCuotaDesbloqueo.ClientID %>");
         var v_hddDesbloqueo = document.getElementById("<%= hddCuota.ClientID %>");
         v_hddDesbloqueo.value = v_Desbloqueo;
     }



     function PressEnterOCC() {

         if (event.which || event.keyCode) {
             if ((event.which == 13) || (event.keyCode == 13)) {
                 var cuenta = document.getElementById("<%= txtCostoFinanciamiento.ClientID %>");
                 __doPostBack("wFocoCostoFinan", "");
                 //cuenta.focus();
                 //cuenta.select();
                 return true;
             }
         }
         else {
             return false;
         };
     }


     function PressOcc(evt) {
         var v_FechaOcc = document.getElementById("<%= txtFechaOCC.ClientID %>");
         var v_hddOcc = document.getElementById("<%= hddOcc.ClientID %>");

         //alert(v_FechaOcc.value);
         v_hddOcc.value = v_Desbloqueo;
     }


     function redondearNumero(number, decimals) {
         var newnumber = new Number(number + '').toFixed(parseInt(decimals));
         return parseFloat(newnumber);
     }


     function calcularValorCuota() {

         var montoFinan = document.getElementById("<%= txtMontoFinanciado.ClientID %>");
         var totalCuotas = document.getElementById("<%= txtTotalCuotas.ClientID %>");
         var valorCuota = document.getElementById("<%= txtValorCuota.ClientID %>");
         var result;

         montoFinan = parseFloat(montoFinan.value);
         totalCuotas = parseInt(totalCuotas.value);
         result = "0.00"

         if (isNaN(montoFinan)) {
             valorCuota.value = result;
             return;
         }

         if (isNaN(totalCuotas)) {
             valorCuota.value = result;
             return;
         }

         if (montoFinan == 0 || totalCuotas == 0) {
             valorCuota.value = result;
             return;
         } else {
             result = montoFinan / totalCuotas;
             result = parseFloat(result);
             valorCuota.value = redondearNumero(result, 2);
         }

     }

     function cancelar() {
         window.open('wfrmBloqueoFinanciamiento.aspx', '_parent', '');

     }

     function buscarCliente() {
         var cuenta = document.getElementById("MainContent_txtCtaCliente");

         if (cuenta.value == null || cuenta.value == "") {
         var url;
         var w = 720;
         var h = 360;
         url = 'wfrmBusquedaCliente.aspx?';
         url += 'w=' + w + '&h=' + h;
         abrirVentana(url, "", w, h, 'wfrmBusquedaCliente', true);
         }

        else

        {
         __doPostBack("wfrmBusquedaCliente", "");
                 //return true;
         };

 }



 function MostrarAjuste() {
     var cuenta = document.getElementById("<%= txtCtaCliente.ClientID %>");
         var url;
         var w = 720;
         var h = 400;
         url = 'wfrmMontoAjuste.aspx?';
         url += 'w=' + w + '&h=' + h;
         abrirVentana(url, "", w, h, 'wfrmMontoAjuste', true);
 }

 function MensajeValidaCierreFinanciamiento() {
     var Valida = document.getElementById("<%= hddValidacion.ClientID %>");
     if (confirm('Si se ha completado el pago de las cuotas pendientes, puede proceder con el Cierre Final del Financiamiento ¿Desea ejecutar el Cierre?')) {
         Valida.value = "-3"; // realiza Modificación y cierre
         __doPostBack("wRegistraFinanciamientoCierre", "");
         return true;
     }
     else {
         Valida.value = "-1"; // no realiza nada
         return false;
     }

 }
 
     function ValidaGrabacionDiferentes() {
         var cuenta = document.getElementById("<%= txtCtaCliente.ClientID %>");
         var txtRazonSocial = document.getElementById("<%= HiddenNombre.ClientID %>");
         var txtCtaCliente = document.getElementById("<%= HiddenCuenta.ClientID %>");
         var txtCiclo = document.getElementById("<%= HiddenCiclo.ClientID %>");
         //var txtEstadoCuenta = document.getElementById("<%= hddEstado.ClientID %>");
         var txtEstadoCuenta = document.getElementById("<%= hddEstCuenta.ClientID %>"); 
         var Valida = document.getElementById("<%= hddValidacion.ClientID %>");
         
         if (confirm(" Se va a modificar la información de la cuenta. Datos anteriores:\n\n" +
                 "Cuenta Cliente:      " + txtCtaCliente.value +
                 "\nNombre Cliente:     " + txtRazonSocial.value +
                 "\nCiclo:                      " + txtCiclo.value +
                 "\nEstado:                  " + txtEstadoCuenta.value +
                 "\n\n¿Esta seguro de continuar?")) {

             Valida.value = "3" // proceso para modificar
             __doPostBack("wActualizarFinanciamiento", "");
             return true;
         }

         else {
   
             if (txtEstadoCuenta == "ACTIVO" || txtEstadoCuenta == "activo") {
                 txtEstadoCuenta.value = "DESACTIVO";
             }
             else {

                 txtEstadoCuenta.value = "ACTIVO";
             }

             Valida.value = "-1" //No realiza ninguna accción
             __doPostBack("");
             return false;
         }
     }

     
     function ValidaGrabacionDiferentesError() {

         var cuenta = document.getElementById("<%= txtCtaCliente.ClientID %>");
         var txtRazonSocial = document.getElementById("<%= txtRazonSocial.ClientID %>");
         var txtCtaCliente = document.getElementById("<%= txtCtaCliente.ClientID %>");
         var txtCiclo = document.getElementById("<%= txtCiclo.ClientID %>");
//         var txtEstadoCuenta = document.getElementById("<%= txtEstadoCuenta.ClientID %>");
         var txtEstadoCuenta = document.getElementById("<%= hddEstCuenta.ClientID %>");

         var Valida = document.getElementById("<%= hddValidacion.ClientID %>");
         if (confirm(" Se va a modificar la información de la cuenta. Datos anteriores:\n\n" +
                 "Cuenta Cliente:       " + cuenta.value +
                 "\nNombre Cliente:     " + txtRazonSocial.value +
                 "\nCiclo:                      " + txtCiclo.value +
                 "\nEstado:                    " + txtEstadoCuenta.value +
                 "\n\n¿Esta seguro de continuar?")) {

             Valida.value = "3" // proceso para modificar
             __doPostBack("wActualizarFinanciamientoError", "");
             return true;
         }

         else {

            

             Valida.value = "-1" //No realiza ninguna accción
             __doPostBack("");
             return false;
         }
     }


     function ValidaGrabacion() {
         var txtMontoFinanciado = document.getElementById("<%= txtMontoFinanciado.ClientID %>");
         var txtTotalCuotas = document.getElementById("<%= txtTotalCuotas.ClientID %>");
         var txtNroCuotaDesbloqueo = document.getElementById("<%= txtNroCuotaDesbloqueo.ClientID %>");
         var txtValorCuota = document.getElementById("<%= txtValorCuota.ClientID %>");
         var txtCostoFinanciamiento = document.getElementById("<%= txtCostoFinanciamiento.ClientID %>");
         var txtNroDocReferencia = document.getElementById("<%= txtNroDocReferencia.ClientID %>");
         var txtNroCasoClarify = document.getElementById("<%= txtNroCasoClarify.ClientID %>");
         var TiProceso = document.getElementById("<%= hddTipProceso.ClientID %>");
         var Valida = document.getElementById("<%= hddValidacion.ClientID %>");
         var txtFechaOCC = document.getElementById("<%= txtFechaOCC.ClientID %>");
         var v_hddDesbloqueo = document.getElementById("<%= hddCuota.ClientID %>");
         var v_hddOcc = document.getElementById("<%= hddOcc.ClientID %>");
         var v_hddClarify = document.getElementById("<%= hddClarify.ClientID %>");
         var v_hddCosto = document.getElementById("<%= hddCosto.ClientID %>");

         var v_txtEtapa=document.getElementById("<%= txtEtapa.ClientID %>");
         var v_txtEstadoEtapa=document.getElementById("<%= txtEstadoEtapa.ClientID %>");
         var v_txtEstadoFinan = document.getElementById("<%= txtEstadoFinan.ClientID %>");
         var v_hddNumLinea = document.getElementById("<%= hddNumLinea.ClientID %>");
//         var v_txtEstadoCuenta = document.getElementById("<%= txtEstadoCuenta.ClientID %>");
         var v_txtEstadoCuenta = document.getElementById("<%= hddEstCuenta.ClientID %>");
         var V_hddAjuste = document.getElementById("<%= hddAjuste.ClientID %>");

         var hddMontoFin = document.getElementById("<%= hddMontoFin.ClientID %>");
         var hddTotCuota = document.getElementById("<%= hddTotCuota.ClientID %>");

         var HddDocRef = document.getElementById("<%= HddDocRef.ClientID %>");
         var txtNroDocReferencia = document.getElementById("<%= txtNroDocReferencia.ClientID %>");
         

         if (txtMontoFinanciado.value == null || txtMontoFinanciado.value == '' || txtMontoFinanciado.value == '0.00' || txtMontoFinanciado.value == '0') {
             Valida.value = "-1"; // OPCION -1 No Realiza nada
             alert("Ingrese Monto a financiar");
             txtMontoFinanciado.value = "0.00";
             __doPostBack("wFocoMonto", "");
             return false;
         }
         

         if (txtTotalCuotas.value == null || txtTotalCuotas.value == '' || txtTotalCuotas.value == '0') {
             Valida.value = "-1";
             alert("Ingrese total de cuotas");
             __doPostBack("wFocoCuotas", "");
             return false;
         }

         if (txtNroCuotaDesbloqueo.value == null || txtNroCuotaDesbloqueo.value == '') {
             Valida.value = "-1";
             alert("Ingrese número de cuotas de desbloqueo");
             __doPostBack("wFocoDesbloqueo", "");
             return false;
         }

         if (txtValorCuota.value == null || txtValorCuota.value == '' || txtValorCuota.value == '0' || txtValorCuota.value == '0.00') {
             Valida.value = "-1";
             alert("Valor de la cuota no puede ser cero");
             return false;
         }

         _txtValorCuota = parseFloat(txtValorCuota.value);
         if (_txtValorCuota < 0) {
             Valida.value = "-1";
             alert("Valor de la cuota no puede ser negativo");
             return false;
         }

         _txtTotalCuotas = parseInt(txtTotalCuotas.value);
         _txtNroCuotaDesbloqueo = parseInt(txtNroCuotaDesbloqueo.value);

         if (_txtNroCuotaDesbloqueo > _txtTotalCuotas) {
             Valida.value = "-1";
             alert("El valor del Nro. de cuotas de desbloqueo no puede ser mayor al total de cuotas");
            // __doPostBack("wFocoNrocuotas", "");
             return false;
         }

         //if (txtCostoFinanciamiento.value == null || txtCostoFinanciamiento.value == '' || txtCostoFinanciamiento.value == '0' || txtCostoFinanciamiento.value == '0.00') {
         if (txtCostoFinanciamiento.value == null || txtCostoFinanciamiento.value == '') {
             Valida.value = "-1";
             //alert("Valor del costo de financiamiento no puede ser menor que cero");
             alert("Valor del costo de financiamiento no puede estar en blanco");
             __doPostBack("wFocoCostoFinan", "");
             return false;
         }


         if (txtNroDocReferencia.value == null || txtNroDocReferencia.value == '') {
             txtNroDocReferencia.value="0";
         }


        //solo si es la primera vez envia mensaje
         if (v_hddNumLinea.value == 0 && TiProceso.value == 0 && v_txtEstadoFinan.value=="NUEVO") {

             if (confirm("La cuenta seleccionada se encuentra activa pero no tiene líneas activas, por lo que se le dará tratamiento de cuenta inactiva")) {
                 Valida.value = "-1"; // no realiza nada
                 __doPostBack("wRegistraFinanciamientoLineas", "");
                 return false;
             }
             else {
                 Valida.value = "-1"; // no realiza nada
                 return false;
             }
         }

         
         Valida.value = "0"; //Graba nuevo financiamiento
         if (TiProceso.value != "" || TiProceso.value > 0) {//existe un financiamiento entoces solo se puede modificar

             //if (v_txtEtapa.value != "REGISTRO" && v_txtEstadoEtapa.value == "OK" && v_txtEstadoFinan.value == "VIGENTE") {

             if ((v_txtEtapa.value == "REGISTRO" && v_txtEstadoEtapa.value == "OK") || (v_txtEtapa.value != "REGISTRO" && v_txtEstadoFinan.value == "VIGENTE") || (v_txtEtapa.value == "CIERRE" && v_txtEstadoFinan.value == "PENDIENTE")) {
             //if (v_txtEtapa.value != "REGISTRO"   && v_txtEstadoFinan.value == "VIGENTE") {

                 //if (txtNroCuotaDesbloqueo.value == v_hddDesbloqueo.value && txtFechaOCC.value == v_hddOcc.value && txtNroCasoClarify.value == v_hddClarify.value && txtCostoFinanciamiento.value == v_hddCosto.value) {

//                 alert(txtNroCuotaDesbloqueo.value +'-'+ v_hddDesbloqueo.value);
//                 alert(txtFechaOCC.value +'-'+ v_hddOcc.value);
//                 alert(txtNroCasoClarify.value +'-'+ v_hddClarify.value);
//                 alert(txtCostoFinanciamiento.value + '-' + v_hddCosto.value);

//                alert(txtMontoFinanciado.value + '-' + hddMontoFin.value);
//                alert(txtTotalCuotas.value + '-' + hddTotCuota.value);
//                alert(txtNroDocReferencia.value + '-' + HddDocRef.value);


                 //if (txtNroCuotaDesbloqueo.value != v_hddDesbloqueo.value || txtFechaOCC.value != v_hddOcc.value || txtNroCasoClarify.value != v_hddClarify.value || txtCostoFinanciamiento.value != v_hddCosto.value || txtMontoFinanciado != hddMontoFin.value || txtTotalCuotas != hddTotCuota.value) {
                 if (txtNroCuotaDesbloqueo.value != v_hddDesbloqueo.value || txtFechaOCC.value != v_hddOcc.value || txtNroCasoClarify.value != v_hddClarify.value || txtCostoFinanciamiento.value != v_hddCosto.value || txtNroDocReferencia.value != HddDocRef.value) {

                     //alert("uno");
                    // alert(v_hddOcc.value);

                     //if (V_hddAjuste.value == 1) {
                                                 if (v_hddOcc.value != "") {
                                                                 if (confirm("ATENCIÓN: Se está modificando el registro de Financiamiento. Deberá considerar una posible regularización manual del Ajuste y/o de la OCC de Envío de Cuotas de Financiamiento ¿Está seguro de continuar?")) {
                                                                     Valida.value = "3" //Modifica financiamiento
                                                                     return true;
                                                                 }
                                                        else {

                                                            Valida.value = "-1" // no realiza nada
                                                            return false;
                                                            }
                                                          }

                                                }


                       if (txtMontoFinanciado.value != hddMontoFin.value || txtTotalCuotas.value != hddTotCuota.value) {


                       //       alert("dos");
                      //        alert(V_hddAjuste.value);

                              if (V_hddAjuste.value == 1) {
                                                        if (confirm("ATENCIÓN: Se está modificando el registro de Financiamiento. Deberá considerar una posible regularización manual del Ajuste y/o de la OCC de Envío de Cuotas de Financiamiento ¿Está seguro de continuar?")) {
                                                            Valida.value = "3" //Modifica financiamiento
                                                            return true;
                                                        }
                                                        else {

                                                            Valida.value = "-1" // no realiza nada
                                                            return false;
                                                        }
                                                    }

                                                }
             
           }
         }

     }

    </script>
    <asp:ScriptManager ID="sm" runat="server"  EnablePartialRendering="true"></asp:ScriptManager>
    <asp:Literal runat="server" ID="mensaje"></asp:Literal>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="myHeader" align="center" colspan="2">
                BLOQUEO  Y DESBLOQUEO POR FINANCIAMIENTO
            </td>
        </tr>

        <tr>
            <td colspan="2"></td>
            
        </tr>

        <tr>
            <td align="center" colspan="2">
            
                                    <fieldset style="width: 954px; height: 160px">
                                        <legend class="TDTexto" style="color: #0000FF">
                                            &nbsp;Datos del Cliente&nbsp;
                                            </legend>
                                        <asp:UpdatePanel ID="upnlCliente" runat="server">
                                            <ContentTemplate>
                                                
                                                <table style="height: 120px; width: 100%">
                                                    <tr>
                                                        <td class="style227" align="right">
                                                            Cuenta :</td>
   
                                                        <td class="style35" colspan="2">
                                                            <asp:TextBox 
                                                                ID="txtCtaCliente" runat="server" 
                                                                Width="145px" MaxLength="25"
                                                                style="text-align: Center"
                                                                onKeydown="PressEnter(event);"></asp:TextBox>

                                                                  <asp:Button 
                                                                ID="btnBuscar" runat="server" Text="Buscar" Width="60px" 
                                                                CssClass="Boton" CausesValidation="False" UseSubmitBehavior="False" OnClientClick="buscarCliente()">
                                                            </asp:Button>
                                                        </td>
                                                        <cc1:FilteredTextBoxExtender 
                                                                ID="fltCtaCliente" runat="server"
                                                                TargetControlID="txtCtaCliente"
                                                                FilterType="Numbers,Custom"
                                                                BehaviorID="fltCtaCliente" ValidChars=".">
                                                        </cc1:FilteredTextBoxExtender>
                                                     
                                                        <td class="style232" align="right">
                                                            Tipo Cliente :
                                                        </td>
                                                        <td class="style249">
                                                            <asp:TextBox ID="txtTipoCliente" style="text-align: Center" runat="server" 
                                                                Width="120px" MaxLength="25"></asp:TextBox>  
                                                        </td>
                                                        <td class="style96" align="right">
                                                            Segmento :
                                                        </td>
                                                        <td class="style13">
                                                            <asp:TextBox ID="txtSegmento" style="text-align: Center" runat="server" 
                                                                Width="100px" MaxLength="25"></asp:TextBox>  
                                                        </td>

                                                    </tr>

                                                    <tr>
                                                        <td class="style227" align="right">
                                                             N° Documento :
                                                        </td>
                                                        <td class="style35" colspan="2">
                                                            <asp:TextBox ID="txtRuc" style="text-align: Center"  runat="server" Width="145px" MaxLength="25"></asp:TextBox>
                                                        </td>
                                                        <td class="style232" align="right">
                                                            ID Cliente :
                                                        </td>
                                                        <td class="style249">
                                                            <asp:TextBox ID="txtCustomerID" style="text-align: Center"  runat="server" 
                                                                MaxLength="25" Width="120px"></asp:TextBox>
                                                             
                                                        </td>
                                                        <td class="style96" align="right">
                                                            Ciclo :
                                                        </td>
                                                        <td class="style13">
                                                            <asp:TextBox ID="txtCiclo" style="text-align: Center" runat="server" 
                                                                Width="100px" MaxLength="25"></asp:TextBox>  
                                                        </td>

                                                        

                                                    </tr>
                                                    <tr>
                                                        <td class="style227" align="right">
                                                            Cliente :
                                                        </td>
                                                        <td class="style35"   colspan="4">
                                                            <asp:TextBox ID="txtRazonSocial" runat="server" Width="508px" MaxLength="100"></asp:TextBox>
                                                        </td>

                                                         <td class="style96" align="right">
                                                             Limite Crédito :
                                                        </td>

                                                        <td class="style13">
                                                            
                                                            <asp:TextBox ID="txtLimiteCredito"  style="text-align: Center" runat="server" 
                                                                MaxLength="25" Width="100px"></asp:TextBox>
                                                        </td>

                                                    </tr>
                                                    <tr>
                                                        <td class="style227" align="right">
                                                            Dirección :
                                                        </td>
                                                        <td class="style35" colspan="4">
                                                            <asp:TextBox ID="txtDireccion" runat="server" Width="509px" MaxLength="25"></asp:TextBox>
                                                        </td>

                                                          <td class="style96" align="right"> Estado de la Cuenta : </td>


                                                          <td class="style13">
                                                              <asp:TextBox ID="txtEstadoCuenta" runat="server" MaxLength="25" 
                                                                  style="text-align: Center" Width="100px" Font-Size="9pt"></asp:TextBox>
                                                        </td>

                                                    </tr>
                                                    <tr>
                                                        <td class="style227" align="right">
                                                            Distrito :
                                                        </td>
                                                        <td class="style35" colspan="2">
                                                            <asp:TextBox ID="txtDistrito" runat="server" Width="145px" MaxLength="25"></asp:TextBox>
                                                        </td>
                                                        <td class="style232" align="right">
                                                            Departamento :
                                                        </td>
                                                        <td class="style249">
                                                            <asp:TextBox ID="txtDepartamento" runat="server" Width="120px" MaxLength="25"></asp:TextBox>  
                                                        </td>
                                                        <td class="style96" align="right">
                                                            &nbsp;</td>
                                                        <td class="style13">
                                                            &nbsp;</td>


                                                    </tr>
                                                </table>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="btnBuscar" EventName="Click" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </fieldset>
            </td>
        </tr> 

        <tr> 
             <td colspan="2" style="height:15px"></td>
        </tr>
                
        <tr>
          <td align="center" colspan="2">
          
                                    <fieldset style="width: 954px; height: 195px">
                                    
                                        <legend class="TDTexto" style="color: #0000FF">
                                            &nbsp;Detalle de Financiamiento&nbsp;
                                        </legend>

                                        <asp:UpdatePanel ID="upnlFinanciamiento" runat="server" UpdateMode="Always">
                                        <ContentTemplate>

                                         <table style="height: 120px; width: 100%">
                                         
                                            <tr>
                                                <td class="style227" align="right">
                                                    Monto Financiado :
                                                </td>


                                                <td class="style35" colspan="2">
                                                    <asp:TextBox ID="txtMontoFinanciado" onKeyUp="Press(event);"  
                                                        style="text-align: Right" runat="server" Width="145px" 
                                                        MaxLength="10"></asp:TextBox> 
                                                    <cc1:FilteredTextBoxExtender 
                                                            ID="fltMontoFinanciado" runat="server"
                                                            TargetControlID="txtMontoFinanciado"
                                                            FilterType="Numbers,Custom"
                                                            BehaviorID="fltMontoFinanciado" ValidChars=".">
                                                    </cc1:FilteredTextBoxExtender>
                                                    <asp:ImageButton ID="ImgMonto" runat="server" Height="20px" 
                                                        ImageUrl="~/images/image_edit.png" ToolTip="Ingreso Montos de ajuste" 
                                                        Visible="False" style="width: 20px" />
                                                </td>


                                                <td class="style232" align="right">
                                                    Fecha Registro :
                                                </td>
                                                <td class="style249">
                                                    <asp:TextBox 
                                                        ID="txtFechaRegistro" runat="server" Width="120px" MaxLength="10"
                                                        ValidationGroup="MKE" style="text-align: right" ReadOnly="True" 
                                                        BackColor="#FFFF99"></asp:TextBox>  
                                                </td>
                                                <td class="style96" align="right" >Fecha Bloqueo :</td>
                                                    
                                                <td class="style13">
                                                      <asp:TextBox 
                                                        ID="TextFechaBloque" runat="server" Width="100px" MaxLength="10"
                                                        ValidationGroup="MKE" style="text-align: right" ReadOnly="True" 
                                                        BackColor="#FFFF99"></asp:TextBox>  
                                                 </td>

                                                                                                 
                                                <%--    <td class="TDLeft" rowspan="2" style="Width: 130px" colspan="2">
                                                        &nbsp;</td>--%>

                                            </tr>
                                            <tr>
                                                <td class="style227" align="right">
                                                    Total de Cuotas :
                                                </td>
                                                <td class="style35" colspan="2">
                                                    <asp:TextBox ID="txtTotalCuotas" runat="server" onKeyUp="Press(event);" 
                                                        style="text-align: Right" Width="145px" MaxLength="3"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender 
                                                            ID="fltTotalCuotas" runat="server"
                                                            TargetControlID="txtTotalCuotas"
                                                            FilterType="Numbers"
                                                            BehaviorID="fltTotalCuotas">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                                <td class="style232" align="right">
                                                    Fecha OCC (Cuotas) :
                                                </td>
                                                <td class="style249" >
                                                 <%--   <asp:TextBox 
                                                        ID="txtFechaOCC" runat="server" Width="120px" MaxLength="10" 
                                                        ValidationGroup="MKE" style="text-align: right"></asp:TextBox>  
                                                    <rjs:PopCalendar ID="pcalFechaOCC" runat="server" Control="txtFechaOCC" 
                                                        Move="True" Separator="/" Shadow="True"/>--%>
                                                              
                                                <asp:TextBox 
                                                        ID="txtFechaOCC" runat="server" Width="120px" MaxLength="10" 
                                                        style="text-align: right" onKeydown="PressEnterOCC(event);"></asp:TextBox>  

                                              <cc1:MaskedEditExtender ID="txtFechaOCC1" runat="server"
                                                TargetControlID="txtFechaOCC" Mask="99/99/9999"
                                                MessageValidatorTip="true" MaskType="Date"
                                                ErrorTooltipEnabled="True" UserDateFormat="DayMonthYear" >
                                              </cc1:MaskedEditExtender>

                                             <rjs:PopCalendar ID="pcalFechaOCC" runat="server" Control="txtFechaOCC" 
                                               Move="True" Separator="/" Shadow="True"/>



                                                </td>
                                                <%--<td class="TDTexto" align="right" style="width: 140px">
                                                    &nbsp;</td>
                                                <td class="TDLeft" style="width: 160px">
                                                    &nbsp;</td>--%>

                                                    <td class="style96" >
                                                        Fecha Ajuste :</td>

                                                     <td class="style13">
                                                      <asp:TextBox 
                                                        ID="TextFechaAjuste" runat="server" Width="100px" MaxLength="10"
                                                        ValidationGroup="MKE" style="text-align: right" ReadOnly="True" 
                                                        BackColor="#FFFF99"></asp:TextBox>  
                                                 </td>

                                            </tr>
                                            <tr>
                                                <td class="style227" align="right">
                                                    Valor de Cuota :
                                                </td>
                                                <td class="style35" colspan="2">
                                                    <asp:TextBox ID="txtValorCuota" style="text-align: Right" runat="server" 
                                                        Width="145px" MaxLength="10" 
                                                      BackColor="#FFFF99" Enabled="False" >0.00</asp:TextBox>
                                                </td>
                                                <td class="style232" align="right">
                                                    Costo Financiamiento :
                                                </td>
                                                <td class="style249">
                                                    <asp:TextBox ID="txtCostoFinanciamiento"  style="text-align: Right" 
                                                        runat="server" Width="120px" 
                                                        MaxLength="10"></asp:TextBox>  

                                                    <cc1:FilteredTextBoxExtender 
                                                            ID="FltxtCostoFinanciamiento" runat="server"
                                                            TargetControlID="txtCostoFinanciamiento"
                                                            FilterType="Numbers,Custom"
                                                            BehaviorID="FltxtCostoFinanciamiento" ValidChars=".">
                                                    </cc1:FilteredTextBoxExtender>


                                                </td>
                                                <td class="style96" align="right">
                                                    Etapa :
                                                </td>
                                                <td class="style13">
                                                    <asp:TextBox ID="txtEtapa" runat="server" Width="100px" MaxLength="25" 
                                                        BackColor="#FFFF99" Enabled="False"></asp:TextBox>  

                                                        

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="style227" align="right">
                                                    Nª Cuota Desbloqueo : 
                                                </td>
                                                <td class="style35" colspan="2">
                                                    <asp:TextBox ID="txtNroCuotaDesbloqueo" style="text-align: Right"  
                                                        runat="server" Width="145px" 
                                                        MaxLength="3">0</asp:TextBox>
                                                       <cc1:FilteredTextBoxExtender 
                                                            ID="fltNroCuotaDesbloqueo" runat="server"
                                                            TargetControlID="txtNroCuotaDesbloqueo"
                                                            FilterType="Numbers"
                                                            BehaviorID="fltNroCuotaDesbloqueo">
                                                       </cc1:FilteredTextBoxExtender>
                                                </td>
                                                <td class="style232" align="right">
                                                    Nº Doc. Referencia :
                                                </td>
                                                <td class="style249">
                                                    <asp:TextBox ID="txtNroDocReferencia"  style="text-align: Right" runat="server" Width="120px" 
                                                        MaxLength="50"></asp:TextBox>  
<%--
                                                        <cc1:FilteredTextBoxExtender 
                                                            ID="FltxtNroDocReferencia" runat="server"
                                                            TargetControlID="txtNroDocReferencia"
                                                            FilterType="Numbers,Custom"
                                                            BehaviorID="FltxtNroDocReferencia" ValidChars=".">
                                                    </cc1:FilteredTextBoxExtender>--%>

                                                </td>


                                                <td class="style96" align="right">
                                                    Estado de Etapa :
                                                </td>
                                                <td class="style13">
                                                    <asp:TextBox ID="txtEstadoEtapa" runat="server" Width="100px" MaxLength="25" 
                                                        BackColor="#FFFF99" Enabled="False"></asp:TextBox>  
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="style227" align="right">
                                                    Nº Cuotas Pagadas :
                                                </td>
                                                <td class="style35" colspan="2">
                                                    <asp:TextBox ID="txtNroCuotaPagada" style="text-align: Right" runat="server" 
                                                        Width="145px" MaxLength="25" 
                                                        BackColor="#FFFF99" Enabled="False">0</asp:TextBox>
                                                    <asp:ImageButton ID="ImgTotCuotas" runat="server" Height="20px" 
                                                        ImageUrl="~/images/image_edit.png" 
                                                        ToolTip="Calcula el número de cuotas pagadas, debería grabar para actualizar" />
                                                </td>
                                                <td class="style232" align="right">
                                                    Nº Caso :
                                                </td>
                                                <td class="style249">
                                                    <asp:TextBox ID="txtNroCasoClarify"  style="text-align: Right" runat="server" 
                                                        Width="120px" MaxLength="50"></asp:TextBox>  
                                                </td>
                                                <td class="style96" align="right">
                                                    Estado Financiamiento :
                                                </td>
                                                <td class="style13">
                                                    <asp:TextBox ID="txtEstadoFinan" runat="server" Width="100px" MaxLength="25" 
                                                        BackColor="#FFFF99" Enabled="False"></asp:TextBox>  
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="style227" align="right">
                                                    Comentarios :</td>

                                                <td class="style35" colspan="4">
                                                 <asp:TextBox ID="TxtObs" runat="server" 
                                                        Width="500px" MaxLength="100"></asp:TextBox>
                                                </td>

                                                <td class="style96" align="right">
                                                </td>

                                                <td class="style13" align="right">
                                                    </td>

                                            </tr>

                                        </table>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="btnBuscar" EventName="Click" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </fieldset>
            </td>
        </tr> 

        <tr>
          <td align="center" colspan="2">
                <asp:UpdatePanel ID="upnlBotonera" runat="server" UpdateMode="Always">
                    <ContentTemplate>
                        <asp:Button 
                            ID="btnEnvio" runat="server" Text='Enviar Cuotas de Financiamiento' 
                            Width="200px"
                            CssClass="Boton" CausesValidation="False" UseSubmitBehavior="False">
                        </asp:Button>

                        &nbsp;
                        <asp:Button 
                            ID="btnDesbloquear" runat="server" Text="Desbloquear" Width="84px"
                            CssClass="Boton" CausesValidation="False" UseSubmitBehavior="False">
                        </asp:Button>
                        &nbsp;

                        <asp:Button 
                            ID="btnGrabar" runat="server" Text="Grabar" Width="84px" 
                            CssClass="Boton" CausesValidation="False" UseSubmitBehavior="False" 
                            onclientclick="ValidaGrabacion()">
                        </asp:Button>
                        &nbsp;

                        <asp:Button 
                            ID="btnCancelar" runat="server" Text="Cancelar" Width="84px" 
                            CssClass="Boton" onclientclick="cancelar()" CausesValidation="False" UseSubmitBehavior="False" >
                        </asp:Button>

                            <asp:HiddenField ID="HiddenCodError" runat="server" />
                            <asp:HiddenField ID="hddOcc" runat="server" />
                            <asp:HiddenField ID="hddCuota" runat="server" />
                            <asp:HiddenField ID="hddTotCuota" runat="server" />
                        <asp:HiddenField ID="hddMontoFin" runat="server" />
                            <asp:HiddenField ID="hddCosto" runat="server" />
                            <asp:HiddenField ID="hddBloqueo" runat="server"  />
                            <asp:HiddenField ID="hddClarify" runat="server" />
                            <asp:HiddenField ID="HddDocRef" runat="server" />
                            <asp:HiddenField ID="hddAjuste" runat="server"  />
                            <asp:HiddenField ID="hddValidacion" runat="server" />
                            <asp:HiddenField ID="hddComparaDatos" runat="server" />
                            <asp:HiddenField ID="hddTipProceso" runat="server" />
                            <asp:HiddenField ID="HiddenMsgError" runat="server"  />
                            <asp:HiddenField ID="hddNumLinea" runat="server" Value="0"  />
                            <asp:HiddenField ID="hddEstado" runat="server" Value=""  />
                            <asp:HiddenField ID="hddEstCuenta" runat="server" Value=""  />
                            <asp:HiddenField ID="HiddenCuenta" runat="server" Value="" />
                            <asp:HiddenField ID="HiddenNombre" runat="server" Value="" />
                            <asp:HiddenField ID="HiddenCiclo" runat="server" Value="" />

                    
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnBuscar" EventName="Click" />
                    </Triggers>
                </asp:UpdatePanel>
            </td>
        </tr>

    </table>

      <asp:Panel ID="pnlProcesando" runat="server" CssClass="updateProgress" Visible="false">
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

    </asp:Content>