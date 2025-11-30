using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeOAC_Documento
    {

        private Int32 _documento_id;
        private Int32 _financiamiento_id;
        private string _numero_documento;
        private DateTime _fecha_emision;
        private DateTime _fecha_vencimiento;
        private string _moneda;
        private decimal _monto_documento;
        private decimal _saldo_pendiente;
        private decimal _monto_disputa;
        private string _tipo_producto;
        private string _familia;
        private string _tipo_documento;
        private decimal _monto_final;
        private string _deuda_ldi; // Agregado 22/07/2013 - José Palomino Lévano
        private string _es_deuda_ldi;

        public string Es_deuda_ldi
        {
            get { return _es_deuda_ldi; }
            set { _es_deuda_ldi = value; }
        }

        public string deuda_ldi
        {
            get { return _deuda_ldi; }
            set { _deuda_ldi = value; }
        }

        public Int32 documento_id
        {
            set { _documento_id = value; }
            get { return _documento_id; }
        }

        public Int32 financiamiento_id
        {
            set { _financiamiento_id = value; }
            get { return _financiamiento_id; }
        }

        public string numero_documento
        {
            set { _numero_documento = value; }
            get { return _numero_documento; }
        }

        public DateTime fecha_emision
        {
            set { _fecha_emision = value; }
            get { return _fecha_emision; }
        }

        public DateTime fecha_vencimiento
        {
            set { _fecha_vencimiento = value; }
            get { return _fecha_vencimiento; }
        }

        public string moneda
        {
            set { _moneda = value; }
            get { return _moneda; }
        }

        public decimal monto_documento
        {
            set { _monto_documento = value; }
            get { return _monto_documento; }
        }

        public decimal saldo_pendiente
        {
            set { _saldo_pendiente = value; }
            get { return _saldo_pendiente; }
        }

        public decimal monto_disputa
        {
            set { _monto_disputa = value; }
            get { return _monto_disputa; }
        }

        public string tipo_producto
        {
            set { _tipo_producto = value; }
            get { return _tipo_producto; }
        }

        public string familia
        {
            set { _familia = value; }
            get { return _familia; }
        }

        public string tipo_documento
        {
            set { _tipo_documento = value; }
            get { return _tipo_documento; }
        }

        public decimal monto_final
        {
            set { _monto_final = value; }
            get { return _monto_final; }
        }
    }
}
