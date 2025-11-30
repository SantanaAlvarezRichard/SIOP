using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.CargaMasivaFinanciamiento
{
    [System.Serializable()]
    [DataContract]

    public class CargaMasivaFinanciamientoResponse
    {
        [DataMember(Name = "MessageResponse")]
        public CargaMasivaFinanciamientoMessageResponse MessageResponse { get; set; }

        public CargaMasivaFinanciamientoResponse()
        {
            MessageResponse = new CargaMasivaFinanciamientoMessageResponse();
        }
    }
}
