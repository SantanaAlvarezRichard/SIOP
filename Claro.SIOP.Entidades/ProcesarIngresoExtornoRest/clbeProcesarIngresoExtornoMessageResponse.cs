using System.Runtime.Serialization;
namespace Claro.SIOP.Entidades
{ 
    [System.Serializable()]
    [DataContract]
    public class clbeProcesarIngresoExtornoMessageResponse
    {       
        [DataMember(Name = "Header")]
        public DataPowerRest.HeadersResponse Header { get; set; }

        [DataMember(Name = "Body")]
        public clbeProcesarIngresoExtornoBodyResponse Body { get; set; }

        public clbeProcesarIngresoExtornoMessageResponse()
        {
            Header = new DataPowerRest.HeadersResponse();
            Body = new clbeProcesarIngresoExtornoBodyResponse();
        }
        
    }
}
