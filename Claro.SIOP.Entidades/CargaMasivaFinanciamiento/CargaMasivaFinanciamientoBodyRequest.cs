using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.CargaMasivaFinanciamiento
{
    [System.Serializable()]
    [DataContract]

    public class CargaMasivaFinanciamientoBodyRequest
    {
        [DataMember(Name = "guardarArchivoRequestType")]
        public CargaMasivaFinanciamientoRequestType guardarArchivoRequestType { get; set; }

        public CargaMasivaFinanciamientoBodyRequest()
        {
            guardarArchivoRequestType = new CargaMasivaFinanciamientoRequestType();
        }
    }
}
