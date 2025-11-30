using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract]
    public class clbeConsConciIngresoExtornoResponse
    {
        [DataMember(Name = "MessageResponse")]
        public clbeConsConciIngresoExtornoMessageResponse MessageResponse { get; set; }

        public clbeConsConciIngresoExtornoResponse()
        {
            MessageResponse = new clbeConsConciIngresoExtornoMessageResponse();
        }
    }
}
