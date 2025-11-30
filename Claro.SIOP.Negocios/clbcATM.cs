using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;


namespace Claro.SIOP.Negocios
{
    public class clbcATM
    {
        public List<clbeATM> BusquedaATMActivos(clbeATM e)
        {
            return new cldalcATM().BusquedaATMActivos(e);
        }

        public Int32 ObtenerCodigo()
        {
            return new cldalcATM().ObtenerCodigo();
        }

        public clbeAuditReportConcil Agregar(clbeATM i)
        {
            return new cldalcATM().Agregar(i);
        }

        public clbeAuditReportConcil Modificar(clbeATM u)
        {
            return new cldalcATM().Modificar(u);
        }

        public clbeAuditReportConcil Eliminar(string idATM)
        {
            return new cldalcATM().Eliminar(idATM);
        }
    }
}
