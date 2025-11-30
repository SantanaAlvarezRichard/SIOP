using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract(Name = "listaMostrarIngreso")]
    public class clbeConsConciListadoIngresoExtornoResponse
    {
        [DataMember(Name = "pid_Operacion")]
        public string pid_Operacion { get; set; }

        [DataMember(Name = "pIdLote")]
        public string pIdLote { get; set; }

        [DataMember(Name = "pIdEntidad")]
        public string pIdEntidad { get; set; }

        [DataMember(Name = "pIdTipoPago")]
        public string pIdTipoPago { get; set; }

        [DataMember(Name = "pDatoPago")]
        public string pDatoPago { get; set; }

        [DataMember(Name = "pCodSap")]
        public string pCodSap { get; set; }

        [DataMember(Name = "pAreaControl_codSap")]
        public string pAreaControl_codSap { get; set; }

        [DataMember(Name = "pImporte")]
        public string pImporte { get; set; }

        [DataMember(Name = "pFechaPago")]
        public string pFechaPago { get; set; }

        [DataMember(Name = "pcustomer_id")]
        public string pcustomer_id { get; set; }

        [DataMember(Name = "pRecibo")]
        public string pRecibo { get; set; }

        [DataMember(Name = "pMoneda")]
        public string pMoneda { get; set; }

        [DataMember(Name = "pNumOperacion")]
        public string pNumOperacion { get; set; }

        [DataMember(Name = "pCtaCorriente")]
        public string pCtaCorriente { get; set; }

        [DataMember(Name = "pNumTransaccion")]
        public string pNumTransaccion { get; set; }

        [DataMember(Name = "ptelefono")]
        public string ptelefono { get; set; }

        [DataMember(Name = "pHoraPago")]
        public string pHoraPago { get; set; }

        [DataMember(Name = "pTrace")]
        public string pTrace { get; set; }

        [DataMember(Name = "pAreaControl")]
        public string pAreaControl { get; set; }

        [DataMember(Name = "pnum_dram")]
        public string pnum_dram { get; set; }

        [DataMember(Name = "ppunto_venta")]
        public string ppunto_venta { get; set; }

        [DataMember(Name = "pnum_cta")]
        public string pnum_cta { get; set; }

        [DataMember(Name = "pcuenta_mayor")]
        public string pcuenta_mayor { get; set; }

        [DataMember(Name = "pforma_pago")]
        public string pforma_pago { get; set; }

        [DataMember(Name = "pcanal")]
        public string pcanal { get; set; }

        [DataMember(Name = "paplic_pago")]
        public string paplic_pago { get; set; }

        [DataMember(Name = "pnum_servicio")]
        public string pnum_servicio { get; set; }

        [DataMember(Name = "pnum_recarga")]
        public string pnum_recarga { get; set; }

        [DataMember(Name = "pnum_documento")]
        public string pnum_documento { get; set; }

        [DataMember(Name = "pdoc_autorizado")]
        public string pdoc_autorizado { get; set; }

        [DataMember(Name = "pfec_documento")]
        public string pfec_documento { get; set; }

        [DataMember(Name = "ptotal_filas")]
        public string ptotal_filas { get; set; }

        [DataMember(Name = "prow_number")]
        public string prow_number { get; set; }

        [DataMember(Name = "pdni")]
        public string pdni { get; set; }

        [DataMember(Name = "pnom_cliente")]
        public string pnom_cliente { get; set; }

        [DataMember(Name = "pnegocio")]
        public string pnegocio { get; set; }

        [DataMember(Name = "piden_servicio")]
        public string piden_servicio { get; set; }

        [DataMember(Name = "pterminal")]
        public string pterminal { get; set; }

        [DataMember(Name = "pcod_transaccion")]
        public string pcod_transaccion { get; set; }

        [DataMember(Name = "pciaci_lote")]
        public string pciaci_lote { get; set; }

        [DataMember(Name = "pciadv_trace")]
        public string pciadv_trace { get; set; }

        [DataMember(Name = "pciacv_tipoejecucion")]
        public string pciacv_tipoejecucion { get; set; }

        [DataMember(Name = "pciaci_entidad_cod")]
        public string pciaci_entidad_cod { get; set; }

        [DataMember(Name = "pciadv_estado_sap")]
        public string pciadv_estado_sap { get; set; }

        [DataMember(Name = "pciadv_doc_sap")]
        public string pciadv_doc_sap { get; set; }

        [DataMember(Name = "pciadv_motivo")]
        public string pciadv_motivo { get; set; }

        [DataMember(Name = "ciadv_des_estado_proc")]
        public string pciadv_des_estado_proc { get; set; }



        //[DataMember(Name = "pCustomerId")]
        //public string pCustomerId { get; set; }

        //[DataMember(Name = "pIdCliente")]
        //public string pIdCliente { get; set; }

        //[DataMember(Name = "pNombreCliente")]
        //public string pNombreCliente { get; set; }

        //[DataMember(Name = "pNumTransaccion")]
        //public string pNumTransaccion { get; set; }

        //[DataMember(Name = "pDocAutorizado")]
        //public string pDocAutorizado { get; set; }

        //[DataMember(Name = "pNumCuenta")]
        //public string pNumCuenta { get; set; }

        //[DataMember(Name = "pNumDocumento")]
        //public string pNumDocumento { get; set; }

        //[DataMember(Name = "pFechaDocumento")]
        //public string pFechaDocumento { get; set; }

        //[DataMember(Name = "pServicio")]
        //public string pServicio { get; set; }

        //[DataMember(Name = "pIdentificadorServicio")]
        //public string pIdentificadorServicio { get; set; }

        //[DataMember(Name = "pCantidadFilas")]
        //public string pCantidadFilas { get; set; }

        //[DataMember(Name = "pPageSize")]
        //public string pPageSize { get; set; }

        //[DataMember(Name = "pPageNumber")]
        //public string pPageNumber { get; set; }

        //[DataMember(Name = "pTerminal")]
        //public string pTerminal { get; set; }

        //[DataMember(Name = "pCodTransaccion")]
        //public string pCodTransaccion { get; set; }


    }
}
