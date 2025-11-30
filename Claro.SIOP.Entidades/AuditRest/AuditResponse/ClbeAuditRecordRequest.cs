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
    /// <typeparam name="T"></typeparam>
    [Serializable()]
    [DataContract]
    public class ClbeAuditRecordRequest<TBody>
    {
        [DataMember(Name = "RegistroRequest")]
        public TBody RecordRequest { get; set; }
    }
}
