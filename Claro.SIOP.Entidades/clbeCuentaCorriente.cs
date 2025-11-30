using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeCuentaCorriente 
    {
        
#region "atributos"
        
            //private const string FechaMinimaBD = "";
            //----------------------------------------
            private string _fechaRegistro;
            private string _fechaEmision;
            private string _fechaVencimiento;
            private string _fechaPago;
            private string _fechaInicio;
            private string _fechaFinal;
            private string _fechaConciliacion;
            private string _fechaCastigo;
            private string _fechaSolicitud;
            private string _fechaRechazo;
            private string _fechaAprobacion;
            private string _fechaDesafiliacion;
            private string _fechaVencTarjeta;
            //----------------------------------------
            private string _carrier;
            private string _transferido;
            private string _tipoAjuste;
            private string _detalle;
            private string _cadenaLog4Net;
            private string _nroReferencia;
            private string _descripcionPago;
            private string _OperadorLdi;
            private string _codigoCuenta;
            private string _nroFacturaClaro;
            private string _nroFacturaExternaLdi;
            private string _nombreOperadorLdi;
            private string _cicloFacturacion;
            private string _nroReciboOld;
            private string _nombreBanco;
            private string _tipoPago;
            private string _cuentaContable;
            private string _referenciaPago;
            private string _diasAprobacion;  
            private string _status;
            private string _tipoDebito;
            private string _moneda;
            private string _tipoCuenta;
            private string _estado;
            private string _nombreTitular;
            private string _dniTitular;       
            private string _motivoRechazo;
            private string _comentarios;
            private string _numeroCuenta;
            private string _aprobado;
            private string _act;
            private string _susp;
            private string _desp;
            private string _limiteCredito;
            private string _creditScore;
            private string _balance;
            private string _descripcion;
            private string _idTransaccion;
            // decimal
            private decimal _montoFacturado;
            private decimal _montoNoExigible;
            private decimal _importePendiente;
            private decimal _importePago;
            private decimal _deudaClaro;
            private decimal _deudaLdi;
            private decimal _montoTotalDeuda;
            private decimal _rebaja;
            private decimal _abono;
            private decimal _saldo;
            private decimal _montoTotal;
            // int
            private int _action;
            private int _item;
            private int _cantidadRegistros;

            // Array
            private object _arr_Nro1;
            private object _arr_Nro2;

        #endregion

#region "metodos"

            public clbeCuentaCorriente()
            {
                //-----------------------------------------
                _descripcion = string.Empty;
                _fechaRegistro = string.Empty;
                _fechaEmision = string.Empty;
                _fechaVencimiento = string.Empty;
                _fechaInicio = string.Empty;
                _fechaFinal = string.Empty;
                _fechaSolicitud = string.Empty;
                _fechaConciliacion = string.Empty;
                _fechaPago = string.Empty;
                _fechaRechazo = string.Empty;
                _fechaAprobacion = string.Empty;
                _fechaDesafiliacion = string.Empty;
                _fechaVencTarjeta = string.Empty;
                _fechaCastigo = string.Empty;
                _carrier = string.Empty;
                //-----------------------------------------
                _action = 0;
                _cantidadRegistros = 0;
                _item = 0;
                //-----------------------------------------
                _montoFacturado = decimal.Zero;
                _montoNoExigible = decimal.Zero;
                _rebaja = decimal.Zero;
                _importePendiente = decimal.Zero;
                _importePago = decimal.Zero;
                _deudaClaro = decimal.Zero;
                _deudaLdi = decimal.Zero;
                _montoTotalDeuda = decimal.Zero;
                _abono = decimal.Zero;
                _saldo = decimal.Zero;
                _montoTotal = decimal.Zero;
                //-----------------------------------------
                _aprobado = string.Empty;
                _tipoDebito = string.Empty;
                _tipoAjuste = string.Empty;
                _cadenaLog4Net = string.Empty;
                _detalle = string.Empty;
                _nroFacturaClaro = string.Empty;
                _nroFacturaExternaLdi = string.Empty;
                _nombreOperadorLdi = string.Empty;
                _transferido = string.Empty;
                _nroReferencia = string.Empty;
                _descripcionPago = string.Empty;
                _OperadorLdi = string.Empty;
                _codigoCuenta = string.Empty;
                _cicloFacturacion = string.Empty;
                _nroReciboOld = string.Empty;
                _nombreBanco = string.Empty;
                _tipoPago = string.Empty;
                _cuentaContable = string.Empty;
                _referenciaPago = string.Empty;
                _diasAprobacion = string.Empty;
                _status = string.Empty;
                _moneda = string.Empty;
                _tipoCuenta = string.Empty;
                _estado = string.Empty;
                _nombreTitular = string.Empty;
                _dniTitular = string.Empty;
                _motivoRechazo = string.Empty;
                _comentarios = string.Empty;
                _numeroCuenta = string.Empty;
                _act = string.Empty;
                _susp = string.Empty;
                _desp = string.Empty;
                _limiteCredito = string.Empty;
                _creditScore = string.Empty;
                _balance = string.Empty;
                _idTransaccion = string.Empty;
                //-------------------------------
                _arr_Nro1 = new object();
                _arr_Nro2 = new object();
            }

#endregion

#region "propiedades"

            public object arr_Nro1
            {
                get
                {
                    return _arr_Nro1;
                }
                set
                {
                    _arr_Nro1 = value;
                }
            }

            public object arr_Nro2
            {
                get
                {
                    return _arr_Nro2;
                }
                set
                {
                    _arr_Nro2 = value;
                }
            }

            public string carrier
            {
                get
                {
                    if ((_carrier != null))
                    {
                        return _carrier;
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
                        _carrier = value;
                    }
                    else
                    {
                        _carrier = string.Empty;
                    }
                }
            }

            public string aprobado
            {
                get
                {
                    if ((_aprobado != null))
                    {
                        return _aprobado;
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
                        _aprobado = value;
                    }
                    else
                    {
                        _aprobado = string.Empty;
                    }
                }
            }

            public string detalle
            {
                get
                {
                    if ((_detalle != null))
                    {
                        return _detalle;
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
                        _detalle = value;
                    }
                    else
                    {
                        _detalle = string.Empty;
                    }
                }
            }

            public string descripcion
            {
                get
                {
                    if ((_descripcion != null))
                    {
                        return _descripcion;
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
                        _descripcion = value;
                    }
                    else
                    {
                        _descripcion = string.Empty;
                    }
                }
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
         
            public string nroFacturaClaro
            {
                get
                {
                    if ((_nroFacturaClaro != null))
                    {
                        return _nroFacturaClaro;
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
                        _nroFacturaClaro = value;
                    }
                    else
                    {
                        _nroFacturaClaro = string.Empty;
                    }
                }
            }

            public string nroFacturaExternaLdi
            {
                get
                {
                    if ((_nroFacturaExternaLdi != null))
                    {
                        return _nroFacturaExternaLdi;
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
                        _nroFacturaExternaLdi = value;
                    }
                    else
                    {
                        _nroFacturaExternaLdi = string.Empty;
                    }
                }
            }

            public string nombreOperadorLdi
            {
                get
                {
                    if ((_nombreOperadorLdi != null))
                    {
                        return _nombreOperadorLdi;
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
                        _nombreOperadorLdi = value;
                    }
                    else
                    {
                        _nombreOperadorLdi = string.Empty;
                    }
                }
            }

            public string fechaRegistro
            {
                get
                {
                    if ((_fechaRegistro != null))
                    {
                        return _fechaRegistro;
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
                        _fechaRegistro = value;
                    }
                    else
                    {
                        _fechaRegistro = string.Empty;
                    }
                }
            }

            public string fechaEmision
            {
                get
                {
                    if ((_fechaEmision != null))
                    {
                        return _fechaEmision;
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
                        _fechaEmision = value;
                    }
                    else
                    {
                        _fechaEmision = string.Empty;
                    }
                }
            }

            public string fechaCastigo
            {
                get
                {
                    if ((_fechaCastigo != null))
                    {
                        return _fechaCastigo;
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
                        _fechaCastigo = value;
                    }
                    else
                    {
                        _fechaCastigo = string.Empty;
                    }
                }
            }

            public string fechaVencimiento
            {
                get
                {
                    if ((_fechaVencimiento != null))
                    {
                        return _fechaVencimiento;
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
                        _fechaVencimiento = value;
                    }
                    else
                    {
                        _fechaVencimiento = string.Empty;
                    }
                }
            }

            public Decimal montoFacturado
            {
                get
                {
                    return _montoFacturado;
                }
                set
                {
                    _montoFacturado = value;
                }
            }

            public Decimal montoNoExigible
            {
                get
                {
                    return _montoNoExigible;
                }
                set
                {
                    _montoNoExigible = value;
                }
            }

            public Decimal montoTotal
            {
                get
                {
                    return _montoTotal;
                }
                set
                {
                    _montoTotal = value;
                }
            }

            public Decimal importePendiente
            {
                get
                {
                    return _importePendiente;
                }
                set
                {
                    _importePendiente = value;
                }
            }

            public Decimal rebaja
            {
                get
                {
                    return _rebaja;
                }
                set
                {
                    _rebaja = value;
                }
            }

            public Int32 item
            {
                get
                {
                    return _item;
                }
                set
                {
                    _item = value;
                }
            }

            public string transferido
            {
                get
                {
                    if ((_transferido != null))
                    {
                        return _transferido;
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
                        _transferido = value;
                    }
                    else
                    {
                        _transferido = string.Empty;
                    }
                }
            }

            public string idTransaccion
            {
                get
                {
                    if ((_idTransaccion != null))
                    {
                        return _idTransaccion;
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
                        _idTransaccion = value;
                    }
                    else
                    {
                        _idTransaccion = string.Empty;
                    }
                }
            }

            public string tipoAjuste
            {
                get
                {
                    if ((_tipoAjuste != null))
                    {
                        return _tipoAjuste;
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
                        _tipoAjuste = value;
                    }
                    else
                    {
                        _tipoAjuste = string.Empty;
                    }
                }
            }

            public string nroReferencia
            {
                get
                {
                    if ((_nroReferencia != null))
                    {
                        return _nroReferencia;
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
                        _nroReferencia = value;
                    }
                    else
                    {
                        _nroReferencia = string.Empty;
                    }
                }
            }

            public string referenciaPago
            {
                get
                {
                    if ((_referenciaPago != null))
                    {
                        return _referenciaPago;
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
                        _referenciaPago = value;
                    }
                    else
                    {
                        _referenciaPago = string.Empty;
                    }
                }
            }

            public string descripcionPago
            {
                get
                {
                    if ((_descripcionPago != null))
                    {
                        return _descripcionPago;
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
                        _descripcionPago = value;
                    }
                    else
                    {
                        _descripcionPago = string.Empty;
                    }
                }
            }

            public Decimal importePago
            {
                get
                {
                    return _importePago;
                }
                set
                {
                    _importePago = value;
                }
            }

            public string fechaInicio
            {
                get
                {
                    if ((_fechaInicio != null))
                    {
                        return _fechaInicio;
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
                        _fechaInicio = value;
                    }
                    else
                    {
                        _fechaInicio = string.Empty;
                    }
                }
            }

            public string fechaFinal
            {
                get
                {
                    if ((_fechaFinal != null))
                    {
                        return _fechaFinal;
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
                        _fechaFinal = value;
                    }
                    else
                    {
                        _fechaFinal = string.Empty;
                    }
                }
            }

            public string diasAprobacion
            {
                get
                {
                    if ((_diasAprobacion != null))
                    {
                        return _diasAprobacion;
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
                        _diasAprobacion = value;
                    }
                    else
                    {
                        _diasAprobacion = string.Empty;
                    }
                }
            }

            public string OperadorLdi
            {
                get
                {
                    if ((_OperadorLdi != null))
                    {
                        return _OperadorLdi;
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
                        _OperadorLdi = value;
                    }
                    else
                    {
                        _OperadorLdi = string.Empty;
                    }
                }
            }

            public string codigoCuenta
            {
                get
                {
                    if ((_codigoCuenta != null))
                    {
                        return _codigoCuenta;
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
                        _codigoCuenta = value;
                    }
                    else
                    {
                        _codigoCuenta = string.Empty;
                    }
                }
            }

            public string numeroCuenta
            {
                get
                {
                    if ((_numeroCuenta != null))
                    {
                        return _numeroCuenta;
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
                        _numeroCuenta = value;
                    }
                    else
                    {
                        _numeroCuenta = string.Empty;
                    }
                }
            }

            public string cicloFacturacion
            {
                get
                {
                    if ((_cicloFacturacion != null))
                    {
                        return _cicloFacturacion;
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
                        _cicloFacturacion = value;
                    }
                    else
                    {
                        _cicloFacturacion = string.Empty;
                    }
                }
            }

            public string nroReciboOld
            {
                get
                {
                    if ((_nroReciboOld != null))
                    {
                        return _nroReciboOld;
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
                        _nroReciboOld = value;
                    }
                    else
                    {
                        _nroReciboOld = string.Empty;
                    }
                }
            }

            public string nombreBanco
            {
                get
                {
                    if ((_nombreBanco != null))
                    {
                        return _nombreBanco;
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
                        _nombreBanco = value;
                    }
                    else
                    {
                        _nombreBanco = string.Empty;
                    }
                }
            }

            public string tipoPago
            {
                get
                {
                    if ((_tipoPago != null))
                    {
                        return _tipoPago;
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
                        _tipoPago = value;
                    }
                    else
                    {
                        _tipoPago = string.Empty;
                    }
                }
            }

            public string fechaPago
            {
                get
                {
                    if ((_fechaPago != null))
                    {
                        return _fechaPago;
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
                        _fechaPago = value;
                    }
                    else
                    {
                        _fechaPago = string.Empty;
                    }
                }
            }

            public int action
            {
                get
                {
                    return _action;
                }
                set
                {
                    _action = value;
                }
            }

            public int cantidadRegistros
            {
                get
                {
                    return _cantidadRegistros;
                }
                set
                {
                    _cantidadRegistros = value;
                }
            }

            public string cuentaContable
            {
                get
                {
                    if ((_cuentaContable != null))
                    {
                        return _cuentaContable;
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
                        _cuentaContable = value;
                    }
                    else
                    {
                        _cuentaContable = string.Empty;
                    }
                }
            }

            public string fechaConciliacion
            {
                get
                {
                    if ((_fechaConciliacion != null))
                    {
                        return _fechaConciliacion;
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
                        _fechaConciliacion = value;
                    }
                    else
                    {
                        _fechaConciliacion = string.Empty;
                    }
                }
            }

            public string status
            {
                get
                {
                    if ((_status != null))
                    {
                        return _status;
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
                        _status = value;
                    }
                    else
                    {
                        _status = string.Empty;
                    }
                }
            }

            public string fechaSolicitud
            {
                get
                {
                    if ((_fechaSolicitud != null))
                    {
                        return _fechaSolicitud;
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
                        _fechaSolicitud = value;
                    }
                    else
                    {
                        _fechaSolicitud = string.Empty;
                    }
                }
            }

            public string tipoDebito
            {
                get
                {
                    if ((_tipoDebito != null))
                    {
                        return _tipoDebito;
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
                        _tipoDebito = value;
                    }
                    else
                    {
                        _tipoDebito = string.Empty;
                    }
                }
            }

            public string moneda
            {
                get
                {
                    if ((_moneda != null))
                    {
                        return _moneda;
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
                        _moneda = value;
                    }
                    else
                    {
                        _moneda = string.Empty;
                    }
                }
            }

            public string tipoCuenta
            {
                get
                {
                    if ((_tipoCuenta != null))
                    {
                        return _tipoCuenta;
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
                        _tipoCuenta = value;
                    }
                    else
                    {
                        _tipoCuenta = string.Empty;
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

            public string nombreTitular
            {
                get
                {
                    if ((_nombreTitular != null))
                    {
                        return _nombreTitular;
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
                        _nombreTitular = value;
                    }
                    else
                    {
                        _nombreTitular = string.Empty;
                    }
                }
            }

            public string dniTitular
            {
                get
                {
                    if ((_dniTitular != null))
                    {
                        return _dniTitular;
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
                        _dniTitular = value;
                    }
                    else
                    {
                        _dniTitular = string.Empty;
                    }
                }
            }

            public string fechaVencTarjeta
            {
                get
                {
                    if ((_fechaVencTarjeta != null))
                    {
                        return _fechaVencTarjeta;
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
                        _fechaVencTarjeta = value;
                    }
                    else
                    {
                        _fechaVencTarjeta = string.Empty;
                    }
                }
            }

            public string motivoRechazo
            {
                get
                {
                    if ((_motivoRechazo != null))
                    {
                        return _motivoRechazo;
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
                        _motivoRechazo = value;
                    }
                    else
                    {
                        _motivoRechazo = string.Empty;
                    }
                }
            }

            public string fechaRechazo
            {
                get
                {
                    if ((_fechaRechazo != null))
                    {
                        return _fechaRechazo;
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
                        _fechaRechazo = value;
                    }
                    else
                    {
                        _fechaRechazo = string.Empty;
                    }
                }
            }

            public string fechaAprobacion
            {
                get
                {
                    if ((_fechaAprobacion != null))
                    {
                        return _fechaAprobacion;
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
                        _fechaAprobacion = value;
                    }
                    else
                    {
                        _fechaAprobacion = string.Empty;
                    }
                }
            }

            public string fechaDesafiliacion
            {
                get
                {
                    if ((_fechaDesafiliacion != null))
                    {
                        return _fechaDesafiliacion;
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
                        _fechaDesafiliacion = value;
                    }
                    else
                    {
                        _fechaDesafiliacion = string.Empty;
                    }
                }
            }

            public string comentarios
            {
                get
                {
                    if ((_comentarios != null))
                    {
                        return _comentarios;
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
                        _comentarios = value;
                    }
                    else
                    {
                        _comentarios = string.Empty;
                    }
                }
            }

            public string act
            {
                get
                {
                    if ((_act != null))
                    {
                        return _act;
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
                        _act = value;
                    }
                    else
                    {
                        _act = string.Empty;
                    }
                }
            }

            public string susp
            {
                get
                {
                    if ((_susp != null))
                    {
                        return _susp;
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
                        _susp = value;
                    }
                    else
                    {
                        _susp = string.Empty;
                    }
                }
            }

            public string desp
            {
                get
                {
                    if ((_desp != null))
                    {
                        return _desp;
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
                        _desp = value;
                    }
                    else
                    {
                        _desp = string.Empty;
                    }
                }
            }

            public string limiteCredito
            {
                get
                {
                    if ((_limiteCredito != null))
                    {
                        return _limiteCredito;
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
                        _limiteCredito = value;
                    }
                    else
                    {
                        _limiteCredito = string.Empty;
                    }
                }
            }

            public string creditScore
            {
                get
                {
                    if ((_creditScore != null))
                    {
                        return _creditScore;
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
                        _creditScore = value;
                    }
                    else
                    {
                        _creditScore = string.Empty;
                    }
                }
            }

            public string balance
            {
                get
                {
                    if ((_balance != null))
                    {
                        return _balance;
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
                        _balance = value;
                    }
                    else
                    {
                        _balance = string.Empty;
                    }
                }
            }

            public Decimal deudaClaro
            {
                get
                {
                    return _deudaClaro;
                }
                set
                {
                    _deudaClaro = value;
                }
            }

            public Decimal deudaLdi
            {
                get
                {
                    return _deudaLdi;
                }
                set
                {
                    _deudaLdi = value;
                }
            }

            public Decimal montoTotalDeuda
            {
                get
                {
                    return _montoTotalDeuda;
                }
                set
                {
                    _montoTotalDeuda = value;
                }
            }

            public Decimal abono
            {
                get
                {
                    return _abono;
                }
                set
                {
                    _abono = value;
                }
            }

            public Decimal saldo
            {
                get
                {
                    return _saldo;
                }
                set
                {
                    _saldo = value;
                }
            }

#endregion

    }
}
