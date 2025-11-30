using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcAuditReportConcil
    {
        public Int32 InsertAudit(clbeAuditReportConcil a)
        {
            return new cldalcAuditReportConcil().InsertAudit(a); 
        }
    }
}
