using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.CargaMasivaFinanciamiento
{
    [System.Serializable()]
    [DataContract]

    public class CargaMasivaFinanciamientoResponseType
    {
        [DataMember(Name = "responseStatus")]
        public CargaMasivaFinanciamientoResponseStatus responseStatus { get; set; }

        public CargaMasivaFinanciamientoResponseType()
        {
            responseStatus = new CargaMasivaFinanciamientoResponseStatus();
        }
    }
}
