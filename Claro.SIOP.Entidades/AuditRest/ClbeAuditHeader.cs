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
    public class ClbeAuditHeader<T>
    {
        [DataMember(Name = "HeaderRequest")]
        public T HeaderRequest { get; set; }

        [DataMember(Name = "HeaderResponse")]
        public T HeaderResponse { get; set; }
    }
}
