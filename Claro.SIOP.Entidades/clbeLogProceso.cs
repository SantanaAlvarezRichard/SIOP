using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeLogProceso
    {
        private Int32 _ID_PROCESO;
        private string _DESC_PROC;
        private string _FEC_PROC;
        private string _EST_PROC;
        private string _DESC_LOG;
        private string _TIPO_LOG;
        private string _FECHA_REG;
        private string _ETAPA;
        private string _SERVICIO;
        private string _FUENTE_ERROR;
        //para consulta
        private string _FECHA_REG_INI;
        private string _FECHA_REG_FIN;

        public clbeLogProceso() { 
            _ID_PROCESO = 0;
            _DESC_PROC = string.Empty;
            _FEC_PROC = string.Empty;
            _EST_PROC = string.Empty;
            _DESC_LOG = string.Empty;
            _TIPO_LOG = string.Empty;
            _FECHA_REG = string.Empty;
            _ETAPA = string.Empty;
            _SERVICIO = string.Empty;
            _FUENTE_ERROR = string.Empty;
            _FECHA_REG_INI = string.Empty;
            _FECHA_REG_FIN = string.Empty;
        }

        public Int32 ID_PROCESO
        {
            get
            {
                if ((_ID_PROCESO != 0))
                {
                    return _ID_PROCESO;
                }
                else
                {
                    return 0;
                }
            }
            set
            {
                if ((value != null))
                {
                    _ID_PROCESO = value;
                }
                else
                {
                    _ID_PROCESO = 0;
                }
            }
        }

        public string DESC_PROC
        {
            get
            {
                if ((_DESC_PROC != ""))
                {
                    return _DESC_PROC;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if ((value != null))
                {
                    _DESC_PROC = value;
                }
                else
                {
                    _DESC_PROC = "";
                }
            }
        }

        public string FEC_PROC
        {
            get
            {
                if ((_FEC_PROC != ""))
                {
                    return _FEC_PROC;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if ((value != null))
                {
                    _FEC_PROC = value;
                }
                else
                {
                    _FEC_PROC = "";
                }
            }
        }

        public string EST_PROC
        {
            get
            {
                if ((_EST_PROC != ""))
                {
                    return _EST_PROC;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if ((value != null))
                {
                    _EST_PROC = value;
                }
                else
                {
                    _EST_PROC = "";
                }
            }
        }

        public string DESC_LOG
        {
            get
            {
                if ((_DESC_LOG != ""))
                {
                    return _DESC_LOG;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if ((value != null))
                {
                    _DESC_LOG = value;
                }
                else
                {
                    _DESC_LOG = "";
                }
            }
        }

        public string TIPO_LOG
        {
            get
            {
                if ((_TIPO_LOG != ""))
                {
                    return _TIPO_LOG;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if ((value != null))
                {
                    _TIPO_LOG = value;
                }
                else
                {
                    _TIPO_LOG = "";
                }
            }
        }

        public string FECHA_REG
        {
            get
            {
                if ((_FECHA_REG != ""))
                {
                    return _FECHA_REG;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if ((value != null))
                {
                    _FECHA_REG = value;
                }
                else
                {
                    _FECHA_REG = "";
                }
            }
        }

        public string ETAPA
        {
            get
            {
                if ((_ETAPA != ""))
                {
                    return _ETAPA;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if ((value != null))
                {
                    _ETAPA = value;
                }
                else
                {
                    _ETAPA = "";
                }
            }
        }

        public string SERVICIO
        {
            get
            {
                if ((_SERVICIO != ""))
                {
                    return _SERVICIO;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if ((value != null))
                {
                    _SERVICIO = value;
                }
                else
                {
                    _SERVICIO = "";
                }
            }
        }

        public string FUENTE_ERROR
        {
            get
            {
                if ((_FUENTE_ERROR != ""))
                {
                    return _FUENTE_ERROR;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if ((value != null))
                {
                    _FUENTE_ERROR = value;
                }
                else
                {
                    _FUENTE_ERROR = "";
                }
            }
        }

        public string FECHA_REG_INI
        {
            get
            {
                if ((_FECHA_REG_INI != ""))
                {
                    return _FECHA_REG_INI;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if ((value != null))
                {
                    _FECHA_REG_INI = value;
                }
                else
                {
                    _FECHA_REG_INI = "";
                }
            }
        }

        public string FECHA_REG_FIN
        {
            get
            {
                if ((_FECHA_REG_FIN != ""))
                {
                    return _FECHA_REG_FIN;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if ((value != null))
                {
                    _FECHA_REG_FIN = value;
                }
                else
                {
                    _FECHA_REG_FIN = "";
                }
            }
        }
    }
}
