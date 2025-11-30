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
    public class ClbeAuditHeaderResponse
    {
        [DataMember(Name = "consumer")]
        public string Consumer { get; set; }

        [DataMember(Name = "pid")]
        public string Pid { get; set; }

        [DataMember(Name = "timestamp")]
        public string TimeStamp { get; set; }

        [DataMember(Name = "VarArg")]
        public string VarArg { get; set; }

        [DataMember(Name = "status")]
        public ClbeAuditStatus Status { get; set; }
    }

    [Serializable()]
    [DataContract]
    public class ClbeAuditStatus {
        [DataMember(Name = "type")]
        public string Type { get; set; }

        [DataMember(Name = "code")]
        public string Code { get; set; }

        [DataMember(Name = "message")]
        public string Message { get; set; }

        [DataMember(Name = "msgid")]
        public string Msgid { get; set; }
    }
}
