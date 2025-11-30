using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.ConsultarFraccionamiento.Request
{
    [System.Serializable()]
    [DataContract]
    public class ConsultarFraccionamientoMessageRequest
    {
        [DataMember(Name = "Header")]
        public DataPowerRest.HeadersRequest Header { get; set; }
        [DataMember(Name = "Body")]
        public ConsultarFraccionamientoBodyRequest Body { get; set; }

        public ConsultarFraccionamientoMessageRequest()
        {
            Header = new DataPowerRest.HeadersRequest();
            Body = new ConsultarFraccionamientoBodyRequest();
        }
    }
}
