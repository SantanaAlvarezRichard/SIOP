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
    public class cldalcCamposArchivo
    {
        // GB - 2014 ****************************************
        public List<clbeCamposArchivo> BusquedaCamposArchivo(clbeCamposArchivo e)
        {
            List<clbeCamposArchivo> listado = new List<clbeCamposArchivo>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_IDCAMPO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = e.pCampoID;
                arrParam[1].Value = e.pDescripcion;

                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION + "." + "SIOPSI_SELECT_CAMPOSARCH";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeCamposArchivo ss = new clbeCamposArchivo();

                        ss.pCampoID = Funciones.CheckStr(dr[0]);
                        ss.pDescripcion = Funciones.CheckStr(dr[1]);
                        ss.pEstado = Funciones.CheckInt(dr[2]);
                        ss.pUsuario = Funciones.CheckStr(dr[3]);
                        ss.pFechaMod = "";
                        if (Funciones.CheckStr(dr[4]) != "") { ss.pFechaMod = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[4])); }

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

                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION + "." + "SP_GET_COD_CAMPOSARCH";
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


        public clbeAuditReportConcil Agregar(clbeCamposArchivo i)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDCAMPO", DbType.Int32, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),												
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),                                               
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };

            arrParam[0].Value = i.pCampoID;
            arrParam[1].Value = i.pDescripcion;
            arrParam[2].Value = i.pEstado;
            arrParam[3].Value = i.pUsuario;

            cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = objSIOPDatos.CreaRequest();
            obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION + "." + "SIOPSI_INSERT_CAMPOSARCH";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar Campos Archivo.");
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


        public clbeAuditReportConcil Modificar(clbeCamposArchivo u)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDCAMPO", DbType.Int32, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),												
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),                                               
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };

            arrParam[0].Value = u.pCampoID;
            arrParam[1].Value = u.pDescripcion;
            arrParam[2].Value = u.pEstado;
            arrParam[3].Value = u.pUsuario;

            cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = objSIOPDatos.CreaRequest();
            obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION + "." + "SIOPSI_UPDATE_CAMPOSARCH";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar Campos Archivo.");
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


        public clbeAuditReportConcil Eliminar(string id)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDCAMPO", DbType.Int32, ParameterDirection.Input),                                         

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };

            arrParam[0].Value = id;

            cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = objSIOPDatos.CreaRequest();
            obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION + "." + "SIOPSI_DELETE_CAMPOSARCH";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar Campos Archivo.");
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
