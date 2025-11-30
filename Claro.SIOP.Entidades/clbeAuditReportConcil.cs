using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeAuditReportConcil
    {
        public string pUsuario { get; set; }
        public string pAccion { get; set; }
        public string pForm { get; set; }
        public string pBoton { get; set; }
        public string pDescripReg { get; set; }
        public string pObservacion { get; set; }
        public string pMsgTecnico { get; set; }
        public Int32 pCodError { get; set; }
    }
}
