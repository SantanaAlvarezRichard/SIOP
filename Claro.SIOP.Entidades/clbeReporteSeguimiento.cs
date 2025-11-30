using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeReporteSeguimiento
    {
        public string   pLote {get; set;}
        public int      pCodigoReproceso { get; set; }
        public int      pTipoProcesoID { get; set; }
        public string   pTipoProceso { get; set; }
        public int      pEntidadID { get; set; }
        public string   pEntidad { get; set; }
        public int      pTipoPagoID { get; set; }
        public string   pTipoPago { get; set; }
        public string   pFechaInicio { get; set; }
        public string   pFechaFin { get; set; }
        public int      pEstadoID { get; set; }
        public string   pEstado { get; set; }
        public string   pFechaRegistro { get; set; }
    }
}
