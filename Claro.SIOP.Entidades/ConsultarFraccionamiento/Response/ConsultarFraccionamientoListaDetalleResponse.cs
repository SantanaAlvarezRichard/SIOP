using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.ConsultarFraccionamiento.Response
{
    [System.Serializable()]
    [DataContract]
    public class ConsultarFraccionamientoListaDetalleResponse
    {
        [DataMember(Name = "customerId")]
        public string customerId { get; set; }

        [DataMember(Name = "nroDocumento")]
        public string nroDocumento { get; set; }

        [DataMember(Name = "emision")]
        public string emision { get; set; }

        [DataMember(Name = "vencimiento")]
        public string vencimiento { get; set; }

        [DataMember(Name = "moneda")]
        public string moneda { get; set; }

        [DataMember(Name = "montoFac")]
        public string montoFac { get; set; }

        [DataMember(Name = "saldo")]
        public string saldo { get; set; }

        [DataMember(Name = "reclamo")]
        public string reclamo { get; set; }

        [DataMember(Name = "tipoProducto")]
        public string tipoProducto { get; set; }

        [DataMember(Name = "familia")]
        public string familia { get; set; }

        [DataMember(Name = "montoFinanciar")]
        public string montoFinanciar { get; set; }

        [DataMember(Name = "tipoDocumento")]
        public string tipoDocumento { get; set; }

        [DataMember(Name = "montoSaldo")]
        public string montoSaldo { get; set; }

        [DataMember(Name = "creacionDate")]
        public string creacionDate { get; set; }

        [DataMember(Name = "createdBy")]
        public string createdBy { get; set; }

        [DataMember(Name = "lastUpdatedBy")]
        public string lastUpdatedBy { get; set; }

        [DataMember(Name = "lastUpdatedDate")]
        public string lastUpdatedDate { get; set; }
    }
}
