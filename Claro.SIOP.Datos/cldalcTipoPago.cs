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
    public class cldalcTipoPago
    {
        public List<clbeTipoPago> ListarTipoPagoActivos()
        {
            List<clbeTipoPago> listado = new List<clbeTipoPago>();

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
                        clbeTipoPago s = new clbeTipoPago();

                        if (Funciones.CheckStr(dr[0]) != null || Funciones.CheckStr(dr[0]) != "") { s.pTipoPagoID = Funciones.CheckStr(dr[0]); } else { s.pTipoPagoID = string.Empty; }
                        if (Funciones.CheckStr(dr[1]) != null || Funciones.CheckStr(dr[1]) != "") { s.pTipoPagoDescripcion = Funciones.CheckStr(dr[1]); } else { s.pTipoPagoDescripcion = string.Empty; }
                        
                        listado.Add(s);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                //throw ex;
            }

            return listado;
        }

        // GB - MARZO 2014 ****************************************
        public List<clbeTipoPago> BusquedaTipoPagoActivos(clbeTipoPago e)
        {
            List<clbeTipoPago> listado = new List<clbeTipoPago>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_IDTIPOPAGO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };                                
                arrParam[0].Value = e.pTipoPagoID;
                arrParam[1].Value = e.pTipoPagoDescripcion;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_LISTA_TIPOPAGO";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeTipoPago s = new clbeTipoPago();

                        s.pTipoPagoID = Funciones.CheckStr(dr[0]);
                        s.pTipoPagoDescripcion = Funciones.CheckStr(dr[1]);
                        s.pPlataformaID = Funciones.CheckInt(dr[2]);
                        s.pPlataformaDesc = Funciones.CheckStr(dr[3]);
                        s.pEstado = Funciones.CheckInt(dr[4]);
                        s.pUsuarioMod = Funciones.CheckStr(dr[5]);
                        s.pFechaMod = "";
                        if (Funciones.CheckStr(dr[6]) != "") { s.pFechaMod = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[6])); }
                        s.pUsuario = Funciones.CheckStr(dr[7]);
                        s.pFechaCre = "";
                        if (Funciones.CheckStr(dr[8]) != "") { s.pFechaCre = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[8])); }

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

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_LIS_COD_TIPOPAG";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Factory.ExecuteReader(ref obRequest);

                dynamic codigoSecuencial = obRequest.Parameters[0];
                _cod =  Convert.ToInt32(codigoSecuencial.Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _cod;
        }


        public clbeAuditReportConcil Agregar(clbeTipoPago i, String ip, String hostname)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                
												new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDPLATAFORMA", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),                                               
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOSTNAME", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };

            arrParam[0].Value = i.pTipoPagoDescripcion;
            arrParam[1].Value = i.pPlataformaID;
            arrParam[2].Value = i.pEstado;
            arrParam[3].Value = i.pUsuario;
            arrParam[4].Value = ip;
            arrParam[5].Value = hostname;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSI_REG_TIPOPAGO";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);                
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar tipo de pago.");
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


        public clbeAuditReportConcil Modificar(clbeTipoPago u, String ip, String hostname)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDTIPOPAGO", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDPLATAFORMA", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOSTNAME", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };

            arrParam[0].Value = u.pTipoPagoID;
            arrParam[1].Value = u.pTipoPagoDescripcion;
            arrParam[2].Value = u.pPlataformaID;
            arrParam[3].Value = u.pEstado;
            arrParam[4].Value = u.pUsuario;
            arrParam[5].Value = ip;
            arrParam[6].Value = hostname;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSU_ACT_TIPOPAGO";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);                
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar tipo pago.");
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
                                                new DAABRequest.Parameter("PI_IDTIPOPAGO", DbType.String, ParameterDirection.Input),                                         

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };

            arrParam[0].Value = idServicio;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSD_ELIM_TIPOPAGO";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar tipo de pago.");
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
