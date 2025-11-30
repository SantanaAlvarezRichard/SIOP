using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeFecha
    {
        private string _accion;
        private string _fechaId;
        private string _anio;
        private string _mes;
        private string _dia;
        private string _estado;
        private string _cadenaLog4Net;
        private string _fec_cre;
        private string _user_cre;
        private string _fec_mod;
        private string _user_mod;

        private int _respuesta;
        private string _msgError;
        private string _mensaje;
        private string _Flag;
        //nhuaringa recarga virtual
        private string _codEntidad;
        private string _Entidad;
        private string _cantArchivos;
        private string _YYYYMM;
        private string _nomArchivo;

        public clbeFecha()
        {
            _accion = string.Empty;
            _fechaId = string.Empty;
            _anio = string.Empty;
            _mes = string.Empty;
            _dia = string.Empty;
            _estado = string.Empty;
            _cadenaLog4Net = string.Empty;
            _fec_cre = string.Empty;
            _user_cre = string.Empty;
            _fec_mod = string.Empty;
            _user_mod = string.Empty;

            _respuesta = 1;
            _Flag = string.Empty;
            _mensaje = string.Empty;
            _msgError = string.Empty;
            //nhuaringa recarga virtual
            _codEntidad = string.Empty;
            _Entidad = string.Empty;
            _cantArchivos = string.Empty;
            _YYYYMM = string.Empty;
            _nomArchivo = string.Empty;
        }
    

        //nhuaringa recarga virtual

        public string nomArchivo
        {
            get
            {
                if ((_nomArchivo != null))
                {
                    return _nomArchivo;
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
                    _nomArchivo = value;
                }
                else
                {
                    _nomArchivo = string.Empty;
                }
            }
        }

        public string YYYYMM
        {
            get
            {
                if ((_YYYYMM != null))
                {
                    return _YYYYMM;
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
                    _YYYYMM = value;
                }
                else
                {
                    _YYYYMM = string.Empty;
                }
            }
        }

        public string codEntidad
        {
            get
            {
                if ((_codEntidad != null))
                {
                    return _codEntidad;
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
                    _codEntidad = value;
                }
                else
                {
                    _codEntidad = string.Empty;
                }
            }
        }

        public string Entidad
        {
            get
            {
                if ((_Entidad != null))
                {
                    return _Entidad;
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
                    _Entidad = value;
                }
                else
                {
                    _Entidad = string.Empty;
                }
            }
        }

        public string cantArchivos
        {
            get
            {
                if ((_cantArchivos != null))
                {
                    return _cantArchivos;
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
                    _cantArchivos = value;
                }
                else
                {
                    _cantArchivos = string.Empty;
                }
            }
        }

        public string accion
        {
            get
            {
                if ((_accion != null))
                {
                    return _accion;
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
                    _accion = value;
                }
                else
                {
                    _accion = string.Empty;
                }
            }
        }

        public string FechaId
        {
            get { return _fechaId; }
            set { _fechaId = value; }
        }
        public string Anio
        {
            get { return _anio; }
            set { _anio = value; }
        }
        public string Mes
        {
            get { return _mes; }
            set { _mes = value; }
        }
        public string Dia
        {
            get { return _dia; }
            set { _dia = value; }
        }
        public string Estado
        {
            get { return _estado; }
            set { _estado = value; }
        }
        public string Fec_cre
        {
            get { return _fec_cre; }
            set { _fec_cre = value; }
        }
        public string User_cre
        {
            get { return _user_cre; }
            set { _user_cre = value; }
        }
        public string Fec_mod
        {
            get { return _fec_mod; }
            set { _fec_mod = value; }
        }
        public string User_mod
        {
            get { return _user_mod; }
            set { _user_mod = value; }
        }

        public int Respuesta
        {
            get { return _respuesta; }
            set { _respuesta = value; }
        }
        public string MsgError
        {
            get { return _msgError; }
            set { _msgError = value; }
        }
        public string Mensaje
        {
            get { return _mensaje; }
            set { _mensaje = value; }
        }
        public string Flag
        {
            get { return _Flag; }
            set { _Flag = value; }
        }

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