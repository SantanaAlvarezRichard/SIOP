using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.ConsultarFraccionamiento.Request
{
    [System.Serializable()]
    [DataContract]
    public class ConsultarFraccionamientoRequest
    {
        [DataMember(Name = "MessageRequest")]
        public ConsultarFraccionamientoMessageRequest MessageRequest { get; set; }

        public ConsultarFraccionamientoRequest()
        {
            MessageRequest = new ConsultarFraccionamientoMessageRequest();
        }
    }
}
