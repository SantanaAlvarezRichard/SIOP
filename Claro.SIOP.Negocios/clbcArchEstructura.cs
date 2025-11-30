using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcArchEstructura
    {
        // GB - 2014 ****************************************
        public List<clbeArchEstructura> BusquedaCabArchivo(clbeArchEstructura s)
        {
            return new cldalcArchEstructura().BusquedaArchEstructura(s);
        }

        public Int32 ObtenerCodigo()
        {
            return new cldalcArchEstructura().ObtenerCodigo();
        }

        public clbeAuditReportConcil Agregar(clbeArchEstructura i, String ip, String hostname)
        {
            return new cldalcArchEstructura().Agregar(i,ip,hostname);
        }

        public clbeAuditReportConcil Modificar(clbeArchEstructura u, String ip, String hostname)
        {
            return new cldalcArchEstructura().Modificar(u,ip,hostname);
        }

        public clbeAuditReportConcil Eliminar(clbeArchEstructura d)
        {
            return new cldalcArchEstructura().Eliminar(d);            
        }
    }
}
