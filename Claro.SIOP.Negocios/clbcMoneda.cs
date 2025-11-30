using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcMoneda
    {
        // GB - MARZO 2014 ****************************************
        public List<clbeMoneda> BusquedaMonedasActivos(clbeMoneda m)
        {
            return new cldalcMoneda().BusquedaMonedasActivos(m);
        }

        public Int32 ObtenerCodigo()
        {
            return new cldalcMoneda().ObtenerCodigo();
        }

        public clbeAuditReportConcil Agregar(clbeMoneda i, String ip, String hostname)
        {
            return new cldalcMoneda().Agregar(i,ip, hostname);
        }

        public clbeAuditReportConcil Modificar(clbeMoneda u, String ip, String hostname)
        {
            return new cldalcMoneda().Modificar(u, ip, hostname);
        }

        public clbeAuditReportConcil Eliminar(Int32 idMoneda)
        {
            return new cldalcMoneda().Eliminar(idMoneda);
        }

    }
}
