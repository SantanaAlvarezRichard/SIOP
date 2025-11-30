using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.CargaMasivaFinanciamiento
{
    [System.Serializable()]
    [DataContract]

    public class CargaMasivaFinanciamientoRequestType
    {
        [DataMember(Name = "archivoClientesCab")]
        public string archivoClientesCab { get; set; }

        [DataMember(Name = "archivoClientesDet")]
        public string archivoClientesDet { get; set; }
    }
}
