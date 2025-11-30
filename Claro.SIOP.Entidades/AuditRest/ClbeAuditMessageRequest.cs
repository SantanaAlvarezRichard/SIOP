using System.Runtime.Serialization;
using System;

namespace Claro.SIOP.Entidades.AuditRest
{
    /// <summary>
    /// IDEA-141929
    /// Global Hitss
    /// RU01
    /// Fecha: 20/10/2023
    /// </summary>
    /// <typeparam name="T"></typeparam>
    [Serializable()]
    [DataContract]
    public class ClbeAuditMessageRequest<T, TBody>
    {
        [DataMember(Name = "Header")]
        public ClbeAuditHeader<T> Header { get; set; }

        [DataMember(Name = "Body")]
        public ClbeAuditBody<TBody> Body { get; set; }
    }
}
