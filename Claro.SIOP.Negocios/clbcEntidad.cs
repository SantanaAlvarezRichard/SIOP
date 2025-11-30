using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcEntidad
    {

        public cldalcEntidad vldalc;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcCiclo));


        public List<clbeEntidad> ListarEntidadesActivas(string _idServicio)
        {
            return new cldalcEntidad().ListarEntidadesActivas(_idServicio);
        }


        public List<clbeEntidad> consultarEntidadesActivas()
        {

            List<clbeEntidad> result = null;
            
            try
            {
                vldalc = new cldalcEntidad();
                result = new List<clbeEntidad>();

                //if (String.IsNullOrEmpty(rpt.cadenaLog4Net))
                //    goto Salir;

                result = vldalc.consultarEntidadesActivas();

                if (result == null) result = new List<clbeEntidad>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", "-", "] - Entidades Activas Error: ", ex.Message)));
                result = null;
            }

        //Salir:
            return result;
        }

        public List<clbeEntidad> consultarCacsActivas()
        {

            List<clbeEntidad> result = null;

            try
            {
                vldalc = new cldalcEntidad();
                result = new List<clbeEntidad>();

                //if (String.IsNullOrEmpty(rpt.cadenaLog4Net))
                //    goto Salir;

                result = vldalc.consultarCacsActivas();

                if (result == null) result = new List<clbeEntidad>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", "-", "] - Entidades Activas Error: ", ex.Message)));
                result = null;
            }

            //Salir:
            return result;
        }


        public List<clbeEntidad> consultarServiciosActivos()
        {

            List<clbeEntidad> result = null;

            try
            {
                vldalc = new cldalcEntidad();
                result = new List<clbeEntidad>();

                //if (String.IsNullOrEmpty(rpt.cadenaLog4Net))
                //    goto Salir;

                result = vldalc.consultarServiciosActivos();

                if (result == null) result = new List<clbeEntidad>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", "-", "] - Servicios Activas Error: ", ex.Message)));
                result = null;
            }

            //Salir:
            return result;
        }

        public List<clbeEntidad> consultarEntidadesActivasLDI()
        {

            List<clbeEntidad> result = null;

            try
            {
                vldalc = new cldalcEntidad();
                result = new List<clbeEntidad>();

                result = vldalc.consultarEntidadesActivasLDI();

                if (result == null) result = new List<clbeEntidad>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", "-", "] - Entidades Activas Error: ", ex.Message)));
                result = null;
            }

            return result;
        }
        
        public List<clbeEntidad> consultarCacsActivasLDI()
        {

            List<clbeEntidad> result = null;

            try
            {
                vldalc = new cldalcEntidad();
                result = new List<clbeEntidad>();

                result = vldalc.consultarCacsActivasLDI();

                if (result == null) result = new List<clbeEntidad>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", "-", "] - Entidades Activas Error: ", ex.Message)));
                result = null;
            }

            return result;
        }

        public List<clbeEntidad> consultarMedioPagoLDI() //AGAYOSO 27/09/2013
        {

            List<clbeEntidad> result = null;

            try
            {
                vldalc = new cldalcEntidad();
                result = new List<clbeEntidad>();

                result = vldalc.consultarMedioPagoLDI();

                if (result == null) result = new List<clbeEntidad>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", "-", "] - Entidades Activas Error: ", ex.Message)));
                result = null;
            }

            return result;
        }
        
    }
}
