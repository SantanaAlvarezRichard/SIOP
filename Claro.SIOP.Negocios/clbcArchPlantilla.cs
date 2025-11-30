using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcArchPlantilla
    {
        // GB - MARZO 2014 ****************************************
        public List<clbeArchPlantilla> BusquedaCabArchivo(clbeArchPlantilla s)
        {
            return new cldalcArchPlantilla().BusquedaCabArchivo(s);
        }

        public Int32 ObtenerCodigo()
        {
            return new cldalcArchPlantilla().ObtenerCodigo();
        }

        public clbeAuditReportConcil Agregar(clbeArchPlantilla i,String ip, String hostname)
        {
            return new cldalcArchPlantilla().Agregar(i,ip,hostname);
        }

        public clbeAuditReportConcil Modificar(clbeArchPlantilla u, String ip, String hostname)
        {
            return new cldalcArchPlantilla().Modificar(u, ip, hostname);
        }

        public clbeAuditReportConcil Eliminar(Int32 id)
        {
            return new cldalcArchPlantilla().Eliminar(id);
        }

        public Int32 OpcionHora(string _valor)
        {
            return new cldalcArchPlantilla().OpcionHora(_valor); 
        }
    }
}
