using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.ConsultarFraccionamiento.Response
{
    [System.Serializable()]
    [DataContract]
    public class ConsultarFraccionamientoStatusResponse
    {
        [DataMember(Name = "idTransaccion")]
        public string idTransaccion { get; set; }
        [DataMember(Name = "codigoRespuesta")]
        public string codigoRespuesta { get; set; }
        [DataMember(Name = "mensajeRespuesta")]
        public string mensajeRespuesta { get; set; }
    }
}
