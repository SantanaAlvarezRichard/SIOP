using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.ConsultarFraccionamiento.Response
{
    [System.Serializable()]
    [DataContract]
    public class ConsultarFraccionamientoConsultarResponse
    {
        [DataMember(Name = "responseData")]
        public ConsultarFraccionamientoDataResponse responseData { get; set; }

        [DataMember(Name = "responseStatus")]
        public ConsultarFraccionamientoStatusResponse responseStatus { get; set; }

        public ConsultarFraccionamientoConsultarResponse()
        {
            responseData = new ConsultarFraccionamientoDataResponse();
            responseStatus = new ConsultarFraccionamientoStatusResponse();
        }
    }
}
