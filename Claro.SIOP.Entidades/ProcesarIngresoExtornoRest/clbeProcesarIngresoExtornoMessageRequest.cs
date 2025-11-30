using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract]
    public class clbeProcesarIngresoExtornoMessageRequest
    {
        [DataMember(Name = "Header")]
        public DataPowerRest.HeadersRequest Header { get; set; }
        [DataMember(Name = "Body")]
        public clbeProcesarIngresoExtornoBodyRequest Body { get; set; }

        public clbeProcesarIngresoExtornoMessageRequest()
        {
            Header = new DataPowerRest.HeadersRequest();
            Body = new clbeProcesarIngresoExtornoBodyRequest();
        }
    }
}
