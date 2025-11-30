using System.Runtime.Serialization;
namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract]
    public class clbeConsProcIngresoExtornoResponse
    {
        [DataMember(Name = "MessageResponse")]
        public clbeConsProcIngresoExtornoMessageResponse MessageResponse { get; set; }
        public clbeConsProcIngresoExtornoResponse()
        {
            MessageResponse = new clbeConsProcIngresoExtornoMessageResponse();
        }
    }
}
