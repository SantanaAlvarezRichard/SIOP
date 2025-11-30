using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;

namespace Claro.SIOP.Negocios
{
    public class clbcCac
    {
        public List<clbeCac> BusquedaCacs(clbeCac s)
        {
            return new cldalcCac().BusquedaCacs(s); 
        }


        // GB - MARZO 2014 ****************************************
        public List<clbeCac> BusquedaCAC_Mant(clbeCac s)
        {
            return new cldalcCac().BusquedaCAC_Mant(s);
        }

        public Int32 ObtenerCodigo()
        {
            return new cldalcCac().ObtenerCodigo();
        }

        public clbeAuditReportConcil Agregar(clbeCac i,String ip, String hostname)
        {
            return new cldalcCac().Agregar(i, ip, hostname);
        }

        public clbeAuditReportConcil Modificar(clbeCac u, String ip, String hostname)
        {
            return new cldalcCac().Modificar(u, ip, hostname);
        }

        public clbeAuditReportConcil Eliminar(Int32 id)
        {
            return new cldalcCac().Eliminar(id);
        }
        //--

    }
}
