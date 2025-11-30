<%@ Page MaintainScrollPositionOnPostback="true" AspCompat="true" Title="" Language="vb"
    AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="wfrmGestionReproceso.aspx.vb"
    Inherits="SIOP.wfrmGestionReproceso" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
    TagPrefix="rjs" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../../Styles/Reproc.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../Scripts/jquery/jquery-1.7.2.min.js"></script>
    <script type="text/javascript" src="../../Scripts/jquery/jquery.validate.min.js"></script>
    <script type="text/javascript">
        var arregloRutas = [];

        $(document).ready(function () {
            var objFldArchivo = document.getElementById("<%=fldArchivo.ClientID %>");
            objFldArchivo.readOnly = false;

            $("#<%=btnReprocesar.ClientID %>").hide();
            cargarTablaArchivos();

            $('#MainContent_btnDemo').click(function () {
                alert($('#MainContent_HDIndexActual').val());
                return false;
            });


        });

        function damecheckSelect() {
            var valores = '';
            $('#MainContent_chklTipoPago tr td input[type=checkbox]').each(function () {
                if ($(this).prop('checked') == true) {
                    if (valores == '')
                        valores += $(this).attr('value');
                   else
                        valores += ';' + $(this).attr('value') ;
                }
            });
            return valores;
        }

        function ValidaCarga() {
            var combo;
            var file;
            var cantidad;
            var strIdCajas_Entidad;
            var btnReprocesar;
            var btnReprocesarSICAR;

            strIdCajas_Entidad = '<%=ConfigurationManager.AppSettings("strIdCajas_Entidad")%>';
            file = document.getElementById('<%=fldArchivo.ClientID %>');
            combo = document.getElementById('<%=ddlEntidad.ClientID %>');
            btnReprocesar = document.getElementById('<%=btnReprocesar.ClientID %>');
            btnReprocesarSICAR = document.getElementById('<%=btnReprocesarSICAR.ClientID %>');

            cantidad = 0;
            checkboxes = document.getElementsByTagName('input');

            for (var i = 0; i < checkboxes.length; i++) {

                if (checkboxes[i].type == 'checkbox') {

                    if (checkboxes[i].checked) {
                        cantidad = cantidad + 1;
                    }
                }
            }

            if (combo.value == "") {
                alert("Debe seleccionar una entidad.");
                return false;
            }

            if (cantidad == 0) {
                alert("Debe seleccionar al menos un tipo pago.");
                return false;
            }

            if (strIdCajas_Entidad == combo.value) {
                var fecha = document.getElementById('MainContent_txtFecha');
                btnReprocesarSICAR.value = "Procesando..."
                btnReprocesarSICAR.disabled = true;

                if (fecha.value == "") {
                    alert("Debe ingresar una fecha");
                    return false;
                }
            }
            else {

                if (file.value == "") {
                    alert("Debe seleccionar archivo para procesar.");
                    return false;
                }
                else {
                    var strData = new Object();
                    var nombreArchivo;
                    var Pos1;
                    var Pos;
                    var respuesta;
                    Pos1 = file.value.toString().lastIndexOf("\\");
                    nombreArchivo = file.value.toString().substring(Pos1 + 1, file.value.length).toString()
                    strData.nombreArchivo = nombreArchivo;
                    strData.codigoEntidad = combo.value;

                    try {
                        $.ajax({
                            type: "post",
                            url: 'wfrmGestionReproceso.aspx/WMValidaNombreArchivo',
                            data: JSON.stringify(strData),
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            async: false,
                            cache: false,
                            success: function (data) {
                                respuesta = data.d;
                            }
                    , error: function (xhr, status, error) {
                        alert('error' + xhr.responseText);
                    }
                        });

                    } catch (e) {
                        alert(e.message);
                    }

                    if (respuesta == "") {
                        return true;
                    }
                    else {
                        alert(respuesta);
                        return false;
                    }
                }
            }

            return true;
        }

        function Borrar() {
            var who = document.getElementById("<%=fldArchivo.ClientID %>");
            var who2 = who.cloneNode(false);
            who2.onchange = who.onchange;
            who.parentNode.replaceChild(who2, who);
        }

        function EjecutarPopupProgress() {
            Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginReq);
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endReq);
        }

        function OcultarPopupProgress() {
            Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(endReq);
        }

        function beginReq(sender, args) {
            // mostrar popup de progreso
            $find(ModalProgress).show();
        }

        function endReq(sender, args) {
            // ocultar popup de progreso
            $find(ModalProgress).hide();
        }

      
        function f_AnadirArchivoLista() {
            var objFldArchivo = document.getElementById("<%=fldArchivo.ClientID %>");
            var btnAnadir = document.getElementById('<%=btnAnadir.ClientID %>');
            var btnReprocesar = document.getElementById('<%=btnReprocesar.ClientID %>');
            var tabla = document.getElementById('MainContent_chklTipoPago');
    
            var filas = "";
            if (f_ValidaArchivo()) {
                arregloRutas.push(objFldArchivo.value);
                btnAnadir.value = "Añadiendo..."
                btnAnadir.disabled = true;
                objFldArchivo.readOnly = true;
                tabla.readOnly = true;
                for (var i = 0; i < arregloRutas.length; i++) {
                    filas = filas + "<tr><td style='width:70px;'>" + (i + 1) + "</td>";
                    filas = filas + "<td id='h' style='width:350px;text-align:left;word-break:break-all;'>" + arregloRutas[i] + "</td>";
                    filas = filas + "<td alignt='center'><div style='background:url(../../images/cancel.png);width:16px;height:16px;' onclick='eliminarTemp()'></div></td></tr>";
                }
                var strData = new Object();
                strData.dato = JSON.stringify(arregloRutas);
                strData.checks = JSON.stringify(damecheckSelect());
                $.ajax({
                    type: "post",
                    url: 'wfrmGestionReproceso.aspx/WMAsignarSesion',
                    data: JSON.stringify(strData),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    cache: false,
                    success: function (data) {
                        
                    },
                    error: function (xhr, status, error) {
                        alert('error' + xhr.responseText);
                    }
                });
                $("#tbListaArchivos tbody").html(filas);
                $("#tbListaArchivos").show();
                btnReprocesar.value = "Reprocesar";
                btnReprocesar.disabled = true;
                $("#<%=btnReprocesar.ClientID %>").show();
                return true;
            }
            return false;
        }

        function cargarTablaArchivos() {
            var strData = new Object();
            strData.accion = 1;
            var arregloRutasSesion = "";
            $.ajax({
                type: "post",
                url: 'wfrmGestionReproceso.aspx/WMObtenerSesion',
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify(strData),
                dataType: "json",
                async: false,
                cache: false,
                success: function (data) {
                    arregloRutasSesion = data.d;
                },
                error: function (xhr, status, error) {
                    alert('error' + xhr.responseText);
                    alert(error);
                }
            });
            if (arregloRutasSesion != null) {
                arregloRutas = JSON.parse(arregloRutasSesion);
                var filas = "";
                for (var i = 0; i < arregloRutas.length; i++) {
                    filas = filas + "<tr><td style='width:70px;'>" + (i + 1) + "</td>";
                    filas = filas + "<td id='h' style='width:350px;text-align:left;word-break:break-all;'>" + arregloRutas[i] + "</td>";
                    filas = filas + "<td align='center'><div style='background:url(../../images/cancel.png);width:16px;height:16px;' onclick='f_eliminarTemp(this)'></div></td></tr>";
                }
                $("#tbListaArchivos tbody").html(filas);
                $("#tbListaArchivos").show();
                $("#<%=btnReprocesar.ClientID %>").show();
            }
        }

        function f_ValidaArchivo() {
            var objFldArchivo = document.getElementById("<%=fldArchivo.ClientID %>");
            if (objFldArchivo.value == "") {
                alert("Debe adjuntar un archivo");
                return false;
            }
            var nombreActualFldArchivo = f_validarArchivoDuplicado(objFldArchivo.value.toString());
            var extensionArchivo = nombreActualFldArchivo.split(".");
            if (extensionArchivo[extensionArchivo.length - 1] != 'TXT') {
                alert("Debe de seleccionar un archivo válido.");
                return false;
            } else {
                for (var i = 0; i < arregloRutas.length; i++) {
                    var nombreArreglo = f_validarArchivoDuplicado(arregloRutas[i]);
                    if (nombreArreglo == nombreActualFldArchivo) {
                        alert("No puede adjuntar el mismo documento.");
                        return false;
                    }
                }
                if (ValidaCarga()) {
                    return true;
                } else {
                    return false;        
                }
            }
            return true;
        }

        function f_validarArchivoDuplicado(pFldArchivo) {
            var arrayFldArchivo = pFldArchivo.split("\\");
            var nombreActualFldArchivo = (arrayFldArchivo[arrayFldArchivo.length - 1]).toUpperCase();
            return nombreActualFldArchivo;
        }

        function f_Reprocesar() {
            try {
                var btnReprocesar = document.getElementById('<%=btnReprocesar.ClientID %>');
                btnReprocesar.value = "Procesando..."
                btnReprocesar.disabled = true;
                var cadenaRutas = "";
                for (var i = 0; i < arregloRutas.length; i++) {
                    cadenaRutas = cadenaRutas + arregloRutas[i] + "|";
                }
                    var nombrePagina = '<%= ResolveClientUrl("~/Paginas/Recaudacion/wfrmGestionReproceso.aspx") %>';
                    var metodo = 'ReprocesoArchivos';

                    var strCadenaRutaArchivos = cadenaRutas;
                    var strIdEntidad = document.getElementById('<%=ddlEntidad.ClientID %>').value;
                    var checkTipoPagos = $('.checkTipoPago input:checked');
                    var tiposPago = "";
                    var j = 1;
                    checkTipoPagos.each(function () {
                        tiposPago = tiposPago + $(this).val();
                        if (checkTipoPagos.length > j) {
                            tiposPago = tiposPago + '|';
                        }
                        j++;
                    });
                    $.ajaxSetup({ cache: false });
                    $.get(nombrePagina, { Metodo: metodo, sCadenaRutaArchivos: strCadenaRutaArchivos, sIdEntidad: strIdEntidad, sTipoPago: tiposPago }, function (result) {
                        if (result != '') {
                            var respuesta = result.split('|');
                            alert(respuesta[0]);
                            $('.checkTipoPago input[type="checkbox"]').prop("disabled", false);
                            $('.checkTipoPago input[type="checkbox"]').attr("checked", false);
                            $("#tbListaArchivos").hide();
                            $("#<%=btnReprocesar.ClientID %>").hide();
                            f_limpiarTabla();

                        }
                    });
                    arregloRutas = [];
                    
            } catch (e) {
                alert(e.message);
                arregloRutas = [];
            }
        }


        function disabledCheck() {
            $('.checkTipoPago input[type="checkbox"]').prop("disabled", false);
        }

        function f_eliminarTemp(e) {
            var filaEliminar = $(e).parents('#tbListaArchivos tr');
            var indexTabla = $('#tbListaArchivos tr').index(filaEliminar);
            var strRutaArchivo = arregloRutas[indexTabla - 1];
            arregloRutas.splice(indexTabla - 1, 1);
            var strData = new Object();
            strData.dato = JSON.stringify(arregloRutas);
            strData.checks = JSON.stringify(damecheckSelect());
            $.ajax({
                type: "post",
                url: 'wfrmGestionReproceso.aspx/WMAsignarSesion',
                data: JSON.stringify(strData),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: false,
                cache: false,
                error: function (xhr, status, error) {
                    alert('error' + xhr.responseText);
                }
            });
            var nombrePagina = '<%= ResolveClientUrl("~/Paginas/Recaudacion/wfrmGestionReproceso.aspx") %>';
            var metodo = 'EliminarTemporal';

            $.ajaxSetup({ cache: false });
            $.get(nombrePagina, { Metodo: metodo, sRutaArchivo: strRutaArchivo }, function (result) {
                if (result != '') {
                    $(filaEliminar).remove();
                    if (arregloRutas.length == 0) {
                        var btnReprocesar = document.getElementById('<%=btnReprocesar.ClientID %>');
                        $('.checkTipoPago input[type="checkbox"]').prop("disabled", false);
                        btnReprocesar.disabled = true;
                    }
                }
            });
        }

        function f_limpiarTabla() {
            var objTblArchivo = $('#tbListaArchivos tbody').html("");
            $('#tbListaArchivos').css('display', 'none');
            $('#<%=btnReprocesar.ClientID %>').css('display', 'none');
            var cadenaRutas = "";
            var strData = new Object();
            strData.accion = 2;
            for (var i = 0; i < arregloRutas.length; i++) {
                cadenaRutas = cadenaRutas + arregloRutas[i] + "|";
            }
            if (arregloRutas.length > 0) {
                arregloRutas = [];
            }
            var strRutasArchivos = cadenaRutas;
            $.ajax({
                type: "post",
                url: 'wfrmGestionReproceso.aspx/WMObtenerSesion',
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify(strData),
                dataType: "json",
                async: false,
                cache: false,
                error: function (xhr, status, error) {
                    alert('error' + xhr.responseText);
                    alert(error);
                }
            });
            
            var nombrePagina = '<%= ResolveClientUrl("~/Paginas/Recaudacion/wfrmGestionReproceso.aspx") %>';
            var metodo = 'EliminarTemporal';

            $.ajaxSetup({ cache: false });
            $.get(nombrePagina, { Metodo: metodo, sRutaArchivo: strRutasArchivos }, function (result) {
                if (result != '') {
                }
            });
            return false
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="360000" >
    </asp:ScriptManager>
    <div class="contenedor">
        <div class="panelDatos">
            <div class="separar">
            </div>
            <div class="filados" style="width:790px;">
                <div class="myHeader" style="text-align:center;">PROGRAMACIÓN DE REPROCESO</div>           
                <div class="separar">
                </div>
                <asp:UpdatePanel ID="UpdateCargaDatos" runat="server">
                    <ContentTemplate>
                        <fieldset>
                            <legend>DATOS DEL REPROCESO</legend>
                            <div class="filados">
                                <div class="textoControl estiloTexto">
                                    Entidad :</div>
                                <div class="controlCombo">
                                    <asp:DropDownList ID="ddlEntidad" runat="server" Width="100%" Font-Size="10px" Style="font-family: Arial"
                                        AutoPostBack="true" onchange="javascript:f_limpiarTabla();">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="separar">
                            </div>
                            <div id="divFecha" runat="server" class="filados">
                                <div class="textoControl estiloTexto">
                                    Fecha :</div>
                                <div class="controlFecha" style="width: 115px;">
                                    <asp:TextBox ID="txtFecha" runat="server" Width="100%" Font-Size="10px"></asp:TextBox>
                                </div>
                                <div class="controlImg">
                                    <rjs:PopCalendar ID="PopCalendarFecha" runat="server" Control="txtFecha" Move="True"
                                        Separator="/" Shadow="True" ControlFocusOnError="True" ShowErrorMessage="False"
                                        ToolTip="Seleccionar fecha conciliación" onchange="javascript:OcultarPopupProgress();" />
                                    <asp:MaskedEditExtender ID="MaskedEditExtenderFecha" runat="server" TargetControlID="txtFecha"
                                        Mask="99/99/9999" MaskType="Date" Enabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder=""
                                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder=""
                                        CultureTimePlaceholder="">
                                    </asp:MaskedEditExtender>
                                    <asp:MaskedEditValidator ID="MaskedEditValidatorFecha" runat="server" ControlExtender="MaskedEditExtenderFecha"
                                        ControlToValidate="txtFecha" EmptyValueMessage="Debe ingresar fecha" InvalidValueMessage="Fecha inválida"
                                        Display="None" EnableTheming="False" ErrorMessage="MaskedEditValidatorFecha"
                                        SetFocusOnError="True"></asp:MaskedEditValidator>
                                    <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtenderFecha" runat="server" TargetControlID="MaskedEditValidatorFecha"
                                        Enabled="True">
                                    </asp:ValidatorCalloutExtender>
                                </div>
                            </div>
                            <div class="separar">
                            </div>
                            <div class="filados" style="height: 60px;">
                                <div class="textoControl estiloTexto">
                                    Tipo Pago :</div>
                                <div class="controlCombo">
                             
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                           <asp:CheckBoxList ID="chklTipoPago" runat="server" RepeatColumns="3" Font-Names="Arial"
                                        Font-Size="10px" TextAlign="Right" Width="700px" CssClass="checkTipoPago">
                                    </asp:CheckBoxList>
                                    </ContentTemplate>
                                    </asp:UpdatePanel>
                             


                                </div>
                            </div>
                            <div class="separar">
                            </div>

                            <br />

                            <div id="divArchivo" runat="server" class="filados" style="width:100%;height:100%;">
                                <table style="width:100%;">
                                    <tr>
                                        <td class="textoControl estiloTexto"> Archivo :</td>
                                        <td class="controlLbl" style="width: 470px;">
                                            <input id="fldArchivo" style="width: 100%; height: 22px" type="file" size="52" runat="server" />
                                        </td>
                                        <td>
                                            <asp:Button ID="btnAnadir" class="Boton" type="button" 
                                                style="width:100px; height:23px;" OnClientClick="if (!f_AnadirArchivoLista()) {return false};" 
                                                UseSubmitBehavior="False" runat="server" Text="Añadir"/>
                                        </td>
                                        <td></td>
                                    </tr>
                                    <tr><td colspan="4">&nbsp;</td></tr>
                                    <tr>
                                        <td colspan="4">
                                            <table id="tbListaArchivos" align="center" style="display:none;width:90%;" cellpadding="1" cellspacing="1">
                                                <thead style="background-color:#B8DBFE; color:#003399; font-family: Verdana; font-size:7.5pt; border-width:1px; border-color:#95b7f3;
                                                        border-style:solid;">
                                                    <tr>
                                                        <th width="70px">Orden</th>
                                                        <th width="350px">Archivo</th>
                                                        <th width="20px">Acción</th>
                                                    </tr>
                                                </thead>
                                                <tbody style="text-align:center;font-size:x-small;font-family:Arial;color:#4A3C8C;">
                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr><td colspan="4">&nbsp;</td></tr>
                                    <tr>
                                        <td colspan="4" style="text-align:right;">
                                            <input ID="btnReprocesar" runat="server" class="Boton" type="button" style="width:110px; height:23px; display:none;" value="Reprocesar" 
                                                onclick="f_Reprocesar();" />
                                        </td>
                                    </tr>
                                    <tr><td colspan="4">&nbsp;</td></tr>
                                </table>
                            </div>
                            <div class="separar">
                            </div>
                            <div class="panelBotones" style="display:none;" runat="server" id="panelBotones">
                                <div class="filados">
                                    <div style="float: right;">
                                        <div class="controlBtn" style="width: 110px;margin-right:23px;">
                                            <asp:Button ID="btnReprocesarSICAR" runat="server" Text="Reprocesar" Width="100%" Height="23px"
                                            class="Boton" OnClientClick="if (!ValidaCarga()) {return false};" UseSubmitBehavior="False" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                        </fieldset>
                        <div class="separar">
                        </div>
                        <div class="separar">
                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnReprocesar" />
                        <asp:PostBackTrigger ControlID="btnReprocesarSICAR" />
                        <asp:PostBackTrigger ControlID="btnAnadir" />
                       <%-- <asp:AsyncPostBackTrigger ControlID="btnAnadir" EventName="click"/>--%>
                        
                    </Triggers>
                </asp:UpdatePanel>
            </div>
            <!--  fin div panel datos  -->
        </div>
        <br />
        <br />
    </div>
    <!-- SALIDA DEL POPUP PROCESANDO PARA TODOS LOS TABS -->
</asp:Content>
