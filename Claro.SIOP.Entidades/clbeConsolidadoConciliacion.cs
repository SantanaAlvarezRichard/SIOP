using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeConsolidadoConciliacion
    {

        public Int32 pIdLote { get; set; }
        public Int32 pIdEntidad { get; set; }
        public Int32 pIdTipoPago { get; set; }
        public string pIdReproceso { get; set; }
        public string pMoneda { get; set; }
        public string pFechaProceso { get; set; }

        public string pCodOacEntidad { get; set; }
        public string pCodOacMoneda { get; set; }

        public string pDescripcionEntidad { get; set; }
        public string pDescripcionMoneda { get; set; }
        public string pDescripcionTipoPago { get; set; }
        public string pDescripcionPlataforma { get; set; }

        public string pNomCortoMoneda { get; set; }

        public Decimal pTotalRecaudacion { get; set; }
        public Decimal pTotalPlataformas { get; set; }
        public Decimal pDiferencia { get; set; }

        public string pIdMoneda { get; set; }
        public int pConfirmacion { get; set; }

        public int PPlataformaID { get; set; }
        public int PCntRecaudacion { get; set; }
        public int PCntPlataforma { get; set; }

        public string Trama { get; set; }
    }

    public class clbeSolicitudConsolidado {
        public int ID { get; set; }
        public int EstadoID { get; set; }

        public string FchReporte { get; set; }
        public string Estado { get; set; }
        public string Usuario { get; set; }
        public string FchSolicitud { get; set; }
    }

    public class ObjetoReporteHojaTrabjo {

        public List<cpagt_ht_entidad_rec> cpagt_ht_entidad_rec1;
        public List<cpagt_ht_entidad_rec> cpagt_ht_entidad_rec2;
        public List<cpagt_ht_plataforma> cpagt_ht_plataforma1;
        public List<cpagt_ht_plataforma> cpagt_ht_plataforma2;    
    
    }

    public class cpagt_ht_entidad_rec {

        public int EREHI_ID { get; set; }
        public int EREHI_ENTIDAD { get; set; }
        public string EREHV_DES_ENTIDAD { get; set; }
        public int EREHI_TIPO_PAGO { get; set; }
        public string EREHV_DESC_TIPO_PAGO { get; set; }
        public string EREHD_FEC_PAGO { get; set; }
        public string EREHV_DATO_PAGO { get; set; }
        public string EREHV_CUSTOMER_ID { get; set; }
        public string EREHV_MONEDA { get; set; }
        public Decimal EREHN_IMPORTE { get; set; }
        public string EREHV_TERMINAL { get; set; }
        public int EREHI_ESTADO { get; set; }
        public string EREHV_DES_ESTADO { get; set; }
        public string EREHV_NUM_OPERACION { get; set; }
        public string EREHV_COD_SAP { get; set; }
        public string EREHV_NUMOPER_TRANSAC { get; set; }
        public string EREHV_DNI { get; set; }
        public string EREHV_IDENTIFICADOR { get; set; }
        public string EREHV_TRACE { get; set; }
        public string EREHV_TELEFONO { get; set; }
        public string EREHV_COD_RA { get; set; }
        public string EREHV_IDEN_SERVICIO { get; set; }
        public int EREHI_CODREPROCESO { get; set; }
        public string EREHV_COD_TRANSACCION { get; set; }
    }

    public class cpagt_ht_plataforma { 

        public int PLAHI_ID { get; set; }
        public int PLAHI_ENTIDAD { get; set; }
        public string PLAHV_DES_ENTIDAD { get; set; }
        public int PLAHI_TIPO_PAGO { get; set; }
        public string PLAHV_DESC_TIPO_PAGO { get; set; }
        public string PLAHV_ORIGEN { get; set; }
        public string PLAHD_FEC_PAGO { get; set; }
        public string PLAHV_DATO_PAGO { get; set; }
        public string PLAHV_CUSTOMER_ID { get; set; }
        public string PLAHV_NOMBRE { get; set; }
        public string PLAHV_NUM_OPERACION { get; set; }
        public string PLAHV_RECIBO { get; set; }
        public string PLAHV_MONEDA { get; set; }
        public Decimal PLAHN_IMPORTE { get; set; }
        public string PLAHV_ATM { get; set; }
        public int PLAHI_ESTADO { get; set; }
        public string PLAHI_DEC_ESTADO { get; set; }
        public string PLAHV_COD_SAP { get; set; }
        public string PLAHV_NUM_TRANSACCION { get; set; }
        public string PLAHV_DNI { get; set; }
        public string PLAHV_IDENTIFICADOR { get; set; }
        public string PLAHV_TRACE { get; set; }
        public string PLAHV_NUM_SERVICIO { get; set; }
        public string PLAHV_NUM_DRAM { get; set; }
        public string PLAHV_SERVICIO { get; set; }
        public int PLAHI_CODREPROCESO { get; set; }
        public string PLAHV_COD_TRANSACCION { get; set; }

    }
}
