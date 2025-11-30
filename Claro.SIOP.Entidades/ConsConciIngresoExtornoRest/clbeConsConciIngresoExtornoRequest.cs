using System.Runtime.Serialization;
namespace Claro.SIOP.Entidades
{
    public class clbeConsConciIngresoExtornoRequest
    {
        [DataMember(Name = "MessageRequest")]
        public clbeConsConciIngresoExtornoMessageRequest MessageRequest { get; set; }
        public clbeConsConciIngresoExtornoRequest()
        {
            MessageRequest = new clbeConsConciIngresoExtornoMessageRequest();
        }
    }
}
