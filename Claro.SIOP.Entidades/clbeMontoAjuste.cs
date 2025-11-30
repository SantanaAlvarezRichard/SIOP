using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeMontoAjuste
    {
        #region "--- atributos ---"

        private Int32    _AJUSN_ID;
        private Int32    _AJUSN_ID_FINAN;
        private Int32    _AJUSN_NUM_OHXACT;  
        private DateTime _AJUSD_FEC_EMISION;
        private DateTime _AJUSD_FEC_VENCIM;
        private string   _AJUSD_FEC_AJUSTE;
        private decimal  _AJUSN_MON_FACTURA; 
        private string   _AJUSV_NUM_FACTURA;
        private decimal   _AJUSN_SALDO_PEND;
        private decimal  _AJUSN_MON_RECLAMO;
        private decimal  _AJUSN_MON_AJUSTE;
        private String   _AJUSV_ESTADO;
        private String   _AJUSC_CUENTA;
        private int      _AJUSC_CUSTOMER;
        private String   _cadenaLog4Net;
        private int      _respuesta;
        private String   _msgError;

       #endregion



        #region "--- Metodos----"
           public clbeMontoAjuste()
        {
              _AJUSN_ID             = 0;
              _AJUSN_ID_FINAN       = 0;
              _AJUSN_NUM_OHXACT     = 0;
              _AJUSV_NUM_FACTURA    = string.Empty;
              _AJUSN_MON_FACTURA    = 0;
              _AJUSN_SALDO_PEND     = 0;
              _AJUSN_MON_RECLAMO    = 0;
              _AJUSN_MON_AJUSTE     = 0;
              _AJUSV_ESTADO         = string.Empty;
              _AJUSC_CUENTA         = string.Empty;
              _AJUSC_CUSTOMER       = 0;
              _cadenaLog4Net        = string.Empty;
              _respuesta            = 0;
              _msgError             = string.Empty;
       }

        #endregion


        #region "--- propiedades ---"

           public int AJUSN_ID
           {
               set { _AJUSN_ID = value; }
               get { return _AJUSN_ID; }
           }

           public Int32  AJUSN_ID_FINAN
           {
               set { _AJUSN_ID_FINAN = value; }
               get { return _AJUSN_ID_FINAN; }
           }

           public Int32 AJUSN_NUM_OHXACT
           {
               set { _AJUSN_NUM_OHXACT = value; }
               get { return _AJUSN_NUM_OHXACT; }
           }

           public string AJUSV_NUM_FACTURA
           {
               set { _AJUSV_NUM_FACTURA = value; }
               get { return _AJUSV_NUM_FACTURA; }
           }


           public decimal AJUSN_SALDO_PEND
           {
               set { _AJUSN_SALDO_PEND = value; }
               get { return _AJUSN_SALDO_PEND; }
           }


        public decimal AJUSN_MON_RECLAMO
           {
               set { _AJUSN_MON_RECLAMO = value; }
               get { return _AJUSN_MON_RECLAMO; }
           }


        public decimal AJUSN_MON_AJUSTE
           {
               set { _AJUSN_MON_AJUSTE = value; }
               get { return _AJUSN_MON_AJUSTE; }
           }


        public string AJUSV_ESTADO
           {
               set { _AJUSV_ESTADO = value; }
               get { return _AJUSV_ESTADO; }
           }
        

        public string AJUSC_CUENTA
           {
               set { _AJUSC_CUENTA = value; }
               get { return _AJUSC_CUENTA; }
           }


        public DateTime AJUSD_FEC_EMISION
        {
            set { _AJUSD_FEC_EMISION = value; }
            get { return _AJUSD_FEC_EMISION; }
        }


        public DateTime AJUSD_FEC_VENCIM
        {
            set { _AJUSD_FEC_VENCIM = value; }
            get { return _AJUSD_FEC_VENCIM; }
        }


        public string AJUSD_FEC_AJUSTE
        {
            set { _AJUSD_FEC_AJUSTE = value; }
            get { return _AJUSD_FEC_AJUSTE; }
        }

        public decimal AJUSN_MON_FACTURA
        {
            set { _AJUSN_MON_FACTURA = value; }
            get { return _AJUSN_MON_FACTURA; }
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


        

        #endregion


    }
}
