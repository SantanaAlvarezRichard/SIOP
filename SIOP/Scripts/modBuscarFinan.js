$(document).ready(function () {
    initializeEvent();
    initializeObject();
});

function initializeEvent() {
    $('#btnAceptar').click(function () {

        if (!$("input:radio[name=rdbselect]").is(':checked')) {
            alert('Debe de seleccionar un financiamiento');
            return;
        }

        var idFinanciamiento = $('input:radio[name=rdbselect]:checked').val();

        window.opener.Buscar(idFinanciamiento);
        window.close();
    });
    $('#btnCancelar').click(function () {
        window.close(); 
    });
}

function initializeObject() {
    Listar();
}

function Listar() {

    var params = $('form').serialize();
    var url = '../../Controller/Financiamiento.ashx';
    var contentType = "application/x-www-form-urlencoded; charset=UTF-8";
    var dataType = "text";
    params += '&proceso=1';
    params += '&pTipo=' + gup('pTipo');
    params += '&pValor=' + gup('pValor');

    $('#tblFinanciamiento tbody tr').next().remove();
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

                        var cadena = '';
                        for (var i = 0; i < data.length; i++) {
                            var objData = data[i];

                            cadena = cadena + '<tr style="color: rgb(74, 60, 140); font-family: Arial; font-size: 11px; background-color: white;">' +
                                            '<td>' + fnRadio(objData.SIOPTN_FINAN_ID) + '</td>' +
                                            '<td>' + objData.SIOPTV_NUME_DOC + '</td>' +
                                            '<td>' + objData.SIOPTV_CODI_CLI + '</td>' +
                                            '<td>' + objData.SIOPTN_FINAN_ID + '</td>' +
                                            '<td>' + objData.SIOPTD_FECH_REG + '</td>' +
                                            '<td>' + objData.SIOPTV_ESTA_FIN + '</td>' +
                                          '</tr>';
                        }
                        $("#tblFinanciamiento tbody").append(cadena);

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

function fnRadio(pid) {
    var input = '<input style="cursor:pointer;" class="mychecked" name="rdbselect" id="rdbselect" type="radio" value="' + pid + '"/>'
    return input;
}

function gup(name) {
    name = name.replace(/[\[]/, "\\\[").replace(/[\]]/, "\\\]");
    var regexS = "[\\?&]" + name + "=([^&#]*)";
    var regex = new RegExp(regexS);
    var results = regex.exec(window.location.href);
    if (results == null)
        return "";
    else
        return results[1];
}