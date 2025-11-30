using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcEntidadRec
    {
        // GB - MARZO 2014 ****************************************
        public List<clbeEntidadRec> BusquedaEntidadRec(clbeEntidadRec s)
        {
            return new cldalcEntidadRec().BusquedaEntidadRec(s);
        }

        public Int32 ObtenerCodigo()
        {
            return new cldalcEntidadRec().ObtenerCodigo();
        }

        public clbeAuditReportConcil Agregar(clbeEntidadRec i, String ip, String hostname)
        {
            return new cldalcEntidadRec().Agregar(i,ip,hostname);
        }

        public clbeAuditReportConcil Modificar(clbeEntidadRec u, String ip, String hostname)
        {
            return new cldalcEntidadRec().Modificar(u, ip, hostname);
        }

        public clbeAuditReportConcil Eliminar(Int32 id)
        {
            return new cldalcEntidadRec().Eliminar(id);
        }
    }
}
