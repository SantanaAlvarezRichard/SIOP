using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract(Name = "clbeConsConciIngresoExtornoBodyRequest")]
    public class clbeConsConciIngresoExtornoBodyRequest
    {
        [DataMember(Name = "p_idoperacion")]
        public string sIdOperacion { get; set; }

        [DataMember(Name = "p_fechapago")]
        public string sFechaPago { get; set; }

        [DataMember(Name = "p_idlote")]
        public string sIdlote { get; set; }

        [DataMember(Name = "p_codacentidad")]
        public string sCodAcentidad { get; set; }

        [DataMember(Name = "p_idtipopago")]
        public string sIdTipoPago { get; set; }

        [DataMember(Name = "p_pagesize")]
        public string sPageSize { get; set; }

        [DataMember(Name = "p_pagenumber")]
        public string sPageNumber { get; set; }

        [DataMember(Name = "p_codrepr")]
        public string sCodRepr { get; set; }
    }
}
