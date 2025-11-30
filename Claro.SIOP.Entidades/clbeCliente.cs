using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeCliente : clbeCuentaCorriente
    {
        private bool _estadoLinea;
        private string _codigo;
        private string _segmento;
        private string _tipoDoc;
        private string _numeroDoc;
        private string _nombres;
	private string _razonSocial;
        private string _apellidos;
        private string _fechaActivacion;
        private string _estado;
        private string _Flag;
        private string _usuario;
        private string _mensaje;
        private string _id;
        private int _respuesta;
        private string _nombresContacto;
        private string _apellidosContacto;
        private string _direccion;
        private string _telefono1Contacto;
        private string _telefono2Contacto;
        private string _tipoCliente;
        private string _provincia;
        private string _msgError;
        private string _telefono;
        private bool _validacion;
        private string _departamento;
        private string _distrito;
        private string _OperadorId;
        //nhuaringa 03092012
        private string _TipoAccion;
        private string _TipoAccionId;
        private string _FormatoArchivo;
        private string _ValorAccion;
        private string _codSegmento;
        private string _rpta;
        private string _campana;
        private string _saldodoc;
        private string _rutaFTP;
        //nhuaringa Recarga Virtual
        private string _FecPago;
        private string _Banco;
        private string _Accion;

        private string _ADQUIRIENTE;
        private string _VENDEDOR;
        private string _COMERCIO;
        private string _CODIGOTRANSACCION;
        private string _STATUSPPV;
        private string _REVERSAL;
        private string _CODIGORESPUESTA;
        private string _FECHATRANSACCION;
        private string _HORATRANSACCION;
        private string _MONEDAPPV;
        private string _MONTO;
        private string _CANAL;
        private string _NUMDOC_TELCO;
        private string _NUMEROREFERENCIA;
        private string _NUMDOCAUTORIZADO;
        private string _NUMDOCAUTANULADO;
        private string _NROTRAN; //PGF=> 15/02/2013 - Nro transaccion
        private string _TRACE; //PGF=> 15/02/2013 - Trace
        private string _TIEMPOSISTEMA;
        private string _DESCMOTIVOREC;
        private string _CODIGOBANCO_BSCS;
        private string _CNENV_DESCRIPCION;
        private string _CNCAV_NOMBRE;
        private string _CNCAV_RUTA;
        private string _CNCAI_IDARCHIVO;
        private string _fecinicio;
        private string _fecfinal;
        private string _TOTALOPERAC;
        private string _MONTOTOTALPPV;
        private string _PRODUCTO; // 07/06/2013 IDEA: 10249 - Proucto - Josè Palomino Lèvano
        
        public clbeCliente()
        {
            _codigo = string.Empty;
            _tipoDoc = string.Empty;
            _segmento = string.Empty;
            _numeroDoc = string.Empty;
	    _razonSocial = string.Empty;
            _nombres = string.Empty;
            _apellidos = string.Empty;
            _fechaActivacion = string.Empty;
            _msgError = string.Empty;
            _telefono = string.Empty;
            _estado = string.Empty;
            _Flag = string.Empty;
            _usuario = string.Empty;
            _mensaje = string.Empty;
            _id = string.Empty;
            _respuesta = 1;
            _nombresContacto = string.Empty;
            _apellidosContacto = string.Empty;
            _direccion = string.Empty;
            _telefono1Contacto = string.Empty;
            _telefono2Contacto = string.Empty;
            _tipoCliente = string.Empty;
            _provincia = string.Empty;
            _validacion = false;
            _estadoLinea = false;
            _departamento = string.Empty;
            _distrito = string.Empty;
            _OperadorId = string.Empty;
            //nhuaringa 03092012
            _TipoAccion = string.Empty;
            _TipoAccionId = string.Empty;
            _FormatoArchivo = string.Empty;
            _ValorAccion =string.Empty;
            _codSegmento = string.Empty;
            _rpta = string.Empty;
            _campana = string.Empty;
            _saldodoc = string.Empty;
            _rutaFTP = string.Empty;
            //nhuaringa recarga virtual
            _FecPago = string.Empty;
            _Banco = string.Empty;
            _Accion = string.Empty;
            
            _ADQUIRIENTE= string.Empty;
            _VENDEDOR= string.Empty;
            _COMERCIO= string.Empty;
            _CODIGOTRANSACCION= string.Empty;
            _STATUSPPV = string.Empty;
            _REVERSAL= string.Empty;
            _CODIGORESPUESTA= string.Empty;
            _FECHATRANSACCION= string.Empty;
            _HORATRANSACCION= string.Empty;
            _MONEDAPPV= string.Empty;
            _MONTO= string.Empty;
            _CANAL= string.Empty;
            _NUMDOC_TELCO= string.Empty;
            _NUMEROREFERENCIA= string.Empty;
            _NUMDOCAUTORIZADO= string.Empty;
            _NUMDOCAUTANULADO= string.Empty;
            _TRACE= string.Empty;
            _NROTRAN = string.Empty; //PGF=> 15/02/2013 - Nro transaccion
            _TIEMPOSISTEMA= string.Empty;
            _DESCMOTIVOREC= string.Empty;

            _CODIGOBANCO_BSCS= string.Empty;
            _CNENV_DESCRIPCION= string.Empty;
            _CNCAV_NOMBRE= string.Empty;
            _CNCAV_RUTA= string.Empty;
            _CNCAI_IDARCHIVO= string.Empty;
            _fecinicio = string.Empty;
            _fecfinal = string.Empty;
            _TOTALOPERAC = string.Empty;
            _MONTOTOTALPPV = string.Empty;

            _PRODUCTO = string.Empty;
        }
       //nhuaringa recarga Virtual

        public string TOTALOPERAC
        {
            get
            {
                if ((_TOTALOPERAC != null))
                {
                    return _TOTALOPERAC;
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
                    _TOTALOPERAC = value;
                }
                else
                {
                    _TOTALOPERAC = string.Empty;
                }
            }
        }

        public string MONTOTOTALPPV
        {
            get
            {
                if ((_MONTOTOTALPPV != null))
                {
                    return _MONTOTOTALPPV;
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
                    _MONTOTOTALPPV = value;
                }
                else
                {
                    _MONTOTOTALPPV = string.Empty;
                }
            }
        }

        public string PRODUCTO
        {
            get
            {
                if (_PRODUCTO != null)
                {
                    return _PRODUCTO;
                }
                else
                {
                    return string.Empty;
                }
            }
            set
            {
                if (value != null)
                {
                    _PRODUCTO = value;
                }
                else
                {
                    _PRODUCTO = string.Empty;
                }
            }
        }

        public string fecinicio
        {
            get
            {
                if ((_fecinicio != null))
                {
                    return _fecinicio;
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
                    _fecinicio = value;
                }
                else
                {
                    _fecinicio = string.Empty;
                }
            }
        }

        public string fecfinal
        {
            get
            {
                if ((_fecfinal != null))
                {
                    return _fecfinal;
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
                    _fecfinal = value;
                }
                else
                {
                    _fecfinal = string.Empty;
                }
            }
        }

        public string CODIGOBANCO_BSCS
        {
            get
            {
                if ((_CODIGOBANCO_BSCS != null))
                {
                    return _CODIGOBANCO_BSCS;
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
                    _CODIGOBANCO_BSCS = value;
                }
                else
                {
                    _CODIGOBANCO_BSCS = string.Empty;
                }
            }
        }

        public string CNENV_DESCRIPCION
        {
            get
            {
                if ((_CNENV_DESCRIPCION != null))
                {
                    return _CNENV_DESCRIPCION;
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
                    _CNENV_DESCRIPCION = value;
                }
                else
                {
                    _CNENV_DESCRIPCION = string.Empty;
                }
            }
        }

        public string CNCAV_NOMBRE
        {
            get
            {
                if ((_CNCAV_NOMBRE != null))
                {
                    return _CNCAV_NOMBRE;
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
                    _CNCAV_NOMBRE = value;
                }
                else
                {
                    _CNCAV_NOMBRE = string.Empty;
                }
            }
        }

        public string CNCAV_RUTA
        {
            get
            {
                if ((_CNCAV_RUTA != null))
                {
                    return _CNCAV_RUTA;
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
                    _CNCAV_RUTA = value;
                }
                else
                {
                    _CNCAV_RUTA = string.Empty;
                }
            }
        }

        public string CNCAI_IDARCHIVO
        {
            get
            {
                if ((_CNCAI_IDARCHIVO != null))
                {
                    return _CNCAI_IDARCHIVO;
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
                    _CNCAI_IDARCHIVO = value;
                }
                else
                {
                    _CNCAI_IDARCHIVO = string.Empty;
                }
            }
        }
         public string ADQUIRIENTE
        {
            get
            {
                if ((_ADQUIRIENTE != null))
                {
                    return _ADQUIRIENTE;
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
                    _ADQUIRIENTE = value;
                }
                else
                {
                    _ADQUIRIENTE = string.Empty;
                }
            }
        }

public string VENDEDOR
        {
            get
            {
                if ((_VENDEDOR != null))
                {
                    return _VENDEDOR;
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
                    _VENDEDOR = value;
                }
                else
                {
                    _VENDEDOR = string.Empty;
                }
            }
        }

         public string COMERCIO
        {
            get
            {
                if ((_COMERCIO != null))
                {
                    return _COMERCIO;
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
                    _COMERCIO = value;
                }
                else
                {
                    _COMERCIO = string.Empty;
                }
            }
        }

         public string CODIGOTRANSACCION
        {
            get
            {
                if ((_CODIGOTRANSACCION != null))
                {
                    return _CODIGOTRANSACCION;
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
                    _CODIGOTRANSACCION = value;
                }
                else
                {
                    _CODIGOTRANSACCION = string.Empty;
                }
            }
        }

         public string STATUSPPV
        {
            get
            {
                if ((_STATUSPPV != null))
                {
                    return _STATUSPPV;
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
                    _STATUSPPV = value;
                }
                else
                {
                    _STATUSPPV = string.Empty;
                }
            }
        }

         public string REVERSAL
        {
            get
            {
                if ((_REVERSAL != null))
                {
                    return _REVERSAL;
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
                    _REVERSAL = value;
                }
                else
                {
                    _REVERSAL = string.Empty;
                }
            }
        }

         public string CODIGORESPUESTA
        {
            get
            {
                if ((_CODIGORESPUESTA != null))
                {
                    return _CODIGORESPUESTA;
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
                    _CODIGORESPUESTA = value;
                }
                else
                {
                    _CODIGORESPUESTA = string.Empty;
                }
            }
        }

         public string FECHATRANSACCION
        {
            get
            {
                if ((_FECHATRANSACCION != null))
                {
                    return _FECHATRANSACCION;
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
                    _FECHATRANSACCION = value;
                }
                else
                {
                    _FECHATRANSACCION = string.Empty;
                }
            }
        }

         public string HORATRANSACCION
        {
            get
            {
                if ((_HORATRANSACCION != null))
                {
                    return _HORATRANSACCION;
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
                    _HORATRANSACCION = value;
                }
                else
                {
                    _HORATRANSACCION = string.Empty;
                }
            }
        }

         public string MONEDAPPV
        {
            get
            {
                if ((_MONEDAPPV != null))
                {
                    return _MONEDAPPV;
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
                    _MONEDAPPV = value;
                }
                else
                {
                    _MONEDAPPV = string.Empty;
                }
            }
        }

         public string MONTO
        {
            get
            {
                if ((_MONTO != null))
                {
                    return _MONTO;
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
                    _MONTO = value;
                }
                else
                {
                    _MONTO = string.Empty;
                }
            }
        }

       public string CANAL
        {
            get
            {
                if ((_CANAL != null))
                {
                    return _CANAL;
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
                    _CANAL = value;
                }
                else
                {
                    _CANAL = string.Empty;
                }
            }
        }

         public string NUMDOC_TELCO
        {
            get
            {
                if ((_NUMDOC_TELCO != null))
                {
                    return _NUMDOC_TELCO;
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
                    _NUMDOC_TELCO = value;
                }
                else
                {
                    _NUMDOC_TELCO = string.Empty;
                }
            }
        }

         public string NUMEROREFERENCIA
        {
            get
            {
                if ((_NUMEROREFERENCIA != null))
                {
                    return _NUMEROREFERENCIA;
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
                    _NUMEROREFERENCIA = value;
                }
                else
                {
                    _NUMEROREFERENCIA = string.Empty;
                }
            }
        }

         public string NUMDOCAUTORIZADO
        {
            get
            {
                if ((_NUMDOCAUTORIZADO != null))
                {
                    return _NUMDOCAUTORIZADO;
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
                    _NUMDOCAUTORIZADO = value;
                }
                else
                {
                    _NUMDOCAUTORIZADO = string.Empty;
                }
            }
        }

         public string NUMDOCAUTANULADO
        {
            get
            {
                if ((_NUMDOCAUTANULADO != null))
                {
                    return _NUMDOCAUTANULADO;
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
                    _NUMDOCAUTANULADO = value;
                }
                else
                {
                    _NUMDOCAUTANULADO = string.Empty;
                }
            }
        }

         public string TRACE
        {
            get
            {
                if ((_TRACE != null))
                {
                    return _TRACE;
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
                    _TRACE = value;
                }
                else
                {
                    _TRACE = string.Empty;
                }
            }
        }

        //PGF=> 15/02/2013 - Nro transaccion
        public string NROTRAN
        {
            get
            {
                if ((_NROTRAN != null))
                {
                    return _NROTRAN;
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
                    _NROTRAN = value;
                }
                else
                {
                    _NROTRAN = string.Empty;
                }
            }
        }

         public string TIEMPOSISTEMA
        {
            get
            {
                if ((_TIEMPOSISTEMA != null))
                {
                    return _TIEMPOSISTEMA;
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
                    _TIEMPOSISTEMA = value;
                }
                else
                {
                    _TIEMPOSISTEMA = string.Empty;
                }
            }
        }

         public string DESCMOTIVOREC
        {
            get
            {
                if ((_DESCMOTIVOREC != null))
                {
                    return _DESCMOTIVOREC;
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
                    _DESCMOTIVOREC = value;
                }
                else
                {
                    _DESCMOTIVOREC = string.Empty;
                }
            }
        }



        public string FecPago
        {
            get
            {
                if ((_FecPago != null))
                {
                    return _FecPago;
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
                    _FecPago = value;
                }
                else
                {
                    _FecPago = string.Empty;
                }
            }
        }
        public string Banco
        {
            get
            {
                if ((_Banco != null))
                {
                    return _Banco;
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
                    _Banco = value;
                }
                else
                {
                    _Banco = string.Empty;
                }
            }
        }
        public string Accion
        {
            get
            {
                if ((_Accion != null))
                {
                    return _Accion;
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
                    _Accion = value;
                }
                else
                {
                    _Accion = string.Empty;
                }
            }
        }


//nhuaringa 03092012


        public string rutaFTP
        {
            get
            {
                if ((_rutaFTP != null))
                {
                    return _rutaFTP;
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
                    _rutaFTP = value;
                }
                else
                {
                    _rutaFTP = string.Empty;
                }
            }
        }

        public string saldodoc
        {
            get
            {
                if ((_saldodoc != null))
                {
                    return _saldodoc;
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
                    _saldodoc = value;
                }
                else
                {
                    _saldodoc = string.Empty;
                }
            }
        }

        public string campana
        {
            get
            {
                if ((_campana != null))
                {
                    return _campana;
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
                    _campana = value;
                }
                else
                {
                    _campana = string.Empty;
                }
            }
        }

        public string rpta
        {
            get
            {
                if ((_rpta != null))
                {
                    return _rpta;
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
                    _rpta = value;
                }
                else
                {
                    _rpta = string.Empty;
                }
            }
        }

        public string CodSegmento
        {
            get
            {
                if ((_codSegmento != null))
                {
                    return _codSegmento;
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
                    _codSegmento = value;
                }
                else
                {
                    _codSegmento = string.Empty;
                }
            }
        }

        public string ValorAccion
        {
            get
            {
                if ((_ValorAccion != null))
                {
                    return _ValorAccion;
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
                    _ValorAccion = value;
                }
                else
                {
                    _ValorAccion = string.Empty;
                }
            }
        }

        public string FormatoArchivo
        {
            get
            {
                if ((_FormatoArchivo != null))
                {
                    return _FormatoArchivo;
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
                    _FormatoArchivo = value;
                }
                else
                {
                    _FormatoArchivo = string.Empty;
                }
            }
        }

        public string TipoAccion
        {
            get
            {
                if ((_TipoAccion != null))
                {
                    return _TipoAccion;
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
                    _TipoAccion = value;
                }
                else
                {
                    _TipoAccion = string.Empty;
                }
            }
        }

        public string TipoAccionId
        {
            get
            {
                if ((_TipoAccionId != null))
                {
                    return _TipoAccionId;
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
                    _TipoAccionId = value;
                }
                else
                {
                    _TipoAccionId = string.Empty;
                }
            }
        }


        public string id
        {
            get
            {
                if ((_id != null))
                {
                    return _id;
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
                    _id = value;
                }
                else
                {
                    _id = string.Empty;
                }
            }
        }

        public string codigo
        {
            get
            {
                if ((_codigo != null))
                {
                    return _codigo;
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
                    _codigo = value;
                }
                else
                {
                    _codigo = string.Empty;
                }
            }
        }


        public string segmento
        {
            get
            {
                if ((_segmento != null))
                {
                    return _segmento;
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
                    _segmento = value;
                }
                else
                {
                    _segmento = string.Empty;
                }
            }
        }


        

        public string msgError
        {
            get
            {
                if ((_msgError != null))
                {
                    return _msgError;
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
                    _msgError = value;
                }
                else
                {
                    _msgError = string.Empty;
                }
            }
        }

        public string tipoDoc
        {
            get
            {
                if ((_tipoDoc != null))
                {
                    return _tipoDoc;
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
                    _tipoDoc = value;
                }
                else
                {
                    _tipoDoc = string.Empty;
                }
            }
        }

        public string numeroDoc
        {
            get
            {
                if ((_numeroDoc != null))
                {
                    return _numeroDoc;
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
                    _numeroDoc = value;
                }
                else
                {
                    _numeroDoc = string.Empty;
                }
            }
        }

  public string razonSocial
        {
            get
            {
                if ((_razonSocial != null))
                {
                    return _razonSocial;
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
                    _razonSocial = value;
                }
                else
                {
                    _razonSocial = string.Empty;
                }
            }
        }


        public string nombres
        {
            get
            {
                if ((_nombres != null))
                {
                    return _nombres;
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
                    _nombres = value;
                }
                else
                {
                    _nombres = string.Empty;
                }
            }
        }

        public string apellidos
        {
            get
            {
                if ((_apellidos != null))
                {
                    return _apellidos;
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
                    _apellidos = value;
                }
                else
                {
                    _apellidos = string.Empty;
                }
            }
        }

        public string fechaActivacion
        {
            get
            {
                if ((_fechaActivacion != null))
                {
                    return _fechaActivacion;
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
                    _fechaActivacion = value;
                }
                else
                {
                    _fechaActivacion = string.Empty;
                }
            }
        }

        public string estado
        {
            get
            {
                if ((_estado != null))
                {
                    return _estado;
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
                    _estado = value;
                }
                else
                {
                    _estado = string.Empty;
                }
            }
        }

        public string flag
        {
            get
            {
                if ((_Flag != null))
                {
                    return _Flag;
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
                    _Flag = value;
                }
                else
                {
                    _Flag = string.Empty;
                }
            }
        }

        public string usuario
        {
            get
            {
                if ((_usuario != null))
                {
                    return _usuario;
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
                    _usuario = value;
                }
                else
                {
                    _usuario = string.Empty;
                }
            }
        }

        public string mensaje
        {
            get
            {
                if ((_mensaje != null))
                {
                    return _mensaje;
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
                    _mensaje = value;
                }
                else
                {
                    _mensaje = string.Empty;
                }
            }
        }

        public int respuesta
        {
            get
            {
                return _respuesta;
            }
            set
            {
                _respuesta = value;
            }
        }

        public string nombresContacto
        {
            get
            {
                if ((_nombresContacto != null))
                {
                    return _nombresContacto;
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
                    _nombresContacto = value;
                }
                else
                {
                    _nombresContacto = string.Empty;
                }
            }
        }

        public string apellidosContacto
        {
            get
            {
                if ((_apellidosContacto != null))
                {
                    return _apellidosContacto;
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
                    _apellidosContacto = value;
                }
                else
                {
                    _apellidosContacto = string.Empty;
                }
            }
        }

        public string direccion
        {
            get
            {
                if ((_direccion != null))
                {
                    return _direccion;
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
                    _direccion = value;
                }
                else
                {
                    _direccion = string.Empty;
                }
            }
        }

        public string telefono1Contacto
        {
            get
            {
                if ((_telefono1Contacto != null))
                {
                    return _telefono1Contacto;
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
                    _telefono1Contacto = value;
                }
                else
                {
                    _telefono1Contacto = string.Empty;
                }
            }
        }

        public string telefono2Contacto
        {
            get
            {
                if ((_telefono2Contacto != null))
                {
                    return _telefono2Contacto;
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
                    _telefono2Contacto = value;
                }
                else
                {
                    _telefono2Contacto = string.Empty;
                }
            }
        }

        public string tipoCliente
        {
            get
            {
                if ((_tipoCliente != null))
                {
                    return _tipoCliente;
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
                    _tipoCliente = value;
                }
                else
                {
                    _tipoCliente = string.Empty;
                }
            }
        }

        public string provincia
        {
            get
            {
                if ((_provincia != null))
                {
                    return _provincia;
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
                    _provincia = value;
                }
                else
                {
                    _provincia = string.Empty;
                }
            }
        }

        public bool validacion
        {
            get
            {
                return _validacion;
            }
            set
            {
                _validacion = value;
            }
        }

        public bool estadoLinea
        {
            get
            {
                return _estadoLinea;
            }
            set
            {
                _estadoLinea = value;
            }
        }

        public string telefono
        {
            get
            {
                if ((_telefono != null))
                {
                    return _telefono;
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
                    _telefono = value;
                }
                else
                {
                    _telefono = string.Empty;
                }
            }
        }

        public string distrito
        {
            get
            {
                if ((_distrito != null))
                {
                    return _distrito;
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
                    _distrito = value;
                }
                else
                {
                    _distrito = string.Empty;
                }
            }
        }

        public string departamento
        {
            get
            {
                if ((_departamento != null))
                {
                    return _departamento;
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
                    _departamento = value;
                }
                else
                {
                    _departamento = string.Empty;
                }
            }
        }

        public string OperadorId
        {
            get
            {
                if ((_OperadorId != null))
                {
                    return _OperadorId;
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
                    _OperadorId = value;
                }
                else
                {
                    _OperadorId = string.Empty;
                }
            }
        }
    }
}