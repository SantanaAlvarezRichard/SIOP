using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.Datos;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcPrebilling
    {
        private cldalcPrebilling vldalc;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcPrebilling));

        public List<clbePrebilling> ListaCiclo(clbePrebilling rpt)
        {
            List<clbePrebilling> result = null;
            if (rpt == null)
                goto goto_out;
            try
            {
                result = new List<clbePrebilling>();
                vldalc = new cldalcPrebilling();

                result = vldalc.ListaCiclo(rpt);

                if (result == null)
                {
                    result = new List<clbePrebilling>();
                 }
            }
            catch (Exception ex)
            {
                result = null;
            }
        goto_out:
            return result;
        }

        public List<clbePrebilling> ListaServicios(clbePrebilling rpt)
        {
            List<clbePrebilling> result = null;
            if (rpt == null)
                goto goto_out;
            try
            {
                result = new List<clbePrebilling>();
                vldalc = new cldalcPrebilling();

                result = vldalc.ListaServicios(rpt);

                if (result == null)
                    result = new List<clbePrebilling>();
            }
            catch (Exception ex)
            {
                result = null;
            }
                goto_out:
                    return result;
        }

        public List<clbePrebilling> ListaOcc(clbePrebilling rpt)
        {
            List<clbePrebilling> result = null;
            if (rpt == null)
                goto goto_out;
            try
            {
                result = new List<clbePrebilling>();
                vldalc = new cldalcPrebilling();

                result = vldalc.ListaOcc(rpt);

                if (result == null)
                    result = new List<clbePrebilling>();
            }
            catch (Exception ex)
            {
                result = null;
            }
        goto_out:
            return result;
        }

        public List<clbePrebilling> ListaPlanes(clbePrebilling rpt)
        {
            List<clbePrebilling> result = null;
            if (rpt == null)
                goto goto_out;
            try
            {
                result = new List<clbePrebilling>();
                vldalc = new cldalcPrebilling();

                result = vldalc.ListaPlanes(rpt);

                if (result == null)
                    result = new List<clbePrebilling>();
            }
            catch (Exception ex)
            {
                result = null;
            }
        goto_out:
            return result;
        }

        public List<clbePrebilling> ListaCampanas15(clbePrebilling rpt)
        {
            List<clbePrebilling> result = null;
            if (rpt == null)
                goto goto_out;
            try
            {
                result = new List<clbePrebilling>();
                vldalc = new cldalcPrebilling();

                result = vldalc.ListaCampanas15(rpt);

                if (result == null)
                    result = new List<clbePrebilling>();
            }
            catch (Exception ex)
            {
                result = null;
            }
        goto_out:
            return result;
        }

        public List<clbePrebilling> ListaCampanas09(clbePrebilling rpt)
        {
            List<clbePrebilling> result = null;
            if (rpt == null)
                goto goto_out;
            try
            {
                result = new List<clbePrebilling>();
                vldalc = new cldalcPrebilling();

                result = vldalc.ListaCampanas09(rpt);

                if (result == null)
                    result = new List<clbePrebilling>();
            }
            catch (Exception ex)
            {
                result = null;
            }
        goto_out:
            return result;
        }

        public List<clbePrebilling> ListaTickler(clbePrebilling rpt)
        {
            List<clbePrebilling> result = null;
            if (rpt == null)
                goto goto_out;
            try
            {
                result = new List<clbePrebilling>();
                vldalc = new cldalcPrebilling();

                result = vldalc.ListaTickler(rpt);

                if (result == null)
                    result = new List<clbePrebilling>();
            }
            catch (Exception ex)
            {
                result = null;
            }
        goto_out:
            return result;
        }

        public List<clbePrebilling> ListaMotivo(clbePrebilling rpt)
        {
            List<clbePrebilling> result = null;
            if (rpt == null)
                goto goto_out;
            try
            {
                result = new List<clbePrebilling>();
                vldalc = new cldalcPrebilling();

                result = vldalc.ListaMotivo(rpt);

                if (result == null)
                    result = new List<clbePrebilling>();
            }
            catch (Exception ex)
            {
                result = null;
            }
        goto_out:
            return result;
        }

        public clbePrebilling InsertarDatos(clbePrebilling rpt)
        {
            clbePrebilling result = null;
            if (rpt == null)
                return result;

            result = new clbePrebilling();
            vldalc = new cldalcPrebilling();

            try
            {
                result = vldalc.InsertarDatos(rpt);

                if (result == null)
                    result = new clbePrebilling();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", rpt.cadenaLog4Net, "] Generación de Muestra - Prebilling Error: ", ex.Message.ToString())));
                result = new clbePrebilling();
            }
        goto_out:
                return result;
        }
    }
}
