using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.ConsultarFraccionamiento.Response
{
    [System.Serializable()]
    [DataContract]
    public class ConsultarFraccionamientoMessageResponse
    {
        [DataMember(Name = "Header")]
        public DataPowerRest.HeadersResponse Header { get; set; }

        [DataMember(Name = "Body")]
        public ConsultarFraccionamientoBodyResponse Body { get; set; }

        public ConsultarFraccionamientoMessageResponse()
        {
            Header = new DataPowerRest.HeadersResponse();
            Body = new ConsultarFraccionamientoBodyResponse();
        }
    }
}
