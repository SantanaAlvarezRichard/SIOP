using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcServicio
    {
        public List<clbeServicio> ListarServiciosActivos()
        {
            return new cldalcServicio().ListarServiciosActivos();
        }

        public List<clbeServicio> BusquedaServiciosActivos(clbeServicio e)
        {
            return new cldalcServicio().BusquedaServiciosActivos(e);
        }

        public Int32 ObtenerCodigo()
        {
            return new cldalcServicio().ObtenerCodigo();
        }

        public clbeAuditReportConcil Agregar(clbeServicio i)
        {             
            return new cldalcServicio().Agregar(i);
        }

        public clbeAuditReportConcil Modificar(clbeServicio u)
        {
            return new cldalcServicio().Modificar(u);
        }

        public clbeAuditReportConcil Eliminar(string idServicio)
        {
            return new cldalcServicio().Eliminar(idServicio);
        }

       
    }
}
