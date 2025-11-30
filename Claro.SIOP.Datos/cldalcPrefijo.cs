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
    public class cldalcPrefijo
    {
        public List<clbePrefijo> BusquedaPrefijos(clbePrefijo s)
        {
            List<clbePrefijo> listado = new List<clbePrefijo>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_IDPREFIJO", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDENTIDADES", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDTIPOPAGO", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_VALOR", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = s.pIdPrefijo;
                arrParam[1].Value = s.pIdEntidades;
                arrParam[2].Value = s.pIdTipoPago;
                arrParam[3].Value = s.pDescripcionPref;
                arrParam[4].Value = s.pValor;
                arrParam[5].Value = s.pEstado;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_LISTA_PREFIJO";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbePrefijo ss = new clbePrefijo();

                        ss.pIdPrefijo = Funciones.CheckInt(dr[0]);
                        ss.pDescripcionPref = Funciones.CheckStr(dr[1]);
                        ss.pIdEntidades = Funciones.CheckInt(dr[2]);
                        ss.pDescripcionEntid = Funciones.CheckStr(dr[3]);
                        ss.pIdTipoPago = Funciones.CheckInt(dr[4]);
                        ss.pDescripcionTipPago = Funciones.CheckStr(dr[5]);
                        ss.pValor = Funciones.CheckStr(dr[6]);
                        ss.pEstado = Funciones.CheckInt(dr[7]);
                        ss.pFechaCrea = "";
                        if (Funciones.CheckStr(dr[8]) != "") { ss.pFechaCrea = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[8])); }
                        ss.pUsuarioCrea = Funciones.CheckStr(dr[9]);
                        ss.pFechaMod = "";
                        if (Funciones.CheckStr(dr[10]) != "") { ss.pFechaMod = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[10])); }
                        ss.pUsuarioMod = Funciones.CheckStr(dr[11]);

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


        public clbeAuditReportConcil Agregar(clbePrefijo i,String ip, String hostname)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDENTIDADES", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDTIPOPAGO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_VALOR", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOSTNAME", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            
            arrParam[0].Value = i.pIdEntidades;
            arrParam[1].Value = i.pIdTipoPago;
            arrParam[2].Value = i.pDescripcionPref;
            arrParam[3].Value = i.pValor;            
            arrParam[4].Value = i.pEstado;
            arrParam[5].Value = i.pUsuarioMod;
            arrParam[6].Value = ip;
            arrParam[7].Value = hostname;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSI_REGIST_PREFIJO";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar Prefijo.");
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


        public clbeAuditReportConcil Modificar(clbePrefijo i, String ip, String hostname)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDPREFIJO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDENTIDADES", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDTIPOPAGO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_VALOR", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),                                                
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOSTNAME", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
           
            arrParam[0].Value = i.pIdPrefijo;
            arrParam[1].Value = i.pIdEntidades;
            arrParam[2].Value = i.pIdTipoPago;
            arrParam[3].Value = i.pDescripcionPref;            
            arrParam[4].Value = i.pValor;
            arrParam[5].Value = i.pEstado;
            arrParam[6].Value = i.pUsuarioMod;
            arrParam[7].Value = ip;
            arrParam[8].Value = hostname;
            

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSU_ACTUAL_PREFIJO";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar Prefijo.");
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
                                                new DAABRequest.Parameter("PI_IDPREFIJO", DbType.Int32, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = id;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSD_ELIM_PREFIJO";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar Prefijo.");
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
