using System.Runtime.Serialization;
using System.Collections.Generic;

namespace Claro.SIOP.Entidades.CargaMasivaFinanciamiento
{
    [System.Serializable()]
    [DataContract]

    public class CargaMasivaFinanciamientoBodyResponse
    {
        [DataMember(Name = "guardarResponseType")]
        public CargaMasivaFinanciamientoResponseType guardarResponseType { get; set; }

        public CargaMasivaFinanciamientoBodyResponse()
        {
            guardarResponseType = new CargaMasivaFinanciamientoResponseType();
        }
    }
}
