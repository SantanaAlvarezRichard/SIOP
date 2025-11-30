<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" 
CodeBehind="wfrmAnulaFinanciamiento.aspx.vb" Inherits="SIOP.wfrmAnulaFinanciamiento" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script>
     var MSG_CONF_ANULACION = '<%=ConfigurationManager.AppSettings("MSG_CONF_ANULACION") %>';
 </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

 <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>

 <script src="../../Scripts/jquery/jquery-1.7.2.min.js" type="text/javascript"></script>
 <script src="../../Scripts/modAnularFinan.js" type="text/javascript"></script>
 
 <style>
     legend
{
    font-family:Arial;
    font-size:11px;
    font-weight:bold;
    color:Navy;
    text-align:left;
}
.separar
{    
    width:100%;
    height:5px;
    margin-bottom: 0px;
    font-weight: 700;
}
.styleCelda
{
    FONT-SIZE: 11px;
    COLOR: navy;
    FONT-FAMILY: Arial;
    TEXT-DECORATION: none;
    FONT-WEIGHT: bold;
    text-align: right;
    width: 180px;
}
 </style>

 <input type="hidden" id="hdidFinanciamiento" name="hdidFinanciamiento" />
 <input type="hidden" id="hdCustomerId" name="hdCustomerId" />
 <input type="hidden" id="hdEstado" name="hdEstado" />

 <table width="840px" align="center">
 <tr>
 <td style="text-align:center;" width="100%;" align="center">

   <div class="myHeader" style="text-align:center;">ANULAR FINANCIAMIENTO</div>            
   <div class="separar"></div>

        <table width="75%" align="center">
        <tr>
        <td style="text-align:right; width:30%;">
              <select id="cboBuscar" name="cboBuscar">
              </select>
        </td>
         <td style="text-align:left;  width:40%;">
            <input type="text" id="txtDato" 
            name="txtDato" 
            class="control-input" 
            style="width:98%" 
            maxlength="15"
            onkeypress="return solonumeros(event)"
            />
        </td>
        <td>
            
        </td>
        <td style="text-align:left; width:30%;">
             <input type="button" class="Boton" id="btnBuscar" value="Buscar" style="height:23px;"/>
        </td>
        </tr>
        </table>

    <div class="separar">
    </div>

      <fieldset class="filtros" style="height:auto; width:99%;" id="FieldsetCliente">
        <legend>
            DATOS DEL CLIENTE - FACTURA
        </legend>
        <div class="separar">
        </div>
        <table width="100%" align="center">
        <tr>
           <td style="text-align:right;  width:20%;" class="styleCelda">
                <label class=" estiloTexto">Nombres y Apellidos : </label>
           </td>
             <td style="text-align:left;  width:80%;" class="styleCelda">
                <label id="lblCliente" class=" estiloTexto"></label>
           </td>
        </tr>
        <tr>
        <td style="text-align:right; width:20%;" class="styleCelda">
             <label class=" estiloTexto">DNI : </label>
        </td>
         <td style="text-align:left;  width:80%;" class="styleCelda">
                <label id="lblDNI" class=" estiloTexto"></label>
           </td>
        </tr>
        </table>
         <div class="separar">
        </div>
     </fieldset>


     <fieldset class="filtros" style="height:auto; width:99%;" id="FieldsetFinan">
        <legend>
            DATOS DEL FINANCIAMIENTO
        </legend>
        <div class="separar">
        </div>
        <table width="100%" align="center">
        <tr>
           <td style="text-align:right;  width:20%;" class="styleCelda">
                <label class=" estiloTexto">Fecha de Registro: </label>
           </td>
             <td style="text-align:left;  width:15%;" class="styleCelda">
                <label id="lblFecRegistro" class=" estiloTexto"></label>
           </td>
             <td style="text-align:right; width:20%;" class="styleCelda">
             <label class=" estiloTexto">Total de Cuotas : </label>
        </td>
         <td style="text-align:left;  width:45%;" class="styleCelda">
                <label id="lblTotCuotas" class=" estiloTexto"></label>
           </td>
        </tr>
        <tr>
        <td style="text-align:right; width:20%;" class="styleCelda">
             <label class=" estiloTexto">Fecha de Emision : </label>
        </td>
         <td style="text-align:left;  width:15%;" class="styleCelda">
                <label id="lblFecEmision" class=" estiloTexto"></label>
           </td>
        <td style="text-align:right; width:20%;" class="styleCelda">
             <label class=" estiloTexto">Importe de Cuota : </label>
        </td>
         <td style="text-align:left;  width:45%;" class="styleCelda">
                <label id="lblImporteCuota" class=" estiloTexto"></label>
           </td>
        </tr>
              <tr>
        <td style="text-align:right; width:20%;" class="styleCelda">
             <label class=" estiloTexto">Importe Financiado : </label>
        </td>
         <td style="text-align:left;  width:15%;" class="styleCelda">
                <label id="lblImporteFinan" class=" estiloTexto"></label>
           </td>
        <td style="text-align:right; width:20%;" class="styleCelda">
             <label class=" estiloTexto">N° Cuota de desbloqueo : </label>
        </td>
         <td style="text-align:left;  width:45%;" class="styleCelda">
                <label id="lblNroCuota" class=" estiloTexto"></label>
           </td>
        </tr>
                     <tr>
        <td style="text-align:right; width:20%;" class="styleCelda">
             <label class=" estiloTexto">Importe de cuota inicial : </label>
        </td>
         <td style="text-align:left;  width:15%;" class="styleCelda">
                <label id="lblImporteCuotaInicial" class=" estiloTexto"></label>
           </td>
        <td style="text-align:right; width:20%;" class="styleCelda">
             <label class=" estiloTexto">Cod Empleado : </label>
        </td>
         <td style="text-align:left;  width:45%;" class="styleCelda">
                <label id="lblCodEmpleado" class=" estiloTexto"></label>
           </td>
        </tr>
        </table>
         <div class="separar">
        </div>

     </fieldset>

         <div class="separar">
        </div>

       <fieldset class="filtros" style="height:auto; width:99%;" id="Fieldset1">
        <legend>

        </legend>

        <div class="separar">
        </div>

         <table width="100%" align="center">
         <tr>
            <td style="text-align:right; width:20%;" class="styleCelda">
             <label class=" estiloTexto">Anulacion N° : </label>
        </td>
         <td style="text-align:left;  width:15%;" class="styleCelda">
         &nbsp;
           <input type="text" id="txtNroAnulacion" 
            name="txtNroAnulacion" 
            style="width:98%;"
            /> 
           </td>
        <td style="text-align:right; width:65%;" class="styleCelda" colspan="6">
              <input type="button" class="Boton" id="btnAnular" value="Anular" style="height:23px;"/>
              <input type="button" class="Boton" id="btnLimpiar" value="Limpiar" style="height:23px;"/>

        </td>

         </tr>

            <tr>

            <td style="text-align:right; width:20%;" class="styleCelda">
                <label class=" estiloTexto">Comentarios : </label>
            </td>
            <td colspan="6" class="styleCelda">
             <textarea style="width:98%;" maxlenght="800" id="txtComentarios" name="txtComentarios">
             </textarea>
            </td>


            </tr>
        </table>

        </fieldset>
   
      </td>
 </tr>
 </table>   

       <script>
           var MAX_COMENTARIO = 800;

           $(function () {
               fn_txtComentario_Maxlength();
           });

           function fn_txtComentario_Maxlength() {
               $('#txtComentarios').keypress(function () {
                   if ($(this).val().length >= MAX_COMENTARIO) {
                       return false;
                   }
               });
               $('#txtComentarios').on("paste", function (e) {
                   var element = this;
                   setTimeout(function () {
                       var text = $(element).val();
                       if (text.length >= MAX_COMENTARIO) {
                           text = text.substr(0, MAX_COMENTARIO);
                           $('#txtComentarios').val(text);
                       }
                   }, 100);
               });
           }

    </script>

</asp:Content>



