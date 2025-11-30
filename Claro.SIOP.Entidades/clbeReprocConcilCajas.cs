using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeReprocConcilCajas
    {
        public string pIdProceso { get; set; }
        public string pIdDet { get; set; }
        public string pFechaInicio { get; set; }
        public string pFechaFin { get; set; }
        public Int32 pEstadoProcCab { get; set; }
        public Int32 pEstadoProcDet { get; set; }
        public string pDescripEstadoProc { get; set; }

        public string pIdCacs { get; set; }
        public string pDescripCacs { get; set; }
        public string pIdServicio { get; set; }
        public string pDescripServicio { get; set; }

        public int pEstado { get; set; }
        public string pEstadoReg { get; set; }
        public string pUsuario { get; set; }
        public string pFechaMod { get; set; }

        public int pCodError { get; set; }
        public string pMsgError { get; set; }
    }
}
