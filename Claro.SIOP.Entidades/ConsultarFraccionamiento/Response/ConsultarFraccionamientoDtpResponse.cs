using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.ConsultarFraccionamiento.Response
{
    [System.Serializable()]
    [DataContract]
    public class ConsultarFraccionamientoDtpResponse
    {
        [DataMember(Name = "MessageResponse")]
        public ConsultarFraccionamientoMessageResponse MessageResponse { get; set; }

        public ConsultarFraccionamientoDtpResponse()
        {
            MessageResponse = new ConsultarFraccionamientoMessageResponse();
        }
    }
}
