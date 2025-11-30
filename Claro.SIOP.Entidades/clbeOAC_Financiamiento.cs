using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeOAC_Financiamiento
    {
        
        private Int32 _financiamiento_id;
        private string _codigo_cliente_unico;
        private string _tipo_documento;
        private string _numero_documento;
        private string _id_cliente;
        private string _tipo_producto;
        private string _origen;
        private string _razonsocial_cliente;
        private string _ciclo;
        private string _direccion_cliente;
        private decimal _limite_credito;
        private string _departamento;
        private string _distrito;
        private string _estado_cuenta;
        private decimal _monto_deuda;
        private decimal _monto_inicial;
        private Int32 _flag_condonacion;
        private decimal _monto_condonacion;
        private Int32 _cuota_reversion;
        private decimal _monto_financiamiento;
        private DateTime? _fecha_bloqueo;
        private Int32 _total_cuotas;
        private decimal _valor_cuotas;
        private decimal _costo_financiamiento;
        private Int32 _cuota_desbloqueo;
        private Int32 _cuotas_pagadas;
        private string _estado_financiamiento;
        private Int32 _flag_estado;
        private string _comentario_financiamiento;
        private Int32 _flag_roaming;
        private string _punto_atencion;
        private string _usuario_registro;
        private DateTime _fecha_registro;
        private DateTime _fecha_emision;
        private string _usuario_modificacion;
        private DateTime _fecha_modificacion;
        private List<clbeOAC_Documento> _documentos;

        private string _msgError;
        private Int32 _respuesta;
        private string _log4net;
        private string _campo_busqueda;

        private string _regla;

        public string regla
        {
            get { return _regla; }
            set { _regla = value; }
        }


        public Int32 financiamiento_id
        {
            set { _financiamiento_id = value; }
            get { return _financiamiento_id; }
        }

        public string codigo_cliente_unico
        {
            set { _codigo_cliente_unico = value; }
            get { return _codigo_cliente_unico; }
        }
        
        public string tipo_documento
        {
            set { _tipo_documento = value; }
            get { return _tipo_documento; }
        }
        
        public string numero_documento
        {
            set { _numero_documento = value; }
            get { return _numero_documento; }
        }

        public string id_cliente
        {
            set { _id_cliente = value; }
            get { return _id_cliente; }
        }

        public string tipo_producto
        {
            set { _tipo_producto = value; }
            get { return _tipo_producto; }
        }
        
        public string origen
        {
            set { _origen = value; }
            get { return _origen; }
        }

        public string razonsocial_cliente
        {
            set { _razonsocial_cliente = value; }
            get { return _razonsocial_cliente; }
        }

        public string ciclo
        {
            set { _ciclo = value; }
            get { return _ciclo; }
        }

        public string direccion_cliente
        {
            set { _direccion_cliente = value; }
            get { return _direccion_cliente; }
        }

        public decimal limite_credito
        {
            set { _limite_credito = value; }
            get { return _limite_credito; }
        }

        public string departamento
        {
            set { _departamento = value; }
            get { return _departamento; }
        }

        public string distrito
        {
            set { _distrito = value; }
            get { return _distrito; }
        }

        public string estado_cuenta
        {
            set { _estado_cuenta = value; }
            get { return _estado_cuenta; }
        }

        public decimal monto_deuda
        {
            set { _monto_deuda = value; }
            get { return _monto_deuda; }
        }

        public decimal monto_inicial
        {
            set { _monto_inicial = value; }
            get { return _monto_inicial; }
        }

        public Int32 flag_condonacion
        {
            set { _flag_condonacion = value; }
            get { return _flag_condonacion; }
        }

        public decimal monto_condonacion
        {
            set { _monto_condonacion = value; }
            get { return _monto_condonacion; }
        }

        public Int32 cuota_reversion
        {
            set { _cuota_reversion = value; }
            get { return _cuota_reversion; }
        }

        public decimal monto_financiamiento
        {
            set { _monto_financiamiento = value; }
            get { return _monto_financiamiento; }
        }

        public DateTime? fecha_bloqueo
        {
            set { _fecha_bloqueo = value; }
            get { return _fecha_bloqueo; }
        }

        public Int32 total_cuotas
        {
            set { _total_cuotas = value; }
            get { return _total_cuotas; }
        }

        public decimal valor_cuotas
        {
            set { _valor_cuotas = value; }
            get { return _valor_cuotas; }
        }

        public decimal costo_financiamiento
        {
            set { _costo_financiamiento = value; }
            get { return _costo_financiamiento; }
        }

        public Int32 cuota_desbloqueo
        {
            set { _cuota_desbloqueo = value; }
            get { return _cuota_desbloqueo; }
        }

        public Int32 cuotas_pagadas
        {
            set { _cuotas_pagadas = value; }
            get { return _cuotas_pagadas; }
        }

        public string estado_financiamiento
        {
            set { _estado_financiamiento = value; }
            get { return _estado_financiamiento; }
        }

        public Int32 flag_estado
        {
            set { _flag_estado = value; }
            get { return _flag_estado; }
        }

        public string comentario_financiamiento
        {
            set { _comentario_financiamiento = value; }
            get { return _comentario_financiamiento; }
        }

        public Int32 flag_roaming
        {
            set { _flag_roaming = value; }
            get { return _flag_roaming; }
        }

        public string punto_atencion
        {
            set { _punto_atencion = value; }
            get { return _punto_atencion; }
        }

        public string usuario_registro
        {
            set { _usuario_registro = value; }
            get { return _usuario_registro; }
        }
        
        public DateTime fecha_registro
        {
            set { _fecha_registro = value; }
            get { return _fecha_registro; }
        }

        public DateTime fecha_emision
        {
            set { _fecha_emision = value; }
            get { return _fecha_emision; }
        }

        public string usuario_modificacion
        {
            set { _usuario_modificacion = value; }
            get { return _usuario_modificacion; }
        }

        public DateTime fecha_modificacion
        {
            set { _fecha_modificacion = value; }
            get { return _fecha_modificacion; }
        }

        public List<clbeOAC_Documento> documentos
        {
            set { _documentos = value; }
            get { return _documentos; }
        }

        public string msgError
        {
            set { _msgError = value; }
            get { return _msgError; }
        }

        public Int32 respuesta
        {
            set { _respuesta = value; }
            get { return _respuesta; }
        }

        public string log4net
        {
            set { _log4net = value; }
            get { return _log4net; }
        }

        public string campo_busqueda
        {
            set { _campo_busqueda = value; }
            get { return _campo_busqueda; }
        }

    }
}
