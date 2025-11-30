using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeSeguimiento
    {
        public string pFechaPago { get; set; }
        public Int32 pIdSeguimiento { get; set; }
        public Int32 pIdLote { get; set; }
        public string pIdReproceso { get; set; }
        public string pDesReproceso { get; set; }
        public Int32 pIdEntidad { get; set; }
        public string pEntidad { get; set; }
        public Int32 pIdTipoPago { get; set; }
        public string pTipoPago { get; set; }
        public Int32 pEstado { get; set; }
        public string pFechaInicio { get; set; }
        public string pFechaFin { get; set; }

        public string pMoneda { get; set; }
        public string pPlataforma { get; set; }
        public Decimal pTotalImporteEntidades { get; set; }
        public Decimal pTotalImporteCajas { get; set; }
        public Decimal pTotalImporteEntidadesRecaudadoras { get; set; }
        public Decimal pTotalDiferencias { get; set; }
        public Decimal pTotalImportePlataformas { get; set; }
        public Int32 pIdOperacion { get; set; }
        public string pOperacion { get; set; }
        public string pCodOacEntidad { get; set; }

        public string pDatoPago { get; set; }
        public string pCodSap { get; set; }
        public string pAreaControlSap { get; set; }
        public Decimal pImporte { get; set; }
        public string pRecibo { get; set; }
        public string pNumOperacion { get; set; }
        public string pCtaCorriente { get; set; }
        public string pAreaControl { get; set; }
        public string pDni { get; set; }
        public string pTelefono { get; set; }
        public string pHoraPago { get; set; }
        public string pTrace { get; set; }
        public string pNumDram { get; set; }
        public string pPuntoVenta { get; set; }
        public string pCuentaMayor { get; set; }
        public string pFormaPago { get; set; }
        public string pCanal { get; set; }
        public string pAplicPago { get; set; }
        public string pNumServicio { get; set; }
        public string pNumRecarga { get; set; }
        public string pNumAsiento { get; set; }
        public string pCustomerId { get; set; }
        public Int32 pIdCliente { get; set; }
        public string pNombreCliente { get; set; }
        public string pNumTransaccion { get; set; }
        public string pDocAutorizado { get; set; }
        public string pNumCuenta { get; set; }
        public string pNumDocumento { get; set; }
        public string pFechaDocumento { get; set; }
        public string pServicio { get; set; }
        public string pIdentificadorServicio { get; set; }

        public int pCantidadFilas { get; set; }
        public int pPageSize { get; set; }
        public int pPageNumber { get; set; }

        public string pTerminal { get; set; }

        public string pCodTransaccion { get; set; }

        public int PCntRecaudacion { get; set; }
        public int PCntPlataforma { get; set; }
    }
}
