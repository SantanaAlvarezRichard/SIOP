using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcOperador
    {

        public cldalcOperador vldalc;
        

        private static readonly ILog log = LogManager.GetLogger(typeof(clbcOperador));

        public List<clbeCuentaCorriente> consultarOperadorLdi(clbeCliente rpt)
        {         

            List<clbeCuentaCorriente> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcOperador();
                result = new List<clbeCuentaCorriente>();
                result = vldalc.consultarOperadorLdi(rpt);

                if (result == null)
                    { 
                        result = new List<clbeCuentaCorriente>(); 
                    }
                else
                    { 
                        clbeCuentaCorriente entidad = new clbeCuentaCorriente();
                        entidad.OperadorLdi = "00";
                        entidad.nombreOperadorLdi = "Todos";
                        result.Insert(0, entidad);
                    }
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", rpt.cadenaLog4Net, "] - consultarOperadorLdi Error: ", ex.Message)));
                result = null;
            }
            finally
            {
                vldalc = null;
            }

            return result;
        }

        public List<clbeCuentaCorriente> consultarOperadorLocal(clbeCliente rpt)
        {
            List<clbeCuentaCorriente> result = null;
            if (rpt == null)
                return result;

            try
                {
                    vldalc = new cldalcOperador();
                    result = new List<clbeCuentaCorriente>();

                    result = vldalc.consultarOperadorLocal(rpt);
                                  
                    if (result == null)
                    {
                        result = new List<clbeCuentaCorriente>();
                    }
                    else
                    {
                        clbeCuentaCorriente entidad = new clbeCuentaCorriente();
                        entidad.nombreOperadorLdi = "Todos";
                        entidad.OperadorLdi = "00";
                        result.Insert(0, entidad);
                    }


                }
            catch (Exception ex)
                {
                    log.Error(string.Concat(rpt.cadenaLog4Net, " [Error] :" ,ex.Message.ToString()));
                    result = null;    
                }
            return result;
        }

        public List<clbeCuentaCorriente> consultarOperadorCobil(clbeCliente rpt)
        {
            List<clbeCuentaCorriente> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcOperador();
                result = new List<clbeCuentaCorriente>();

                result = vldalc.consultarOperadorCobil(rpt);

                if (result == null)
                {
                    result = new List<clbeCuentaCorriente>();
                }
                else
                {
                    clbeCuentaCorriente entidad = new clbeCuentaCorriente();
                    entidad.nombreOperadorLdi = "Todos";
                    entidad.OperadorLdi = "00";
                    result.Insert(0, entidad);
                }


            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " [Error] :", ex.Message.ToString()));
                result = null;
            }
            return result;
        }

        public List<clbeCuentaCorriente> consultarOperadorLocalconNinguno(clbeCliente rpt)
        {
            List<clbeCuentaCorriente> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcOperador();
                result = new List<clbeCuentaCorriente>();

                result = vldalc.consultarOperadorLocal(rpt);

                if (result == null)
                {
                    result = new List<clbeCuentaCorriente>();
                }
                else
                {
                    clbeCuentaCorriente entidad;

                    entidad = new clbeCuentaCorriente();
                    entidad.nombreOperadorLdi = "[Todos]";
                    entidad.OperadorLdi = "00";
                    result.Insert(0, entidad);

                    entidad = new clbeCuentaCorriente();
                    entidad.nombreOperadorLdi = "[Seleccione]";
                    entidad.OperadorLdi = "";
                    result.Insert(0, entidad);

                }


            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }

        Salir:
            return result;
        }

        public List<clbeCuentaCorriente> consultarOperadorLocalSolo(clbeCliente rpt)
        {
            List<clbeCuentaCorriente> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcOperador();
                result = new List<clbeCuentaCorriente>();

                //if (String.IsNullOrEmpty(rpt.cadenaLog4Net))
                //    goto Salir;

                result = vldalc.consultarOperadorLocal(rpt);


                if (result == null)
                {
                    result = new List<clbeCuentaCorriente>();
                }


            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", rpt.cadenaLog4Net, "] - Operador Local Error: ", ex.Message)));
                result = null;
            }

        Salir:
            return result;
        }
        
        public List<clbeCuentaCorriente> consultarOperadorLocalconTodos(clbeCliente rpt)
        {
            List<clbeCuentaCorriente> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcOperador();
                result = new List<clbeCuentaCorriente>();

                result = vldalc.consultarOperadorLocalIdOperador(rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }
            return result;
        }


//nhuaringa 21092012 recarga Virtual

        public List<clbeCliente> consultarEntidadRec(clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcOperador();
                result = new List<clbeCliente>();

                result = vldalc.consultarEntidadRec(rpt);

                if (result == null)
                {
                    result = new List<clbeCliente>();
                }

            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " [Error] :", ex.Message.ToString()));
                result = null;
            }
            return result;
        }

        public List<clbeCliente> PagoxFechaEntidad(clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcOperador();
                result = new List<clbeCliente>();

                result = vldalc.PagoxFechaEntidad(rpt);

                if (result == null)
                {
                    result = new List<clbeCliente>();
                }

            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " [Error] :", ex.Message.ToString()));
                result = null;
            }
            return result;
        }

        public List<clbeCliente> SelRutaFTPxEntidad(clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcOperador();
                result = new List<clbeCliente>();

                result = vldalc.SelRutaFTPxEntidad(rpt);

                if (result == null)
                {
                    result = new List<clbeCliente>();
                }

            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " [Error] :", ex.Message.ToString()));
                result = null;
            }
            return result;
        }

        public List<clbeCliente> ReporteTotalxMes(clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcOperador();
                result = new List<clbeCliente>();

                result = vldalc.ReporteTotalxMes(rpt);

                if (result == null)
                {
                    result = new List<clbeCliente>();
                }

            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " [Error] :", ex.Message.ToString()));
                result = null;
            }
            return result;
        }

        public List<clbeCliente> ConsultaComparacion(clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcOperador();
                result = new List<clbeCliente>();

                result = vldalc.ConsultaComparacion(rpt);

                if (result == null)
                {
                    result = new List<clbeCliente>();
                }

            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " [Error] :", ex.Message.ToString()));
                result = null;
            }
            return result;
        }

        //nhuaringa acc cobranza
        public List<clbeCliente> consultarTipoAccion(clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcOperador();
                result = new List<clbeCliente>();

                result = vldalc.consultarTipoAccion(rpt);

                if (result == null)
                {
                    result = new List<clbeCliente>();
                }

            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " [Error] :", ex.Message.ToString()));
                result = null;
            }
            return result;
        }

        public List<clbeCliente> ObtenerRutaFTP(clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcOperador();
                result = new List<clbeCliente>();

                result = vldalc.ObtenerRutaFTP(rpt);

                if (result == null)
                {
                    result = new List<clbeCliente>();
                }

            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " [Error] :", ex.Message.ToString()));
                result = null;
            }
            return result;
        }

        //aotane 07.03.2013 Direccion de Facturacion
        public List<clbeCliente> consultarTipoArchivo(clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcOperador();
                result = new List<clbeCliente>();

                result = vldalc.consultarTipoArchivo(rpt);

                if (result == null)
                {
                    result = new List<clbeCliente>();
                }

            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " [Error] :", ex.Message.ToString()));
                result = null;
            }
            return result;
        }

    }
}
