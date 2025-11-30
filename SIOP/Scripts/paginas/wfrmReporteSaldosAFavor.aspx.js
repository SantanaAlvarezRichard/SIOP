
$(document).ready(function () {
    /**** INICIALIZACIONES ***/
    fn_StylePager();

    //Evento que cierra el Popup del ModalPopupExtender desde el JavaScript
    $('#PopupHeader .TitlebarRight, #btnCancelarConsulta').click(function () {
        HideModalPopup2();
    });

});


/***** FUNCIONES ***/

/*************************************************************************************
Descripcion : Permite hacer un redimensionamiento de la secciòn de paginaciòn de la tabla
              del fomrulario.
Autor		: Gary Velásquez
Fecha/hora	: 20/12/2014
Empresa		: COSAPI SOFT S.A.
*************************************************************************************/
function fn_StylePager() {
    var divPager = document.getElementById('MainContent_PagerGridErrores_pnlPagBody');
    if (typeof divPager === "undefined" || divPager===null) {

    } else {
        var divPagerTable = divPager.parentNode.parentNode.parentNode.parentNode;
        divPagerTable.style.width = '100%';
    }
}

/*************************************************************************************
Descripcion : Permite llamar al Web Method WMEliminarConsulta, encargado del borrado 
              lògico de las consultas.
del fomrulario.
Autor		: Gary Velásquez
Fecha/hora	: 20/12/2014
Empresa		: COSAPI SOFT S.A.
*************************************************************************************/
function onOk() {
    var pParams = new Object();
    pParams.pIdConsulta = parseInt($('.lblShowID').text()) ;

    fn_EjecutarOperacion('wfrmReporteSaldosAFavor.aspx/WMEliminarConsulta', pParams,
                function (result) {
                    //console.log("result 0", result);
                    if (result.d) {
                        opcioagp = true;
                        window.location.href = window.location;
                    }

                });
}


/*************************************************************************************
Descripcion : Funciones que controlan el Popup de ModalPopupExtender desde el Javascript.
Autor		: Gary Velásquez
Fecha/hora	: 20/12/2014
Empresa		: COSAPI SOFT S.A.
*************************************************************************************/
function onShowPopup(e) {
    var padre = $(e).parent();
    var idCosulta = $(padre).find('input[type=hidden]').val();
    $('.lblShowID').text(idCosulta);
    ShowModalPopup()
}

function onShowPopup2(e) {
    $find("mpe2").show();
    return false;
}

function HideModalPopup2() {
    $find("mpe2").hide();
    return false;
}


function ShowModalPopup() {
    $find("mpe").show();
    return false;
}
function HideModalPopup() {
    $find("mpe").hide();
    return false;
}


/*************************************************************************************
Descripcion : Envìa peticiones Ajax a los web Method del Servidor.
Autor		: Gary Velásquez
Fecha/hora	: 20/12/2014
Empresa		: COSAPI SOFT S.A.
*************************************************************************************/
function fn_EjecutarOperacion(pRuta, pParametros, pFuncionOK) {
    //console.log("pFuncionOK", pFuncionOK);
    $.ajax({
        type: "post",
        url: pRuta,
        data: JSON.stringify(pParametros),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: false,
        cache: false,
        success: function (result) {
            //console.log("resulñt 2", result);
            if (pFuncionOK) {
                pFuncionOK(result);
                //console.log("resulñt 3", result);
            }
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            var ex = '';
            var error = '';
            var stack = '';
            var url = location.href;

            if (XMLHttpRequest.responseText.indexOf('html') != -1) {
                ex = $(XMLHttpRequest.responseText);
                error = ex.find('h2').find('i').html().replace('<br>', ' ').replace('<BR>', ' ');
                stack = $(ex.find('table')[1]).find('pre').html();
            }
            else {
                ex = $.parseJSON(XMLHttpRequest.responseText);
                if (ex) {
                    error = ex.Message;
                    stack = ex.StackTrace;
                }
            }
        }
    });   
};


/*************************************************************************************
Descripcion : Permite validar un rango de 7 días de diferencia.
Se hace uso del plugin moment.js
Autor		: Gary Velásquez
Fecha/hora	: 07/01/2015
Empresa		: COSAPI SOFT S.A.
*************************************************************************************/
function fc_ValidaRango7diasFecha(ran1, ran2) {
   
    var bRespuesta = false;
    var rangoFinalForChange = moment(ran1, "DD/MM/YYYY");
    var rangoFinal = moment(ran1, "DD/MM/YYYY");
    var vRangoInicial = ran2;
    var rangoInicial = moment(vRangoInicial, "DD/MM/YYYY");

    var tempRangoInicial = rangoFinalForChange.subtract(7, 'days');

    if (rangoInicial > rangoFinal) {
        bRespuesta = false;
    } else {
        if (rangoInicial >= tempRangoInicial) {
            bRespuesta = true;
        } else {
            bRespuesta = false;
        }
    }

    
    return bRespuesta;   
}

/*************************************************************************************
Descripcion : Permite validar caracteres no validos en una fecha.
Muestra un mensaje de error en caso de que los 
caracteres sean no validos.
Autor		: Gary Velásquez
Fecha/hora	: 07/01/2015
Empresa		: COSAPI SOFT S.A.
*************************************************************************************/
function fc_ValidaFechaOnblur(strIdObj) {

    var Obj = document.getElementById(strIdObj);
    var error = false;
    var formatoIdioma = "dd/MM/yyyy";

    var today = new Date();
    var strDia, strMes, strAnho, dActual, dFec;
    var strFechaActual;

    if (navigator.appName == "Netscape") {
        strAnho = "" + ((today.getYear()) - 0 + 1900);
    } else if (navigator.appName == "Microsoft Internet Explorer") {
        strAnho = today.getYear();
    }
    strMes = (today.getMonth() + 1);
    if (parseInt(strMes) <= 9) { strMes = '0' + strMes; }
    strDia = today.getDate();
    if (parseInt(strDia) <= 9) { strDia = '0' + strDia; }
    strFechaActual = strDia + "/" + strMes + "/" + strAnho;
   
    if (Obj.value != "") {
        if (Obj.value.length == 8) {
            var _anio = Obj.value.substring(6, 8)
            Obj.value = Obj.value.substring(0, 6) + '20' + _anio
        }
        if (!isFecha(Obj.value, formatoIdioma)) error = true;
        else {
            strAnho = Obj.value.split("/")[2];

            if (strAnho < '1900') error = true;
        }
        if (error) {

            Obj.value = strFechaActual;
            alert('Debe ingresar una fecha valida.');
            Obj.focus();
        }
    }
    else {

        Obj.value = strFechaActual;


    }
}


/*************************************************************************************
Descripcion : Permite validar que los caracteres ingresados sean fechas.
Adicionalmente rellena las fechas con slash.
Autor		: Gary Velásquez
Fecha/hora	: 07/01/2015
Empresa		: COSAPI SOFT S.A.
*************************************************************************************/
function fc_Slash(ObjId, separador) {
    var obj
    fc_PermiteNumeros();
    obj = document.getElementById(ObjId);
    if ((obj.value.length == 2) || (obj.value.length == 5)) { obj.value = obj.value + separador; }
    if (obj.value.length = obj.maxlength - 1) { return; }
}


/*************************************************************************************
Descripcion : Permite validar que los caracteres ingresados sean numericos
Autor		: Gary Velásquez
Fecha/hora	: 07/01/2015
Empresa		: COSAPI SOFT S.A.
*************************************************************************************/
function fc_PermiteNumeros() {
    if ((window.event.keyCode < 48) || (window.event.keyCode > 57)) {
        window.event.returnValue = 0;
    }
}


/*************************************************************************************
Descripcion : Permite validar si la cadena recibida en val es una fecha con el formato format.
Autor		: Gary Velásquez
Fecha/hora	: 07/01/2015
Empresa		: COSAPI SOFT S.A.
*************************************************************************************/
function isFecha(val, format) {
    var date = getDateFromFormat(val, format);
    if (date == 0) { return false; }
    return true;
}

// ------------------------------------------------------------------
// getDateFromFormat( date_string , format_string )
//
// This function takes a date string and a format string. It matches
// If the date string matches the format string, it returns the 
// getTime() of the date. If it does not match, it returns 0.
// ------------------------------------------------------------------
function getDateFromFormat(val, format) {
    val = val + "";
    format = format + "";
    var i_val = 0;
    var i_format = 0;
    var c = "";
    var token = "";
    var token2 = "";
    var x, y;
    var now = new Date();
    var year = now.getYear();
    var month = now.getMonth() + 1;
    var date = now.getDate();
    var hh = now.getHours();
    var mm = now.getMinutes();
    var ss = now.getSeconds();
    var ampm = "";

    while (i_format < format.length) {

        // Get next token from format string
        c = format.charAt(i_format);
        token = "";
        while ((format.charAt(i_format) == c) && (i_format < format.length)) {
            token += format.charAt(i_format++);
        }

        // Extract contents of value based on format token
        if (token == "yyyy" || token == "yy" || token == "y") {
            if (token == "yyyy") { x = 4; y = 4; }
            if (token == "yy") { x = 2; y = 2; }
            if (token == "y") { x = 2; y = 4; }
            year = _getInt(val, i_val, x, y);
            if (year == null) { return 0; }
            i_val += year.length;
            if (year.length == 2) {
                if (year > 70) { year = 1900 + (year - 0); }
                else { year = 2000 + (year - 0); }
            }
        }
        else if (token == "MMM") {
            month = 0;
            for (var i = 0; i < MONTH_NAMES.length; i++) {
                var month_name = MONTH_NAMES[i];
                if (val.substring(i_val, i_val + month_name.length).toLowerCase() == month_name.toLowerCase()) {
                    month = i + 1;
                    if (month > 12) { month -= 12; }
                    i_val += month_name.length;
                    break;
                }
            }
            if ((month < 1) || (month > 12)) { return 0; }
        }
        else if (token == "MM" || token == "M") {

            month = _getInt(val, i_val, token.length, 2);

            if (month == null || (month < 1) || (month > 12)) { return 0; }
            i_val += month.length;
        }
        else if (token == "dd" || token == "d") {
            date = _getInt(val, i_val, token.length, 2);
            if (date == null || (date < 1) || (date > 31)) { return 0; }
            i_val += date.length;
        }
        else if (token == "hh" || token == "h") {
            hh = _getInt(val, i_val, token.length, 2);
            if (hh == null || (hh < 1) || (hh > 12)) { return 0; }
            i_val += hh.length;
        }
        else if (token == "HH" || token == "H") {
            hh = _getInt(val, i_val, token.length, 2);
            if (hh == null || (hh < 0) || (hh > 23)) { return 0; }
            i_val += hh.length;
        }
        else if (token == "KK" || token == "K") {
            hh = _getInt(val, i_val, token.length, 2);
            if (hh == null || (hh < 0) || (hh > 11)) { return 0; }
            i_val += hh.length;
        }
        else if (token == "kk" || token == "k") {
            hh = _getInt(val, i_val, token.length, 2);
            if (hh == null || (hh < 1) || (hh > 24)) { return 0; }
            i_val += hh.length; hh--;
        }
        else if (token == "mm" || token == "m") {
            mm = _getInt(val, i_val, token.length, 2);
            if (mm == null || (mm < 0) || (mm > 59)) { return 0; }
            i_val += mm.length;
        }
        else if (token == "ss" || token == "s") {
            ss = _getInt(val, i_val, token.length, 2);
            if (ss == null || (ss < 0) || (ss > 59)) { return 0; }
            i_val += ss.length;
        }
        else if (token == "a") {
            if (val.substring(i_val, i_val + 2).toLowerCase() == "am") { ampm = "AM"; }
            else if (val.substring(i_val, i_val + 2).toLowerCase() == "pm") { ampm = "PM"; }
            else { return 0; }
            i_val += 2;
        }
        else {
            if (val.substring(i_val, i_val + token.length) != token) { return 0; }
            else { i_val += token.length; }
        }
    }
    // If there are any trailing characters left in the value, it doesn't match
    if (i_val != val.length) { return 0; }
    // Is date valid for month?
    if (month == 2) {
        // Check for leap year
        if (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0)) { // leap year
            if (date > 29) { return false; }
        }
        else { if (date > 28) { return false; } }
    }
    if ((month == 4) || (month == 6) || (month == 9) || (month == 11)) {
        if (date > 30) { return false; }
    }
    // Correct hours value
    if (hh < 12 && ampm == "PM") { hh += 12; }
    else if (hh > 11 && ampm == "AM") { hh -= 12; }
    var newdate = new Date(year, month - 1, date, hh, mm, ss);
    return newdate.getTime();
}

/*************************************************************************************
Descripcion : Permite validar caracteres no validos en un Timer.
Muestra un mensaje de error en caso de que los 
caracteres sean no validos.
Autor		: Gary Velásquez
Fecha/hora	: 06/01/2015
Empresa		: COSAPI SOFT S.A.
*************************************************************************************/
function fc_ValidaHoraOnblur(strIdObj) {

    var Obj = document.getElementById(strIdObj);

    var error = false;
    var strHoraActual;

    var t = new Date();

    strHoraActual = formatAMPM(t);

    if (Obj.value != "") {
        if (!validatetime(Obj.value))
            error = true;

        if (error) {
            Obj.value = strHoraActual;
            alert("Debe ingresar una Hora valida");
            Obj.focus();
        }
    }
    else {
        Obj.value = strHoraActual;
    }
}

function formatAMPM(date) {
    var hours = date.getHours();
    var minutes = date.getMinutes();
    var ampm = hours >= 12 ? 'PM' : 'AM';
    hours = hours % 12;
    hours = hours ? (hours < 10 ? '0' + hours : hours) : 12; // the hour '0' should be '12'
    minutes = minutes < 10 ? '0' + minutes : minutes;
    var strTime = hours + ':' + minutes + ' ' + ampm;
    return strTime;
}

/*************************************************************************************
Descripcion : Permite validar un campo de fecha ha sido ingresado correctamente.
Muestra un mensaje de error en caso de que los 
caracteres sean no validos.
Autor		: Gary Velásquez
Fecha/hora	: 06/01/2015
Empresa		: COSAPI SOFT S.A.
*************************************************************************************/
function validatetime(strval) {
    var strval1;

    //minimum lenght is 6. example 1:2 AM
    if (strval.length < 6) {
        //Time format should be HH:MM AM/PM.
        return false;
    }

    //Maximum length is 8. example 10:45 AM
    if (strval.lenght > 8) {
        //Time format should be HH:MM AM/PM.
        return false;
    }

    //Removing all space
    strval = trimAllSpace(strval);

    //Checking AM/PM
    if (strval.charAt(strval.length - 1) != "M" && strval.charAt(
      strval.length - 1) != "m") {
        //Time shoule be end with AM or PM.
        return false;

    }
    else if (strval.charAt(strval.length - 2) != 'A' && strval.charAt(
      strval.length - 2) != 'a' && strval.charAt(
      strval.length - 2) != 'p' && strval.charAt(strval.length - 2) != 'P') {
        //Time shoule be end with AM or PM.
        return false;

    }

    //Give one space before AM/PM

    strval1 = strval.substring(0, strval.length - 2);
    strval1 = strval1 + ' ' + strval.substring(strval.length - 2, strval.length)

    strval = strval1;

    var pos1 = strval.indexOf(':');

    if (pos1 < 0) {
        //A color(:) is missing between hour and minute.
        return false;
    }
    else if (pos1 > 2 || pos1 < 1) {
        //Time format should be HH:MM AM/PM.
        return false;
    }

    //Checking hours
    var horval = trimString(strval.substring(0, pos1));

    if (horval == -100) {
        //Hour should contain only integer value (0-11).
        return false;
    }

    if (horval > 12) {
        // Hour can not be greater that 12.
        return false;
    }
    else if (horval < 0) {
        //Hour can not be hours less than 0.
        return false;
    }
    //Completes checking hours.

    //Checking minutes.
    var minval = trimString(strval.substring(pos1 + 1, pos1 + 3));

    if (minval == -100) {
        //Minute should have only integer value (0-59).
        return false;
    }

    if (minval > 59) {
        //alert("Invalid time. Minute can not be more than 59.");
        return false;
    }
    else if (minval < 0) {
        //alert("Invalid time. Minute can not be less than 0.");
        return false;
    }

    //Checking minutes completed.

    //Checking one space after the mintues 
    minpos = pos1 + minval.length + 1;
    if (strval.charAt(minpos) != ' ') {
        //alert("Invalid time. Space missing after minute. Time should have HH:MM AM/PM format.");
        return false;
    }

    return true;
}

function trimAllSpace(str) {
    var str1 = '';
    var i = 0;
    while (i != str.length) {
        if (str.charAt(i) != ' ')
            str1 = str1 + str.charAt(i); i++;
    }
    return str1;
}

function trimString(str) {
    var str1 = '';
    var i = 0;
    while (i != str.length) {
        if (str.charAt(i) != ' ') str1 = str1 + str.charAt(i); i++;
    }
    var retval = IsNumeric(str1);
    if (retval == false)
        return -100;
    else
        return str1;
}

function IsNumeric(strString) {
    var strValidChars = "0123456789";
    var strChar;
    var blnResult = true;
    //Valida caracteres listado en la parte de abajo.
    if (strString.length == 0)
        return false;
    for (i = 0; i < strString.length && blnResult == true; i++) {
        strChar = strString.charAt(i);
        if (strValidChars.indexOf(strChar) == -1) {
            blnResult = false;
        }
    }
    return blnResult;
}

// ------------------------------------------------------------------
// Utilitario functions para parseo en getDateFromFormat()
// ------------------------------------------------------------------
function _isInteger(val) {
    var digits = "1234567890";
    for (var i = 0; i < val.length; i++) {
        if (digits.indexOf(val.charAt(i)) == -1) { return false; }
    }
    return true;
}
function _getInt(str, i, minlength, maxlength) {
    for (var x = maxlength; x >= minlength; x--) {
        var token = str.substring(i, i + x);
        if (token.length < minlength) { return null; }
        if (_isInteger(token)) { return token; }
    }
    return null;
}