using System.Runtime.Serialization;
namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract]
    public class clbeProcesarListDetalleIngresoExtornoRequest
    {
        [DataMember(Name = "cod_deudor")]
        public string sCodDeudor { get; set; }

        [DataMember(Name = "cod_recarga")]
        public string sCodRecarga { get; set; }

        [DataMember(Name = "telefono")]
        public string sTelefono { get; set; }

        [DataMember(Name = "customer_id")]
        public string sCustomerId { get; set; }

        [DataMember(Name = "nro_doc")]
        public string sNroDoc { get; set; }

        [DataMember(Name = "tipo_linea")]
        public string sTipoLinea { get; set; }

        [DataMember(Name = "moneda")]
        public string sMoneda { get; set; }

        [DataMember(Name = "importe")]
        public string sImporte { get; set; }

        [DataMember(Name = "importe_proc")]
        public string sImporteProc { get; set; }

        [DataMember(Name = "fec_pago")]
        public string sFecPago { get; set; }

        [DataMember(Name = "hora_pago")]
        public string sHoraPago { get; set; }

        [DataMember(Name = "trace")]
        public string sTrace { get; set; }

        [DataMember(Name = "cod_transac")]
        public string sCodTransac { get; set; }

        [DataMember(Name = "doc_autorizado")]
        public string sDocAutorizado { get; set; }

        [DataMember(Name = "cod_estado_proc")]
        public string sCodEstadoProc { get; set; }

        [DataMember(Name = "des_estado_proc")]
        public string sDesEstadoProc { get; set; }


        [DataMember(Name = "usuarioreg_detalle")]
        public string sUsuReg { get; set; }


    }
}
