using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeReglasFinanciamiento
    {
        private int idReglasFinanciamiento;
        private string servicios;
        private string estado_servicios_deseado;
        private string tipo_cli;
        private double monto_min_finan;
        private double monto_max_finan;
        private int max_cuotas;
        private int cuota_min_inicial;
        private int costo_finan;
        private string regla;
        private string usuario;
        private string _cadenaLog4Net;
        private int _respuesta;
        private string _msgError;
        private string estado;
        private int plazo_pago;
        private string aplica_condo;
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

        public clbeReglasFinanciamiento()
        {
            //
            // TODO: agregar aquí la lógica del constructor
            
            _cadenaLog4Net = string.Empty;
            respuesta=0;
            msgError = "";
         
            _importePendiente = decimal.Zero;
            _item = 0;
        }
        public int IdReglasFinanciamiento
        {
            get { return idReglasFinanciamiento; }
            set { idReglasFinanciamiento = value; }
        }

        public string Servicios
        {
            get { return servicios; }
            set { servicios = value; }
        }
	
        public string Estado_servicios_deseado
        {
            get { return estado_servicios_deseado; }
            set { estado_servicios_deseado = value; }
        }
        
        public string Tipo_cli
        {
            get { return tipo_cli; }
            set { tipo_cli = value; }
        }

        public double Monto_min_finan
        {
            get { return monto_min_finan; }
            set { monto_min_finan = value; }
        }
	
        public double Monto_max_finan
        {
            get { return monto_max_finan; }
            set { monto_max_finan = value; }
        }

        public int Max_cuotas
        {
            get { return max_cuotas; }
            set { max_cuotas = value; }
        }

        public int Cuota_min_inicial
        {
            get { return cuota_min_inicial; }
            set { cuota_min_inicial = value; }
        }

        public int Costo_finan
        {
            get { return costo_finan; }
            set { costo_finan = value; }
        }

        public string Regla
        {
            get { return regla; }
            set { regla = value; }
        }

        public string Usuario
        {
            get { return usuario; }
            set { usuario = value; }
        }

        public string Estado
        {
            get { return estado; }
            set { estado = value; }
        }

        public int Plazo_pago
        {
            get { return plazo_pago; }
            set { plazo_pago = value; }
        }

        public string Aplica_condo
        {
            set { aplica_condo = value; }
            get { return aplica_condo; }
        }

        public string cadenaLog4Net
        {
            set { _cadenaLog4Net = value; }
            get { return _cadenaLog4Net; }
        }
        public int respuesta
        {
            set { _respuesta = value; }
            get { return _respuesta; }
        }

        public string msgError
        {
            set { _msgError = value; }
            get { return _msgError; }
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
    }
}
