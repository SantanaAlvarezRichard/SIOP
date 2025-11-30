using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Common;
    
namespace Claro.SIOP.Datos
{
    public class cldalcBSCS
    {
        private static string _BD_BSCS = Funciones.extraerConfiguracion("BD_BSCS");
        private static string _PKG_BSCS_CONSULTAS = string.Empty;
        private static string _PKG_BSCS_CONSULTAS_PREBILLING = string.Empty;
        private static string _PKG_BSCS705_CONSULTAS = string.Empty;
        private static string _PKG_BSCS705_CONSULTAS_COBRANZA = string.Empty;
        private static string _PKG_BSCS_SAP = string.Empty;
        private static string _PKG_BSCS_AJUSTE_MASIVO_AJUSTE = string.Empty;
        private static string _PKG_BSCS_CONSULTAS_FACTURA = string.Empty;
        private static string _PKG_BSCS_GEVENUE_BLOQUEO = string.Empty;
        private static string _PKG_BSCS_OCC_MASIVOS = string.Empty;
        private static string _PKG_BSCS_AJUSTE_MASIVO_ERRORES = string.Empty;
        private static string _PKG_BSCS_SIAC_TRX = string.Empty; // Agregado el 18/06/2013 por Josè Palomino Lèvano IDEA:11290
                   

        public static string BD_BSCS
        {
            get { return _BD_BSCS; }
        }

        public static string PKG_BSCS_CONSULTAS
        {
            get
            {

                if (Funciones.extraerConfiguracion("EsquemaBSCS") != string.Empty)
                    _PKG_BSCS_CONSULTAS = Funciones.extraerConfiguracion("EsquemaBSCS") + ".TIM027_PKG_DOMICILIACION";
                else
                    _PKG_BSCS_CONSULTAS = "TIM027_PKG_DOMICILIACION";
                return _PKG_BSCS_CONSULTAS;
            }
        }

        public static string PKG_BSCS_CONSULTAS_PREBILLING
        {
            get
            {

                if (Funciones.extraerConfiguracion("EsquemaBSCS") != string.Empty)
                    _PKG_BSCS_CONSULTAS_PREBILLING = Funciones.extraerConfiguracion("EsquemaBSCS") + ".TIM144_PKG_PREBILLING";
                else
                    _PKG_BSCS_CONSULTAS_PREBILLING = "TIM144_PKG_PREBILLING";
                return _PKG_BSCS_CONSULTAS_PREBILLING;
            }
        }

        public static string PKG_BSCS705_CONSULTAS
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaBSCS") != string.Empty)
                    _PKG_BSCS705_CONSULTAS = Funciones.extraerConfiguracion("EsquemaBSCS") + ".tim010_pkg_clientes";
                else
                    _PKG_BSCS705_CONSULTAS = "tim010_pkg_clientes";
                return _PKG_BSCS705_CONSULTAS;
            }
        }

        public static string PKG_BSCS705_CONSULTAS_COBRANZA
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaBSCSllx") != string.Empty)
                    _PKG_BSCS705_CONSULTAS_COBRANZA = Funciones.extraerConfiguracion("EsquemaBSCSllx") + ".llx_pkg_cobranza";
                else
                    _PKG_BSCS705_CONSULTAS_COBRANZA = "llx_pkg_cobranza";
                return _PKG_BSCS705_CONSULTAS_COBRANZA;
            }
        }

        public static string PKG_BSCS_SAP
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaBSCS") != string.Empty)
                    _PKG_BSCS_SAP = Funciones.extraerConfiguracion("EsquemaBSCS") + ".tim048_pkg_sap";
                else
                    _PKG_BSCS_SAP = "tim048_pkg_sap";
                return _PKG_BSCS_SAP;
            }
        }

        public static string PKG_BSCS_AJUSTE_MASIVO_AJUSTE
        {
            get
            {

                if (Funciones.extraerConfiguracion("EsquemaBSCS") != string.Empty)
                    _PKG_BSCS_AJUSTE_MASIVO_AJUSTE = Funciones.extraerConfiguracion("EsquemaBSCS") + ".tim051_pkg_ajustes_masivos";
                else
                    _PKG_BSCS_AJUSTE_MASIVO_AJUSTE = "tim051_pkg_ajustes_masivos";
                return _PKG_BSCS_AJUSTE_MASIVO_AJUSTE;
            }
        }

        public static string PKG_BSCS_AJUSTE_MASIVO_ERRORES
        {
            get
            {

                if (Funciones.extraerConfiguracion("EsquemaBSCS") != string.Empty)
                    _PKG_BSCS_AJUSTE_MASIVO_ERRORES = Funciones.extraerConfiguracion("EsquemaBSCS") + ".TIM018_PKG_PAGOSBSCS";
                else
                    _PKG_BSCS_AJUSTE_MASIVO_ERRORES = "TIM018_PKG_PAGOSBSCS";
                    //_PKG_BSCS_AJUSTE_MASIVO_ERRORES = "TIM018_PKG_PAGOSBSCS_CB";
                return _PKG_BSCS_AJUSTE_MASIVO_ERRORES;
            }
        }

       public static string PKG_BSCS_GEVENUE_BLOQUEO
        {
            get
            {

                if (Funciones.extraerConfiguracion("EsquemaBSCS") != string.Empty)
                    _PKG_BSCS_GEVENUE_BLOQUEO = Funciones.extraerConfiguracion("EsquemaBSCS") + ".TIM112_PKG_GEVENUE";
                else
                    _PKG_BSCS_GEVENUE_BLOQUEO = "TIM112_PKG_GEVENUE";
                return _PKG_BSCS_GEVENUE_BLOQUEO;
            }
        }

   public static string PKG_BSCS_OCC_MASIVOS
        {
            get
            {

                if (Funciones.extraerConfiguracion("EsquemaBSCS") != string.Empty)
                    _PKG_BSCS_OCC_MASIVOS = Funciones.extraerConfiguracion("EsquemaBSCS") + ".TIM053_PKG_OCC_MASIVOS";
                else
                    _PKG_BSCS_GEVENUE_BLOQUEO = "TIM053_PKG_OCC_MASIVOS";
                return _PKG_BSCS_OCC_MASIVOS;
            }
        }

  public static string PKG_BSCS_SIAC_CONSULTAS
        {
            get
            {

                if (Funciones.extraerConfiguracion("EsquemaBSCS") != string.Empty)
                    _PKG_BSCS_AJUSTE_MASIVO_AJUSTE = Funciones.extraerConfiguracion("EsquemaBSCS") + ".PP004_SIAC_CONSULTAS";
                else
                   _PKG_BSCS_AJUSTE_MASIVO_AJUSTE = "PP004_SIAC_CONSULTAS";
                return _PKG_BSCS_AJUSTE_MASIVO_AJUSTE;
            }
        }

      public static string PKG_BSCS_SIAC_TRX
      {
          get 
          {
              if (Funciones.extraerConfiguracion("EsquemaBSCS") != string.Empty)
                  _PKG_BSCS_SIAC_TRX = Funciones.extraerConfiguracion("EsquemaBSCS") + ".PP005_SIAC_TRX";
              else
                  _PKG_BSCS_SIAC_TRX = "PP005_SIAC_TRX";
              return cldalcBSCS._PKG_BSCS_SIAC_TRX; 
          }
      }

public static string PKG_BSCS_CONSULTAS_FACTURA
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaBSCS") != string.Empty)
                    _PKG_BSCS_CONSULTAS_FACTURA = Funciones.extraerConfiguracion("EsquemaBSCS") + ".tim039_pkg_timpostpago_factura";
                else
                    _PKG_BSCS_CONSULTAS_FACTURA = "tim039_pkg_timpostpago_factura";
                return _PKG_BSCS_CONSULTAS_FACTURA;
            }
        }

    }	
}
