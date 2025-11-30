using System.Runtime.Serialization;
using System.Collections.Generic;
namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract]
    public class clbeConsConciIngresoExtornoBodyResponse
    {
        [DataMember(Name = "p_codigoerror")]
        public string sCodError { get; set; }

        [DataMember(Name = "p_msjerror")]
        public string sMsjError { get; set; }

        [DataMember(Name = "listaMostrarIngreso")]
        public List<clbeConsConciListadoIngresoExtornoResponse> lstMostrarIngreso { get; set; }

        public clbeConsConciIngresoExtornoBodyResponse()
        {
            lstMostrarIngreso = new List<clbeConsConciListadoIngresoExtornoResponse>();
        }
    }
}
