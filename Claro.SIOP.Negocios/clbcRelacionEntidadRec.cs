using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcRelacionEntidadRec
    {
        // GB - MARZO 2014 ****************************************
        public List<clbeRelacionEntidadRec> LLenarComboEntidadRec(clbeRelacionEntidadRec s)
        {
            return new cldalcRelacionEntidadRec().LLenarComboEntidadRec(s);
        }

        public List<clbeRelacionEntidadRec> BusquedaRelacionEntidadRec(clbeRelacionEntidadRec s)
        {
            return new cldalcRelacionEntidadRec().BusquedaRelacionEntidadRec(s);
        }

        public Int32 ObtenerCodigo()
        {
            return new cldalcRelacionEntidadRec().ObtenerCodigo();
        }

        public clbeAuditReportConcil Agregar(clbeRelacionEntidadRec i, String ip, String hostname)
        {
            return new cldalcRelacionEntidadRec().Agregar(i, ip, hostname);
        }

        public clbeAuditReportConcil Modificar(clbeRelacionEntidadRec u, String ip, String hostname)
        {
            return new cldalcRelacionEntidadRec().Modificar(u, ip, hostname);
        }

        public clbeAuditReportConcil Eliminar(Int32 id)
        {
            return new cldalcRelacionEntidadRec().Eliminar(id);
        }
    }
}
