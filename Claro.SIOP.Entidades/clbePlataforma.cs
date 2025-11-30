using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbePlataforma
    {
        public int pPlataformaID { get; set; }
        public string pDescripcion { get; set; }
        public int pEstado { get; set; }
        public string pUsuario { get; set; }
        public string pFechaMod { get; set; }

        public string pDescripTipoPago { get; set; }
        public string pOrigen { get; set; }
        public string pFechaPago { get; set; }
        public string pDatoPago { get; set; }
        public string pCodCliente { get; set; }
        public string pNomCliente { get; set; }
        public string pNumOperacion { get; set; }
        public string pNumRecibo { get; set; }
        public string pMoneda { get; set; }
        public Decimal pMonto { get; set; }
        public string pTerminal { get; set; }
        public string pDescripEstado { get; set; }


        public string CODIGO_SAP { get; set; }
        public string NRO_TRANSACCION { get; set; }
        public string DNI { get; set; }
        public string IDENTIFICADOR { get; set; }
        public string TRACE { get; set; }
        public string TELEFONO { get; set; }
        public string CODIGO_DRAM { get; set; }
        public string IDENTIFICADOR_SERVICIO { get; set; }

       
        public string CODIGO_TRANSACCION{ get; set; }

      
        public string CODOAC_ENTIDAD { get; set; }
        public string DES_ENTIDAD { get; set; }

    }
}
