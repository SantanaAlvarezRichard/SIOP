using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace Claro.SIOP.Entidades
{
    [System.Serializable()]
    [DataContract]
    public class clbeAuditoriaRequest
    {
        [DataMember(Name = "canal")]
        public string canal { get; set; }
        [DataMember(Name = "idAplicacion")]
        public string idAplicacion { get; set; }
        [DataMember(Name = "usuarioAplicacion")]
        public string usuarioAplicacion { get; set; }
        [DataMember(Name = "usuarioSesion")]
        public string usuarioSesion { get; set; }
        [DataMember(Name = "idTransaccionESB")]
        public string idTransaccionESB { get; set; }
        [DataMember(Name = "idTransaccionNegocio")]
        public string idTransaccionNegocio { get; set; }
        [DataMember(Name = "fechaInicio")]
        public string fechaInicio { get; set; }
        [DataMember(Name = "nodoAdicional")]
        public string nodoAdicional { get; set; }
        [DataMember(Name = "timestamp")]
        public string timestamp { get; set; }
        [DataMember(Name = "idTransaccion")]
        public string idTransaccion { get; set; }
        [DataMember(Name = "userId")]
        public string userId { get; set; }
        [DataMember(Name = "nameRegEdit")]
        public string nameRegEdit { get; set; }
        [DataMember(Name = "applicationCodeWS")]
        public string applicationCodeWS { get; set; }
        [DataMember(Name = "applicationCode")]
        public string applicationCode { get; set; }
        [DataMember(Name = "ipApplication")]
        public string ipApplication { get; set; }

        [DataMember(Name = "msgid")]
        public string msgid { get; set; }
        [DataMember(Name = "Authorization")]
        public string Authorization { get; set; }
        [DataMember(Name = "accept")]
        public string accept { get; set; }
        [DataMember(Name = "applicationName")]
        public string applicationName { get; set; }
    }
}
