using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.DAAB;
using Claro.SIOP.Common;
using System.Data;
using System.Collections;
using System.Data.SqlClient;
using System.Data.OracleClient;
using log4net;

using System.Configuration; 

namespace Claro.SIOP.Datos
{
    public class cldalcEntidad
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcCiclo));

        public List<clbeEntidad> ListarEntidadesActivas(string _idServicio)
        {
            List<clbeEntidad> listado = new List<clbeEntidad>();

            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_IDSERVICIO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PO_CUR_RESULTADO", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_DESERROR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = _idServicio;

                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();                
                //obRequest.Command = "PKG_SIOP_REPROC_CONCILIACION" + "." + "SIOPSI_SELEC_ENTIDADES_ACTIVAS";
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_SELEC_ENTIDADES_ACTIVAS";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeEntidad e = new clbeEntidad();

                        if (dr[0] != null || Funciones.CheckInt(dr[0]) != 0) { e.pEntidadID = Funciones.CheckInt(dr[0]); } else { e.pEntidadID = 0; }
                        if (Funciones.CheckStr(dr[1]) != null || Funciones.CheckStr(dr[1]) != "") { e.pEntidadDescripcion = Funciones.CheckStr(dr[1]); } else { e.pEntidadDescripcion = string.Empty; }

                        listado.Add(e);
                    }
                    dr.Close();
                }
            }


            catch (Exception ex)
            {
                //log.Error(string.Concat("", " | ", ex.Message.ToString()));
                //result = null;
                throw ex;
            }

            return listado;
        }

        public List<clbeEntidad> consultarEntidadesActivas()
        {
            List<clbeEntidad> result = null;
            
            result = new List<clbeEntidad>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("p_cur_salida", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_codError", DbType.Int16, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_desError", DbType.String, ParameterDirection.Output)};

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_FASE2 + ".sp_lista_entidades_activas";
                obRequest.Parameters.AddRange(arrParam);
                
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    while (dr.Read())
                    {
                        clbeEntidad item = new clbeEntidad();
                        item.entidadID = Funciones.CheckInt(dr["IDENTIDAD"]);
                        item.codigoOAC = Funciones.CheckStr(dr["COD_OAC"]);
                        item.descripcion = Funciones.CheckStr(dr["DESCRIPCION"]);

                        result.Add(item);
                    }



                    dr.Close();
                }
            }


            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                result =   null;
            }

            return result;
        }


        public List<clbeEntidad> consultarCacsActivas()
        {
            List<clbeEntidad> result = null;

            result = new List<clbeEntidad>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("p_cur_salida", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_codError", DbType.Int16, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_desError", DbType.String, ParameterDirection.Output)};

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_FASE2 + ".sp_lista_CACs_activas";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    while (dr.Read())
                    {
                        clbeEntidad item = new clbeEntidad();
                        item.entidadID = Funciones.CheckInt(dr["IDCAC"]);
                        item.descripcion = Funciones.CheckStr(dr["DESCRIPCION"]);

                        result.Add(item);
                    }



                    dr.Close();
                }
            }


            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }

        public List<clbeEntidad> consultarServiciosActivos()
        {
            List<clbeEntidad> result = null;

            result = new List<clbeEntidad>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("p_cur_salida", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_codError", DbType.Int16, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_desError", DbType.String, ParameterDirection.Output)};

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_FASE2 + ".SP_LISTA_SERVICIOS_ACTIVOS";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    while (dr.Read())
                    {
                        clbeEntidad item = new clbeEntidad();
                        item.entidadID = Funciones.CheckInt(dr["IDSERVICIO"]);
                        item.descripcion = Funciones.CheckStr(dr["DESCRIPCION"]);
                        result.Add(item);
                    }



                    dr.Close();
                }
            }


            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }

        //AGAYOSO 08/07/2013
        public List<clbeEntidad> consultarEntidadesActivasLDI()
        {
            List<clbeEntidad> result = null;

            result = new List<clbeEntidad>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("p_cur_salida", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_codError", DbType.Int16, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_desError", DbType.String, ParameterDirection.Output)};

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_LDI_CLIENTES + ".SP_LISTA_ENTIDADES_ACTIVAS_LDI";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    while (dr.Read())
                    {
                        clbeEntidad item = new clbeEntidad();
                        item.entidadID = Funciones.CheckInt(dr["IDENTIDAD"]);
                        item.codigoOAC = Funciones.CheckStr(dr["COD_OAC"]);
                        item.descripcion = Funciones.CheckStr(dr["DESCRIPCION"]);

                        result.Add(item);
                    }



                    dr.Close();
                }
            }


            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }

        public List<clbeEntidad> consultarCacsActivasLDI()
        {
            List<clbeEntidad> result = null;

            result = new List<clbeEntidad>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("p_cur_salida", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_codError", DbType.Int16, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_desError", DbType.String, ParameterDirection.Output)};

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_LDI_CLIENTES + ".SP_LISTA_CAC_ACTIVAS_LDI";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    while (dr.Read())
                    {
                        clbeEntidad item = new clbeEntidad();
                        item.entidadID = Funciones.CheckInt(dr["IDCAC"]);
                        item.codigoOAC = Funciones.CheckStr(dr["COD_OAC"]);
                        item.descripcion = Funciones.CheckStr(dr["DESCRIPCION"]);

                        result.Add(item);
                    }



                    dr.Close();
                }
            }


            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }

        public List<clbeEntidad> consultarMedioPagoLDI() //AGAYOSO 27/09/2013
        {
            List<clbeEntidad> result = null;

            result = new List<clbeEntidad>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("p_cur_salida", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_codError", DbType.Int16, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_desError", DbType.String, ParameterDirection.Output)};

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_LDI_CLIENTES + ".SP_LISTA_MEDIO_PAGO";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    while (dr.Read())
                    {
                        clbeEntidad item = new clbeEntidad();
                        item.entidadID = Funciones.CheckInt(dr["CODIGO_DET"]);
                        item.codigoOAC = Funciones.CheckStr(dr["VALOR"]);
                        item.descripcion = Funciones.CheckStr(dr["DESCRIPCION"]);

                        result.Add(item);
                    }



                    dr.Close();
                }
            }


            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }
        
       
    }
}
