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
    public class cldalcServicio
    {
        public List<clbeServicio> ListarServiciosActivos()
        {
            List<clbeServicio> listado = new List<clbeServicio>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PO_CUR_RESULTADO", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_DESERROR", DbType.String, ParameterDirection.Output)
                                                   };
                
                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();                
                //obRequest.Command = "PKG_SIOP_REPROC_CONCILIACION" + "." + "SIOPSI_SELEC_SERVICIOS_ACTIVOS";
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_SELEC_SERVICIOS_ACTIVOS";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeServicio s = new clbeServicio();

                        if (Funciones.CheckStr(dr[0]) != null || Funciones.CheckStr(dr[0]) != "") { s.pServicioID = Funciones.CheckStr(dr[0]); } else { s.pServicioID = string.Empty; }
                        if (Funciones.CheckStr(dr[1]) != null || Funciones.CheckStr(dr[1]) != "") { s.pServicioDescripcion = Funciones.CheckStr(dr[1]); } else { s.pServicioDescripcion = string.Empty; }
                        
                        listado.Add(s);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return listado;
        }

        // GB - MARZO 2014 ****************************************
        public List<clbeServicio> BusquedaServiciosActivos(clbeServicio e)
        {
            List<clbeServicio> listado = new List<clbeServicio>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_IDSERVICIO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };                                
                arrParam[0].Value = e.pServicioID;
                arrParam[1].Value = e.pServicioDescripcion;

                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION + "." + "SIOPSI_SELECT_SERVICIOS";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeServicio s = new clbeServicio();

                        s.pServicioID = Funciones.CheckStr(dr[0]);
                        s.pServicioDescripcion = Funciones.CheckStr(dr[1]);
                        s.pEstado = Funciones.CheckInt(dr[2]);
                        s.pUsuario = Funciones.CheckStr(dr[3]);
                        s.pFechaMod = "";
                        if (Funciones.CheckStr(dr[4]) != "") { s.pFechaMod = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[4])); }

                        listado.Add(s);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;                
            }

            return listado;
        }

        public Int32 ObtenerCodigo()
        {
            Int32 _cod;

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PO_COD", DbType.Int32, ParameterDirection.Output)
                                                   };

                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION + "." + "SP_GET_COD_SERVICIOS";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Factory.ExecuteReader(ref obRequest);

                dynamic codigoSecuencial = obRequest.Parameters[0];
                _cod = Convert.ToInt32(codigoSecuencial.Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _cod;
        }


        public clbeAuditReportConcil Agregar(clbeServicio i)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDSERVICIO", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),												
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),                                               
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };

            arrParam[0].Value = i.pServicioID;
            arrParam[1].Value = i.pServicioDescripcion;
            arrParam[2].Value = i.pEstado;
            arrParam[3].Value = i.pUsuario;

            cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = objSIOPDatos.CreaRequest();
            obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION + "." + "SIOPSI_INSERT_SERVICIOS";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);                
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar servicio.");
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();

                audit.pMsgTecnico = parSalida2.Value.ToString();
                audit.pCodError = Convert.ToInt32(parSalida1.Value.ToString()); 
            }

            return audit;
        }


        public clbeAuditReportConcil Modificar(clbeServicio u)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDSERVICIO", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),												
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),                                               
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };

            arrParam[0].Value = u.pServicioID;
            arrParam[1].Value = u.pServicioDescripcion;
            arrParam[2].Value = u.pEstado;
            arrParam[3].Value = u.pUsuario;

            cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = objSIOPDatos.CreaRequest();
            obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION + "." + "SIOPSI_UPDATE_SERVICIOS";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);                
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar servicio.");
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();

                audit.pMsgTecnico = parSalida2.Value.ToString();
                audit.pCodError = Convert.ToInt32(parSalida1.Value.ToString()); 
            }

            return audit;
        }


        public clbeAuditReportConcil Eliminar(string idServicio)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDSERVICIO", DbType.String, ParameterDirection.Input),                                         

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };

            arrParam[0].Value = idServicio;

            cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = objSIOPDatos.CreaRequest();
            obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION + "." + "SIOPSI_DELETE_SERVICIOS";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar servicio.");
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();

                audit.pMsgTecnico = parSalida2.Value.ToString();
                audit.pCodError = Convert.ToInt32(parSalida1.Value.ToString());
            }

            return audit;
        }


    }
}
