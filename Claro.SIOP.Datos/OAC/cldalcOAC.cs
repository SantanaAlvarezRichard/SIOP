using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Common;
    
namespace Claro.SIOP.Datos
{
    public class cldalcOAC
    {
        private static string _BD_OAC = Funciones.extraerConfiguracion("BD_OAC");
        private static string _BD_SIOP_OAC = Funciones.extraerConfiguracion("BD_SIOP_OAC");
        private static string _TS_OAC_CL_DOCUMENTOS_PKG = string.Empty;
        private static string _PWD_OAC_FINANCIAMIENTO_PKG = string.Empty;
        private static string _CSP_SIOP_REPORTES_PKG = string.Empty;
        private static string _PKG_SIOP_CONCILIACION = string.Empty;
        private static string _PKG_FINAN_SIOP_OAC = string.Empty;
        private static string _PKG_OAC_PAG_DOBL = string.Empty;
        private static string _TS_OAC_ONE_GEST_PORT_PKG = string.Empty;
        private static string _TS_OAC_CL_CONS_COMP_PAG_PKG = string.Empty;


        public static string BD_OAC
        {
            get { return _BD_OAC; }
        }

        public static string BD_SIOP_OAC
        {
            get { return _BD_SIOP_OAC; }
        }


        public static string TS_OAC_ONE_GEST_PORT_PKG
        {
            get
            {

                if (Funciones.extraerConfiguracion("EsquemaOAC") != string.Empty)
                    _TS_OAC_ONE_GEST_PORT_PKG = Funciones.extraerConfiguracion("EsquemaOAC") + ".TS_OAC_ONE_GEST_PORT_PKG";
                else
                    _TS_OAC_ONE_GEST_PORT_PKG = "TS_OAC_ONE_GEST_PORT_PKG";
                return _TS_OAC_ONE_GEST_PORT_PKG;
            }
        }

        public static string TS_OAC_CL_CONS_COMP_PAG_PKG
        {
            get
            {

                if (Funciones.extraerConfiguracion("EsquemaOAC") != string.Empty)
                    _TS_OAC_CL_CONS_COMP_PAG_PKG = Funciones.extraerConfiguracion("EsquemaOAC") + ".TS_OAC_CL_CONS_COMP_PAG_PKG";
                else
                    _TS_OAC_CL_CONS_COMP_PAG_PKG = "TS_OAC_CL_CONS_COMP_PAG_PKG";
                return _TS_OAC_CL_CONS_COMP_PAG_PKG;
            }
        }


        public static string TS_OAC_CL_DOCUMENTOS_PKG
        {
            get
            {

                if (Funciones.extraerConfiguracion("EsquemaOAC") != string.Empty)
                    _TS_OAC_CL_DOCUMENTOS_PKG = Funciones.extraerConfiguracion("EsquemaOAC") + ".TS_OAC_CL_DOCUMENTOS_PKG";
                else
                    _TS_OAC_CL_DOCUMENTOS_PKG = "TS_OAC_CL_DOCUMENTOS_PKG";
                return _TS_OAC_CL_DOCUMENTOS_PKG;
            }
        }


        public static string PWD_OAC_FINANCIAMIENTO_PKG
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaOAC") != string.Empty)
                    _PWD_OAC_FINANCIAMIENTO_PKG = Funciones.extraerConfiguracion("EsquemaOAC") + ".PWD_OAC_FINANCIAMIENTO_PKG";
                else
                    _PWD_OAC_FINANCIAMIENTO_PKG = "PWD_OAC_FINANCIAMIENTO_PKG";
                return _PWD_OAC_FINANCIAMIENTO_PKG;
            }
        }

        // @GV 10/12/2014
        public static string CSP_SIOP_REPORTES_PKG
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaOAC") != string.Empty)
                    _CSP_SIOP_REPORTES_PKG = Funciones.extraerConfiguracion("EsquemaOAC") + ".CSP_SIOP_REPORTES_PKG";
                else
                    _CSP_SIOP_REPORTES_PKG = "CSP_SIOP_REPORTES_PKG";
                return _CSP_SIOP_REPORTES_PKG;
            }
        }

        public static string PKG_SIOP_CONCILIACION
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaSIOPOAC") != string.Empty)
                    _PKG_SIOP_CONCILIACION = Funciones.extraerConfiguracion("EsquemaSIOPOAC") + ".PKG_SIOP_CONCILIACION";
                else
                    _PKG_SIOP_CONCILIACION = "PKG_SIOP_CONCILIACION";
                return _PKG_SIOP_CONCILIACION;
            }
        }

        public static string PKG_FINAN_SIOP_OAC
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaOAC") != string.Empty)
                    _PKG_FINAN_SIOP_OAC = Funciones.extraerConfiguracion("EsquemaOAC") + ".PKG_FINAN_SIOP_OAC";
                else
                    _PKG_FINAN_SIOP_OAC = "PKG_FINAN_SIOP_OAC";
                return _PKG_FINAN_SIOP_OAC;
            }
        }
        //Proy-40018
        public static string PKG_OAC_PAG_DOBL
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaOAC") != string.Empty)
                    _PKG_OAC_PAG_DOBL = Funciones.extraerConfiguracion("EsquemaOAC") + ".TS_OAC_ONE_PAG_DOBL_MASI_PKG";
                else
                    _PKG_OAC_PAG_DOBL = "TS_OAC_ONE_PAG_DOBL_MASI_PKG";
                return _PKG_OAC_PAG_DOBL;
            }
        }
        //Proy-40018

    }	
}
