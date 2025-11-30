using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.ConsultarFraccionamiento.Request
{
    [System.Serializable()]
    [DataContract]
    public class ConsultarFraccionamientoDataRequest
    {
        [DataMember(Name = "customerId")]
        public string customerId { get; set; }
    }
}
