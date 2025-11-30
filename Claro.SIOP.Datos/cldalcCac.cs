using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.DAAB;
using Claro.SIOP.Common;
using System.Data;

namespace Claro.SIOP.Datos
{
    public class cldalcCac
    {
        public List<clbeCac> BusquedaCacs(clbeCac s)
        {
            List<clbeCac> listado = new List<clbeCac>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_IDCAC", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_OFVENTA", DbType.String, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = s.pIdCac;
                arrParam[1].Value = s.pDescripcionCac;
                arrParam[2].Value = s.pOfVenta;

                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_SELECT_CACS";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeCac ss = new clbeCac();

                        ss.pIdCac = Funciones.CheckStr(dr[0]);
                        ss.pDescripcionCac = Funciones.CheckStr(dr[1]);
                        ss.pOfVenta = Funciones.CheckStr(dr[2]);
                        ss.pEstado = Funciones.CheckInt(dr[3]);
                        ss.pUsuarioMod = Funciones.CheckStr(dr[4]);
                        ss.pFechaMod = "";
                        if (Funciones.CheckStr(dr[5]) != "") { ss.pFechaMod = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[5])); }
                        ss.pUsuario = Funciones.CheckStr(dr[6]);
                        ss.pFechaCre = "";
                        if (Funciones.CheckStr(dr[7]) != "") { ss.pFechaCre = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[7])); }

                        listado.Add(ss);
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
        public List<clbeCac> BusquedaCAC_Mant(clbeCac s)
        {
            List<clbeCac> listado = new List<clbeCac>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_IDCAC", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_OFVENTA", DbType.String, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = s.pIdCac;
                arrParam[1].Value = s.pDescripcionCac;
                arrParam[2].Value = s.pOfVenta;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_LISTA_CACS";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeCac ss = new clbeCac();

                        ss.pIdCac = Funciones.CheckStr(dr[0]);
                        ss.pDescripcionCac = Funciones.CheckStr(dr[1]);
                        ss.pOfVenta = Funciones.CheckStr(dr[2]);                    
                        ss.pEstado = Funciones.CheckInt(dr[3]);
                        ss.pUsuarioMod = Funciones.CheckStr(dr[4]);
                        ss.pFechaMod = "";
                        if (Funciones.CheckStr(dr[5]) != "") { ss.pFechaMod = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[5])); }
                        ss.pUsuario = Funciones.CheckStr(dr[6]);
                        ss.pFechaCre = "";
                        if (Funciones.CheckStr(dr[7]) != "") { ss.pFechaCre = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[7])); }

                        listado.Add(ss);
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
                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_LIST_COD_CAC";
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


        public clbeAuditReportConcil Agregar(clbeCac i, String ip, String hostname)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDCAC", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_OFVENTA", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),                                               
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOSTNAME", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = i.pIdCac;
            arrParam[1].Value = i.pDescripcionCac;
            arrParam[2].Value = i.pOfVenta;
            arrParam[3].Value = i.pEstado;
            arrParam[4].Value = i.pUsuario;
            arrParam[5].Value = ip;
            arrParam[6].Value = hostname;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSI_REGISTRA_CAC";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar CAC.");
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


        public clbeAuditReportConcil Modificar(clbeCac i, String ip, String hostname)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDCAC", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_OFVENTA", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOSTNAME", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = i.pIdCac;
            arrParam[1].Value = i.pDescripcionCac;
            arrParam[2].Value = i.pOfVenta;
            arrParam[3].Value = i.pEstado;
            arrParam[4].Value = i.pUsuario;
            arrParam[5].Value = ip;
            arrParam[6].Value = hostname;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSU_ACTUALIZA_CAC";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar CAC.");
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


        public clbeAuditReportConcil Eliminar(Int32 id)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDCAC", DbType.Int32, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = id;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSD_ELIMINA_CAC";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar CAC.");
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
