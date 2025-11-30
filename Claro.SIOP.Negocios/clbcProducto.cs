using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcProducto
    {
        public List<clbeProducto> BusquedaProductosActivos(clbeProducto p)
        {
            return new cldalcProducto().BusquedaProductosActivos(p); 
        }

        public Int32 ObtenerCodigo()
        {
            return new cldalcProducto().ObtenerCodigo();
        }

        public clbeAuditReportConcil Agregar(clbeProducto i)
        {
            return new cldalcProducto().Agregar(i);
        }

        public clbeAuditReportConcil Modificar(clbeProducto u, string idServicio_old)
        {
            return new cldalcProducto().Modificar(u, idServicio_old);
        }

        public clbeAuditReportConcil Eliminar(Int32 idProducto, string idServicio)
        {
            return new cldalcProducto().Eliminar(idProducto,idServicio);
        }

    }
}
