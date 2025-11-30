using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract]
    public class clbeConsConciIngresoExtornoMessageResponse
    {
       [DataMember(Name = "Header")]
        public DataPowerRest.HeadersResponse Header { get; set; }

        [DataMember(Name = "Body")]
       public clbeConsConciIngresoExtornoBodyResponse Body { get; set; }

        public clbeConsConciIngresoExtornoMessageResponse()
        {
            Header = new DataPowerRest.HeadersResponse();
            Body = new clbeConsConciIngresoExtornoBodyResponse();
        }
    }
}
