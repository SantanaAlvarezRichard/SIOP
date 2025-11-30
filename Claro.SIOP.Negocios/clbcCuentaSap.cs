using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcCuentaSap
    {

        public List<clbeCuentaSap> BusquedaCuentasSap(clbeCuentaSap e)
        {
            return new cldalcCuentaSap().BusquedaCuentasSap(e);
        }

        public List<clbeEntidad> LLenarComboOrigen(clbeEntidad e)
        {
            return new cldalcCuentaSap().LLenarComboOrigen(e);
        }

        public clbeAuditReportConcil Agregar(clbeCuentaSap i, String ip, String hostname)
        {
            return new cldalcCuentaSap().Agregar(i, ip, hostname);
        }

        public clbeAuditReportConcil Modificar(clbeCuentaSap u, String ip, String hostname)
        {
            return new cldalcCuentaSap().Modificar(u, ip, hostname);
        }

        public clbeAuditReportConcil Eliminar(Int32 id)
        {
            return new cldalcCuentaSap().Eliminar(id);
        }
    }
}
