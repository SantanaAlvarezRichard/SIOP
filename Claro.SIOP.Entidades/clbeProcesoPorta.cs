using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeProcesoPorta
    {
        public int procesoId { get; set; }
        public int tipoProceso { get; set; }
        public string tipoProcesoDes { get; set; }
        public string fechaInicial { get; set; }
        public string fechaFinal { get; set; }
        public int nroRegistros { get; set; }
        public int nroRegistrosOK { get; set; }
        public int nroRegistrosError { get; set; }
        public string nombreArchivo { get; set; }
        public string observacion { get; set; }
        public int estado { get; set; }
        public string estadoDes { get; set; }
        public string usuarioReg { get; set; }
        public DateTime fechaReg { get; set; }
        public string usuarioAct { get; set; }
        public DateTime fechaAct { get; set; }
        public string filtro { get; set; }
    }
}
