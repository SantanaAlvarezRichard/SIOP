using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Common
{
    public class Comunes
    {
        public const string CadenaAleatoria = "CadenaAleatoria";
        public enum EstadosLog
        {
            Inicio,
            Fin,
            Ninguno,
        }
        public enum SiopConfig
        {
            PorcPrebilling,
            estados,
            TipoCuenta,
            constCargaMaximaAfiliacionDesafiliacion,
            constOrigenAfiliacionDesafiliacion,
            TipoArchivo,
            constCargaMaxima_FrmActualizacionFechaVencimiento,
            TipoServicio_FrmActualizacionFechaVencimiento,
            TipoaArchivo_FrmActualizacionFechaVencimiento,
            CodigoMovil_FrmActualizacionFechaVencimiento,
            CodigoFija_FrmActualizacionFechaVencimiento,
            CodigoLista_FrmActualizacionFechaVencimiento,
            CodigoBatch_FrmActualizacionFechaVencimiento,
            Extension_FrmActualizacionFechaVencimiento,
            Directorio_FrmActualizacionFechaVencimiento,
            MaxUploadSize_FrmActualizacionFechaVencimiento,
            //aotane 07.03.2013 Direccion de Facturacion
            MaxUploadSize_FrmCargaPerfilLocucion,
 //nhuaringa recarga virtual

            Directorio_wfrmCargaArchivoPlano,
            //nhuaringa acc cobranza

            Directorio_wfrmCargaAccCobranza,
            //aotane 07.03.2013 Direccion de Facturacion
            Directorio_wfrmCargaPerfilLocucion,
            MaximoEliminacionOCCs, //Agregado por Josè Palomino Lèvano 20/06/2013 IDEA:11290
            PeriodoActivo_wfrmAnulacionMasivaOCC, //Agregado por Josè Palomino Lèvano 20/06/2013 IDEA:11290
			//dramirez financiamiento oac
            OAC_ORIGEN_BSCS,
            OAC_ORIGEN_SGA,
            OAC_ESTADO_CLIENTE,
            OAC_MOTIVO_METRICA,
            OAC_EXCLUSION_REGLAS,
            // JVasquez
            Facturador_FrmActualizacionFechaVencimiento, 
            CodigoBSCS_FrmActualizacionFechaVencimiento,
            CodigoSGA_FrmActualizacionFechaVencimiento,
            CodigoCOBIL_FrmActualizacionFechaVencimiento, //MZA 02.06.2014
            CodigoCOBIL_SGA_FrmActualizacionFechaVencimiento, //MZA 02.06.2014
            NombreBSCS_FrmActualizacionFechaVencimiento,
            NombreSGA_FrmActualizacionFechaVencimiento,
            NombreCOBIL_FrmActualizacionFechaVencimiento, //MZA 02.06.2014
            NombreCOBIL_SGA_FrmActualizacionFechaVencimiento //MZA 02.06.2014
        }

        public class Sesion
        {
            public  const  string AJAXVALORES = "sessionAjaxValores";
            public const string NOAJAXVALORES = "sessionNoAjaxValores";
        }

        public enum EstadoArchivo 
        {
			NoExiste = 0,
            Pendiente = 1,
            Extraido = 2,
			Procesado = 3,
            Conciliado = 4,
            Errado = 5
        }

        public enum EstadoReproceso
        { 
            Pendiente = 0,
            Proceso = 1,
            Error = 2
        }

        public enum TipoProceso
        { 
            ProcesoAutomatico = 0,
            Reproceso = 1
        }

        public enum TipoConsultaCliente
        {
            //Se agrego Custcode=4 INICIATIVA 556
            NroLinea = 1,
            CustomerId = 2,
            Custcode=4 
        }

    }
}
