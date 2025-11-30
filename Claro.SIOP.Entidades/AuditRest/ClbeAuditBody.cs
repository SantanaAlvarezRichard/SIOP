using System;
using System.Runtime.Serialization;
using Claro.SIOP.Entidades.AuditRest.AuditResponse;

namespace Claro.SIOP.Entidades.AuditRest
{
    /// <summary>
    /// IDEA-141929
    /// Global Hitss
    /// RU01
    /// Fecha: 20/10/2023
    /// </summary>
    /// <typeparam name="TBody"></typeparam>
    [Serializable()]
    [DataContract]
    public class ClbeAuditBody<TBody>
    {
        [DataMember(Name = "registroAuditoria")]
        public ClbeAuditRecord<TBody> RecordRequest { get; set; }
    }
}
