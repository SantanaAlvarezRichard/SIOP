using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.ConsultarFraccionamiento.Response
{
    [System.Serializable()]
    [DataContract]
    public class ConsultarFraccionamientoClaroFaultResponse
    {
        [DataMember(Name = "idAudit")]
        public string idAudit { get; set; }

        [DataMember(Name = "codeError")]
        public string codeError { get; set; }

        [DataMember(Name = "descriptionError")]
        public string descriptionError { get; set; }

        [DataMember(Name = "locationError")]
        public string locationError { get; set; }

        [DataMember(Name = "date")]
        public string date { get; set; }

        [DataMember(Name = "originError")]
        public string originError { get; set; }
    }
}
