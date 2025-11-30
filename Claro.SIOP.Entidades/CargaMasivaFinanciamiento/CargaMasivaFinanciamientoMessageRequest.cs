using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.CargaMasivaFinanciamiento
{
    [System.Serializable()]
    [DataContract]

    public class CargaMasivaFinanciamientoMessageRequest
    {
        [DataMember(Name = "Header")]
        public DataPowerRest.HeadersRequest Header { get; set; }
        [DataMember(Name = "Body")]
        public CargaMasivaFinanciamientoBodyRequest Body { get; set; }

        public CargaMasivaFinanciamientoMessageRequest()
        {
            Header = new DataPowerRest.HeadersRequest();
            Body = new CargaMasivaFinanciamientoBodyRequest();
        }
    }
}
