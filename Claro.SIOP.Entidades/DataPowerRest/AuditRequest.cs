using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract]
    public class AuditRequest
    {
        [DataMember(Name = "idTransaccion")]
        public string idTransaccion { get; set; }
        [DataMember(Name = "ipAplicacion")]
        public string ipAplicacion { get; set; }
        [DataMember(Name = "nombreAplicacion")]
        public string nombreAplicacion { get; set; }
        [DataMember(Name = "usuarioAplicacion")]
        public string usuarioAplicacion { get; set; }
    }
}
