using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcMedioPago
    {
        public List<clbeMedioPago> BusquedaMedioPago(clbeMedioPago s)
        {
            return new cldalcMedioPago().BusquedaMedioPago(s);
        }

        public clbeAuditReportConcil Agregar(clbeMedioPago i,String ip, String hostname)
        {
            return new cldalcMedioPago().Agregar(i, ip, hostname);
        }

        public clbeAuditReportConcil Modificar(clbeMedioPago u, String ip, String hostname)
        {
            return new cldalcMedioPago().Modificar(u,ip,hostname);
        }

        public clbeAuditReportConcil Eliminar(Int32 id)
        {
            return new cldalcMedioPago().Eliminar(id);
        }
    }
}
