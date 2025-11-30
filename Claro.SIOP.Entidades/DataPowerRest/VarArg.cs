using System.Collections.Generic;
using System;
using System.Runtime.Serialization;


namespace Claro.SIOP.Entidades
{
    [Serializable()]
    [DataContract]
    public class VarArg
    {
        [DataMember(Name = "Arg")]
        public List<Arg> Arg { get; set; }

        public VarArg()
        {
            Arg = new List<Arg>();
        }
    }
}
