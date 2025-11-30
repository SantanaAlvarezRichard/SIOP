using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcComision
    {
        // GB - MARZO 2014 ****************************************
        public List<clbeComision> BusquedaComisiones(clbeComision s)
        {
            return new cldalcComision().BusquedaComisiones(s);  
        }

        public Int32 ObtenerCodigo()
        {
            return new cldalcComision().ObtenerCodigo();
        }

        public clbeAuditReportConcil Agregar(clbeComision i)
        {
            return new cldalcComision().Agregar(i);
        }

        public clbeAuditReportConcil Modificar(clbeComision u)
        {
            return new cldalcComision().Modificar(u);
        }

        public clbeAuditReportConcil Eliminar(Int32 id)
        {
            return new cldalcComision().Eliminar(id);
        }
        //--
    }
}
