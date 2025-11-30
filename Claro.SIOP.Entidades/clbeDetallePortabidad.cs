using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeDetallePortabidad
    {
        public int procesoId { get; set; }
        public int detalleId { get; set; }
        public string origen { get; set; }
        public string customerId { get; set; }
        public string custnum { get; set; }
        public string nroSolicitudPorta { get; set; }
        public string coId { get; set; }
        public string nombres { get; set; }
        public string nroDocumento { get; set; }
        public string nroTelefonoPortado { get; set; }
        public int nroLineas { get; set; }
        public string operadorCedente { get; set; }
        public string operadorReceptor { get; set; }
        public string chValidFromFormat { get; set; }
        public DateTime FechaPortabilidad { get; set; }
        public DateTime FechaEstado { get; set; }
        public DateTime FechaActivacion { get; set; }
        public string DesDetalle { get; set; }
        public string rsDesc { get; set; }
        public string chStatus { get; set; }

        public string Recibo { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public double MontoOriginal { get; set; }
        public double MontoReclamado { get; set; }
        public double Saldo { get; set; }
        public int codEstado { get; set; }
        public string observacion { get; set; }
        public string usuario { get; set; }
        
    }
}
