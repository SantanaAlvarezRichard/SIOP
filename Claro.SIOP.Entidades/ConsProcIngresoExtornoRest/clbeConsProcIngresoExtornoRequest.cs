using System.Runtime.Serialization;
namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract]
    public class clbeConsProcIngresoExtornoRequest
    {
        [DataMember(Name = "MessageRequest")]
        public clbeConsProcIngresoExtornoMessageRequest MessageRequest { get; set; }
        public clbeConsProcIngresoExtornoRequest()
        {
            MessageRequest = new clbeConsProcIngresoExtornoMessageRequest();
        }
    }
}
