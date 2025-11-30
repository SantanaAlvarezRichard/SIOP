using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Common;

namespace Claro.SIOP.Datos
{
    public class cldalcSIOP
    {
        private static string _BD_SIOP = Funciones.extraerConfiguracion("BD_SIOP");
        private static string _PKG_SIOP_TRANSACCIONES = string.Empty;
        private static string _PKG_COBOPE_CONSULTA = string.Empty;
        private static string _PKG_SIOP_FINANCIAMIENTO = string.Empty;
        private static string _PKG_SIOP_FINAN_OAC = string.Empty;
        private static string _PKG_SIOP_CONSULTAS = string.Empty;
        private static string _PKG_SIOP_CONCILIACION_RECVIRT = string.Empty;
        private static string _PKG_SIOP_REPROC_CONCILIACION = string.Empty;
        private static string _PKG_SIOP_CONCILIACION = string.Empty;
        private static string _PKG_PARAMETROS = string.Empty;
        private static string _PKG_SIOP_PORTABILIDAD = string.Empty;
        private static string _PKG_SIOP_CREACION_OCC = string.Empty; //INICIATIVA-556
        private static string _pkg_siop_faaa = string.Empty; //INICIATIVA-556
        private static string _PKG_SIOP_ANULACION_OCC = string.Empty; // Agregado el 18/06/2013 por Josè Palomino IDEA:11290

	private static string _PKG_SIOP_CONCILIACION_FASE2 = string.Empty;

	private static string _PKG_SIOP_LDI_CLIENTES = string.Empty;//AGAYOSO 08/07/2013
        
        public static string PKG_SIOP_ANULACION_OCC
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaSIOP") != "")
                    _PKG_SIOP_ANULACION_OCC = Funciones.extraerConfiguracion("EsquemaSIOP") + ".PKG_SIOP_ANULACION_OCC";
                else
                    _PKG_SIOP_ANULACION_OCC = "PKG_SIOP_ANULACION_OCC";
                return _PKG_SIOP_ANULACION_OCC;
            }
           
        }

        public static string BD_SIOP
        {
            get { return _BD_SIOP; }
        }

        public static string PKG_SIOP_TRANSACCIONES
        {
            get
            {

                if (Funciones.extraerConfiguracion("EsquemaSIOP") != "")
                    _PKG_SIOP_TRANSACCIONES = Funciones.extraerConfiguracion("EsquemaSIOP") + ".PKG_SIOP_TRANSACCIONES";
                else
                    _PKG_SIOP_TRANSACCIONES = "PKG_SIOP_TRANSACCIONES";
                return _PKG_SIOP_TRANSACCIONES;
            }
        }

        public static string PKG_COBOPE_CONSULTA
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaSIOP") != string.Empty)
                    _PKG_COBOPE_CONSULTA = Funciones.extraerConfiguracion("EsquemaSIOP") + ".PKG_COBOPE_CONSULTA";
                else
                    _PKG_COBOPE_CONSULTA = "PKG_COBOPE_CONSULTA";
                return _PKG_COBOPE_CONSULTA;
            }
        }

        public static string PKG_SIOP_CONSULTAS
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaSIOP") != string.Empty)
                    _PKG_SIOP_CONSULTAS = Funciones.extraerConfiguracion("EsquemaSIOP") + ".PKG_SIOP_CONSULTAS";
                else
                    _PKG_SIOP_CONSULTAS = "PKG_SIOP_CONSULTAS";
                return _PKG_SIOP_CONSULTAS;
            }
        }


        public static string PKG_SIOP_FINANCIAMIENTO
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaSIOP") != "")
                    _PKG_SIOP_FINANCIAMIENTO = Funciones.extraerConfiguracion("EsquemaSIOP") + ".PKG_SIOP_FINANCIAMIENTO";
                else
                    _PKG_SIOP_FINANCIAMIENTO = "PKG_SIOP_FINANCIAMIENTO";
                return _PKG_SIOP_FINANCIAMIENTO;
            }
        }
        public static string PKG_SIOP_CONCILIACION_RECVIRT
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaSIOP") != "")
                    _PKG_SIOP_CONCILIACION_RECVIRT = Funciones.extraerConfiguracion("EsquemaSIOP") + ".PKG_SIOP_CONCILIACION_RECVIRT";
                else
                    _PKG_SIOP_CONCILIACION_RECVIRT = "PKG_SIOP_CONCILIACION_RECVIRT";
                return _PKG_SIOP_CONCILIACION_RECVIRT;
            }
        }

        public static string PKG_SIOP_FINAN_OAC
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaSIOP") != "")
                    _PKG_SIOP_FINAN_OAC = Funciones.extraerConfiguracion("EsquemaSIOP") + ".PKG_SIOP_FINAN_OAC";
                else
                    _PKG_SIOP_FINAN_OAC = "PKG_SIOP_FINAN_OAC";
                return _PKG_SIOP_FINAN_OAC;
            }
		}


        public static string PKG_SIOP_REPROC_CONCILIACION
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaSIOP") != "")
                    _PKG_SIOP_REPROC_CONCILIACION = Funciones.extraerConfiguracion("EsquemaSIOP") + ".PKG_SIOP_REPROC_CONCILIACION";
                else
                    _PKG_SIOP_REPROC_CONCILIACION = "PKG_SIOP_REPROC_CONCILIACION";
                return _PKG_SIOP_REPROC_CONCILIACION;
            }
        }
        //SISREC
        public static string PKG_PARAMETROS
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaSIOP") != "")
                    _PKG_PARAMETROS = Funciones.extraerConfiguracion("EsquemaSIOP") + ".PKG_PARAMETROS";
                else
                    _PKG_PARAMETROS = "PKG_PARAMETROS";
                return _PKG_PARAMETROS;
            }
        }

        public static string PKG_SIOP_CONCILIACION_FASE2
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaSIOP") != string.Empty)
                    _PKG_SIOP_CONCILIACION_FASE2 = Funciones.extraerConfiguracion("EsquemaSIOP") + ".PKG_SIOP_CONCILIACION_FASE2";
                else
                    _PKG_SIOP_CONCILIACION_FASE2 = "PKG_SIOP_CONCILIACION_FASE2";
                return _PKG_SIOP_CONCILIACION_FASE2;
            }
        }

        //AGAYOSO 08/07/2013
        public static string PKG_SIOP_LDI_CLIENTES
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaSIOP") != string.Empty)
                    _PKG_SIOP_LDI_CLIENTES = Funciones.extraerConfiguracion("EsquemaSIOP") + ".PKG_SIOP_LDI_CLIENTES";
                else
                    _PKG_SIOP_LDI_CLIENTES = "PKG_SIOP_LDI_CLIENTES";
                return _PKG_SIOP_LDI_CLIENTES;
            }
        }

		//GB 04/03/2014
        public static string PKG_SIOP_CONCILIACION
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaSIOP") != "")
                    _PKG_SIOP_REPROC_CONCILIACION = Funciones.extraerConfiguracion("EsquemaSIOP") + ".PKG_SIOP_CONCILIACION";
                else
                    _PKG_SIOP_REPROC_CONCILIACION = "PKG_SIOP_CONCILIACION";
                return _PKG_SIOP_REPROC_CONCILIACION;
            }
        }
        // @GV 10/12/2014
        public static string PKG_SIOP_REPORTES
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaSIOP") != string.Empty)
                    _PKG_SIOP_CONSULTAS = Funciones.extraerConfiguracion("EsquemaSIOP") + ".PKG_SIOP_REPORTES";
                else
                    _PKG_SIOP_CONSULTAS = "PKG_SIOP_REPORTES";
                return _PKG_SIOP_CONSULTAS;
            }
        }


        public static string PKG_SIOP_PORTABILIDAD
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaSIOP") != string.Empty)
                    _PKG_SIOP_PORTABILIDAD = Funciones.extraerConfiguracion("EsquemaSIOP") + ".PKG_PORTABILIDAD";
                else
                    _PKG_SIOP_PORTABILIDAD = "PKG_PORTABILIDAD";
                return _PKG_SIOP_PORTABILIDAD;
            }
        }
        //INICIATIVA-556
        public static string PKG_SIOP_CREACION_OCC
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaSIOP") != "")
                    _PKG_SIOP_CREACION_OCC = Funciones.extraerConfiguracion("EsquemaSIOP") + ".PKG_SIOP_CREACION_OCC";
                else
                    _PKG_SIOP_CREACION_OCC = "PKG_SIOP_CREACION_OCC";
                return _PKG_SIOP_CREACION_OCC;
            }
           
        }
        public static string pkg_siop_faaa
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaSIOP") != "")
                    _pkg_siop_faaa = Funciones.extraerConfiguracion("EsquemaSIOP") + ".pkg_siop_faaa";
                else
                    _pkg_siop_faaa = "pkg_siop_faaa";
                return _pkg_siop_faaa;
            }

        }


        }
}
