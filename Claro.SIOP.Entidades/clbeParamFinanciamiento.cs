using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;

namespace Claro.SIOP.Entidades
{
    public class clbeParamFinanciamiento
    {
        private int idParamFinanciamiento;
  
        private string _cadenaLog4Net;
        private int _respuesta;
        private string _msgError;
        private string estado;
        private int cod_parametro;
        private string des_parametro;
        private string val_parametro;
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

        private string _usumodificacion; //Agregado por Josè Palomino 18/07/2013

        public clbeParamFinanciamiento()
        {
            //
            // TODO: agregar aquí la lógica del constructor

            _cadenaLog4Net = string.Empty;
            respuesta = 0;
            msgError = "";

            _importePendiente = decimal.Zero;
            _item = 0;
        }

        public string UsuModificacion
        {
            get { return _usumodificacion; }
            set { _usumodificacion = value; }
        }

        public int IdParamFinanciamiento
        {
            get { return idParamFinanciamiento; }
            set { idParamFinanciamiento = value; }
        }

        public string Estado
        {
            get { return estado; }
            set { estado = value; }
        }

        public int Cod_parametro
        {
            get { return cod_parametro; }
            set { cod_parametro = value; }
        }

        public string Des_parametro
        {
            get { return des_parametro; }
            set { des_parametro = value; }
        }

        public string Val_parametro
        {
            get { return val_parametro; }
            set { val_parametro = value; }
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
