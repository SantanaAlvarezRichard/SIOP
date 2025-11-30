using System.Runtime.Serialization;
namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract]
    public class clbeConsProcIngresoExtornoMessageResponse
    {
        [DataMember(Name = "Header")]
        public DataPowerRest.HeadersResponse Header { get; set; }

        [DataMember(Name = "Body")]
        public clbeConsProcIngresoExtornoBodyResponse Body { get; set; }

        public clbeConsProcIngresoExtornoMessageResponse()
        {
            Header = new DataPowerRest.HeadersResponse();
            Body = new clbeConsProcIngresoExtornoBodyResponse();
        }
    }
}
