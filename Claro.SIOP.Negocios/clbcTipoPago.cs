using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcTipoPago
    {
        public List<clbeTipoPago> ListarTipoPagoActivos()
        {
            return new cldalcTipoPago().ListarTipoPagoActivos();
        }

        public List<clbeTipoPago> BusquedaTipoPagoActivos(clbeTipoPago e)
        {
            return new cldalcTipoPago().BusquedaTipoPagoActivos(e);
        }

        public Int32 ObtenerCodigo()
        {
            return new cldalcTipoPago().ObtenerCodigo();
        }

        public clbeAuditReportConcil Agregar(clbeTipoPago i, String ip, String hostname)
        {             
            return new cldalcTipoPago().Agregar(i,ip,hostname);
        }

        public clbeAuditReportConcil Modificar(clbeTipoPago u, String ip, String hostname)
        {
            return new cldalcTipoPago().Modificar(u, ip, hostname);
        }

        public clbeAuditReportConcil Eliminar(string idServicio)
        {
            return new cldalcTipoPago().Eliminar(idServicio);
        }

       
    }
}
