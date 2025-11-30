using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbePrebilling
    {
        private string _CONTROL;
        private string _CICLO;
        private string _SERVICIOS;
        private string _OCC;
        private string _PLANES;
        private string _CAMPANAS;
        private string _CAMPANASBU;
        private string _TICKLER;
        private string _MOTIVO;
        private string _CODIGO;
        private string _DESCRIPCION;
        private string _PORCENTAJE;
        private string _cadenaLog4Net;
        private string _RPTA;
        private string _MSG;
        private DBNull _CODERR;
        private DBNull _MSGERR;

        public clbePrebilling()
        {
            _CONTROL = string.Empty;
            _CICLO = string.Empty;
            _SERVICIOS = string.Empty;
            _OCC = string.Empty;
            _PLANES = string.Empty;
            _CAMPANAS = string.Empty;
            _CAMPANASBU = string.Empty;
            _TICKLER = string.Empty;
            _MOTIVO = string.Empty;
            _CODIGO = string.Empty;
            _DESCRIPCION = string.Empty;
            _PORCENTAJE = string.Empty;
            _RPTA = string.Empty;
            _MSG = string.Empty;
            _CODERR = DBNull.Value;
            _MSGERR = DBNull.Value;
            _cadenaLog4Net = string.Empty;
        }

        public string CONTROL { set { _CONTROL = value; } get { return _CONTROL; } }
        public string CICLO { set { _CICLO = value; } get { return _CICLO; } }
        public string SERVICIOS { set { _SERVICIOS = value; } get { return _SERVICIOS; } }
        public string OCC { set { _OCC = value; } get { return _OCC; } }
        public string PLANES { set { _PLANES = value; } get { return _PLANES; } }
        public string CAMPANAS { set { _CAMPANAS = value; } get { return _CAMPANAS; } }
        public string CAMPANASBU { set { _CAMPANASBU = value; } get { return _CAMPANASBU; } }
        public string TICKLER { set { _TICKLER = value; } get { return _TICKLER; } }
        public string MOTIVO { set { _MOTIVO = value; } get { return _MOTIVO; } }
        public string CODIGO { set { _CODIGO = value; } get { return _CODIGO; } }
        public string DESCRIPCION { set { _DESCRIPCION = value; } get { return _DESCRIPCION; } }
        public string PORCENTAJE { set { _PORCENTAJE = value; } get { return _PORCENTAJE; } }
        public string RPTA { set { _RPTA = value; } get { return _RPTA; } }
        public string MSG { set { _MSG = value; } get { return _MSG; } }
        public DBNull CODERR { set { _CODERR = value; } get { return _CODERR; } }
        public DBNull MSGERR { set { _MSGERR = value; } get { return _MSGERR; } }
        public string cadenaLog4Net
        {
            get
            {
                if ((_cadenaLog4Net != null))
                {
                    return _cadenaLog4Net;
                }
                else
                {
                    return string.Empty;
                }
            }
            set
            {
                if ((value != null))
                {
                    _cadenaLog4Net = value;
                }
                else
                {
                    _cadenaLog4Net = string.Empty;
                }
            }
        }
    }
}
