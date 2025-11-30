$(document).ready(function () {
    initializeObject();
    initializeEvent();
});


function initializeEvent() {

    $('#btnLimpiar').click(function () {
        initializeObject();
        $('#btnBuscar').attr('disabled', false);
        $('#txtDato').focus();
    });

    $('#btnBuscar').click(function () {

        var pTipo = $('#cboBuscar').val();
        var pValor = $('#txtDato').val();

        if (pTipo == '') {
            alert('Debe seleccionar un valor');
            $('#cboBuscar').focus();
            return;
        } else if (pValor == '') {
            alert("Debes digitar el " + $("#cboBuscar option:selected").text());
            $('#txtDato').focus();
            return;
        }

        if (pTipo == 1 || pTipo == 2) {
            //Abril Modal
            AbrirFinanciamiento(pTipo, pValor);
        }
        else {
            //Buscar Directo
            Buscar(pValor);
        }

    });

    $('#btnAnular').click(function () {

        if (confirm(MSG_CONF_ANULACION) == true) {

            var params = $('form').serialize();
            var url = '../../Controller/Financiamiento.ashx';
            var contentType = "application/x-www-form-urlencoded; charset=UTF-8";
            var dataType = "text";
            params += '&proceso=3';

            $.ajax({
                type: 'POST',
                dataType: dataType,
                contentType: contentType,
                url: url,
                data: params,
                success: function (response) {

                    if (response != null && response != undefined) {

                        response = $.trim(response);
                        var jsonDatos = $.parseJSON(response);
                        var tipo = $.trim(jsonDatos.xxtipo);
                        var mensaje = $.trim(jsonDatos.mensaje);

                        if (tipo == "C") {
                            var oRpta = mensaje.split('-');
                            alert(oRpta[0]);
                            $('#txtNroAnulacion').val(oRpta[1]);
                            $('#btnAnular').attr('disabled', 'disabled');


                        }
                        else if (tipo == "I") {
                            alert(mensaje);
                        }
                        else if (tipo == "E")
                            alert(jsonDatos.mensaje);

                    }

                },
                error: function (XmlHttpError, Error, Description) {
                    alert(XmlHttpError.responseText);
                },
                async: true
            });

        }

    });

}

function AbrirFinanciamiento(pTipo, pValor) {
    var url;
    var w = 620;
    var h = 260;
    url = 'wfrmBuscarFinanciamiento.aspx?';
    url += 'w=' + w + '&h=' + h;
    url += '&pTipo=' + pTipo + '&pValor=' + pValor;
    abrirVentana(url, "status=yes,scrollbars=yes,resizable=yes,toolbar=no,top=0,left=0", w, h, 'wfrmBuscarFinanciamiento', true);
}

function initializeObject() {
    cargarCombo();
    $('#txtComentarios').val('');
    $('#btnAnular').attr('disabled', 'disabled');
    $('#btnLimpiar').attr('disabled', 'disabled');
    $('#txtNroAnulacion').attr('disabled', 'disabled');
    $('#hdidFinanciamiento').val('');
    $('#hdCustomerId').val('');
    $('#hdEstado').val('');

    $('#lblCliente').html('');
    $('#lblDNI').html('');
    $('#lblFecRegistro').html('');
    $('#lblTotCuotas').html('');
    $('#lblFecEmision').html('');
    $('#lblImporteCuota').html('');
    $('#lblImporteFinan').html('');
    $('#lblNroCuota').html('');
    $('#lblImporteCuotaInicial').html('');
    $('#lblCodEmpleado').html('');
    $('#txtNroAnulacion').val('');
    $('#txtDato').val('');
}

function cargarCombo() {
    var oLista = ['Customer ID', 'DNI Cliente', 'Cod. Financiamiento'];
    var cadena = '';
    $('#cboBuscar').html('');
    for (var i = 1; i <= oLista.length; i++) {
        cadena += '<option value="' + i + '">' + oLista[i - 1] + '</option>'
    }
    $('#cboBuscar').append(cadena);
}

function solonumeros(e) {
    tecla_codigo = (document.all) ? e.keyCode : e.which;
    if (tecla_codigo == 8 || tecla_codigo == 9) { return true };
    /*para negativos patron =/[0-9\-]/;*/

    patron = /[0-9]/;
    tecla_valor = String.fromCharCode(tecla_codigo);
    return patron.test(tecla_valor);
}

function Buscar(pidFinanciamiento) {

    var params = $('form').serialize();
    var url = '../../Controller/Financiamiento.ashx';
    var contentType = "application/x-www-form-urlencoded; charset=UTF-8";
    var dataType = "text";
    params += '&proceso=2';
    params += '&pidFinanciamiento=' + pidFinanciamiento;

    $.ajax({
        type: 'POST',
        dataType: dataType,
        contentType: contentType,
        url: url,
        data: params,
        success: function (response) {

            if (response != null && response != undefined) {

                response = $.trim(response);
                var jsonDatos = $.parseJSON(response);
                var tipo = $.trim(jsonDatos.xxtipo);
                var mensaje = $.trim(jsonDatos.mensaje);

                if (tipo == "C") {
                    var data = jQuery.parseJSON(mensaje);

                    if (data != null) {

                        $('#hdidFinanciamiento').val(pidFinanciamiento);
                        $('#hdCustomerId').val(data.SIOPTV_CODI_CLI);
                        $('#hdEstado').val(data.SIOPTV_ESTA_FIN);

                        $('#lblCliente').html(data.SIOPTV_CLIENTE);
                        $('#lblDNI').html(data.SIOPTV_NUME_DOC);
                        $('#lblFecRegistro').html(data.SIOPTD_FECH_REG);
                        $('#lblTotCuotas').html(data.TOTAL_CUOTAS);

                        $('#lblFecEmision').html(data.FECHA_EMISION);
                        $('#lblImporteCuota').html(data.IMPORTE_CUOTA);
                        $('#lblImporteFinan').html(data.IMPORTE_FINANCIADO);
                        $('#lblNroCuota').html(data.NRO_CUOTADESBLOQUEO);
                        $('#lblImporteCuotaInicial').html(data.IMPORTE_CUOTAINICIAL);
                        $('#lblCodEmpleado').html(data.COD_EMPLEADO);

                        $('#txtNroAnulacion').val(data.CANT_ANULACIONES);
                        $('#txtComentarios').val(data.SIOPTV_COMENTARIO_ANUL);

                        if (data.SIOPTV_ESTA_FIN != 'ANULADO') {
                            $('#btnAnular').attr('disabled', false);
                            $('#btnLimpiar').attr('disabled', false);
                            $('#btnBuscar').attr('disabled', 'disabled');
                        }
                        else {
                            $('#btnAnular').attr('disabled', 'disabled');
                            $('#btnLimpiar').attr('disabled', false);
                        }
                    }
                }
                else if (tipo == "I") {
                    alert(mensaje);
                }
                else if (tipo == "E")
                //f_showError(jsonDatos.mensaje);
                    alert(jsonDatos.mensaje);

            }
        },
        error: function (XmlHttpError, Error, Description) {
            alert(XmlHttpError.responseText);
        },
        async: true
    });

}