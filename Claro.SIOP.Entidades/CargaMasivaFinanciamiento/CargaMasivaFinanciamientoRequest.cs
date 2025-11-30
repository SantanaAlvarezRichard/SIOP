using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.CargaMasivaFinanciamiento
{
    [System.Serializable()]
    [DataContract]

    public class CargaMasivaFinanciamientoRequest
    {
        [DataMember(Name = "MessageRequest")]
        public CargaMasivaFinanciamientoMessageRequest MessageRequest { get; set; }
        
        public CargaMasivaFinanciamientoRequest()
        {
            MessageRequest = new CargaMasivaFinanciamientoMessageRequest();
        }
    }
}
