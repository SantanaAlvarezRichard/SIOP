using System;
using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.AuditRest.AuditResponse.AuditSave
{
    /// <summary>
    /// IDEA-141929
    /// Global Hitss
    /// RU01
    /// Fecha: 20/10/2023
    /// </summary>
    [Serializable()]
    [DataContract]
    public class ClbeAuditResponseSave
    {
        [DataMember(Name = "idTransaccion")]
        public string TransactionCode { get; set; }

        [DataMember(Name = "codigoRespuesta")]
        public string ResponseCode { get; set; }

        [DataMember(Name = "mensajeRespuesta")]
        public string ResponseMessage { get; set; }
    }
}
