using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.ConsultarFraccionamiento.Request
{
    [System.Serializable()]
    [DataContract]
    public class ConsultarFraccionamientoDtpRequest
    {
        [DataMember(Name = "MessageRequest")]
        public ConsultarFraccionamientoMessageRequest MessageRequest { get; set; }

        public ConsultarFraccionamientoDtpRequest()
        {
            MessageRequest = new ConsultarFraccionamientoMessageRequest();
        }
    }
}
