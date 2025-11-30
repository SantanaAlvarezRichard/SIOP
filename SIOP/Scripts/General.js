//function abriVentana(pagina) {
//    var opciones = '';
//    opciones = "status=yes,resizable=no,toolbar=no,top=0,left=0,width=995,height=705";
//    ventanaSipo = window.open(pagina, "SIOP", opciones);
//    ventanaSipo.focus();
//}

function ToUpper() {
    window.event.keyCode = String.fromCharCode(window.event.keyCode).toUpperCase().charCodeAt();
}

function ToUpper_Pegar(campo) {
    return NumerosYLetras_Pegar(campo, true);
}

function NumerosYLetras_Pegar(campo, espacio) {    
    var textoCopiado = window.clipboardData.getData("Text").toUpperCase();    
    window.clipboardData.setData("Text", textoCopiado);
    return true;
}

function abriVentana(pagina) {
    var opciones = '';
    opciones = "status=yes,resizable=yes,toolbar=no,top=0,left=0,width=100%,height=100%";
    ventanaSipo = window.open(pagina, "SIOP", opciones);
    ventanaSipo.resizeTo(screen.width, screen.height)
    ventanaSipo.focus();
}

function abrirVentana(url, opciones, w, h, nombre, focus) {
    var v;
    if (w == '') w = 0;
    if (h == '') h = 0;
    var leftScreen = (screen.width - w) / 2;
    var topScreen = (screen.height - h) / 2;

    if (opciones == '')
        opciones = 'directories=no,menubar=no,scrollbars=yes,status=yes,resizable=no,width=' + w + ',height=' + h + ',left=' + leftScreen + ',top=' + topScreen;

    if (focus == true) {
        v = window.open(url, nombre, opciones);
        v.focus();
    } else {
        window.open(url, nombre, opciones);
    }
}

function cerrarVentana() {
    var nav = null;
    if (typeof document.body.style.maxHeight != "undefined") {
        // IE 7, mozilla, safari, opera 9  
        var ventana = window.open('', '_parent', '');
    ventana.close();
    } else {
        // IE6, older browsers  
        //        var ventana = window.self;
        //        ventana.opener = null; //window.self;
        //        ventana.opener.close();
    }
}

function inicio(pagina) {
    abriVentana(pagina);
    cerrarVentana();
}//document.onkeydown = function () {
//    if (window.event && (window.event.keyCode == 122)) { window.event.keyCode = 505; }
//    if (window.event.keyCode == 505) { return false; }
//    var controlPressed = 0;
//    controlPressed = event.ctrlKey;
//    if (controlPressed) {
//        if (window.event.keyCode == 65 || window.event.keyCode == 76 || window.event.keyCode == 85) {
//            return false;
//        }
//    }
//}
var controlprecionado = 0;
var altprecionado = 0;
function desactivarCrlAlt(teclaactual) {
    //alert(teclaactual);
    var desactivar = false;
    //Ctrl + 
    if (controlprecionado == 17) {
        if (teclaactual == 78 || teclaactual == 85) {
            //alert("Ctrl+N y Ctrl+U deshabilitado");
            desactivar = true;
        }
        if (teclaactual == 82) {
            //alert("Ctrl+R deshabilitado");
            desactivar = true;
        }
        if (teclaactual == 116) {
            //alert("Ctrl+F5 deshabilitado");
            desactivar = true;
        }
        if (teclaactual == 114) {
            //alert("Ctrl+F3 deshabilitado");
            desactivar = true;
        }
    }
    //Alt +
    if (altprecionado == 18) {
        if (teclaactual == 37) {
            //alert("Alt+ [<-] deshabilitado");
            desactivar = true;
        }
        if (teclaactual == 39) {
            //alert("Alt+ [->] deshabilitado");
            desactivar = true;
        }
    }
    if (teclaactual == 17) controlprecionado = teclaactual;
    if (teclaactual == 18) altprecionado = teclaactual;
    return desactivar;
}

document.onkeyup = function () {
    if (window.event && window.event.keyCode == 17) {
        controlprecionado = 0;
    }
    if (window.event && window.event.keyCode == 18) {
        altprecionado = 0;
    }
}

document.onkeydown = function () {
    //116->f5
    //122->f11
    //117->f6
    //114->f3
    //alert(window.event.keyCode);
    if (window.event &&
         desactivarCrlAlt(window.event.keyCode)) {
        return false;
    }
    if (window.event &&
      (window.event.keyCode == 122 ||
       window.event.keyCode == 116 ||
       window.event.keyCode == 114 ||
       window.event.keyCode == 117)) {
        //alert("lo siento!, no hay f5, f3, f6 ni f11 :P");
        window.event.keyCode = 505;
    }
    if (window.event.keyCode == 505) {
        return false;
    }
    if (window.event && (window.event.keyCode == 8)) {
        valor = document.activeElement.value;
        if (valor == undefined) {
            //Evita Back en página.
            //alert("lo siento!, no hay back :P");
            return false;
        }
        else {
            if (document.activeElement.getAttribute('type')
          == 'select-one')
            { return false; } //Evita Back en select.
            if (document.activeElement.getAttribute('type')
          == 'button')
            { return false; } //Evita Back en button.
            if (document.activeElement.getAttribute('type')
          == 'radio')
            { return false; } //Evita Back en radio.
            if (document.activeElement.getAttribute('type')
          == 'checkbox')
            { return false; } //Evita Back en checkbox.
            if (document.activeElement.getAttribute('type')
          == 'file')
            { return false; } //Evita Back en file.
            if (document.activeElement.getAttribute('type')
          == 'reset')
            { return false; } //Evita Back en reset.
            if (document.activeElement.getAttribute('type')
          == 'submit')
            { return false; } //Evita Back en submit.
            else //Text, textarea o password
            {
                if (document.activeElement.value.length == 0) {
                    //No realiza el backspace(largo igual a 0).
                    return false;
                }
                else {
                    //Realiza el backspace.
                    document.activeElement.value.keyCode = 8;
                }
            }
        }
    }
}