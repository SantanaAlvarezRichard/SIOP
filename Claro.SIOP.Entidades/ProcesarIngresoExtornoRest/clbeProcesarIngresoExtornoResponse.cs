using System.Runtime.Serialization;
namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract]
    public class clbeProcesarIngresoExtornoResponse
    {
        [DataMember(Name = "MessageResponse")]
        public clbeProcesarIngresoExtornoMessageResponse MessageResponse { get; set; }
        public clbeProcesarIngresoExtornoResponse()
        {
            MessageResponse = new clbeProcesarIngresoExtornoMessageResponse();
        }
    }
}
