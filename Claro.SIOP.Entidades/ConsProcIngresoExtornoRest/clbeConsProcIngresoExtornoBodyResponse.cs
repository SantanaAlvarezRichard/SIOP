using System.Runtime.Serialization;
using System.Collections.Generic;
namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract]
    public class clbeConsProcIngresoExtornoBodyResponse
    {
        [DataMember(Name = "p_ajuste")]
        public string sAjuste { get; set; }

        [DataMember(Name = "p_codigo_error")]
        public string sCodigoError { get; set; }

        [DataMember(Name = "p_msjerror")]
        public string sMensajeError { get; set; }

        [DataMember(Name = "consultaIngresocursor")]
        public List<clbeConsProcListIngresoExtornoResponse> lstConsutaProcesoIngresoAnulacion { get; set; }

        public clbeConsProcIngresoExtornoBodyResponse()
        {
            lstConsutaProcesoIngresoAnulacion = new List<clbeConsProcListIngresoExtornoResponse>();
        }
                     
    }
}
