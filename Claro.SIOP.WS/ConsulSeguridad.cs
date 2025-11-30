using System;
using System.Configuration;
using System.Collections;
using System.Net;
using log4net;
using Claro.SIOP.Entidades;

namespace Claro.SIOP.WS
{
	/// <summary>
	/// Descripción breve de ConsulSeguridad.
	/// </summary>
	public class ConsulSeguridad
	{
		public ConsulSeguridad(){}

        /// <summary>
        /// Lee las Opciones del Menú y las retorna en una lista
        /// </summary>
        /// <param name="idTrans"></param>
        /// <param name="IpAplicacion"></param>
        /// <param name="Aplicacion"></param>
        /// <param name="usuario"></param>
        /// <param name="appCod"></param>
        /// <param name="nivel"></param>
        /// <param name="opcPadre"></param>
        /// <param name="errorMsg"></param>
        /// <param name="codError"></param>
        /// <returns>ArrayList</returns>
        /// <remarks><list type="bullet">
        /// <item><Mot>Evaluación del Control Interno de códigos fuente.</Mot></item></list></remarks> 
		public ArrayList leerOpcionesMenu(ref string idTrans, string IpAplicacion, string Aplicacion, long usuario, long appCod, long nivel, long opcPadre, ref string errorMsg, ref string codError)
		{
			ArrayList lista = new ArrayList();
			try
			{
				ConsultaSeguridad.ConsultaSeguridad ConsSegur = new ConsultaSeguridad.ConsultaSeguridad();
                ConsSegur.Url = ConfigurationManager.AppSettings["strWebServiceDBAUDIT"];
				ConsSegur.Credentials = System.Net.CredentialCache.DefaultCredentials;				
				ConsultaSeguridad.menuType[] objMen;				
				codError = ConsSegur.leerOpcionesMenu(ref idTrans, IpAplicacion, Aplicacion, usuario, appCod, nivel, opcPadre, out errorMsg, out objMen);

				if (objMen != null)
				{
					for(int i=0; i< objMen.Length ; i++)
					{
                        Claro.SIOP.Entidades.clbeConsulSeguridad item = new Claro.SIOP.Entidades.clbeConsulSeguridad();
						item.APLICCOD = objMen[i].AplicCod;
						item.OPCCODPAD = objMen[i].OpcCodPad;
						item.OPCICCOD = objMen[i].OpcicCod;
						item.OPCICNIVPAD = objMen[i].OpcicNivPad;
						item.OPCICNIV = objMen[i].OpcicNiv;
						item.OPCICDES = objMen[i].OpcicDes;
						item.OPCICABREV = objMen[i].OpcicAbrev;
						item.OPCICNOMPAG = objMen[i].OpcicNomPag;
						item.OPCICNUMORD = objMen[i].OpcicNumOrd;
						item.OPCICD1 = objMen[i].OpcicD1;
						lista.Add(item);
					}
				}
			}
			catch(Exception e)
			{
   
				errorMsg = e.Message.ToString();
			}
			return lista;
		}

        /// <summary>
        /// _Retorna Lista con la Verificación de Usuario
        /// </summary>

		public ArrayList verificaUsuario(ref string idTrans, string IpAplicacion, string Aplicacion, string usuario, long appCod, ref string errorMsg, ref string codError)
		{
			ArrayList lista = new ArrayList();			
			try
			{
				ConsultaSeguridad.ConsultaSeguridad ConsSegur = new ConsultaSeguridad.ConsultaSeguridad();
				ConsSegur.Url = ConfigurationManager.AppSettings["strWebServiceDBAUDIT"];
				ConsSegur.Credentials = System.Net.CredentialCache.DefaultCredentials;
				ConsultaSeguridad.seguridadType[] objSeg;
				codError = ConsSegur.verificaUsuario(ref idTrans, IpAplicacion, Aplicacion, usuario, appCod, out errorMsg, out objSeg);
				
				if (objSeg != null)
				{
					for(int i=0; i< objSeg.Length ; i++)
					{
                        Claro.SIOP.Entidades.clbeConsulSeguridad item = new Claro.SIOP.Entidades.clbeConsulSeguridad();
						item.USUACCOD = objSeg[i].UsuacCod;
						item.PERFCCOD = objSeg[i].PerfcCod;
						item.USUACCODVENSAP = objSeg[i].UsuacCodVenSap;
						lista.Add(item);
					}
				}
				
			}
			catch(Exception e)
			{

				errorMsg = e.Message.ToString();
			}
			return lista;
		}
	}
}
