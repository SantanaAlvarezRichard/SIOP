/*************************************************************************************
Descripcion : Funciones y Metodos Para el Frm Carga Masiva Ingreso y Extorno
Autor		: Adeir Modragon
Fecha/hora	: 27/02/2020
Empresa		: SAPIA
*************************************************************************************/
//---------------------------------------------------------------------------------------
//---------------------------------------------------------------------------------------
$(document).ready(function () {
    // Instrucciones al TERMINO DE LA CARGA DE LA PAGINA
    //----------------CARGA MASIVA--------------------------
    //------------------------------------------------------
    Open_Modal_Loading();
    GrvOcultarColumnas();
    var iTamanoInicialPage = $('#ddlTamanoPagina').find('option:selected').val();
    GrvOcultarFilas_TamanoPagina(iTamanoInicialPage);
    GrvPaginacion_CargaMasiva(iTamanoInicialPage);
    //---Seleccionar Todo (chkAll) 
    $('#chkSelectorTodo').change(function () {
        if ($(this).is(":checked")) {

            $("#gvCargaIngreAnul input[id*='chkSelector']:checkbox").attr('checked', true);


        } else {
            $("#gvCargaIngreAnul input[id*='chkSelector']:checkbox").attr('checked', false);
        }
    });    
    //--Cambiar Tamaño de Pagina
    $('#ddlTamanoPagina').on('change', function () {
        var iTamanoPage = this.value;
        GrvOcultarFilas_TamanoPagina(iTamanoPage);
        GrvPaginacion_CargaMasiva(iTamanoPage);
    });   
    //--Cambiar Nro de Pagina
    $('#ddlNroPagina').on('change', function () {
        var iNroPage = this.value;
        GrvOcultarFilas_NroPagina(iNroPage);
    });
    //----------------CONSULTAR--------------------------
    //---------------------------------------------------
    var iTamanoInicialPageConsultar = $('#ddlTamanoPaginaConsultar').find('option:selected').val();
    GrvOcultarFilas_TamanoPaginaConsultar(iTamanoInicialPageConsultar);
    GrvPaginacion_Consultar(iTamanoInicialPageConsultar);    
    //--Cambiar Nro de Pagina
    $('#ddlNroPaginaConsultar').on('change', function () {
        var iNroPage = this.value;
        GrvOcultarFilas_NroPaginaConsultar(iNroPage);
    });
    //--Cambiar Tamaño de Pagina
    $('#ddlTamanoPaginaConsultar').on('change', function () {
        var iTamanoPage = this.value;
        GrvOcultarFilas_TamanoPaginaConsultar(iTamanoPage);
        GrvPaginacion_Consultar(iTamanoPage);
    });
    //---quitar un style
    var element = document.getElementById('divCargaMasiva');
    element.style.height = null;
    Close_Modal_Loading();
});

//-------------------------Funciones y Metodos----------------CARGA MASIVA----------------------------------------
//----------------------------------------------------------------------------------------------------------------
$(document).on('click', 'input[type="checkbox"][id^="chkSelectTodoConsulta"]', function (e) {
    if ($('#chkSelectTodoConsulta').is(":checked")) {
        $("#gvDescargaIngresoAnulacion input[id*='chkSelectorConsulta']:checkbox").attr('checked', true);
    } else {
        $("#gvDescargaIngresoAnulacion input[id*='chkSelectorConsulta']:checkbox").attr('checked', false);
    }
});
//---Botones de Paginación gvCargaIngreAnul
$(document).on('click', 'input[type="image"][id^="imgBtnFirst"]', function (e) {
    e.preventDefault();
    GrvOcultarFilas_NroPagina("1");
    $("#ddlNroPagina").val("1");
});
$(document).on('click', 'input[type="image"][id^="imgBtnLast"]', function (e) {
    e.preventDefault();
    var iTamanoPagina = $('#ddlTamanoPagina').find('option:selected').val();
    var rowCount = $("table[id*=gvCargaIngreAnul] tr").length;
    var iCantPaginas = (rowCount - 1) / iTamanoPagina;
    if (iCantPaginas > 1) {
        GrvOcultarFilas_NroPagina(iCantPaginas);
    } else {
        iCantPaginas = 1;
    }
    $("#ddlNroPagina").val(iCantPaginas);
});
$(document).on('click', 'input[type="image"][id^="imgBtnAnterior"]', function (e) {
    e.preventDefault();
    var iNroPagina = $('#ddlNroPagina').find('option:selected').val();
    if (iNroPagina > 1) {
        iNroPagina = iNroPagina - 1;
        GrvOcultarFilas_NroPagina(iNroPagina);
        $("#ddlNroPagina").val(iNroPagina);
    }
});
$(document).on('click', 'input[type="image"][id^="imgBtnSiguiente"]', function (e) {
    e.preventDefault();
    var iTamanoPagina = $('#ddlTamanoPagina').find('option:selected').val();
    var rowCount = $("table[id*=gvCargaIngreAnul] tr").length;
    var iCantPaginas = (rowCount - 1) / iTamanoPagina;
    var iNroPagina = $('#ddlNroPagina').find('option:selected').val();
    if (iNroPagina < iCantPaginas) {
        iNroPagina = parseInt(iNroPagina) + 1;
        GrvOcultarFilas_NroPagina(iNroPagina);
        $("#ddlNroPagina").val(iNroPagina);
    }
});
function fnc_ValidaSeleccion() {
    var TipoAjuste = $('#ddlTipoAjuste').val();
    var Canal = $('#ddlCanal').val();
    var File = $('#fldArchivo').val(); 
    if (TipoAjuste == "") {
        alert("Seleccione Tipo Ajuste.");
        return false;
    }
    if (Canal == "") {
        alert("Seleccione Canal.");
        return false;
    }
    if (File == "") {
        alert("Seleccione un archivo.");
        return false;
    }
    return true;
}
//----gvCargaIngreAnul--Ocultar columnas
function GrvOcultarColumnas() {
    $("table[id*=gvCargaIngreAnul] th").each(function (index, item) {
        var headertext = $("table[id*=gvCargaIngreAnul] th").eq(index).text();
        var arreHeader = headertext.split("|");
        if (arreHeader.length > 0) {
            if (arreHeader[1] == "0") {
                //----Ocultar Columnas
                $("table[id*=gvCargaIngreAnul] th:nth-child(" + (index+1) + ")").toggle();
                $("table[id*=gvCargaIngreAnul] td:nth-child(" + (index+1) + ")").toggle();
            }
            //---Cambiar Header Text
            if (index>0) {
                $("table[id*=gvCargaIngreAnul] tr>th:eq(" + index + ")").html(arreHeader[0]);
            }
        }
    });
    $("table[id*=gvDescargaIngresoAnulacion] th").each(function (index, item) {
        var headertext = $("table[id*=gvDescargaIngresoAnulacion] th").eq(index).text();
        var arreHeader = headertext.split("|");
        if (arreHeader.length > 0) {
            if (arreHeader[1] == "0") {
                //----Ocultar Columnas
                $("table[id*=gvDescargaIngresoAnulacion] th:nth-child(" + (index + 1) + ")").toggle();
                $("table[id*=gvDescargaIngresoAnulacion] td:nth-child(" + (index + 1) + ")").toggle();
            }
            //---Cambiar Header Text
            if (index > 0) {
                $("table[id*=gvDescargaIngresoAnulacion] tr>th:eq(" + index + ")").html(arreHeader[0]);
            }
        }
    });    
};
//---Ocultar filas Tamaño Pagina
function GrvOcultarFilas_TamanoPagina(iTamanoPagina) {
    var iFila = 0;
    $("table[id*=gvCargaIngreAnul] tr").each(function (index, item) {
        if (iFila > 0) {
            if (iFila > iTamanoPagina) {
                $(this).hide();
            } else {
                $(this).show();
            }
        }
        iFila++;
    });
}
//-----Paginacion
function GrvPaginacion_CargaMasiva(iTamanoPagina) {
    //---Add Lista Paginas
    var rowCount = $("table[id*=gvCargaIngreAnul] tr").length;
    if (rowCount - 1 > 0) {
        $('#ddlNroPagina').empty();
        var iCantPaginas = (rowCount - 1) / iTamanoPagina;
        if (iCantPaginas >= 1) {
            var residuo = (rowCount - 1) % iTamanoPagina;
            if (residuo > 0) {
                iCantPaginas = parseInt(iCantPaginas); 
                iCantPaginas = iCantPaginas + 1;
            }
            for (var i = 1; i <= iCantPaginas; i++) {
                $("#ddlNroPagina").append('<option value="' + i + '">' + i + '</option>');
            }
        } else {
            $("#ddlNroPagina").append('<option value="1">1</option>');
            iCantPaginas = 1;
        }
        $("#lblnroPaginaTotal").html(iCantPaginas);
        $("#lblnroPagina").html("1");     
    }
}
//---Ocultar filas Nro Pagina
function GrvOcultarFilas_NroPagina(iNroPagina) {    
    var iTamanoPagina = $('#ddlTamanoPagina').find('option:selected').val();
    var rowCount = $("table[id*=gvCargaIngreAnul] tr").length;
    var iCantPaginas = (rowCount - 1) / iTamanoPagina;
    var iFila = 0;
    $("table[id*=gvCargaIngreAnul] tr").each(function (index, item) {
        if (iFila > 0) {
            if (iFila >= (((iNroPagina - 1) * iTamanoPagina)+1) && iFila <= (iTamanoPagina * iNroPagina)) {
                $(this).show();
            } else {
                $(this).hide();
            }
        }
        iFila++;
    });
    $("#lblnroPagina").html(iNroPagina);    
}
//---Abrir Cerrar Modal
function Open_Modal_Loading() {
    $("#modal_Procesando1").css("display", "block");
    $("#background_ModalProgress").css("display", "block");
    $("#modal_updateProcesando").css("display", "block");
}
function Close_Modal_Loading() {
    $("#modal_Procesando1").css("display", "none");
    $("#background_ModalProgress").css("display", "none");
    $("#modal_updateProcesando").css("display", "none");
}
//--Limpiar File Upload
function Limpiar_FileInput() {
    var fu = document.getElementById("fldArchivo");
    if (fu != null) {
        fu.setAttribute("type", "input");
        fu.setAttribute("type", "file");
    }
}

function OnReady_CargaMasiva(){     
    GrvOcultarColumnas();
    var iTamanoInicialPage = $('#ddlTamanoPagina').find('option:selected').val();
    GrvOcultarFilas_TamanoPagina(iTamanoInicialPage);
    GrvPaginacion_CargaMasiva(iTamanoInicialPage);
    //----Desactvacion del check y cambio de estado
    var rowColumn = $("table[id*=gvCargaIngreAnul] th").length;   
    $("[id*=gvCargaIngreAnul] input[type=checkbox]").each(function () {
        var row = $(this).closest("tr")[0];
        var sEstado = row.cells[rowColumn - 1].innerHTML;
        if (sEstado == "Enviado a Procesar") {
            $(this).closest("tr").attr('disabled', "disabled");        
            if ($(this).is(":checked")) {
                $("#gvCargaIngreAnul input[id*='chkSelector']:checkbox").attr('checked', false);
                //$(this).closest("tr")[0].cells[rowColumn - 1].innerHTML = "Enviado a Procesar";
                //$(this).closest("tr").attr('disabled', "disabled");
                //alert("adeir");
            }
        }
    });
    //---Seleccionar Todo (chkAll)
    $('#chkSelectorTodo').change(function () {
        if ($(this).is(":checked")) {
            var rowColumn2 = $("table[id*=gvCargaIngreAnul] th").length;
            $("[id*=gvCargaIngreAnul] input[type=checkbox]").each(function () {
                var row = $(this).closest("tr")[0];
                var sEstado = row.cells[rowColumn2 - 1].innerHTML;
                if (sEstado == "Enviado a Procesar") {
                    $(this).closest("tr").attr('disabled', "disabled");
                    if ($(this).is(":checked")) {
                        $(this).attr('checked', false);                        
                    }
                } else {
                    $(this).attr('checked', true);
                }
            });
        } else {
            var rowColumn3 = $("table[id*=gvCargaIngreAnul] th").length;
            $("[id*=gvCargaIngreAnul] input[type=checkbox]").each(function () {                
                    $(this).attr('checked', false);
            });
            //$("#gvCargaIngreAnul input[id*='chkSelector']:checkbox").attr('checked', false);
        }
    });
    //--Cambiar Tamaño de Pagina
    $('#ddlTamanoPagina').on('change', function () {
        var iTamanoPage = this.value;
        GrvOcultarFilas_TamanoPagina(iTamanoPage);
        GrvPaginacion_CargaMasiva(iTamanoPage);
    });
    //--Cambiar Nro de Pagina
    $('#ddlNroPagina').on('change', function () {
        var iNroPage = this.value;
        GrvOcultarFilas_NroPagina(iNroPage);
    });
    //---quitar un style
    var element = document.getElementById('divCargaMasiva');
    element.style.height = null; 
    Close_Modal_Loading();
}


//---------------------------Funciones y Metodos----------------CONSULTA----------------------------------------
//----------------------------------------------------------------------------------------------------------------
function fnc_ValidarConsulta() {   
    var TipoAjuste = $('#ddlTipoAjusteConsulta').val();
    var Canal = $('#ddlCanalConsulta').val();
    var fecha_Desde = $('#txtFechaDesde').val();
    var fecha_Hasta = $('#txtFechaHasta').val();
    if (TipoAjuste == "") {
        alert("Seleccione Tipo Ajuste.");
        return false;
    }
    if (Canal == "") {
        alert("Seleccione Canal.");
        return false;
    }
    if (fecha_Desde == "") {
        alert("Ingrese una Fecha Desde.");
        return false;
    } else {
        var ValidarFecha = fnc_ExisteFecha(fecha_Desde);
        if (!ValidarFecha) {
            alert("Ingrese una Fecha Correcta (Desde).");
            return false;
        }
    }
    if (fecha_Hasta == "") {
        alert("Ingrese una Fecha Hasta.");
        return false;
    } else {
        var ValidarFecha = fnc_ExisteFecha(fecha_Hasta);
        if (!ValidarFecha) {
            alert("Ingrese una Fecha Correcta (Hasta).");
            return false;
        }
    }
    return true;
}
function fnc_ExisteFecha(fecha) {
    var fechaf = fecha.split("/");
    var d = fechaf[0];
    var m = fechaf[1];
    var y = fechaf[2];
    return m > 0 && m < 13 && y > 0 && y < 32768 && d > 0 && d <= (new Date(y, m, 0)).getDate();
}

function fnc_LimpiarConsulta() {
    $('#ddlTipoAjusteConsulta').val("");
    $('#ddlCanalConsulta').val("1");
    $('#txtFechaDesde').val("");
    $('#txtFechaHasta').val("");
    return true;
}
//---Ocultar filas Tamaño Pagina
function GrvOcultarFilas_TamanoPaginaConsultar(iTamanoPagina) {
    var iFila = 0;
    $("table[id*=gvDescargaIngresoAnulacion] tr").each(function (index, item) {
        if (iFila > 0) {
            if (iFila > iTamanoPagina) {
                $(this).hide();
            } else {
                $(this).show();
            }
        }
        iFila++;
    });
}
//-----Paginacion
function GrvPaginacion_Consultar(iTamanoPagina) {
    //---Add Lista Paginas
    var rowCount = $("table[id*=gvDescargaIngresoAnulacion] tr").length;
    if (rowCount - 1 > 0) {
        $('#ddlNroPaginaConsultar').empty();
        var iCantPaginas = (rowCount - 1) / iTamanoPagina;
        if (iCantPaginas >= 1) {
            var res = (rowCount - 1) % iTamanoPagina;
            if (res > 0) {
                iCantPaginas = parseInt(iCantPaginas); 
                iCantPaginas = iCantPaginas + 1;
            }
            for (var i = 1; i <= iCantPaginas; i++) {
                $("#ddlNroPaginaConsultar").append('<option value="' + i + '">' + i + '</option>');
            }
        } else {
            $("#ddlNroPaginaConsultar").append('<option value="1">1</option>');
            iCantPaginas = 1;
        }
        $("#lblnroPaginaTotalConsultar").html(iCantPaginas);
        $("#lblnroPaginaConsultar").html("1");
    }
}
//---Ocultar filas Nro Pagina
function GrvOcultarFilas_NroPaginaConsultar(iNroPagina) {
    var iTamanoPagina = $('#ddlTamanoPaginaConsultar').find('option:selected').val();
    var rowCount = $("table[id*=gvDescargaIngresoAnulacion] tr").length;
    var iCantPaginas = (rowCount - 1) / iTamanoPagina;
    var iFila = 0;
    $("table[id*=gvDescargaIngresoAnulacion] tr").each(function (index, item) {
        if (iFila > 0) {
            if (iFila >= (((iNroPagina - 1) * iTamanoPagina) + 1) && iFila <= (iTamanoPagina * iNroPagina)) {
                $(this).show();
            } else {
                $(this).hide();
            }
        }
        iFila++;
    });
    $("#lblnroPaginaConsultar").html(iNroPagina);
}

//---Botones de Paginación gvDescargaIngresoAnulacion
$(document).on('click', 'input[type="image"][id^="btnimgPrimero"]', function (e) {
    e.preventDefault();    
    GrvOcultarFilas_NroPaginaConsultar("1");
    $("#ddlNroPaginaConsultar").val("1");
});
$(document).on('click', 'input[type="image"][id^="btnimgUltimo"]', function (e) {
    e.preventDefault();
    var iTamanoPagina = $('#ddlTamanoPaginaConsultar').find('option:selected').val();
    var rowCount = $("table[id*=gvDescargaIngresoAnulacion] tr").length;
    var iCantPaginas = (rowCount - 1) / iTamanoPagina;
    if (iCantPaginas > 1) {
        GrvOcultarFilas_NroPaginaConsultar(iCantPaginas);
    } else {
        iCantPaginas = 1;
    }
    $("#ddlNroPaginaConsultar").val(iCantPaginas);
});
$(document).on('click', 'input[type="image"][id^="btnimgAnterior"]', function (e) {
    e.preventDefault();
    var iNroPagina = $('#ddlNroPaginaConsultar').find('option:selected').val();
    if (iNroPagina > 1) {
        iNroPagina = iNroPagina - 1;
        GrvOcultarFilas_NroPaginaConsultar(iNroPagina);
        $("#ddlNroPaginaConsultar").val(iNroPagina);
    }
});
$(document).on('click', 'input[type="image"][id^="btnimgSiguiente"]', function (e) {
    e.preventDefault();
    var iTamanoPagina = $('#ddlTamanoPaginaConsultar').find('option:selected').val();
    var rowCount = $("table[id*=gvDescargaIngresoAnulacion] tr").length;
    var iCantPaginas = (rowCount - 1) / iTamanoPagina;
    var iNroPagina = $('#ddlNroPaginaConsultar').find('option:selected').val();
    if (iNroPagina < iCantPaginas) {
        iNroPagina = parseInt(iNroPagina) + 1;
        GrvOcultarFilas_NroPaginaConsultar(iNroPagina);
        $("#ddlNroPaginaConsultar").val(iNroPagina);
    }
});
function Fnc_EjecutarPaginacion(){
    var iTamanoPage = $('#ddlTamanoPaginaConsultar').find('option:selected').val();
    GrvOcultarFilas_TamanoPaginaConsultar(iTamanoPage);
    GrvPaginacion_Consultar(iTamanoPage);
}
function GuardarColumnas() {
    var sNombresColumnas = "";
    $("table[id*=gvDescargaIngresoAnulacion] th").each(function (index, item) {
        if (index > 0) {
            var headertext = $("table[id*=gvDescargaIngresoAnulacion] th").eq(index).text();
            sNombresColumnas = sNombresColumnas + "#" + headertext;
        }
    });
    $("#HiddenFieldColumnas").val(sNombresColumnas);
    return true;
}
function Resetear_ddlNroPagina() {
    $('#ddlNroPagina').empty();
    $("#ddlNroPagina").append("<option value='1'>1</option>");
    return false;
};

function OnReady_Consulta() {
    var filasCount = $("table[id*=gvDescargaIngresoAnulacion] tr").length;
    var ssd = "asds";
    if (filasCount -1 > 0) {
        $("#divPaginacionConsultar").css("display", "block");
    } else {
        $("#divPaginacionConsultar").css("display", "none");
    }
    $("table[id*=gvDescargaIngresoAnulacion] th").each(function (index, item) {
        var headertext = $("table[id*=gvDescargaIngresoAnulacion] th").eq(index).text();
        var arreHeader = headertext.split("|");
        if (arreHeader.length > 0) {
            if (arreHeader[1] == "0") {
                //----Ocultar Columnas
                $("table[id*=gvDescargaIngresoAnulacion] th:nth-child(" + (index + 1) + ")").toggle();
                $("table[id*=gvDescargaIngresoAnulacion] td:nth-child(" + (index + 1) + ")").toggle();
            }
            //---Cambiar Header Text
            if (index > 0) {
                $("table[id*=gvDescargaIngresoAnulacion] tr>th:eq(" + index + ")").html(arreHeader[0]);
            }
        }
    }); 

    var iTamanoInicialPageConsultar = $('#ddlTamanoPaginaConsultar').find('option:selected').val();
    GrvOcultarFilas_TamanoPaginaConsultar(iTamanoInicialPageConsultar);
    GrvPaginacion_Consultar(iTamanoInicialPageConsultar);
    //--Cambiar Nro de Pagina
    $('#ddlNroPaginaConsultar').on('change', function () {
        var iNroPage = this.value;
        GrvOcultarFilas_NroPaginaConsultar(iNroPage);
    });
    //--Cambiar Tamaño de Pagina
    $('#ddlTamanoPaginaConsultar').on('change', function () {
        var iTamanoPage = this.value;
        GrvOcultarFilas_TamanoPaginaConsultar(iTamanoPage);
        GrvPaginacion_Consultar(iTamanoPage);
    });
    //---quitar un style
    var element = document.getElementById('divConsulta');
    element.style.height = null;
    Close_Modal_Loading();
};

function ValidaLogin(v_opcion,valorKey) {
    //            document.getElementById("hidOpcion").value = v_opcion;
    var P_OPERACION = String($('#ddlTipoAjuste').val()).trim().toUpperCase();
    var gConstKeyProcesoExtorno = valorKey;
    //            alert("P_OPERACION:" + P_OPERACION);
    //            alert("gConstKeyProcesoExtorno:" + gConstKeyProcesoExtorno);


    //            P_ENTIDAD = String($('#MainContent_ddlEntidad_v1').val()).trim().toUpperCase();

    if (P_OPERACION == gConstKeyProcesoExtorno) {
        var opcion = v_opcion;
        var pag = '1';
        //                var co = getValue('hidCodOpcion');
        var url = '../../Soporte/SIOP_Validar.aspx?pag=';

        //                var url = '../../Soporte/wfrmValidar.aspx?pag=';

        url = url + pag + '&opcion=' + opcion //+ '&modalidad=' + modalidad;  //+ '&telefono=' + telefono;
        //                alert("url:" + url);
        //                window.showModelessDialog(url, window, 'dialogTop:200;status:no;edge:sunken;dialogHide:true;help:no;dialogWidth:283px;dialogHeight:153px');
        window.showModalDialog(url, '', 'dialogWidth:282px;dialogHeight:130px;Menubar=no;Status=no;Titlebar=no;Toolbar=no;Location=no');
        return
    } else {
        return false
    }
};
