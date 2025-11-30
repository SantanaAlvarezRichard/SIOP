using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeReglasFin_Roaming
    {
        private int idReglasFin_Roaming;
        private string alternativa;
        private int prioridad;        
        private string usuario;
        private string _cadenaLog4Net;
        private int _respuesta;
        private string _msgError;
        private string estado;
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

        public clbeReglasFin_Roaming()
        {
            //
            // TODO: agregar aquí la lógica del constructor
            
            _cadenaLog4Net = string.Empty;
            respuesta=0;
            msgError = "";
         
            _importePendiente = decimal.Zero;
            _item = 0;
        }
        public int IdReglasFin_Roaming
        {
            get { return idReglasFin_Roaming; }
            set { idReglasFin_Roaming = value; }
        }

        public string Alternativa
        {
            get { return alternativa; }
            set { alternativa = value; }
        }
        
        public int Prioridad
        {
            get { return prioridad; }
            set { prioridad = value; }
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
