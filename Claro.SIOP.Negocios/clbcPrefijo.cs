using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcPrefijo
    {
        public List<clbePrefijo> BusquedaPrefijos(clbePrefijo p)
        {
            return new cldalcPrefijo().BusquedaPrefijos(p); 
        }

        public clbeAuditReportConcil Agregar(clbePrefijo i,String ip, String hostname)
        {
            return new cldalcPrefijo().Agregar(i,ip,hostname);
        }

        public clbeAuditReportConcil Modificar(clbePrefijo u, String ip, String hostname)
        {
            return new cldalcPrefijo().Modificar(u, ip, hostname);
        }

        public clbeAuditReportConcil Eliminar(Int32 idPrefijo)
        {
            return new cldalcPrefijo().Eliminar(idPrefijo);
        }

    }
}
