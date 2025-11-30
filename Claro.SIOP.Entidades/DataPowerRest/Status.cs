using System;
using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.DataPowerRest
{
    [Serializable()]
    [DataContract]
	public class Status
	{
        [DataMember(Name = "code")]
        public string code { get; set; }
        [DataMember(Name = "message")]
        public string message { get; set; }
        [DataMember(Name = "msgid")]
        public string msgid { get; set; }
        [DataMember(Name = "type")]
        public string type { get; set; }
    }
}
