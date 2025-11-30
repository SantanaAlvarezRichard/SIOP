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
    public class cldalcCuentaSap
    {

        public List<clbeCuentaSap> BusquedaCuentasSap(clbeCuentaSap s)
        {
            List<clbeCuentaSap> listado = new List<clbeCuentaSap>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_IDCTASAP", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_ORIGEN", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_MEDIOPAGO", DbType.String, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = s.pCuentaSapID;
                arrParam[1].Value = s.pTipoOrigen;
                arrParam[2].Value = s.pCodMedioPago;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_LISTA_CTASSAP";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeCuentaSap ss = new clbeCuentaSap();

                        ss.pCuentaSapID = Funciones.CheckStr(dr[0]);
                        ss.pCodTipoOrigen = Funciones.CheckInt(dr[1]);
                        ss.pTipoOrigen = Funciones.CheckStr(dr[2]);
                        ss.pCodOrigen = Funciones.CheckInt(dr[3]);
                        ss.pDescOrigen = Funciones.CheckStr(dr[4]);
                        ss.pCodMedioPago = Funciones.CheckStr(dr[5]);
                        ss.pMedioPago = Funciones.CheckStr(dr[6]);
                        ss.pNroCuenta = Funciones.CheckStr(dr[7]);
                        ss.pEstado = Funciones.CheckInt(dr[8]);
                        ss.pUsuarioMod = Funciones.CheckStr(dr[9]);

                        ss.pFechaMod = "";
                        if (Funciones.CheckStr(dr[10]) != "") { ss.pFechaMod = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[10])); }

                        ss.pUsuario = Funciones.CheckStr(dr[11]);
                        ss.pFechaCre = "";
                        if (Funciones.CheckStr(dr[12]) != "") { ss.pFechaCre = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[12])); }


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

        public List<clbeEntidad> LLenarComboOrigen(clbeEntidad e)
        {
            List<clbeEntidad> listado = new List<clbeEntidad>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_OPCION", DbType.String, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = e.codigoOAC;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_LIST_ORIGEN_ENTID";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeEntidad ss = new clbeEntidad();

                        ss.pEntidadID = Funciones.CheckInt(dr[0]);
                        ss.pEntidadDescripcion = Funciones.CheckStr(dr[1]);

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

        public clbeAuditReportConcil Agregar(clbeCuentaSap i, String ip, String hostname)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_ORIGEN", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_CODORIGEN", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_CODMEDIO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_NROCTA", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),                                               
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOSTNAME", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };

            arrParam[0].Value = i.pTipoOrigen;
            arrParam[1].Value = i.pCodOrigen;
            arrParam[2].Value = i.pCodMedioPago;
            arrParam[3].Value = i.pNroCuenta;
            arrParam[4].Value = i.pEstado;
            arrParam[5].Value = i.pUsuario;
            arrParam[6].Value = ip;
            arrParam[7].Value = hostname;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSI_REG_CTASSAP";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar la cuenta sap.");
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

        public clbeAuditReportConcil Modificar(clbeCuentaSap u, String ip, String hostname)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDCTASAP", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ORIGEN", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_CODORIGEN", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_CODMEDIO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_NROCTA", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),                                               
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOSTNAME", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = u.pCuentaSapID;
            arrParam[1].Value = u.pTipoOrigen;
            arrParam[2].Value = u.pCodOrigen;
            arrParam[3].Value = u.pCodMedioPago;
            arrParam[4].Value = u.pNroCuenta;
            arrParam[5].Value = u.pEstado;
            arrParam[6].Value = u.pUsuario;
            arrParam[7].Value = ip;
            arrParam[8].Value = hostname;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSU_ACT_CTASSAP";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar cuenta sap.");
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
                                                new DAABRequest.Parameter("PI_IDCTASAP", DbType.Int32, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = id;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSD_ELIM_CTASSAP";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar Cuenta Sap.");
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
