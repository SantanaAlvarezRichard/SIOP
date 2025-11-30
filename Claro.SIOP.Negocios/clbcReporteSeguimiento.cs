using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcReporteSeguimiento
    {
        public List<clbeEstado> ListaEstados()
        {
            return new cldalcReporteSeguimiento().ListaEstados();
        }

        public List<clbeReporteSeguimiento> BusquedaSeguimiento(clbeReporteSeguimiento m) {
            return new cldalcReporteSeguimiento().BusquedaSeguimiento(m);
        }

        public List<clbeReporteSeguimientoDet> BusquedaSeguimientoDetalle(clbeReporteSeguimiento m) {
            return new cldalcReporteSeguimiento().BusquedaSeguimientoDetalle(m);
        }
    }
}
