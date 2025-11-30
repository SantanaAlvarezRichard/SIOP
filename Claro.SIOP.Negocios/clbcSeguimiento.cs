using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcSeguimiento
    {

        /* Para reporte de consolidado de conciliación */
        public List<clbeSeguimiento> ListaLotesxFecha(clbeSeguimiento objEntSeguimiento)
        {
            return new cldalcSeguimiento().ListaLotesxFecha(objEntSeguimiento);
        }

        public List<clbeSeguimiento> ListaCodReprxLoteFecha(clbeSeguimiento objEntSeguimiento)
        {
            return new cldalcSeguimiento().ListaCodReprxLoteFecha(objEntSeguimiento);
        }

        public List<clbeSeguimiento> ListaEntidadxLoteFecha(clbeSeguimiento objEntSeguimiento)
        {
            return new cldalcSeguimiento().ListaEntidadxLoteFecha(objEntSeguimiento);
        }

        public List<clbeSeguimiento> ListaTipoPagoxEntidad(clbeSeguimiento objEntSeguimiento)
        {
            return new cldalcSeguimiento().ListaTipoPagoxEntidad(objEntSeguimiento);
        }

        public List<clbeSeguimiento> ListaImportesConsolidado(clbeSeguimiento objEntSeguimiento)
        {
            return new cldalcSeguimiento().ListaImportesConsolidado(objEntSeguimiento);
        }

        /* Para reporte de ingresos y anulaciones */
        public List<clbeSeguimiento> ListaLote_ErecCaj(clbeSeguimiento objEntSeguimiento)
        {
            return new cldalcSeguimiento().ListaLote_ErecCaj(objEntSeguimiento);
        }

        public List<clbeSeguimiento> ListaCodRepr_ErecCaj(clbeSeguimiento objEntSeguimiento)
        {
            return new cldalcSeguimiento().ListaCodRepr_ErecCaj(objEntSeguimiento);
        }

        public List<clbeSeguimiento> ListaEntidad_ErecCaj(clbeSeguimiento objEntSeguimiento)
        {
            return new cldalcSeguimiento().ListaEntidad_ErecCaj(objEntSeguimiento);
        }

        public List<clbeSeguimiento> ListaTipoPago_ErecCaj(clbeSeguimiento objEntSeguimiento)
        {
            return new cldalcSeguimiento().ListaTipoPago_ErecCaj(objEntSeguimiento);
        }

        public List<clbeSeguimiento> ListaReporteIngresAnul(clbeSeguimiento objEntSeguimiento)
        {
            return new cldalcSeguimiento().ListaReporteIngresAnul(objEntSeguimiento);
        }
    }
}
