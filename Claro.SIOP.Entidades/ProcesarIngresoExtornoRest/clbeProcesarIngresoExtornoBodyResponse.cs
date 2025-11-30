using System.Runtime.Serialization;
using System.Collections.Generic;
namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract]
    public class clbeProcesarIngresoExtornoBodyResponse
    {
        [DataMember(Name = "codigo_rpta")]
        public string sCodigoRpta { get; set; }

        [DataMember(Name = "mensajeRespuesta")]
        public string sMensajeRespuesta { get; set; }

        [DataMember(Name = "validacion")]
        public string sValidacion { get; set; }
             
    }
}
