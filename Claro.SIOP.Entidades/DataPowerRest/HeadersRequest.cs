using System;
using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.DataPowerRest
{
    [Serializable()]
    [DataContract]
	public class HeadersRequest
	{
       [DataMember(Name = "HeaderRequest")]
       public HeaderRequest HeaderRequest { get; set; }
	}
}
