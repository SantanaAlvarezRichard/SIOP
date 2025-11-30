using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.ConsultarFraccionamiento.Response
{
    [System.Serializable()]
    [DataContract]
    public class ConsultarFraccionamientoListaCabeceraResponse
    {
        [DataMember(Name = "customerId")]
        public string customerId { get; set; }

        [DataMember(Name = "tipoDocCliente")]
        public string tipoDocCliente { get; set; }

        [DataMember(Name = "nroDocCliente")]
        public string nroDocCliente { get; set; }

        [DataMember(Name = "montoDeuda")]
        public string montoDeuda { get; set; }

        [DataMember(Name = "cuotaInicial")]
        public string cuotaInicial { get; set; }

        [DataMember(Name = "montoFinanciar")]
        public string montoFinanciar { get; set; }

        [DataMember(Name = "totalCuotas")]
        public string totalCuotas { get; set; }

        [DataMember(Name = "valorCuota")]
        public string valorCuota { get; set; }

        [DataMember(Name = "cuotaDesbloqueo")]
        public string cuotaDesbloqueo { get; set; }

        [DataMember(Name = "correoCliente")]
        public string correoCliente { get; set; }

        [DataMember(Name = "estado")]
        public string estado { get; set; }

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
