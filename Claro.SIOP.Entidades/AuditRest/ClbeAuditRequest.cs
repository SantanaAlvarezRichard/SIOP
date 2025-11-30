using System;
using System.Runtime.Serialization;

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
    public class ClbeAuditRequest<T, TBody>
    {
        [DataMember(Name = "MessageRequest")]
        public ClbeAuditMessageRequest<T, TBody> MessageRequest { get; set; }
    }

    public class ClbeAuditRequestKeyInquiry {
        public string TransactionCode { get; set; }
        public string ApplicationIp { get; set; }
        public string TransactionIp { get; set; }
        public string ApplicationUser { get; set; }
        public string ApplicationCode { get; set; }
        public string Application { get; set; }
        public string EncryptedUser { get; set; }
        public string EncryptedKey { get; set; }
    }
}
