using System.Runtime.Serialization;
namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract]
    public class clbeConsProcListIngresoExtornoResponse
    {
        [DataMember(Name = "id_con_cab")]
        public string sIdConCab { get; set; }

        [DataMember(Name = "ciacv_canal")]
        public string sCiavCanal { get; set; }

        [DataMember(Name = "nom_arc_carga")]
        public string sNomArcCarga { get; set; }

        [DataMember(Name = "nom_arc_envio")]
        public string sNomArcEnvio { get; set; }

        [DataMember(Name = "tipo_ejecucion")]
        public string sTipoEjecucion { get; set; }

        [DataMember(Name = "lote")]
        public string sIaciLote { get; set; }

        [DataMember(Name = "operacion_des")]
        public string sOperacionDes { get; set; }

        [DataMember(Name = "operacion_cod")]
        public string sOperacionCod { get; set; }

        [DataMember(Name = "fec_conc")]
        public string sFecConc { get; set; }

        [DataMember(Name = "proceso_des")]
        public string sProcesoDes { get; set; }

        [DataMember(Name = "proceso_cod")]
        public string sProcesoCod { get; set; }

        [DataMember(Name = "entidad_des")]
        public string sEntidadDes { get; set; }

        [DataMember(Name = "entidad_cod")]
        public string sEntidadCod { get; set; }

        [DataMember(Name = "tipo_pago_des")]
        public string sTipoPagoDes { get; set; }

        [DataMember(Name = "tipo_pago_cod")]
        public string sTipoPagoCod { get; set; }

        [DataMember(Name = "codigo_deudor")]
        public string sCodigoDeudor { get; set; }

        [DataMember(Name = "estado_proceso")]
        public string sEstadoProceso { get; set; }

        [DataMember(Name = "fec_carga")]
        public string sFechaCarga { get; set; }

        [DataMember(Name = "fec_envio_sap")]
        public string sFechaEnvioSAP { get; set; }

        [DataMember(Name = "estado_reg")]
        public string sEstadoReg { get; set; }

        [DataMember(Name = "id_con_det")]
        public string sIdConDet { get; set; }

        [DataMember(Name = "d_id_con_cab")]
        public string sDIdConCab { get; set; }

        [DataMember(Name = "d_cod_deudor")]
        public string sCodDeudor { get; set; }

        [DataMember(Name = "d_cod_recarga")]
        public string sCodRecarga { get; set; }

        [DataMember(Name = "d_telefono")]
        public string sTelefono { get; set; }

        [DataMember(Name = "d_customer_id")]
        public string sCustomerId { get; set; }

        [DataMember(Name = "d_nro_doc")]
        public string sNroDoc { get; set; }

        [DataMember(Name = "d_nro_linea")]
        public string sNroLinea { get; set; }

        [DataMember(Name = "d_moneda")]
        public string sMoneda { get; set; }

        [DataMember(Name = "d_importe")]
        public string sImporte { get; set; }

        [DataMember(Name = "d_importe_proc")]
        public string sImporteProc { get; set; }

        [DataMember(Name = "d_fec_pago")]
        public string sFecPago { get; set; }

        [DataMember(Name = "d_hora_pago")]
        public string sHoraPago { get; set; }

        [DataMember(Name = "d_trace")]
        public string sTrace { get; set; }

        [DataMember(Name = "d_cod_transac")]
        public string sCodTrans { get; set; }

        [DataMember(Name = "d_doc_autorizado")]
        public string sDocAutorizado { get; set; }

        [DataMember(Name = "d_cod_estadoproc")]
        public string sCodEstadoProc { get; set; }

        [DataMember(Name = "d_des_estadoproc")]
        public string sDesEstadoProc { get; set; }

        [DataMember(Name = "d_doc_sap")]
        public string sDocSAP { get; set; }

        [DataMember(Name = "d_doc_sunat")]
        public string sDocSunat { get; set; }

        [DataMember(Name = "d_estado_operacion")]
        public string sEstadoOperacion { get; set; }

        [DataMember(Name = "d_estado_sap")]
        public string sEstadoSAP { get; set; }

        [DataMember(Name = "d_estado_sunat")]
        public string sEstadoSunat { get; set; }

        [DataMember(Name = "d_motivo")]
        public string sMotivo { get; set; }

        [DataMember(Name = "d_cod_interaccion")]
        public string sCodInteraccion { get; set; }

        [DataMember(Name = "d_estado_reg")]
        public string sDEstadoReg { get; set; }
              
      
    }
}
