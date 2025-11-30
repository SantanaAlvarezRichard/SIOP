using System.Runtime.Serialization;
namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract]
    public class clbeProcesarIngresoExtornoRequest
    {
        [DataMember(Name = "MessageRequest")]
        public clbeProcesarIngresoExtornoMessageRequest MessageRequest { get; set; }
        public clbeProcesarIngresoExtornoRequest()
        {
            MessageRequest = new clbeProcesarIngresoExtornoMessageRequest();
        }
    }
}
