using System.Runtime.Serialization;
using System.Collections.Generic;
namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract]
    public class clbeProcesarIngresoExtornoBodyRequest
    {
        [DataMember(Name = "listaperfil")]
        public string slstPerfil { get; set; }

        [DataMember(Name = "monto")]
        public double dMonto { get; set; }

        [DataMember(Name = "unidad")]
        public string sUnidad { get; set; }

        [DataMember(Name = "modalidad")]
        public string sModalidad { get; set; }

        [DataMember(Name = "tipotelefono")]
        public string sTipoTelefono { get; set; }

        [DataMember(Name = "canal")]
        public string sCanal { get; set; }

        [DataMember(Name = "tipo_operacion")]
        public string sTipoOperacion { get; set; }

        [DataMember(Name = "nombre_archivocarga")]
        public string sNomArcCarga { get; set; }

        [DataMember(Name = "nombre_archivoenvio")]
        public string sNomArcEnvio { get; set; }

        [DataMember(Name = "tipoejecucion")]
        public string sTipoEjecucion { get; set; }

        [DataMember(Name = "lote")]
        public string sLote { get; set; }

        [DataMember(Name = "operacion_descripcion")]
        public string sOperacionDes { get; set; }

        [DataMember(Name = "codigo_operacion")]
        public string sOperacionCod { get; set; }

        [DataMember(Name = "fecha_conc")]
        public string sFecConc { get; set; }

        [DataMember(Name = "proceso_descripcion")]
        public string sProcesoDes { get; set; }

        [DataMember(Name = "codigo_proceso")]
        public string sProcesoCod { get; set; }

        [DataMember(Name = "entidad_descripcion")]
        public string sEntidadDes { get; set; }

        [DataMember(Name = "entidad_codigo")]
        public string sEntidadCod { get; set; }

        [DataMember(Name = "tipopago_descripcion")]
        public string sTipoPagoDes { get; set; }

        [DataMember(Name = "tipopago_codigo")]
        public string sTipoPagoCod { get; set; }

        [DataMember(Name = "codigo_deudor")]
        public string sCodigoDeudor { get; set; }

        [DataMember(Name = "estadoproceso")]
        public string sEstadoProceso { get; set; }

        [DataMember(Name = "fecha_carga")]
        public string sFecCarga { get; set; }

        [DataMember(Name = "fecha_enviosap")]
        public string sFecEnvioSap { get; set; }

        [DataMember(Name = "usuarioreg_cabecera")]
        public string sUsuarioReg { get; set; }

        [DataMember(Name = "tbingranudet")]
        public string sTbIngrAnuDet { get; set; }

        [DataMember(Name = "listaAnulaDetalle")]
        public List<clbeProcesarListDetalleIngresoExtornoRequest> lstAnulaDetalle { get; set; }

        public clbeProcesarIngresoExtornoBodyRequest()
        {
            lstAnulaDetalle = new List<clbeProcesarListDetalleIngresoExtornoRequest>();
        }

    }
}
