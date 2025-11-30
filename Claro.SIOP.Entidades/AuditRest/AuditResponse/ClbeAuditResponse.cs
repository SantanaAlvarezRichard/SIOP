using System;
using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.AuditRest.AuditResponse
{
    /// <summary>
    /// IDEA-141929
    /// Global Hitss
    /// RU01
    /// Fecha: 20/10/2023
    /// </summary>
    [Serializable()]
    [DataContract]
    public class ClbeAuditResponse<T, TBody>
    {
        [DataMember(Name = "MessageResponse")]
        public ClbeAuditMessageResponse<T, TBody> MessageResponse { get; set; }
    }
}
