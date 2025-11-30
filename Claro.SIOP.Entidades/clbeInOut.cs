using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeInOut
    {
        private string _CodCli;
        private string _NomCli;
        private int _CodMoneda;
        private string _DescMoneda;
        private decimal _Monto;
        private string _FecPago;
        private string _CodTipoFuente;
        private int _CodFuente;
        private string _NomFuente;
        private string _CodTipCan;
        private string _Recibo;
        private string _Transacc;
        private string _Observaciones;
        private int _CodServicio;
        private string _DescServicio;
        private decimal _IdDoc;
        private decimal _IdCor;
        private string _Usuanu;
        private string _Motanu;
        private string _DesMotanu;
        private int _resultado;
        private string _MsgError;
        private Int32 _CusId;
        private string _ClaroBill;
        private string _TsId;
        private Int32 _PayId;
        private Int32 _PayIdOut;
        private int _bdDest;
        private DateTime _fecConc;
        private string _Periodo;
        private string _Ejercicio;
        private string _FecCont;
        private string _nroDocumento;
        private string _Motivo;
        private string _SerSut;
        private string _NumSut;
        private string _CodSrv;
        private string _CodBan;
        private string _NroOpe;
        private string _TipCan;
        private string _CodAgencia;
        private string _LedgAcc;
        private string _CtaBan;
        private int _Estado;
        private string _EstadoDesc=string.Empty;
        private string _Celular;
        private string _TipoIdDeudor;
        private string _UsuModif;

        //variables para OAC pago y anulacion
        private string _txId; 
        private string _pCodAplicacion;
        private string _pExtorno; 
        private string _pCodBanco;
        private string _pCodReenvia; 
        private string _pCodMoneda; 
        private string _pTipoIdentific;
        private string _pDatoIdentific;
        private string _pFechaHora; 
        private string _pTrace;
        private string _pCodBancoOrig;
        private string _pCodReenviaOrig;
        private string _pNroOperCobOrig;
        private DateTime _pFechaHoraOrig;
        private string _pTraceOrig;
        private string _pNroOperacion;
        private string _pNombreComercio; 
        private string _pNroComercio; 
        private string _pCodAgencia;
        private string _pCodCanal;
        private string _pCodCiudad;
        private string _pNroTerminal;
        private string _pPlaza;
        private string _pMedioPago;
        private string _pNroReferencia; 
        private string _pNroCheque1;
        private string _pNroCheque2;
        private string _pNroCheque3;
        private string _pPlazaBcoCheque1;
        private string _pPlazaBcoCheque2;
        private string _pPlazaBcoCheque3;
        private string _pBcoGiradCheque1;
        private string _pBcoGiradCheque2;
        private string _pBcoGiradCheque3;
        private decimal _pPagoEfectivo;
        private decimal _pPagoTotal;
        private string _pDatoTransaccion;
        private string _pEstadoDeudor;
        private string _pCodTipoServicio;
        private decimal _pNroDocs;
        private decimal _pMontoPagado;
        private string _pDatoServicio;
        private string _pTipoServicio;
        private string _pNumeroDoc;
        private string _pMontoOrigDeuda;
        private string _pPeriodoCotizacion;
        private string _pCodConcepto1;
        private string _pCodConcepto2;
        private string _pCodConcepto3;
        private string _pCodConcepto4;
        private string _pCodConcepto5;
        private decimal _pImporteConcepto1; 
        private decimal _pImporteConcepto2;
        private decimal _pImporteConcepto3;
        private decimal _pImporteConcepto4;
        private decimal _pImporteConcepto5;
        private string _pDatoDocumento;
        private decimal _pPosUltDocumento;
        private string _pNumeroComercio;
        private decimal _pImportePago; 

        //variables para OAC consulta
        private string _xNombreCliente;
        private decimal _xDeudaActual;
        private decimal _xDeudaVencida;
        private decimal _xTotalMontoDisputa;
        private string _xFechaUltFactura;
        private string _xFechaUtlPago;
        private string _xCodCuenta;
        private string _xCodCuentaAlterna;
        private string _xDescUbigeo;
        private string _xTipoCliente;
        private string _xEstadoCuenta;
        private string _xFechaActivacion;
        private string _xCicloFacturacion;
        private decimal _xLimiteCredito;
        private string _xCreditScore;
        private string _xTipoPago;

        private decimal _xAbono;
        private decimal _xCargo;
        private string _xDescripDocumento;
        private decimal _xDeudaPEN;
        private decimal _xDeudaUSD;
        private decimal _xDocAnio;
        private decimal _xDocAnioVenc;
        private decimal _xDocMes;
        private decimal _xDocMesVenc;
        private string _xEstadoDocumento;
        private string _xFechaEmision;
        private string _xFechaPago;
        private string _xFechaRegistro;
        private string _xFechaVencimiento;
        private string _xFlagCargoCta;
        private decimal _xImportePendiente;
        private string _xMoneda;
        private decimal _xMontoFco;
        private decimal _xMontoFinan;
        private decimal _xMontoReclamado;
        private string _xNroDocumento;
        private string _xNroOperacionPago;
        private string _xNroTicket;
        private decimal _xSaldo;
        private decimal _xSaldoFco;
        private decimal _xSaldoFinan;
        private string _xTelefono;
        private string _xTipoDocumento;
        private string _xUsuario;
        private decimal _xMontoDocumento;
        private string _xFormaPago;
        private string _xSaldoCuenta;
        private string _MontoStr;

        
        //variables para OAC Combo Origen Facurador - 11/12/2014
        private string _xOrgFacID;
        private string _xOrgFacNombre;
        //variables para OAC Combo Origen Facurador - 11/12/2014
        private string _xEstDocID;
        private string _xEstDocNombre;
        //variables para OAC Combo Entidades - 15/12/2014
        private string _xEntidadID;
        private string _xEntidadNombre;
        //variables para OAC Combo Moneda - 15/12/2014
        private string _xMonedaID;
        private string _xMonedaNombre;
       
        public clbeInOut()
		{
            _CodCli = string.Empty;
            _NomCli = string.Empty;
            _CodMoneda = 0;
            _DescMoneda = string.Empty;
            _Monto = 0;
            _FecPago = string.Empty;
            _CodTipoFuente = string.Empty;
            _CodFuente = 0;
            _NomFuente = string.Empty;
            _CodTipCan = string.Empty;
            _Recibo = string.Empty;
            _Transacc = string.Empty;
            _Observaciones = string.Empty;
            _CodServicio = 0;
            _DescServicio = string.Empty;
            _IdDoc = 0;
            _Usuanu = string.Empty;
            _Motanu = string.Empty;
            _resultado = 0;
            _MsgError = string.Empty;
            _CusId = 0;
            _ClaroBill = string.Empty;
            _TsId = string.Empty;
            _PayId = 0;
            _PayIdOut = 0;
            _bdDest = 0;
            _Periodo = string.Empty;
            _Ejercicio = string.Empty;
            _FecCont = string.Empty;
            _nroDocumento = string.Empty;
            _Motivo = string.Empty;
            _SerSut = string.Empty;
            _NumSut = string.Empty;
            _CodSrv = string.Empty;
            _CodBan = string.Empty;
            _NroOpe = string.Empty;
            _TipCan = string.Empty;
            _CodAgencia = string.Empty;
            _LedgAcc = string.Empty;
            _CtaBan = string.Empty;
            _Celular = string.Empty;
            _TipoIdDeudor = string.Empty;
            _UsuModif = string.Empty;

            //VARIABLES PARA PAGO EN OAC
            _txId = string.Empty;
            _pCodAplicacion = string.Empty;
            _pExtorno = string.Empty;
            _pCodBanco = string.Empty;
            _pCodReenvia = string.Empty;
            _pCodBancoOrig = string.Empty;
            _pCodReenviaOrig = string.Empty;
            _pNroOperCobOrig = string.Empty;
            _pCodMoneda = string.Empty;
            _pTipoIdentific = string.Empty;
            _pDatoIdentific = string.Empty;
            _pFechaHora = string.Empty;
            _pTrace = string.Empty;
            _pFechaHoraOrig = DateTime.MinValue;
            _pTraceOrig = string.Empty;
            _pNroOperacion = string.Empty;
            _pNombreComercio = string.Empty;
            _pNroComercio = string.Empty;
            _pCodAgencia = string.Empty;
            _pCodCanal = string.Empty;
            _pCodCiudad = string.Empty;
            _pNroTerminal = string.Empty;
            _pPlaza = string.Empty;
            _pMedioPago = string.Empty;
            _pNroReferencia = string.Empty;
            _pNroCheque1 = string.Empty;
            _pNroCheque2 = string.Empty;
            _pNroCheque3 = string.Empty;
            _pPlazaBcoCheque1 = string.Empty;
            _pPlazaBcoCheque2 = string.Empty;
            _pPlazaBcoCheque3 = string.Empty;
            _pBcoGiradCheque1 = string.Empty;
            _pBcoGiradCheque2 = string.Empty;
            _pBcoGiradCheque3 = string.Empty;
            _pPagoEfectivo = 0;
            _pPagoTotal = 0;
            _pDatoTransaccion = string.Empty;
            //VARIABLES PARA PAGO EN OAC - VARIABLES DEL SERVICIO
            _pEstadoDeudor = string.Empty;
            _pCodTipoServicio = string.Empty;
            _pNroDocs = 0;
            _pMontoPagado = 0;
            _pDatoServicio = string.Empty;
            //VARIABLES PARA PAGO EN OAC - VARIABLES DEL DETALLE DE PAGO
            _pTipoServicio = string.Empty;
            _pNumeroDoc = string.Empty;
            _pMontoOrigDeuda = string.Empty;
            
            //_pMontoPagado;--repetido
            _pPeriodoCotizacion = string.Empty;
            _pCodConcepto1 = string.Empty;
            _pCodConcepto2 = string.Empty;
            _pCodConcepto3 = string.Empty;
            _pCodConcepto4 = string.Empty;
            _pCodConcepto5 = string.Empty;
            _pImporteConcepto1 = 0; 
            _pImporteConcepto2 = 0;
            _pImporteConcepto3 = 0;
            _pImporteConcepto4 = 0;
            _pImporteConcepto5 = 0;
            _pDatoDocumento = string.Empty;
            _pPosUltDocumento = 0;
            _pNumeroComercio = string.Empty;
            _pImportePago = 0;
            //variables para consulta OAC
            _xNombreCliente = string.Empty;
            _xDeudaActual = 0;
            _xDeudaVencida = 0;
            _xTotalMontoDisputa = 0;
            _xFechaUltFactura = string.Empty;
            _xFechaUtlPago = string.Empty;
            _xCodCuenta = string.Empty;
            _xCodCuentaAlterna = string.Empty;
            _xDescUbigeo = string.Empty;
            _xTipoCliente = string.Empty;
            _xEstadoCuenta = string.Empty;
            _xFechaActivacion = string.Empty;
            _xCicloFacturacion = string.Empty;
            _xLimiteCredito = 0;
            _xCreditScore = string.Empty;
            _xTipoPago = string.Empty;
            
            _xAbono = 0;
            _xCargo = 0;
            _xDescripDocumento = string.Empty;
            _xDeudaPEN = 0;
            _xDeudaUSD = 0;
            _xDocAnio = 0;
            _xDocAnioVenc = 0;
            _xDocMes = 0;
            _xDocMesVenc = 0;
            _xEstadoDocumento = string.Empty;
            _xFechaEmision = string.Empty;
            _xFechaPago = string.Empty;
            _xFechaRegistro = string.Empty;
            _xFechaVencimiento = string.Empty;
            _xFlagCargoCta = string.Empty;
            _xImportePendiente = 0;
            _xMoneda = string.Empty;
            _xMontoFco = 0;
            _xMontoFinan = 0;
            _xMontoReclamado = 0;
            _xNroDocumento = string.Empty;
            _xNroOperacionPago = string.Empty;
            _xNroTicket = string.Empty;
            _xSaldo = 0;
            _xSaldoFco = 0;
            _xSaldoFinan = 0;
            _xTelefono = string.Empty;
            _xTipoDocumento = string.Empty;
            _xUsuario = string.Empty;
            _xMontoDocumento = 0;
            _xFormaPago = string.Empty;
            _xSaldoCuenta = string.Empty;
            _MontoStr = string.Empty;
		}

        public string CodCli
        {
            get
            {
                if ((_CodCli != null))
                {
                    return _CodCli;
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
                    _CodCli = value;
                }
                else
                {
                    _CodCli = string.Empty;
                }
            }
        }
        public string NomCli
        {
            get
            {
                if ((_NomCli != null))
                {
                    return _NomCli;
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
                    _NomCli = value;
                }
                else
                {
                    _NomCli = string.Empty;
                }
            }
        }
        public int CodMoneda
        {
            get
            {
                if ((_CodMoneda != 0))
                {
                    return _CodMoneda;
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
                    _CodMoneda = value;
                }
                else
                {
                    _CodMoneda = 0;
                }
            }
        }
        public string DescMoneda
        {
            get
            {
                if ((_DescMoneda != null))
                {
                    return _DescMoneda;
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
                    _DescMoneda = value;
                }
                else
                {
                    _DescMoneda = string.Empty;
                }
            }
        }
        public decimal Monto
        {
            get
            {
                if ((_Monto != 0))
                {
                    return _Monto;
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
                    _Monto = value;
                }
                else
                {
                    _Monto = 0;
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
        public string CodTipoFuente
        {
            get
            {
                if ((_CodTipoFuente != null))
                {
                    return _CodTipoFuente;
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
                    _CodTipoFuente = value;
                }
                else
                {
                    _CodTipoFuente = string.Empty;
                }
            }
        }
        public int CodFuente
        {
            get
            {
                if ((_CodFuente != null))
                {
                    return _CodFuente;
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
                    _CodFuente = value;
                }
                else
                {
                    _CodFuente = 0;
                }
            }
        }
        public string NomFuente
        {
            get
            {
                if ((_NomFuente != null))
                {
                    return _NomFuente;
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
                    _NomFuente = value;
                }
                else
                {
                    _NomFuente = string.Empty;
                }
            }
        }
        public string CodTipCan
        {
            get
            {
                if ((_CodTipCan != null))
                {
                    return _CodTipCan;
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
                    _CodTipCan = value;
                }
                else
                {
                    _CodTipCan = string.Empty;
                }
            }
        }
        public string Recibo
        {
            get
            {
                if ((_Recibo != null))
                {
                    return _Recibo;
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
                    _Recibo = value;
                }
                else
                {
                    _Recibo = string.Empty;
                }
            }
        }
        public string Transacc
        {
            get
            {
                if ((_Transacc != null))
                {
                    return _Transacc;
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
                    _Transacc = value;
                }
                else
                {
                    _Transacc = string.Empty;
                }
            }
        }
        public string Observaciones
        {
            get
            {
                if ((_Observaciones != null))
                {
                    return _Observaciones;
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
                    _Observaciones = value;
                }
                else
                {
                    _Observaciones = string.Empty;
                }
            }
        }
        public int CodServicio
        {
            get
            {
                if ((_CodServicio != null))
                {
                    return _CodServicio;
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
                    _CodServicio = value;
                }
                else
                {
                    _CodServicio = 0;
                }
            }
        }
        public string DescServicio
        {
            get
            {
                if ((_DescServicio != null))
                {
                    return _DescServicio;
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
                    _DescServicio = value;
                }
                else
                {
                    _DescServicio = string.Empty;
                }
            }
        }
        public decimal IdDoc
        {
            get
            {
                if ((_IdDoc != null))
                {
                    return _IdDoc;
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
                    _IdDoc = value;
                }
                else
                {
                    _IdDoc = 0;
                }
            }
        }
        public decimal IdCor
        {
            get
            {
                if ((_IdCor != null))
                {
                    return _IdCor;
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
                    _IdCor = value;
                }
                else
                {
                    _IdCor = 0;
                }
            }
        }
        public string Usuanu
        {
            get
            {
                if ((_Usuanu != null))
                {
                    return _Usuanu;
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
                    _Usuanu = value;
                }
                else
                {
                    _Usuanu = string.Empty;
                }
            }
        }
        public string Motanu
        {
            get
            {
                if ((_Motanu != null))
                {
                    return _Motanu;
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
                    _Motanu = value;
                }
                else
                {
                    _Motanu = string.Empty;
                }
            }
        }
        public string DesMotanu
        {
            get
            {
                if ((_DesMotanu != null))
                {
                    return _DesMotanu;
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
                    _DesMotanu = value;
                }
                else
                {
                    _DesMotanu = string.Empty;
                }
            }
        }
        public int resultado
        {
            get
            {
                if ((_resultado != null))
                {
                    return _resultado;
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
                    _resultado = value;
                }
                else
                {
                    _resultado = 0;
                }
            }
        }
        public string MsgError
        {
            get
            {
                if ((_MsgError != null))
                {
                    return _MsgError;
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
                    _MsgError = value;
                }
                else
                {
                    _MsgError = string.Empty;
                }
            }
        }
        public Int32 CusId
        {
            get
            {
                if ((_CusId != null))
                {
                    return _CusId;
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
                    _CusId = value;
                }
                else
                {
                    _CusId = 0;
                }
            }
        }
        public string ClaroBill
        {
            get
            {
                if ((_ClaroBill != null))
                {
                    return _ClaroBill;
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
                    _ClaroBill = value;
                }
                else
                {
                    _ClaroBill = string.Empty;
                }
            }
        }
        public string TsId
        {
            get
            {
                if ((_TsId != null))
                {
                    return _TsId;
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
                    _TsId = value;
                }
                else
                {
                    _TsId = string.Empty;
                }
            }
        }
        public Int32 PayId
        {
            get
            {
                if ((_PayId != null))
                {
                    return _PayId;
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
                    _PayId = value;
                }
                else
                {
                    _PayId = 0;
                }
            }
        }
        public Int32 PayIdOut
        {
            get
            {
                if ((_PayIdOut != null))
                {
                    return _PayIdOut;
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
                    _PayIdOut = value;
                }
                else
                {
                    _PayIdOut = 0;
                }
            }
        }
        public int bdDest
        {
            get
            {
                if ((_bdDest != null))
                {
                    return _bdDest;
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
                    _bdDest = value;
                }
                else
                {
                    _bdDest = 0;
                }
            }
        }
        public DateTime fecConc
        {
            get
            {
                if ((_fecConc != null))
                {
                    return _fecConc;
                }
                else
                {
                    return System.DateTime.Today;
                }
            }
            set
            {
                if ((value != null))
                {
                    _fecConc = value;
                }
                else
                {
                    _fecConc = System.DateTime.Today;
                }
            }
        }
        public string Periodo
        {
            get
            {
                if ((_Periodo != null))
                {
                    return _Periodo;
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
                    _Periodo = value;
                }
                else
                {
                    _Periodo = string.Empty;
                }
            }
        }
        public string Ejercicio
        {
            get
            {
                if ((_Ejercicio != null))
                {
                    return _Ejercicio;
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
                    _Ejercicio = value;
                }
                else
                {
                    _Ejercicio = string.Empty;
                }
            }
        }
        public string FecCont
        {
            get
            {
                if ((_FecCont != null))
                {
                    return _FecCont;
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
                    _FecCont = value;
                }
                else
                {
                    _FecCont = string.Empty;
                }
            }
        }
        public string NroDocumento
        {
            get
            {
                if ((_nroDocumento != null))
                {
                    return _nroDocumento;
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
                    _nroDocumento = value;
                }
                else
                {
                    _nroDocumento = string.Empty;
                }
            }
        }
        public string Motivo
        {
            get
            {
                if ((_Motivo != null))
                {
                    return _Motivo;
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
                    _Motivo = value;
                }
                else
                {
                    _Motivo = string.Empty;
                }
            }
        }
        public string SerSut
        {
            get
            {
                if ((_SerSut != null))
                {
                    return _SerSut;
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
                    _SerSut = value;
                }
                else
                {
                    _SerSut = string.Empty;
                }
            }
        }
        public string NumSut
        {
            get
            {
                if ((_NumSut != null))
                {
                    return _NumSut;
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
                    _NumSut = value;
                }
                else
                {
                    _NumSut = string.Empty;
                }
            }
        }
        public string CodSrv
        {
            get
            {
                if ((_CodSrv != null))
                {
                    return _CodSrv;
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
                    _CodSrv = value;
                }
                else
                {
                    _CodSrv = string.Empty;
                }
            }
        }
        public string CodBan
        {
            get
            {
                if ((_CodBan != null))
                {
                    return _CodBan;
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
                    _CodBan = value;
                }
                else
                {
                    _CodBan = string.Empty;
                }
            }
        }
        public string NroOpe
        {
            get
            {
                if ((_NroOpe != null))
                {
                    return _NroOpe;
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
                    _NroOpe = value;
                }
                else
                {
                    _NroOpe = string.Empty;
                }
            }
        }
        public string TipCan
        {
            get
            {
                if ((_TipCan != null))
                {
                    return _TipCan;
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
                    _TipCan = value;
                }
                else
                {
                    _TipCan = string.Empty;
                }
            }
        }
        public string CodAgencia
        {
            get
            {
                if ((_CodAgencia != null))
                {
                    return _CodAgencia;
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
                    _CodAgencia = value;
                }
                else
                {
                    _CodAgencia = string.Empty;
                }
            }
        }
        public string LedgAcc
        {
            get
            {
                if ((_LedgAcc != null))
                {
                    return _LedgAcc;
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
                    _LedgAcc = value;
                }
                else
                {
                    _LedgAcc = string.Empty;
                }
            }
        }
        public string CtaBan
        {
            get
            {
                if ((_CtaBan != null))
                {
                    return _CtaBan;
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
                    _CtaBan = value;
                }
                else
                {
                    _CtaBan = string.Empty;
                }
            }
        }
        public int Estado
        {
            get
            {
                if ((_Estado != null))
                {
                    return _Estado;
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
                    _Estado = value;
                }
                else
                {
                    _Estado = 0;
                }
            }
        }
        public string EstadoDesc
        {
            get
            {
                if ((_EstadoDesc != null))
                {
                    return _EstadoDesc;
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
                    _EstadoDesc = value;
                }
                else
                {
                    _EstadoDesc = string.Empty;
                }
            }
        }
        public string Celular
        {
            get
            {
                if ((_Celular != null))
                {
                    return _Celular;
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
                    _Celular = value;
                }
                else
                {
                    _Celular = string.Empty;
                }
            }
        }
        public string Tipo_Id_Deudor
        {
            get
            {
                if ((_TipoIdDeudor != null))
                {
                    return _TipoIdDeudor;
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
                    _TipoIdDeudor = value;
                }
                else
                {
                    _TipoIdDeudor = string.Empty;
                }
            }
        }
        public string UsuModif
        {
            get
            {
                if ((_UsuModif != null))
                {
                    return _UsuModif;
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
                    _UsuModif = value;
                }
                else
                {
                    _UsuModif = string.Empty;
                }
            }
        }

        public string txId
        {
            get
            {
                if ((_txId != null))
                {
                    return _txId;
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
                    _txId = value;
                }
                else
                {
                    _txId = string.Empty;
                }
            }
        }
        public string pCodAplicacion
        {
            get
            {
                if ((_pCodAplicacion != null))
                {
                    return _pCodAplicacion;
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
                    _pCodAplicacion = value;
                }
                else
                {
                    _pCodAplicacion = string.Empty;
                }
            }
        }
        public string pExtorno
        {
            get
            {
                if ((_pExtorno != null))
                {
                    return _pExtorno;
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
                    _pExtorno = value;
                }
                else
                {
                    _pExtorno = string.Empty;
                }
            }
        }
        public string pCodBanco
        {
            get
            {
                if ((_pCodBanco != null))
                {
                    return _pCodBanco;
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
                    _pCodBanco = value;
                }
                else
                {
                    _pCodBanco = string.Empty;
                }
            }
        }
        public string pCodReenvia
        {
            get
            {
                if ((_pCodReenvia != null))
                {
                    return _pCodReenvia;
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
                    _pCodReenvia = value;
                }
                else
                {
                    _pCodReenvia = string.Empty;
                }
            }
        }
        public string pCodMoneda
        {
            get
            {
                if ((_pCodMoneda != null))
                {
                    return _pCodMoneda;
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
                    _pCodMoneda = value;
                }
                else
                {
                    _pCodMoneda = string.Empty;
                }
            }
        }
        public string pTipoIdentific
        {
            get
            {
                if ((_pTipoIdentific != null))
                {
                    return _pTipoIdentific;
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
                    _pTipoIdentific = value;
                }
                else
                {
                    _pTipoIdentific = string.Empty;
                }
            }
        }
        public string pDatoIdentific
        {
            get
            {
                if ((_pDatoIdentific != null))
                {
                    return _pDatoIdentific;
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
                    _pDatoIdentific = value;
                }
                else
                {
                    _pDatoIdentific = string.Empty;
                }
            }
        }
        public string pFechaHora
        {
            get
            {
                if ((_pFechaHora != null))
                {
                    return _pFechaHora;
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
                    _pFechaHora = value;
                }
                else
                {
                    _pFechaHora = string.Empty;
                }
            }
        }
        public string pTrace
        {
            get
            {
                if ((_pTrace != null))
                {
                    return _pTrace;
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
                    _pTrace = value;
                }
                else
                {
                    _pTrace = string.Empty;
                }
            }
        }
        public string pCodBancoOrig
        {
            get
            {
                if ((_pCodBancoOrig != null))
                {
                    return _pCodBancoOrig;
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
                    _pCodBancoOrig = value;
                }
                else
                {
                    _pCodBancoOrig = string.Empty;
                }
            }
        }
        public string pCodReenviaOrig
        {
            get
            {
                if ((_pCodReenviaOrig != null))
                {
                    return _pCodReenviaOrig;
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
                    _pCodReenviaOrig = value;
                }
                else
                {
                    _pCodReenviaOrig = string.Empty;
                }
            }
        }
        public string pNroOperCobOrig
        {
            get
            {
                if ((_pNroOperCobOrig != null))
                {
                    return _pNroOperCobOrig;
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
                    _pNroOperCobOrig = value;
                }
                else
                {
                    _pNroOperCobOrig = string.Empty;
                }
            }
        }
        public DateTime pFechaHoraOrig
        {
            get
            {
                if ((_pFechaHoraOrig != null))
                {
                    return _pFechaHoraOrig;
                }
                else
                {
                    return System.DateTime.Today;
                }
            }
            set
            {
                if ((value != null))
                {
                    _pFechaHoraOrig = value;
                }
                else
                {
                    _pFechaHoraOrig = System.DateTime.Today;
                }
            }
        }
        public string pTraceOrig
        {
            get
            {
                if ((_pTraceOrig != null))
                {
                    return _pTraceOrig;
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
                    _pTraceOrig = value;
                }
                else
                {
                    _pTraceOrig = string.Empty;
                }
            }
        }
        public string pNroOperacion
        {
            get
            {
                if ((_pNroOperacion != null))
                {
                    return _pNroOperacion;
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
                    _pNroOperacion = value;
                }
                else
                {
                    _pNroOperacion = string.Empty;
                }
            }
        }
        public string pNombreComercio
        {
            get
            {
                if ((_pNombreComercio != null))
                {
                    return _pNombreComercio;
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
                    _pNombreComercio = value;
                }
                else
                {
                    _pNombreComercio = string.Empty;
                }
            }
        }
        public string pNroComercio
        {
            get
            {
                if ((_pNroComercio != null))
                {
                    return _pNroComercio;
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
                    _pNroComercio = value;
                }
                else
                {
                    _pNroComercio = string.Empty;
                }
            }
        }
        public string pCodAgencia
        {
            get
            {
                if ((_pCodAgencia != null))
                {
                    return _pCodAgencia;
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
                    _pCodAgencia = value;
                }
                else
                {
                    _pCodAgencia = string.Empty;
                }
            }
        }
        public string pCodCanal
        {
            get
            {
                if ((_pCodCanal != null))
                {
                    return _pCodCanal;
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
                    _pCodCanal = value;
                }
                else
                {
                    _pCodCanal = string.Empty;
                }
            }
        }
        public string pCodCiudad
        {
            get
            {
                if ((_pCodCiudad != null))
                {
                    return _pCodCiudad;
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
                    _pCodCiudad = value;
                }
                else
                {
                    _pCodCiudad = string.Empty;
                }
            }
        }
        public string pNroTerminal
        {
            get
            {
                if ((_pNroTerminal != null))
                {
                    return _pNroTerminal;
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
                    _pNroTerminal = value;
                }
                else
                {
                    _pNroTerminal = string.Empty;
                }
            }
        }
        public string pPlaza
        {
            get
            {
                if ((_pPlaza != null))
                {
                    return _pPlaza;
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
                    _pPlaza = value;
                }
                else
                {
                    _pPlaza = string.Empty;
                }
            }
        }
        public string pMedioPago
        {
            get
            {
                if ((_pMedioPago != null))
                {
                    return _pMedioPago;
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
                    _pMedioPago = value;
                }
                else
                {
                    _pMedioPago = string.Empty;
                }
            }
        }
        public string pNroReferencia
        {
            get
            {
                if ((_pNroReferencia != null))
                {
                    return _pNroReferencia;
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
                    _pNroReferencia = value;
                }
                else
                {
                    _pNroReferencia = string.Empty;
                }
            }
        }
        public string pNroCheque1
        {
            get
            {
                if ((_pNroCheque1 != null))
                {
                    return _pNroCheque1;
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
                    _pNroCheque1 = value;
                }
                else
                {
                    _pNroCheque1 = string.Empty;
                }
            }
        }
        public string pNroCheque2
        {
            get
            {
                if ((_pNroCheque2 != null))
                {
                    return _pNroCheque2;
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
                    _pNroCheque2 = value;
                }
                else
                {
                    _pNroCheque2 = string.Empty;
                }
            }
        }
        public string pNroCheque3
        {
            get
            {
                if ((_pNroCheque3 != null))
                {
                    return _pNroCheque3;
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
                    _pNroCheque3 = value;
                }
                else
                {
                    _pNroCheque3 = string.Empty;
                }
            }
        }
        public string pPlazaBcoCheque1
        {
            get
            {
                if ((_pPlazaBcoCheque1 != null))
                {
                    return _pPlazaBcoCheque1;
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
                    _pPlazaBcoCheque1 = value;
                }
                else
                {
                    _pPlazaBcoCheque1 = string.Empty;
                }
            }
        }
        public string pPlazaBcoCheque2
        {
            get
            {
                if ((_pPlazaBcoCheque2 != null))
                {
                    return _pPlazaBcoCheque2;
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
                    _pPlazaBcoCheque2 = value;
                }
                else
                {
                    _pPlazaBcoCheque2 = string.Empty;
                }
            }
        }
        public string pPlazaBcoCheque3
        {
            get
            {
                if ((_pPlazaBcoCheque3 != null))
                {
                    return _pPlazaBcoCheque3;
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
                    _pPlazaBcoCheque3 = value;
                }
                else
                {
                    _pPlazaBcoCheque3 = string.Empty;
                }
            }
        }
        public string pBcoGiradCheque1
        {
            get
            {
                if ((_pBcoGiradCheque1 != null))
                {
                    return _pBcoGiradCheque1;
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
                    _pBcoGiradCheque1 = value;
                }
                else
                {
                    _pBcoGiradCheque1 = string.Empty;
                }
            }
        }
        public string pBcoGiradCheque2
        {
            get
            {
                if ((_pBcoGiradCheque2 != null))
                {
                    return _pBcoGiradCheque2;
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
                    _pBcoGiradCheque2 = value;
                }
                else
                {
                    _pBcoGiradCheque2 = string.Empty;
                }
            }
        }
        public string pBcoGiradCheque3
        {
            get
            {
                if ((_pBcoGiradCheque3 != null))
                {
                    return _pBcoGiradCheque3;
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
                    _pBcoGiradCheque3 = value;
                }
                else
                {
                    _pBcoGiradCheque3 = string.Empty;
                }
            }
        }
        public decimal pPagoEfectivo
        {
            get
            {
                if ((_pPagoEfectivo != null))
                {
                    return _pPagoEfectivo;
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
                    _pPagoEfectivo = value;
                }
                else
                {
                    _pPagoEfectivo = 0;
                }
            }
        }
        public decimal pPagoTotal
        {
            get
            {
                if ((_pPagoTotal != null))
                {
                    return _pPagoTotal;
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
                    _pPagoTotal = value;
                }
                else
                {
                    _pPagoTotal = 0;
                }
            }
        }
        public string pDatoTransaccion
        {
            get
            {
                if ((_pDatoTransaccion != null))
                {
                    return _pDatoTransaccion;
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
                    _pDatoTransaccion = value;
                }
                else
                {
                    _pDatoTransaccion = string.Empty;
                }
            }
        }
        public string pEstadoDeudor
        {
            get
            {
                if ((_pEstadoDeudor != null))
                {
                    return _pEstadoDeudor;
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
                    _pEstadoDeudor = value;
                }
                else
                {
                    _pEstadoDeudor = string.Empty;
                }
            }
        }
        public string pCodTipoServicio
        {
            get
            {
                if ((_pCodTipoServicio != null))
                {
                    return _pCodTipoServicio;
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
                    _pCodTipoServicio = value;
                }
                else
                {
                    _pCodTipoServicio = string.Empty;
                }
            }
        }
        public decimal pNroDocs
        {
            get
            {
                if ((_pNroDocs != null))
                {
                    return _pNroDocs;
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
                    _pNroDocs = value;
                }
                else
                {
                    _pNroDocs = 0;
                }
            }
        }
        public decimal pMontoPagado
        {
            get
            {
                if ((_pMontoPagado != null))
                {
                    return _pMontoPagado;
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
                    _pMontoPagado = value;
                }
                else
                {
                    _pMontoPagado = 0;
                }
            }
        }
        public string pDatoServicio
        {
            get
            {
                if ((_pDatoServicio != null))
                {
                    return _pDatoServicio;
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
                    _pDatoServicio = value;
                }
                else
                {
                    _pDatoServicio = string.Empty;
                }
            }
        }
        public string pTipoServicio
        {
            get
            {
                if ((_pTipoServicio != null))
                {
                    return _pTipoServicio;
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
                    _pTipoServicio = value;
                }
                else
                {
                    _pTipoServicio = string.Empty;
                }
            }
        }
        public string pNumeroDoc
        {
            get
            {
                if ((_pNumeroDoc != null))
                {
                    return _pNumeroDoc;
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
                    _pNumeroDoc = value;
                }
                else
                {
                    _pNumeroDoc = string.Empty;
                }
            }
        }
        public string pMontoOrigDeuda
        {
            get
            {
                if ((_pMontoOrigDeuda != null))
                {
                    return _pMontoOrigDeuda;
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
                    _pMontoOrigDeuda = value;
                }
                else
                {
                    _pMontoOrigDeuda = string.Empty;
                }
            }
        }
        
        public string pPeriodoCotizacion
        {
            get
            {
                if ((_pPeriodoCotizacion != null))
                {
                    return _pPeriodoCotizacion;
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
                    _pPeriodoCotizacion = value;
                }
                else
                {
                    _pPeriodoCotizacion = string.Empty;
                }
            }
        }
        public string pCodConcepto1
        {
            get
            {
                if ((_pCodConcepto1 != null))
                {
                    return _pCodConcepto1;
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
                    _pCodConcepto1 = value;
                }
                else
                {
                    _pCodConcepto1 = string.Empty;
                }
            }
        }
        public string pCodConcepto2
        {
            get
            {
                if ((_pCodConcepto2 != null))
                {
                    return _pCodConcepto2;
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
                    _pCodConcepto2 = value;
                }
                else
                {
                    _pCodConcepto2 = string.Empty;
                }
            }
        }
        public string pCodConcepto3
        {
            get
            {
                if ((_pCodConcepto3 != null))
                {
                    return _pCodConcepto3;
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
                    _pCodConcepto3 = value;
                }
                else
                {
                    _pCodConcepto3 = string.Empty;
                }
            }
        }
        public string pCodConcepto4
        {
            get
            {
                if ((_pCodConcepto4 != null))
                {
                    return _pCodConcepto4;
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
                    _pCodConcepto4 = value;
                }
                else
                {
                    _pCodConcepto4 = string.Empty;
                }
            }
        }
        public string pCodConcepto5
        {
            get
            {
                if ((_pCodConcepto5 != null))
                {
                    return _pCodConcepto5;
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
                    _pCodConcepto5 = value;
                }
                else
                {
                    _pCodConcepto5 = string.Empty;
                }
            }
        }
        public decimal pImporteConcepto1
        {
            get
            {
                if ((_pImporteConcepto1 != null))
                {
                    return _pImporteConcepto1;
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
                    _pImporteConcepto1 = value;
                }
                else
                {
                    _pImporteConcepto1 = 0;
                }
            }
        }
        public decimal pImporteConcepto2
        {
            get
            {
                if ((_pImporteConcepto2 != null))
                {
                    return _pImporteConcepto2;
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
                    _pImporteConcepto2 = value;
                }
                else
                {
                    _pImporteConcepto2 = 0;
                }
            }
        }
        public decimal pImporteConcepto3
        {
            get
            {
                if ((_pImporteConcepto3 != null))
                {
                    return _pImporteConcepto3;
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
                    _pImporteConcepto3 = value;
                }
                else
                {
                    _pImporteConcepto3 = 0;
                }
            }
        }
        public decimal pImporteConcepto4
        {
            get
            {
                if ((_pImporteConcepto4 != null))
                {
                    return _pImporteConcepto4;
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
                    _pImporteConcepto4 = value;
                }
                else
                {
                    _pImporteConcepto4 = 0;
                }
            }
        }
        public decimal pImporteConcepto5
        {
            get
            {
                if ((_pImporteConcepto5 != null))
                {
                    return _pImporteConcepto5;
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
                    _pImporteConcepto5 = value;
                }
                else
                {
                    _pImporteConcepto5 = 0;
                }
            }
        }
        public string pDatoDocumento
        {
            get
            {
                if ((_pDatoDocumento != null))
                {
                    return _pDatoDocumento;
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
                    _pDatoDocumento = value;
                }
                else
                {
                    _pDatoDocumento = string.Empty;
                }
            }
        }
        public decimal pPosUltDocumento
        {
            get
            {
                if ((_pPosUltDocumento != null))
                {
                    return _pPosUltDocumento;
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
                    _pPosUltDocumento = value;
                }
                else
                {
                    _pPosUltDocumento = 0;
                }
            }
        }
        public string pNumeroComercio
        {
            get
            {
                if ((_pNumeroComercio != null))
                {
                    return _pNumeroComercio;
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
                    _pNumeroComercio = value;
                }
                else
                {
                    _pNumeroComercio = string.Empty;
                }
            }
        }
        public decimal pImportePago
        {
            get
            {
                if ((_pImportePago != null))
                {
                    return _pImportePago;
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
                    _pImportePago = value;
                }
                else
                {
                    _pImportePago = 0;
                }
            }
        }


        //variables para consulta OAC
        public string xNombreCliente
        {
            get
            {
                if ((_xNombreCliente != null))
                {
                    return _xNombreCliente;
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
                    _xNombreCliente = value;
                }
                else
                {
                    _xNombreCliente = string.Empty;
                }
            }
        }
        public decimal xDeudaActual
        {


            get
            {
                if ((_xDeudaActual != null))
                {
                    return _xDeudaActual;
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
                    _xDeudaActual = value;
                }
                else
                {
                    _xDeudaActual = 0;
                }
            }
        }
        public decimal xDeudaVencida
        {
            get
            {
                if ((_xDeudaVencida != null))
                {
                    return _xDeudaVencida;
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
                    _xDeudaVencida = value;
                }
                else
                {
                    _xDeudaVencida = 0;
                }
            }
        }
        public decimal xTotalMontoDisputa
        {
            get
            {
                if ((_xTotalMontoDisputa != null))
                {
                    return _xTotalMontoDisputa;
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
                    _xTotalMontoDisputa = value;
                }
                else
                {
                    _xTotalMontoDisputa = 0;
                }
            }
        }
        public string xFechaUltFactura
        {
            get
            {
                if ((_xFechaUltFactura != null))
                {
                    return _xFechaUltFactura;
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
                    _xFechaUltFactura = value;
                }
                else
                {
                    _xFechaUltFactura = string.Empty;
                }
            }
        }
        public string xFechaUtlPago
        {
            get
            {
                if ((_xFechaUtlPago != null))
                {
                    return _xFechaUtlPago;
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
                    _xFechaUtlPago = value;
                }
                else
                {
                    _xFechaUtlPago = string.Empty;
                }
            }
        }
        public string xCodCuenta
        {
            get
            {
                if ((_xCodCuenta != null))
                {
                    return _xCodCuenta;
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
                    _xCodCuenta = value;
                }
                else
                {
                    _xCodCuenta = string.Empty;
                }
            }
        }
        public string xCodCuentaAlterna
        {
            get
            {
                if ((_xCodCuentaAlterna != null))
                {
                    return _xCodCuentaAlterna;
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
                    _xCodCuentaAlterna = value;
                }
                else
                {
                    _xCodCuentaAlterna = string.Empty;
                }
            }
        }
        public string xDescUbigeo
        {
            get
            {
                if ((_xDescUbigeo != null))
                {
                    return _xDescUbigeo;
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
                    _xDescUbigeo = value;
                }
                else
                {
                    _xDescUbigeo = string.Empty;
                }
            }
        }
        public string xTipoCliente
        {
            get
            {
                if ((_xTipoCliente != null))
                {
                    return _xTipoCliente;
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
                    _xTipoCliente = value;
                }
                else
                {
                    _xTipoCliente = string.Empty;
                }
            }
        }
        public string xEstadoCuenta
        {
            get
            {
                if ((_xEstadoCuenta != null))
                {
                    return _xEstadoCuenta;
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
                    _xEstadoCuenta = value;
                }
                else
                {
                    _xEstadoCuenta = string.Empty;
                }
            }
        }
        public string xFechaActivacion
        {
            get
            {
                if ((_xFechaActivacion != null))
                {
                    return _xFechaActivacion;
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
                    _xFechaActivacion = value;
                }
                else
                {
                    _xFechaActivacion = string.Empty;
                }
            }
        }
        public string xCicloFacturacion
        {
            get
            {
                if ((_xCicloFacturacion != null))
                {
                    return _xCicloFacturacion;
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
                    _xCicloFacturacion = value;
                }
                else
                {
                    _xCicloFacturacion = string.Empty;
                }
            }
        }
        public decimal xLimiteCredito
        {
            get
            {
                if ((_xLimiteCredito != null))
                {
                    return _xLimiteCredito;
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
                    _xLimiteCredito = value;
                }
                else
                {
                    _xLimiteCredito = 0;
                }
            }
        }
        public string xCreditScore
        {
            get
            {
                if ((_xCreditScore != null))
                {
                    return _xCreditScore;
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
                    _xCreditScore = value;
                }
                else
                {
                    _xCreditScore = string.Empty;
                }
            }
        }
        public string xTipoPago
        {
            get
            {
                if ((_xTipoPago != null))
                {
                    return _xTipoPago;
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
                    _xTipoPago = value;
                }
                else
                {
                    _xTipoPago = string.Empty;
                }
            }
        }

        public decimal xAbono
        {
            get
            {
                if ((_xAbono != null))
                {
                    return _xAbono;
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
                    _xAbono = value;
                }
                else
                {
                    _xAbono = 0;
                }
            }
        }
        public decimal xCargo
        {
            get
            {
                if ((_xCargo != null))
                {
                    return _xCargo;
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
                    _xCargo = value;
                }
                else
                {
                    _xCargo = 0;
                }
            }
        }
        public string xDescripDocumento
        {
            get
            {
                if ((_xDescripDocumento != null))
                {
                    return _xDescripDocumento;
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
                    _xDescripDocumento = value;
                }
                else
                {
                    _xDescripDocumento = string.Empty;
                }
            }
        }
        public decimal xDeudaPEN
        {
            get
            {
                if ((_xDeudaPEN != null))
                {
                    return _xDeudaPEN;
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
                    _xDeudaPEN = value;
                }
                else
                {
                    _xDeudaPEN = 0;
                }
            }
        }
        public decimal xDeudaUSD
        {
            get
            {
                if ((_xDeudaUSD != null))
                {
                    return _xDeudaUSD;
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
                    _xDeudaUSD = value;
                }
                else
                {
                    _xDeudaUSD = 0;
                }
            }
        }
        public decimal xDocAnio
        {
            get
            {
                if ((_xDocAnio != null))
                {
                    return _xDocAnio;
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
                    _xDocAnio = value;
                }
                else
                {
                    _xDocAnio = 0;
                }
            }
        }
        public decimal xDocAnioVenc
        {
            get
            {
                if ((_xDocAnioVenc != null))
                {
                    return _xDocAnioVenc;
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
                    _xDocAnioVenc = value;
                }
                else
                {
                    _xDocAnioVenc = 0;
                }
            }
        }
        public decimal xDocMes
        {
            get
            {
                if ((_xDocMes != null))
                {
                    return _xDocMes;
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
                    _xDocMes = value;
                }
                else
                {
                    _xDocMes = 0;
                }
            }
        }
        public decimal xDocMesVenc
        {
            get
            {
                if ((_xDocMesVenc != null))
                {
                    return _xDocMesVenc;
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
                    _xDocMesVenc = value;
                }
                else
                {
                    _xDocMesVenc = 0;
                }
            }
        }
        public string xEstadoDocumento
        {
            get
            {
                if ((_xEstadoDocumento != null))
                {
                    return _xEstadoDocumento;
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
                    _xEstadoDocumento = value;
                }
                else
                {
                    _xEstadoDocumento = string.Empty;
                }
            }
        }
        public string xFechaEmision
        {
            get
            {
                if ((_xFechaEmision != null))
                {
                    return _xFechaEmision;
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
                    _xFechaEmision = value;
                }
                else
                {
                    _xFechaEmision = string.Empty;
                }
            }
        }
        public string xFechaPago
        {
            get
            {
                if ((_xFechaPago != null))
                {
                    return _xFechaPago;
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
                    _xFechaPago = value;
                }
                else
                {
                    _xFechaPago = string.Empty;
                }
            }
        }
        public string xFechaRegistro
        {
            get
            {
                if ((_xFechaRegistro != null))
                {
                    return _xFechaRegistro;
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
                    _xFechaRegistro = value;
                }
                else
                {
                    _xFechaRegistro = string.Empty;
                }
            }
        }
        public string xFechaVencimiento
        {
            get
            {
                if ((_xFechaVencimiento != null))
                {
                    return _xFechaVencimiento;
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
                    _xFechaVencimiento = value;
                }
                else
                {
                    _xFechaVencimiento = string.Empty;
                }
            }
        }
        public string xFlagCargoCta
        {
            get
            {
                if ((_xFlagCargoCta != null))
                {
                    return _xFlagCargoCta;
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
                    _xFlagCargoCta = value;
                }
                else
                {
                    _xFlagCargoCta = string.Empty;
                }
            }
        }
        public decimal xImportePendiente
        {
            get
            {
                if ((_xImportePendiente != null))
                {
                    return _xImportePendiente;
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
                    _xImportePendiente = value;
                }
                else
                {
                    _xImportePendiente = 0;
                }
            }
        }
        public string xMoneda
        {
            get
            {
                if ((_xMoneda != null))
                {
                    return _xMoneda;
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
                    _xMoneda = value;
                }
                else
                {
                    _xMoneda = string.Empty;
                }
            }
        }
        public decimal xMontoFco
        {
            get
            {
                if ((_xMontoFco != null))
                {
                    return _xMontoFco;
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
                    _xMontoFco = value;
                }
                else
                {
                    _xMontoFco = 0;
                }
            }
        }
        public decimal xMontoFinan
        {
            get
            {
                if ((_xMontoFinan != null))
                {
                    return _xMontoFinan;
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
                    _xMontoFinan = value;
                }
                else
                {
                    _xMontoFinan = 0;
                }
            }
        }
        public decimal xMontoReclamado
        {
            get
            {
                if ((_xMontoReclamado != null))
                {
                    return _xMontoReclamado;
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
                    _xMontoReclamado = value;
                }
                else
                {
                    _xMontoReclamado = 0;
                }
            }
        }
        public string xNroDocumento
        {
            get
            {
                if ((_xNroDocumento != null))
                {
                    return _xNroDocumento;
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
                    _xNroDocumento = value;
                }
                else
                {
                    _xNroDocumento = string.Empty;
                }
            }
        }
        public string xNroOperacionPago
        {
            get
            {
                if ((_xNroOperacionPago != null))
                {
                    return _xNroOperacionPago;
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
                    _xNroOperacionPago = value;
                }
                else
                {
                    _xNroOperacionPago = string.Empty;
                }
            }
        }
        public string xNroTicket
        {
            get
            {
                if ((_xNroTicket != null))
                {
                    return _xNroTicket;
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
                    _xNroTicket = value;
                }
                else
                {
                    _xNroTicket = string.Empty;
                }
            }
        }
        public decimal xSaldo
        {
            get
            {
                if ((_xSaldo != null))
                {
                    return _xSaldo;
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
                    _xSaldo = value;
                }
                else
                {
                    _xSaldo = 0;
                }
            }
        }
        public decimal xSaldoFco
        {
            get
            {
                if ((_xSaldoFco != null))
                {
                    return _xSaldoFco;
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
                    _xSaldoFco = value;
                }
                else
                {
                    _xSaldoFco = 0;
                }
            }
        }
        public decimal xSaldoFinan
        {
            get
            {
                if ((_xSaldoFinan != null))
                {
                    return _xSaldoFinan;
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
                    _xSaldoFinan = value;
                }
                else
                {
                    _xSaldoFinan = 0;
                }
            }
        }
        public string xTelefono
        {
            get
            {
                if ((_xTelefono != null))
                {
                    return _xTelefono;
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
                    _xTelefono = value;
                }
                else
                {
                    _xTelefono = string.Empty;
                }
            }
        }
        public string xTipoDocumento
        {
            get
            {
                if ((_xTipoDocumento != null))
                {
                    return _xTipoDocumento;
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
                    _xTipoDocumento = value;
                }
                else
                {
                    _xTipoDocumento = string.Empty;
                }
            }
        }
        public string xUsuario
        {
            get
            {
                if ((_xUsuario != null))
                {
                    return _xUsuario;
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
                    _xUsuario = value;
                }
                else
                {
                    _xUsuario = string.Empty;
                }
            }
        }
        public decimal xMontoDocumento
        {
            get
            {
                if ((_xMontoDocumento != null))
                {
                    return _xMontoDocumento;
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
                    _xMontoDocumento = value;
                }
                else
                {
                    _xMontoDocumento = 0;
                }
            }
        }
        public string xFormaPago
        {
            get
            {
                if ((_xFormaPago != null))
                {
                    return _xFormaPago;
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
                    _xFormaPago = value;
                }
                else
                {
                    _xFormaPago = string.Empty;
                }
            }
        }
        public string xSaldoCuenta
        {
            get
            {
                if ((_xSaldoCuenta != null))
                {
                    return _xSaldoCuenta;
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
                    _xSaldoCuenta = value;
                }
                else
                {
                    _xSaldoCuenta = string.Empty;
                }
            }
        }

        public string MontoStr
        {
            get
            {
                if ((_MontoStr != null))
                {
                    return _MontoStr;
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
                    _MontoStr = value;
                }
                else
                {
                    _MontoStr = string.Empty;
                }
            }
        }

        /***** PROPIEDADES PARA LLENAR COMBOS DEL REPORTE SALDOS A FAVOR ******/
        //@INICIO 15/12/2014
        public string OrgFacID
        {
            get
            {
                if ((_xOrgFacID != null))
                {
                    return _xOrgFacID;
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
                    _xOrgFacID = value;
                }
                else
                {
                    _xOrgFacID = string.Empty;
                }
            }
        }

        public string OrgFacNombre
        {
            get
            {
                if ((_xOrgFacNombre != null))
                {
                    return _xOrgFacNombre;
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
                    _xOrgFacNombre = value;
                }
                else
                {
                    _xOrgFacNombre = string.Empty;
                }
            }
        }

        public string EstDocID
        {
            get
            {
                if ((_xEstDocID != null))
                {
                    return _xEstDocID;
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
                    _xEstDocID = value;
                }
                else
                {
                    _xEstDocID = string.Empty;
                }
            }
        }

        public string EstDocNombre
        {
            get
            {
                if ((_xEstDocNombre != null))
                {
                    return _xEstDocNombre;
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
                    _xEstDocNombre = value;
                }
                else
                {
                    _xEstDocNombre = string.Empty;
                }
            }
        }

        public string EntidadId
        {
            get
            {
                if ((_xEntidadID != null))
                {
                    return _xEntidadID;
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
                    _xEntidadID = value;
                }
                else
                {
                    _xEntidadID = string.Empty;
                }
            }
        }

        public string EntidadNombre
        {
            get
            {
                if ((_xEntidadNombre != null))
                {
                    return _xEntidadNombre;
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
                    _xEntidadNombre = value;
                }
                else
                {
                    _xEntidadNombre = string.Empty;
                }
            }
        }

        public string MonendaId
        {
            get
            {
                if ((_xMonedaID != null))
                {
                    return _xMonedaID;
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
                    _xMonedaID = value;
                }
                else
                {
                    _xMonedaID = string.Empty;
                }
            }
        }

        public string MonendaNombre
        {
            get
            {
                if ((_xMonedaNombre != null))
                {
                    return _xMonedaNombre;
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
                    _xMonedaNombre = value;
                }
                else
                {
                    _xMonedaNombre = string.Empty;
                }
            }
        }

        
        //@FIN 15/12/2014


        //-- GB 05-2014
        public string pIdATM { get; set; }
        public string pDescripATM { get; set; }
        //--

        // @GV 10/12/2014 : Reporte Saldos a favor
        public string RSFID { get; set; }
        public string RSFFecRegitro { get; set; }
        public string RSFFecPagoIni { get; set; }
        public string RSFFecPagoFin { get; set; }
        public string RSFFecRegPagoIni { get; set; }
        public string RSFFecRegPagoFin { get; set; }
        public string RSFUsuario { get; set; }
        public string RSFEntidad { get; set; }
        public string RSFEntidadDesc { get; set; }
        public string RSFMoneda { get; set; }
        public string RSFMonedaDesc { get; set; }
        public string RSFOrigen { get; set; }
        public string RSFOrigenDesc { get; set; }
        public string RSFEstDoc { get; set; }
        public string RSFEstDocDesc { get; set; }
        public string RSFIdnPago { get; set; }
        public string RSFEstado { get; set; }
    }
 }
