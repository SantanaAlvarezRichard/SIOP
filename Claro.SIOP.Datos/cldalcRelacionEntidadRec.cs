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
    public class cldalcRelacionEntidadRec
    {
        // GB - MARZO 2014 ****************************************
        public List<clbeRelacionEntidadRec> LLenarComboEntidadRec(clbeRelacionEntidadRec s)
        {
            List<clbeRelacionEntidadRec> listado = new List<clbeRelacionEntidadRec>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_OPCION", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDENTIDAD", DbType.Int32, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = s.pOpcion;
                arrParam[1].Value = s.pIdEntidad;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_LIST_RELENTID_REC";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeRelacionEntidadRec ss = new clbeRelacionEntidadRec();                                                
                        ss.pIdEntidad = Funciones.CheckStr(dr[0]);
                        ss.pDescripEntidad = Funciones.CheckStr(dr[1]);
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

        public List<clbeRelacionEntidadRec> BusquedaRelacionEntidadRec(clbeRelacionEntidadRec s)
        {
            List<clbeRelacionEntidadRec> listado = new List<clbeRelacionEntidadRec>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_IDRELACIONENTTIPG", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDENTIDAD", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDTIPOPAGO", DbType.String, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = s.pRelacionEntidadRecID;
                arrParam[1].Value = s.pIdEntidad;
                arrParam[2].Value = s.pIdServicio;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_LIST_RELENTID_TIPG";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeRelacionEntidadRec ss = new clbeRelacionEntidadRec();

                        ss.pRelacionEntidadRecID = Funciones.CheckStr(dr[0]);
                        ss.pIdEntidad = Funciones.CheckStr(dr[1]);
                        ss.pDescripEntidad = Funciones.CheckStr(dr[2]);
                        ss.pIdServicio = Funciones.CheckStr(dr[3]);
                        ss.pDescripServicio = Funciones.CheckStr(dr[4]);                        
                        ss.pEstado = Funciones.CheckInt(dr[5]);
                        ss.pUsuarioMod = Funciones.CheckStr(dr[6]);

                        ss.pFechaMod = "";
                        if (Funciones.CheckStr(dr[7]) != "") { ss.pFechaMod = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[7])); }

                        ss.pNivelID = Funciones.CheckInt(dr[8]);
                        ss.pNivel = Funciones.CheckStr(dr[9]);
                        ss.pCampoID = Funciones.CheckInt(dr[10]);
                        ss.pCampo = Funciones.CheckStr(dr[11]);
                        ss.pAgrupador = Funciones.CheckInt(dr[12]);
                        ss.pUsuario = Funciones.CheckStr(dr[13]);

                        ss.pFechaCre = "";
                        if (Funciones.CheckStr(dr[14]) != "") { ss.pFechaCre = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[14])); }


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
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_COD_RELENTID_TIPG";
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


        public clbeAuditReportConcil Agregar(clbeRelacionEntidadRec i, String ip, String hostname)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDRELACIONENTTIPG", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDENTIDAD", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDTIPOPAGO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_NIVEL", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_CAMPO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_AGRUPADO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOSTNAME", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = i.pRelacionEntidadRecID;
            arrParam[1].Value = i.pIdEntidad;
            arrParam[2].Value = i.pIdServicio;
            arrParam[3].Value = i.pEstado;
            arrParam[4].Value = i.pNivelID;
            arrParam[5].Value = i.pCampoID;
            arrParam[6].Value = i.pAgrupador;
            arrParam[7].Value = i.pUsuario;
            arrParam[8].Value = ip;
            arrParam[9].Value = hostname;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSI_REG_RELENTID_TIPG";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar llave de comparación.");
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


        public clbeAuditReportConcil Modificar(clbeRelacionEntidadRec u, String ip, String hostname)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDRELACIONENTTIPG", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDENTIDAD", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDTIPOPAGO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_NIVEL", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_CAMPO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_AGRUPADO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOSTNAME", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = u.pRelacionEntidadRecID;
            arrParam[1].Value = u.pIdEntidad;
            arrParam[2].Value = u.pIdServicio;
            arrParam[3].Value = u.pEstado;
            arrParam[4].Value = u.pNivelID;
            arrParam[5].Value = u.pCampoID;
            arrParam[6].Value = u.pAgrupador;
            arrParam[7].Value = u.pUsuario;
            arrParam[8].Value = ip;
            arrParam[9].Value = hostname;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSU_ACT_RELENTID_TIPG";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar llace de comparación.");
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
                                                new DAABRequest.Parameter("PI_IDRELACIONENTTIPG", DbType.Int32, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = id;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSD_ELIM_RELENTID_TIPG";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar llave de comparación.");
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
