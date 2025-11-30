using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeReglasFin_DecisionDet
    {
        private int idReglasFin_DecisionDet;
        private int pos_ini;
        private int pos_fin;
        private int descuento;
        private int max_cuotas;
        private int cuota_min_inicial;
        private string usuario;
        private int idReglasFin_Roaming;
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

        public clbeReglasFin_DecisionDet()
        {
            //
            // TODO: agregar aquí la lógica del constructor

            _cadenaLog4Net = string.Empty;
            respuesta = 0;
            msgError = "";

            _importePendiente = decimal.Zero;
            _item = 0;
        }
        public int IdReglasFin_DecisionDet
        {
            get { return idReglasFin_DecisionDet; }
            set { idReglasFin_DecisionDet = value; }
        }

        public int Pos_ini
        {
            get { return pos_ini; }
            set { pos_ini = value; }
        }

        public int Pos_fin
        {
            get { return pos_fin; }
            set { pos_fin = value; }
        }

        public int Descuento
        {
            get { return descuento; }
            set { descuento = value; }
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

        public int IdReglasFin_Roaming
        {
            get { return idReglasFin_Roaming; }
            set { idReglasFin_Roaming = value; }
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

