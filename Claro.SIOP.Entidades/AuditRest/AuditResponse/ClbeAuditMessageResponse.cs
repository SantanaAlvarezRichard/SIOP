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
    public class ClbeAuditMessageResponse<T, TBody>
    {
        [DataMember(Name = "Header")]
        public ClbeAuditHeader<T> Header { get; set; }

        [DataMember(Name = "Body")]
        public ClbeAuditBodyResponse<TBody> Body { get; set; }
    }
}
