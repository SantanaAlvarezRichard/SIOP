using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using log4net;

namespace Claro.SIOP.Common
{
    public class LogClaro
    {
        /// <summary>
        /// Permite registrar un Log
        /// </summary>
        /// <param name="log">Clase Log inicializada</param>
        /// <param name="ex">Excepción obtenida</param>
        public static void Registrar(ref ILog log, Exception ex)
        {
            Registrar(ref log, Comunes.EstadosLog.Ninguno, ex, string.Empty);
        }
        /// <summary>
        /// Permite registrar un Log
        /// </summary>
        /// <param name="log">Clase Log inicializada</param>
        /// <param name="strValor">Texto a registrar</param>
        public static void Registrar(ref ILog log, params string[] strValor)
        {
            Registrar(ref log, Comunes.EstadosLog.Ninguno, strValor);
        }
        /// <summary>
        /// Permite registrar un Log
        /// </summary>
        /// <param name="log">Clase Log inicializada</param>
        /// <param name="estadoLog">Estado a Informar</param>
        /// <param name="strValor">Texto a registrar</param>
        public static void Registrar(ref ILog log, Comunes.EstadosLog estadoLog, params string[] strValor)
        {
            Registrar(ref log, estadoLog, null, strValor);
        }
        /// <summary>
        /// Permite registrar un Log
        /// </summary>
        /// <param name="log">Clase Log inicializada</param>
        /// <param name="estadoLog">Estado a Informar</param>
        /// <param name="ex">Excepción obtenida</param>
        /// <param name="strValor">Texto a registrar</param>
        public static void Registrar(ref ILog log, Comunes.EstadosLog estadoLog, Exception ex, params string[] strValor)
        {
            try
            {
                if (log != null)
                {
                    //HttpContext.Current.Session[Comunes.CadenaAleatoria] = "xxxx";

                    string strSeparador = " - ";
                    string strEstado = String.Empty;
                    string strCadenaAleatoria = String.Empty;
                    string strMensajeError = String.Empty;
                    string strMensajePrincipal = String.Empty;
                    if (estadoLog != Comunes.EstadosLog.Ninguno) { strEstado = estadoLog.ToString() + strSeparador; }
                    if (ex != null) { strMensajeError = "Ocurrió un Error: " + ex.Message; }

                    strCadenaAleatoria = string.Concat("[", HttpContext.Current.Session[Comunes.CadenaAleatoria].ToString(), "]", strSeparador);
                    foreach (string valor in strValor)
                    {
                        strMensajePrincipal = string.Concat(strMensajePrincipal, valor, strSeparador);
                    }
                    if (strMensajePrincipal.EndsWith(strSeparador)) { strMensajePrincipal = strMensajePrincipal.Remove(strMensajePrincipal.Length - strSeparador.Length, strSeparador.Length); }

                    log.Info(string.Concat(strCadenaAleatoria, strEstado, strMensajePrincipal, strMensajeError));
                }
            }
            catch (Exception excep)
            {
                throw excep;
            }
        }


    }
}
