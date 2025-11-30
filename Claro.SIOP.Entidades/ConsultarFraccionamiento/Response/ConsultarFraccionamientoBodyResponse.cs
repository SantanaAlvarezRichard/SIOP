using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.ConsultarFraccionamiento.Response
{
    [System.Serializable()]
    [DataContract]
    public class ConsultarFraccionamientoBodyResponse
    {
        [DataMember(Name = "consultarResponse")]
        public ConsultarFraccionamientoConsultarResponse consultarResponse { get; set; }

        [DataMember(Name = "claroFault")]
        public ConsultarFraccionamientoClaroFaultResponse claroFault { get; set; }

        public ConsultarFraccionamientoBodyResponse()
        {
            consultarResponse = new ConsultarFraccionamientoConsultarResponse();
            claroFault = new ConsultarFraccionamientoClaroFaultResponse();
        }
    }
}
