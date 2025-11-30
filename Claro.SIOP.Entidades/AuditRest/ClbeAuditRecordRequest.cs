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
    [Serializable()]
    [DataContract]
    public class ClbeAuditRecordRequest
    {
        [DataMember(Name = "transaccion")]
        public string Transaction { get; set; }

        [DataMember(Name = "servicio")]
        public string Service { get; set; }

        [DataMember(Name = "ipCliente")]
        public string IpClient { get; set; }

        [DataMember(Name = "nombreCliente")]
        public string ClientName { get; set; }

        [DataMember(Name = "ipServidor")]
        public string IpServer { get; set; }

        [DataMember(Name = "nombreServidor")]
        public string ServerName { get; set; }

        [DataMember(Name = "cuentaUsuario")]
        public string UserAccount { get; set; }

        [DataMember(Name = "telefono")]
        public string Phone { get; set; }

        [DataMember(Name = "monto")]
        public string Amount { get; set; }

        [DataMember(Name = "texto")]
        public string Text { get; set; }
    }
}
