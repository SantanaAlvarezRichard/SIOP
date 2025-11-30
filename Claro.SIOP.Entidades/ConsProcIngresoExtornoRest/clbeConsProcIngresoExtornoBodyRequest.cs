using System.Runtime.Serialization;
namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract]
    public class clbeConsProcIngresoExtornoBodyRequest
    {
        [DataMember(Name = "fecha_inicio")]
        public string sFechaInicio { get; set; }

        [DataMember(Name = "fecha_fin")]
        public string sFechaFin { get; set; }

        [DataMember(Name = "canal")]
        public string sCodCanal { get; set; }

        [DataMember(Name = "ajuste")]
        public string sCodAjuste { get; set; }
    }
}
