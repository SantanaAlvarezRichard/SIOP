using System;
using System.Collections;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using System.Data;

namespace Claro.SIOP.Negocios
{
    public class clbcSeguridadNegocios
    {
        public clbcSeguridadNegocios()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public ArrayList ListaOpcionesUsuario(string Usuario, string Aplicacion)
        {
            cldalcSeguridadDatos oSeguridad = new cldalcSeguridadDatos();
            return oSeguridad.ListaOpcionesUsuario(Usuario, Aplicacion);
        }

        public DataTable ListaOpcionesPaginaUsuario(int Usuario, int Aplicacion)
        {
            cldalcSeguridadDatos oSeguridad = new cldalcSeguridadDatos();
            return oSeguridad.ListaOpcionesPaginaUsuario(Usuario, Aplicacion);
        }

        public bool registrarAuditoria(string vTransaccion, string vServicio, string vIPCliente, string vNombreCliente, string vIPServidor,
            string vNombreServidor, string vCuentaUsuario, string vTelefono, string vMonto, string vTexto)
        {
            cldalcSeguridadDatos oSeguridad = new cldalcSeguridadDatos();
            return oSeguridad.registrarAuditoria(vTransaccion, vServicio, vIPCliente, vNombreCliente, vIPServidor, vNombreServidor,
                vCuentaUsuario, vTelefono, vMonto, vTexto);
        }

        public clbeUsuario datosUsuarioLogin(string pStrUserLogin, string pStrCodAplicacion)
        {
            cldalcSeguridadDatos oSeguridad = new cldalcSeguridadDatos();
            return oSeguridad.datosUsuarioLogin(pStrUserLogin, pStrCodAplicacion);
        }
    }
}
