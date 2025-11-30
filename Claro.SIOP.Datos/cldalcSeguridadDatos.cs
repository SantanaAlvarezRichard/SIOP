using System;
using System.Collections;
using Claro.SIOP.Entidades;
using System.Configuration;
using Claro.SIOP.WS;
using System.Data;
using log4net;

namespace Claro.SIOP.Datos
{
    public class cldalcSeguridadDatos
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcMontoAjuste));

        public cldalcSeguridadDatos() { }

        public ArrayList ListaOpcionesUsuario(string Usuario, string Aplicacion)
        {
            ArrayList salida = new ArrayList();
            int i = 0;
            int j = 0;
            int k = 0;
            int l = 0;

            WS.WSSeguridad.EbsAuditoriaService oservice = new WS.WSSeguridad.EbsAuditoriaService();
            WS.WSSeguridad.OpcionesUsuarioRequest oservicereq = new WS.WSSeguridad.OpcionesUsuarioRequest();
            WS.WSSeguridad.OpcionesUsuarioResponse oserviceresp = new WS.WSSeguridad.OpcionesUsuarioResponse();
            oservice.Url = ConfigurationManager.AppSettings["strRutaWSAuditoria"];
            oservice.Credentials = System.Net.CredentialCache.DefaultCredentials;

            oservicereq.usuario = Usuario;
            oservicereq.aplicacion = Aplicacion;

            oserviceresp = oservice.leerOpcionesPorUsuario(oservicereq);

            if (oserviceresp.menues.menuItem.Length >= 1)
            {

                for (i = 0; i < oserviceresp.menues.menuItem.Length; i++)
                {
                    clbeWSMenu omenu = new clbeWSMenu();
                    omenu.abreviatura = oserviceresp.menues.menuItem[i].datosMenu.abreviatura;
                    omenu.aplicacion = oserviceresp.menues.menuItem[i].datosMenu.aplicacion;
                    omenu.descripcion = oserviceresp.menues.menuItem[i].datosMenu.descripcion;
                    omenu.nivel = oserviceresp.menues.menuItem[i].datosMenu.nivel;
                    omenu.nivelPadre = oserviceresp.menues.menuItem[i].datosMenu.nivelPadre;
                    omenu.opcion = oserviceresp.menues.menuItem[i].datosMenu.opcion;
                    omenu.orden = oserviceresp.menues.menuItem[i].datosMenu.orden;
                    omenu.otro = oserviceresp.menues.menuItem[i].datosMenu.otro;
                    omenu.padre = oserviceresp.menues.menuItem[i].datosMenu.padre;
                    omenu.pagina = oserviceresp.menues.menuItem[i].datosMenu.pagina;
                    salida.Add(omenu);
                    if (oserviceresp.menues.menuItem[i].padres.padreItem.Length > 0)
                    {

                        for (j = 0; j < oserviceresp.menues.menuItem[i].padres.padreItem.Length; j++)
                        {

                            clbeWSMenu omenu1 = new clbeWSMenu();

                            omenu1.abreviatura = oserviceresp.menues.menuItem[i].padres.padreItem[j].datosPadre.abreviatura;
                            omenu1.aplicacion = oserviceresp.menues.menuItem[i].padres.padreItem[j].datosPadre.aplicacion;
                            omenu1.descripcion = oserviceresp.menues.menuItem[i].padres.padreItem[j].datosPadre.descripcion;
                            omenu1.nivel = oserviceresp.menues.menuItem[i].padres.padreItem[j].datosPadre.nivel;
                            omenu1.nivelPadre = oserviceresp.menues.menuItem[i].padres.padreItem[j].datosPadre.nivelPadre;
                            omenu1.opcion = oserviceresp.menues.menuItem[i].padres.padreItem[j].datosPadre.opcion;
                            omenu1.orden = oserviceresp.menues.menuItem[i].padres.padreItem[j].datosPadre.orden;
                            omenu1.otro = oserviceresp.menues.menuItem[i].padres.padreItem[j].datosPadre.otro;
                            omenu1.padre = oserviceresp.menues.menuItem[i].padres.padreItem[j].datosPadre.padre;
                            omenu1.pagina = oserviceresp.menues.menuItem[i].padres.padreItem[j].datosPadre.pagina;
                            salida.Add(omenu1);
                            if (omenu1.opcion != null)
                            {
                                try
                                {
                                    if (oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem != null) //> 0)
                                    {

                                        for (k = 0; k < oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem.Length; k++)
                                        {
                                            clbeWSMenu omenu2 = new clbeWSMenu();
                                            omenu2.abreviatura = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].datosHijos.abreviatura;
                                            omenu2.aplicacion = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].datosHijos.aplicacion;
                                            omenu2.descripcion = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].datosHijos.descripcion;
                                            omenu2.nivel = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].datosHijos.nivel;
                                            omenu2.nivelPadre = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].datosHijos.nivelPadre;
                                            omenu2.opcion = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].datosHijos.opcion;
                                            omenu2.orden = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].datosHijos.orden;
                                            omenu2.otro = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].datosHijos.otro;
                                            omenu2.padre = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].datosHijos.padre;
                                            omenu2.pagina = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].datosHijos.pagina;
                                            salida.Add(omenu2);

                                            if (omenu2.opcion != null) 
                                            {
                                                try
                                                {
                                                    if (oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].nietos.nietoItem != null) //> 0)
                                                    {

                                                        for (l = 0; l < oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].nietos.nietoItem.Length; l++)
                                                        {

                                                            clbeWSMenu omenu3 = new clbeWSMenu();
                                                            omenu3.abreviatura = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].nietos.nietoItem[l].nieto.abreviatura;
                                                            omenu3.aplicacion = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].nietos.nietoItem[l].nieto.aplicacion;
                                                            omenu3.descripcion = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].nietos.nietoItem[l].nieto.descripcion;
                                                            omenu3.nivel = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].nietos.nietoItem[l].nieto.nivel;
                                                            omenu3.nivelPadre = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].nietos.nietoItem[l].nieto.nivelPadre;
                                                            omenu3.opcion = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].nietos.nietoItem[l].nieto.opcion;
                                                            omenu3.orden = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].nietos.nietoItem[l].nieto.orden;
                                                            omenu3.otro = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].nietos.nietoItem[l].nieto.otro;
                                                            omenu3.padre = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].nietos.nietoItem[l].nieto.padre;
                                                            omenu3.pagina = oserviceresp.menues.menuItem[i].padres.padreItem[j].hijos.hijoItem[k].nietos.nietoItem[l].nieto.pagina;
                                                            salida.Add(omenu3);

                                                        }
                                                    }
                                                }

                                                catch (Exception e)
                                                {
                                                    throw e;
                                                }
                                            } 

                                        }
                                    }
                                }

                                catch (Exception e)
                                {
                                    throw e;
                                }
                            }
                        }
                    }
                }
            }
            return salida;
        }

        public DataTable ListaOpcionesPaginaUsuario(int Usuario, int Aplicacion)
        {
            string ubicacion = "Claro.SIOP.Datos - cldalcSeguridadDatos - ListaOpcionesPaginaUsuario";
            DataTable salida = new DataTable();
            DataRow drow;

            int i = 0;
            try
            {
            
                WS.WSSeguridad.EbsAuditoriaService oservice = new WS.WSSeguridad.EbsAuditoriaService();
                WS.WSSeguridad.PaginaOpcionesUsuarioRequest oservicereq = new WS.WSSeguridad.PaginaOpcionesUsuarioRequest();
                WS.WSSeguridad.PaginaOpcionesUsuarioResponse oserviceresp = new WS.WSSeguridad.PaginaOpcionesUsuarioResponse();

                oservice.Url = ConfigurationManager.AppSettings["strRutaWSAuditoria"];
                oservice.Credentials = System.Net.CredentialCache.DefaultCredentials;

                oservicereq.user = Usuario;
                oservicereq.aplicCod = Aplicacion;

                oserviceresp = oservice.leerPaginaOpcionesPorUsuario(oservicereq);

                salida.Columns.Add("CLAVE", typeof(string));
                salida.Columns.Add("OPCICCOD", typeof(string));
                salida.Columns.Add("OPCICDES", typeof(string));

                for (i = 0; i < oserviceresp.listaOpciones.Length; i++)
                {

                    drow = salida.NewRow();

                    drow["CLAVE"] = oserviceresp.listaOpciones[i].clave;
                    drow["OPCICCOD"] = oserviceresp.listaOpciones[i].opcicCod;
                    drow["OPCICDES"] = oserviceresp.listaOpciones[i].opcicDes;

                    salida.Rows.Add(drow);
                                
                }
            }
            catch (Exception ex)
            {
                log.Error(ubicacion + " | " + ex.Message.ToString());
            }    

            return salida;
        }

        public bool registrarAuditoria(string vTransaccion,
            string vServicio,
            string vIPCliente,
            string vNombreCliente,
            string vIPServidor,
            string vNombreServidor,
            string vCuentaUsuario,
            string vTelefono,
            string vMonto,
            string vTexto)
        {
            bool Respuesta = false;
            WS.WSSeguridad.EbsAuditoriaService objAuditoria = new WS.WSSeguridad.EbsAuditoriaService();
            WS.WSSeguridad.RegistroRequest objRequestAuditoria = new WS.WSSeguridad.RegistroRequest();
            WS.WSSeguridad.RegistroResponse objResponseAuditoria = new WS.WSSeguridad.RegistroResponse();

            objAuditoria.Url = ConfigurationManager.AppSettings["strRutaWSAuditoria"];
            objAuditoria.Credentials = System.Net.CredentialCache.DefaultCredentials;

            objRequestAuditoria.transaccion = vTransaccion;
            objRequestAuditoria.servicio = vServicio;
            objRequestAuditoria.ipCliente = vIPCliente;
            objRequestAuditoria.nombreCliente = vNombreCliente;
            objRequestAuditoria.ipServidor = vIPServidor;
            objRequestAuditoria.nombreServidor = vNombreServidor;
            objRequestAuditoria.cuentaUsuario = vCuentaUsuario;
            objRequestAuditoria.telefono = vTelefono;
            objRequestAuditoria.monto = vMonto;
            objRequestAuditoria.texto = vTexto;

            objResponseAuditoria = objAuditoria.registroAuditoria(objRequestAuditoria);

            string strResultado = objResponseAuditoria.resultado;

            //0-Error    1-Éxito
            if (objResponseAuditoria.estado == "0")
            {
                Respuesta = false;
            }
            else
            {
                Respuesta = true;
            }
            return Respuesta;
        }

        public clbeUsuario datosUsuarioLogin(string pStrUserLogin, string pStrCodAplicacion)
        {
            WS.WSSeguridad.EbsAuditoriaService oservice = new WS.WSSeguridad.EbsAuditoriaService();
            WS.WSSeguridad.AccesoRequest oservicereq = new WS.WSSeguridad.AccesoRequest();
            WS.WSSeguridad.AccesoResponse oserviceresp = new WS.WSSeguridad.AccesoResponse();

            oservice.Url = ConfigurationManager.AppSettings["strRutaWSAuditoria"];
            oservice.Credentials = System.Net.CredentialCache.DefaultCredentials;

            oservicereq.usuario = pStrUserLogin;
            oservicereq.aplicacion = pStrCodAplicacion;

            oserviceresp = oservice.leerDatosUsuario(oservicereq);

            clbeUsuario oUsuario;

            if (oserviceresp.resultado.estado.ToString() == "1")
            {
                oUsuario = new clbeUsuario();
                oUsuario.Resultado = oserviceresp.resultado.estado;
                oUsuario.Login = pStrUserLogin;
                oUsuario.Nombre = oserviceresp.empleado.nombres;
                oUsuario.Apellidos = oserviceresp.empleado.paterno + " " + oserviceresp.empleado.materno;
                oUsuario.NombreCompleto = oserviceresp.empleado.nombres + " " + oserviceresp.empleado.paterno + " " + oserviceresp.empleado.materno;
                oUsuario.AreaUsuario = oserviceresp.empleado.descripcionArea;
                oUsuario.AreaID = oserviceresp.empleado.codigoArea;
                oUsuario.Email = oserviceresp.empleado.correo;

                for (int i = 0; i < oserviceresp.auditoria.AuditoriaItem.item.Length; i++)
                {
                    oUsuario.UsuarioId = oserviceresp.auditoria.AuditoriaItem.item[i].codigo;
                    oUsuario.Perfil = oserviceresp.auditoria.AuditoriaItem.item[i].perfil;
                }
            }
            else
            {
                oUsuario = null;
            }

            return oUsuario;

        }
    }
}
