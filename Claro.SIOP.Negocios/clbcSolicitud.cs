using System;
using System.Data;

using System.Reflection;
using System.Runtime.InteropServices;

//using System.EnterpriseServices;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{


    public class clbcSolicitud
    {
        public cldalcSolicitud ObjDatos;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcSolicitud));



        public void CargaMasivaAfiliacionDesafiliacion(ref List<clbeSolicitud> Item, string pCadenaLog4Net, int cantMaxima)
        {

            ObjDatos = new cldalcSolicitud();


            log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - CargaMasivaAfiliacionDesafiliacion() - Business")));

            int intBucle = 0;

            if (Item.Count > cantMaxima) intBucle = cantMaxima; else intBucle = Item.Count;

            for (int i = 0; i < intBucle; i++)
            {
                try
                {
                    clbeSolicitud objSolicitud = new clbeSolicitud();
                    objSolicitud = Item[i];
                    EntidadMoneda(ref objSolicitud);
                    ObjDatos.ProcesoAfiliacionDesafiliacion(ref objSolicitud, pCadenaLog4Net);
                    Item[i] = objSolicitud;
                }
                catch (Exception ex)
                {
                    log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - validarRegistrobyBSCS() - Business", ex)));
                }


            }


        }

        private void EntidadMoneda(ref clbeSolicitud objSolicitud)
        {
            int moneda = 0;
            if (!int.TryParse(objSolicitud.Moneda,out moneda))
            {
                cldalcSolicitud objDatos = new cldalcSolicitud();

                DataTable dt = objDatos.ListarEntidadMoneda(int.Parse(objSolicitud.Entidad_Bancaria));
                if (dt != null)
                {
                    DataRow[] dr = dt.Select(string.Concat("DESCRIPCION_LARGA='", objSolicitud.Moneda, "'"));
                    if (!dr.Length.Equals(0))
                    {
                        objSolicitud.Moneda = dr[0]["MONEDA"].ToString();
                    }
                }
            }
           objSolicitud.Numero_Cuenta= objSolicitud.Numero_Cuenta.Replace("-", string.Empty);
        }

        public void validarRegistrobyBSCS(ref List<clbeSolicitud> ListobjSolicitudIN, string pCadenaLog4Net)
        {

            ObjDatos = new cldalcSolicitud();


            try
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - validarRegistrobyBSCS() - Business")));


                for (int i = 0; i < ListobjSolicitudIN.Count; i++)
                {
                    clbeSolicitud objSolicitud = new clbeSolicitud();
                    objSolicitud = ListobjSolicitudIN[i];
                    EntidadMoneda(ref objSolicitud);
                    try
                    {
                    ObjDatos.validarRegistrobyBSCS(ref objSolicitud, pCadenaLog4Net);
                    }
                    catch
                    {
                        objSolicitud.Observacion = "Registro tiene un Formato Errado";
                        ListobjSolicitudIN[i] = objSolicitud;
                    }

                    ListobjSolicitudIN[i] = objSolicitud;

                }

            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - validarRegistrobyBSCS() - Business", ex)));
            }
            finally
            {
                ObjDatos = null;
            }


        }


        //public List<clbeCliente> ListadoClientes(int pTipo, string pCadenaLog4Net)
        //{

        //    List<clbeCliente> result = null;
        //    if (String.IsNullOrEmpty(pCadenaLog4Net))
        //        return result;

        //    try
        //    {
        //        log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ListadoClientes(", pTipo, ")")));
        //        vldalc = new cldalcCliente();
        //        result = new List<clbeCliente>();
        //        result = vldalc.ListadoClientes(pTipo, pCadenaLog4Net);
        //        if (result == null) result = new List<clbeCliente>();
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ListadoClientes(", pTipo, ") Error: ", ex)));
        //    }
        //    finally
        //    {
        //        vldalc = null;
        //    }
        //    return result;
        //}



        public List<clbeObjetoGenerico> ListarEntidad(string pTipo, string pCadenaLog4Net)
        {

            List<clbeObjetoGenerico> result = null;

            cldalcSolicitud Entidad = new cldalcSolicitud();

            try
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ListarEntidad(", pTipo, ")")));

                result = new List<clbeObjetoGenerico>();
                result = Entidad.ListarEntidad(pTipo, pCadenaLog4Net);
                if (result == null) result = new List<clbeObjetoGenerico>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ListarEntidad(", pTipo, ") Error: ", ex)));
            }
            finally
            {
                Entidad = null;
            }
            return result;

        }



        public List<clbeObjetoGenerico> ListarCiclo(string pCadenaLog4Net)
        {
            List<clbeObjetoGenerico> result = null;
            //if (String.IsNullOrEmpty(pCadenaLog4Net))
            //    return result;

            cldalcSolicitud Entidad = new cldalcSolicitud();

            try
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ListarCiclo()")));

                result = new List<clbeObjetoGenerico>();
                result = Entidad.ListarCiclo(pCadenaLog4Net);
                if (result == null) result = new List<clbeObjetoGenerico>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ListarCiclo() Error: ", ex)));
            }
            finally
            {
                Entidad = null;
            }
            return result;

        }

        public List<clbeEstatusAfiliacion> ListarStatusCuenta(int pEntidad, string pFecIni, string pFecFin, char pEstado, string pCiclo, string pCadenaLog4Net)
        {
            List<clbeEstatusAfiliacion> result = null;
            //if (String.IsNullOrEmpty(pCadenaLog4Net))
            //    return result;

            cldalcSolicitud Entidad = new cldalcSolicitud();

            try
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ListarStatusCuenta() -Business")));

                result = new List<clbeEstatusAfiliacion>();
                result = Entidad.ListarStatusCuenta(pEntidad, pFecIni, pFecFin, pEstado, pCiclo, pCadenaLog4Net);
                if (result == null) result = new List<clbeEstatusAfiliacion>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ListarStatusCuenta() -Business Error: ", ex)));
            }
            finally
            {
                Entidad = null;
            }
            return result;

        }


    }
}
