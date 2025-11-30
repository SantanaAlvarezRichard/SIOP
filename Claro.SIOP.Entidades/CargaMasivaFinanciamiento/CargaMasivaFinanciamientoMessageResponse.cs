using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.CargaMasivaFinanciamiento
{
        [System.Serializable()]
    [DataContract]

    public class CargaMasivaFinanciamientoMessageResponse
    {
        [DataMember(Name = "Body")]
        public CargaMasivaFinanciamientoBodyResponse Body { get; set; }

        [DataMember(Name = "Header")]
        public DataPowerRest.HeadersResponse Header { get; set; }

        public CargaMasivaFinanciamientoMessageResponse()
        {
            Body = new CargaMasivaFinanciamientoBodyResponse();
            Header = new DataPowerRest.HeadersResponse();
        }
    }
}
