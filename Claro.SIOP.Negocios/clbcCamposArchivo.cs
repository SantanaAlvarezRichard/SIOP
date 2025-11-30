using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcCamposArchivo
    {
        public List<clbeCamposArchivo> BusquedaCamposArchivo(clbeCamposArchivo s)
        {
            return new cldalcCamposArchivo().BusquedaCamposArchivo(s);
        }

        public Int32 ObtenerCodigo()
        {
            return new cldalcCamposArchivo().ObtenerCodigo();
        }

        public clbeAuditReportConcil Agregar(clbeCamposArchivo i)
        {
            return new cldalcCamposArchivo().Agregar(i);
        }

        public clbeAuditReportConcil Modificar(clbeCamposArchivo u)
        {
            return new cldalcCamposArchivo().Modificar(u);
        }

        public clbeAuditReportConcil Eliminar(string id)
        {
            return new cldalcCamposArchivo().Eliminar(id);
        }
    }
}
