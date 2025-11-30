using System;
using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades.DataPowerRest
{
    [Serializable()]
    [DataContract]
	public class HeadersResponse
	{
        [DataMember(Name = "HeaderResponse")]
        public HeaderResponse HeaderResponse;
	}
}
