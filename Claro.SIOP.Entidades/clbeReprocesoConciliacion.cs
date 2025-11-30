using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;

namespace Claro.SIOP.Entidades
{
    public class clbeReprocesoConciliacion
    {
        public int pItemGrilla { get; set; }
        public int pItemGrilla2 { get; set; }
        public int pIdArchivo { get; set; }
        public string pNombreArchivo { get; set; }
        public string pFechaCargaArchivo { get; set; }
        public string pDetalleError { get; set; }
        public string pRegistroArchivo { get; set; }
        
        public int pIdEntidad { get; set; }
        public string pDescripEntidad { get; set; }

        public string pIdServicio { get; set; }
        public string pDescripServicio { get; set; }

        public int pIdEstadoArchivo { get; set; }
        public string pDescripEstadoArchivo { get; set; }

        public int pIdOrigenArchivo { get; set; }
        public string pDescripOrigenArchivo { get; set; }

        public string pRutaArchivo { get; set; }
        public string pExtensionArchivo { get; set; }
                
        public string pCNCAV_FORFEC { get; set; }
                
        public string pFechaInicial { get; set; }
        public string pFechaFinal { get; set; }

        public string pUsuarioCreacion { get; set; }

        public string pFechaPag { get; set; }
        public string pIdCliente { get; set; }
        public string pMonto { get; set; }
        public string pEstComparativo { get; set; }
       
        public int pIdArchivoCarga { get; set; }
        public int pLote { get; set; }
        public string pstrLote { get; set; }
        public int pIdEstado { get; set; }
                
        public string pIdArchivoCarga_pIdEstado { get; set; }
        public string pNumeroCtaCte { get; set; }
        public string pNombreCliente { get; set; }
        public string pNumeroRecibo { get; set; }
        public string pEstadoComparativo { get; set; }
        public string pMoneda { get; set; }

        public string pDescripProducto { get; set; }
        public string pCuentaBSCS { get; set; }

        public string pCodProceso { get; set; }
        
        public int pCodTipoProceso { get; set; }
        public string pDescripTipoProceso { get; set; }
        public string pObservacion { get; set; }
        public string pIpCliente { get; set; }
        public string pIpHost { get; set; }
        public int pIdReproceso { get; set; }
        public int pIdTipoPago { get; set; }
        public string pDescripTipoPago { get; set; }
        public string pFechaConciliacion { get; set; }

        public ArrayList arrayTipoPago;
    }
}
