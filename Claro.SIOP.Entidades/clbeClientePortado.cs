using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeClientePortado
    {
        public int ProcesoId { get; set; }
        public int ProcesoDetId { get; set; }
        public string Origen { get; set; }
        public string CustomerId { get; set; }
        public string Custnum { get; set; }
        public string CoId { get; set; }
        public string SolicitudPorta { get; set; }
        public string Cliente { get; set; }
        public string NroLinea { get; set; }
        public string EstadoLinea { get; set; }        
        public string TipoDocumentoIden { get; set; }
        public string TipoDocumentoDesc { get; set; }
        public string NroDocumentoIden { get; set; }
        public int? CantidadLineas { get; set; }
        public string Recibo { get; set; }
        public Double MontoOriginal { get; set; }
        public Double MontoReclamo { get; set; }
        public Double MontoSaldo { get; set; } 

        public string Servicios { get; set; }
        public string FechaEmision { get; set; }
        public string FechaVcto { get; set; }
        public string FlagDisputa { get; set; }
        public string DeudaDisputa { get; set; }
        public string Deuda { get; set; }
        public string Motivo { get; set; }
        public string FechaActivacion { get; set; }
        public string FechaPortabilidad { get; set; }
        public string FechaDesacLinea { get; set; }
        public string MotivoDesactivacion { get; set; }
        public string FechaEjecucion { get; set; }
        public string TipoPort { get; set; }
        public string OperadorCedente { get; set; }
        public string OperadorReceptor { get; set; }
        public string OperadorReceptorDesc { get; set; }
        public string Estado { get; set; }
        public string EstadoDesc { get; set; }
        public string FlagEstadoError { get; set; }
        public string DescEstadoError { get; set; }
        public string Usuario { get; set; }        

        public List<clbeRecibosPortabilidad> RecibosDeuda { get; set; }

    }
}
