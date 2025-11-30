using System;
using System.Data;

using System.Reflection;
using System.Runtime.InteropServices;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using Claro.SIOP.Common;
using System.Web;
using log4net;
using System.Configuration;
using System.Net;
using System.Net.Sockets;
using System.Globalization;

namespace Claro.SIOP.Negocios
{


    public class clbcActualizacionFecha
    {
        public cldalcActualizacionFecha ObjDatos;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcActualizacionFecha));


        public bool ValidarFacturador(string documento , string facturador)
        {

             List<string> LstSeries = new List<string>();

            if (facturador.Equals("BSCSIX"))
            {
                string SeriesValidasBSCSIX =  ConfigurationManager.AppSettings["Series_Recibo_BSCSIX"];

                LstSeries = SeriesValidasBSCSIX.Split(';').ToArray().ToList();

                return (LstSeries.Count(x => x.Contains(documento.Substring(0, 4))) > 0 ? true : false);
                
            }
            else
            {
                string SeriesValidasBSCS7 = ConfigurationManager.AppSettings["Series_Recibo_BSCS7"];

                LstSeries = SeriesValidasBSCS7.Split(';').ToArray().ToList();

                return (LstSeries.Count(x => x.Contains(documento.Substring(0, 4))) > 0 ? true : false);
            }
        
        }

        public List<clbeActualizacionFecha> ObtenerRecibos(List<clbeActualizacionFecha> lstRecibosFront, string facturador)
        {
            List<clbeActualizacionFecha> lstRecibos = new List<clbeActualizacionFecha>();
 
            lstRecibos = lstRecibosFront.Where(x => ValidarFacturador(x.Documento, facturador)).ToList();
            
            return lstRecibos;
        
        }

       public void CargaFechasTablaBSCS(ref List<clbeActualizacionFecha> Item, string pCadenaLog4Net, int cantMaxima, ref string mensaje, ref Int32 codigo)
        {


            List<clbeActualizacionFecha> lstRecibosBSCSIX = new List<clbeActualizacionFecha>();
            List<clbeActualizacionFecha> lstRecibosBSCS7 = new List<clbeActualizacionFecha>();

            lstRecibosBSCSIX = ObtenerRecibos(Item, "BSCSIX");
            lstRecibosBSCS7 = ObtenerRecibos(Item, "BSCS7");

            HttpContext.Current.Session["LstRecibosBSCSIX"] = lstRecibosBSCSIX;
            HttpContext.Current.Session["LstRecibosBSCS7"] = lstRecibosBSCS7;
             
            ObjDatos = new cldalcActualizacionFecha();
            log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - CargaFechasTablaBSCS() - Business")));

            int intBucle = 0;
            if (lstRecibosBSCS7.Count > cantMaxima) intBucle = cantMaxima; else intBucle = lstRecibosBSCS7.Count;
            ObjDatos.borrarTemporal(pCadenaLog4Net);

            for (int i = 0; i < intBucle; i++)
            {
                try
                {                   
                    clbeActualizacionFecha objActualizacionFecha = new clbeActualizacionFecha();

                    objActualizacionFecha = lstRecibosBSCS7[i];  
                    ObjDatos.ProcesoCargaTablaBSCS(ref objActualizacionFecha, pCadenaLog4Net);                  
                         
                }
                catch (Exception ex)
                {
                    log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - validarRegistrobyBSCS() - Business", ex)));
                    throw ex;
                }
            }
        }

       public List<clbeActualizacionFecha> ActualizarFechas(string pCadenaLog4Net)
       {
           ObjDatos = new cldalcActualizacionFecha();
           List<clbeActualizacionFecha> result = null;
           
           try
           {
               result = new List<clbeActualizacionFecha>();
               result = ObjDatos.ActualizarFechas(pCadenaLog4Net);
               if (result == null) result = new List<clbeActualizacionFecha>();
           }
           catch (Exception ex)
           {
               log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - validarRegistrobyBSCS() - Business", ex)));
               throw ex;
           }
           return result;
       }

       public void CargaFechasTablaSGA(ref List<clbeActualizacionFecha> Item, string pCadenaLog4Net, int cantMaxima, ref string mensaje, ref Int32 codigo)
       {
           ObjDatos = new cldalcActualizacionFecha();
           log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - CargaFechasTablaSGA() - Business")));
           int intBucle = 0;

           string mensajerespuesta="";
           Int32 codigorespuesta=0;

           if (Item.Count > cantMaxima) intBucle = cantMaxima; else intBucle = Item.Count;
           ObjDatos.borrarTemporalSGA(pCadenaLog4Net, ref mensajerespuesta, ref codigorespuesta);

           if (codigorespuesta == -1)
           {
               codigo = codigorespuesta;
               mensaje = mensajerespuesta;
           }
           else
           {
               for (int i = 0; i < intBucle; i++)
               {
                   try
                   {
                       clbeActualizacionFecha objActualizacionFecha = new clbeActualizacionFecha();
                       objActualizacionFecha = Item[i];
                      
                       ObjDatos.ProcesoCargaTablaSGA(ref objActualizacionFecha, pCadenaLog4Net);
                       Item[i] = objActualizacionFecha;
                   }
                   catch (Exception ex)
                   {
                       log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - validarRegistrobySGA() - Business", ex)));
                       throw ex;
                   }
               }
           }

           

       }
       
       public List<clbeActualizacionFecha> ActualizarFechasSGA(string pCadenaLog4Net)
       {
           ObjDatos = new cldalcActualizacionFecha();
           List<clbeActualizacionFecha> result = null;

           try
           {
               result = new List<clbeActualizacionFecha>();
               result = ObjDatos.ActualizarFechasSGA(pCadenaLog4Net);
               if (result == null) result = new List<clbeActualizacionFecha>();
           }
           catch (Exception ex)
           {
               log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - validarRegistrobySGA() - Business", ex)));
               throw ex;
           }
           return result;
       }

       /*JCORTEZ 25/02/2012 */
       public List<clbeActualizacionFecha> ActualizarFechasBSCS9(List<clbeActualizacionFecha> Item, string pCadenaLog4Net, ref string mensaje, ref Int32 codigo)
       {

           List<clbeActualizacionFecha> lstErrorBSCS9 = null;
           lstErrorBSCS9 = new List<clbeActualizacionFecha>();


           return lstErrorBSCS9;
       
       }


       public List<clbeActualizacionFecha> ActualizarFechasOAC(ref List<clbeActualizacionFecha> Item, string pCadenaLog4Net, int cantMaxima, ref string mensaje, ref Int32 codigo)
       {
           List<clbeActualizacionFecha> result = null;
           result = new List<clbeActualizacionFecha>();

           List<clbeActualizacionFecha> resultAux = null;  
          
           ObjDatos = new cldalcActualizacionFecha();
           log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ActualizarFechasOAC() - Business")));
           int intBucle = 0;
           int contador = 0;
           if (Item.Count > cantMaxima) intBucle = cantMaxima; else intBucle = Item.Count;
        
           foreach (clbeActualizacionFecha RegistroOac in Item)   
           {
               try
               {
                   contador = contador +  1 ;

                   resultAux = new List<clbeActualizacionFecha>();

                   clbeActualizacionFecha objActualizacionFecha = new clbeActualizacionFecha();

                   objActualizacionFecha = RegistroOac;            

                   resultAux = ObjDatos.ActualizarFechasOAC(ref objActualizacionFecha, pCadenaLog4Net);

                    log.Info(string.Format("[" + pCadenaLog4Net + "] - ActualizarFechasOAC() :[{0}][{1}]", "resultAux.Count", resultAux.Count));

                    if (resultAux.Count > 0)
                    {
                        log.Info(string.Format("[" + pCadenaLog4Net + "] - ActualizarFechasOAC() :[{0}][{1}][{2}]", "Customer ID", objActualizacionFecha.CustomerId, "Error OAC"));
                        resultAux[0].Tipo_Error = "OAC";
                        result.Insert(result.Count, resultAux[0]);
                    }

                   if (result == null) result = new List<clbeActualizacionFecha>();
                    
                   if (contador >= cantMaxima) break;
               }
               catch (Exception ex)
               {
                   RegistroOac.Estado_Desc = ex.Message.ToString() + "/ Error en OAC";
                   RegistroOac.Tipo_Error = "OAC";
                   result.Add(RegistroOac); 
                   log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ActualizarFechasOAC() - Business", ex)));
               }

           }

           return result;
       }

       public void ConsultarEstadoRegistro(string pCadenaLog4Net, int idregistro, ref Int32 estado, ref Int32 codigo, ref string mensaje)
       {
           ObjDatos = new cldalcActualizacionFecha();
           log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ConsultarEstadoRegistro() - Business")));
           
            try
            {
                clbeActualizacionFecha objActualizacionFecha = new clbeActualizacionFecha();
                ObjDatos.ConsultarEstadoRegistro(pCadenaLog4Net, idregistro, ref estado, ref codigo, ref mensaje);
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ConsultarEstadoRegistro() - Business", ex)));
            }
              



       }

       public void ActualizaEstadoRegistro(string pCadenaLog4Net, int idregistro, ref Int32 estado, ref Int32 codigo, ref string mensaje)
       {
           ObjDatos = new cldalcActualizacionFecha();
           log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ActualizaEstadoRegistro() - Business")));

           try
           {
               clbeActualizacionFecha objActualizacionFecha = new clbeActualizacionFecha();
               ObjDatos.ActualizaEstadoRegistro(pCadenaLog4Net, idregistro, ref estado, ref codigo, ref mensaje);
           }
           catch (Exception ex)
           {
               log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ActualizaEstadoRegistro() - Business", ex)));
           }




       }

    }
}
