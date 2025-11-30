using System.Runtime.Serialization;
using System;
namespace Claro.SIOP.Entidades
{
    [Serializable()]
    [DataContract]
    public class Arg
    {
        [DataMember(Name = "Key")]
        public string Key { get; set; }
        [DataMember(Name = "Value")]
        public string Value { get; set; }
    }
}
