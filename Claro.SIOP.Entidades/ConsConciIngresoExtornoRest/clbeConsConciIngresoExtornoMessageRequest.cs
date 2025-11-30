using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades
{
    public class clbeConsConciIngresoExtornoMessageRequest
    {
        [DataMember(Name = "Header")]
        public DataPowerRest.HeadersRequest Header { get; set; }
        [DataMember(Name = "Body")]
        public clbeConsConciIngresoExtornoBodyRequest Body { get; set; }

        public clbeConsConciIngresoExtornoMessageRequest()
        {
            Header = new DataPowerRest.HeadersRequest();
            Body = new clbeConsConciIngresoExtornoBodyRequest();
        }
    }
}
