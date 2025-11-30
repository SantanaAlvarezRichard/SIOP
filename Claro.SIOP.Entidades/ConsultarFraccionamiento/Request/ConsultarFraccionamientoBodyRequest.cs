using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.ConsultarFraccionamiento.Request
{
    [System.Serializable()]
    [DataContract]
    public class ConsultarFraccionamientoBodyRequest
    {
        [DataMember(Name = "consultarRequest")]
        public ConsultarFraccionamientoDataRequest consultarRequest { get; set; }

        public ConsultarFraccionamientoBodyRequest()
        {
            consultarRequest = new ConsultarFraccionamientoDataRequest();
        }

    }
}
