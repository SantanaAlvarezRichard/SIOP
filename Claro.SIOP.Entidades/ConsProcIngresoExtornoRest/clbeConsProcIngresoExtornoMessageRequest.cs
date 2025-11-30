using System.Runtime.Serialization;
namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract]
    public class clbeConsProcIngresoExtornoMessageRequest
    {
        [DataMember(Name = "Header")]
        public DataPowerRest.HeadersRequest Header { get; set; }
        [DataMember(Name = "Body")]
        public clbeConsProcIngresoExtornoBodyRequest Body { get; set; }

        public clbeConsProcIngresoExtornoMessageRequest()
        {
            Header = new DataPowerRest.HeadersRequest();
            Body = new clbeConsProcIngresoExtornoBodyRequest();
        }
    }
}
