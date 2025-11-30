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
    public class cldalcComision
    {
        // GB - MARZO 2014 ****************************************
        public List<clbeComision> BusquedaComisiones(clbeComision s)
        {
            List<clbeComision> listado = new List<clbeComision>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_IDENTIDAD", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDSERVICIO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_TIPOMEDIOPAGO", DbType.String, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = s.pIdEntidad;
                arrParam[1].Value = s.pIdServicio;
                arrParam[2].Value = s.pIdMedioPago;                

                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION + "." + "SIOPSI_SELECT_COMISIONES";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeComision ss = new clbeComision();

                        ss.pIdCom = Funciones.CheckInt(dr[0]);
                        ss.pIdEntidad = Funciones.CheckStr(dr[1]);
                        ss.pDescripEntidad = Funciones.CheckStr(dr[2]);
                        ss.pIdServicio = Funciones.CheckStr(dr[3]);
                        ss.pDescripServicio = Funciones.CheckStr(dr[4]);
                        ss.pIdMedioPago = Funciones.CheckStr(dr[5]);
                        ss.pDescripMedioPago = Funciones.CheckStr(dr[6]);
                        ss.pValorComision = Funciones.CheckStr(dr[7]);
                        ss.pEstado = Funciones.CheckInt(dr[8]);
                        ss.pUsuario = Funciones.CheckStr(dr[9]);
                        ss.pFechaMod = "";
                        if (Funciones.CheckStr(dr[10]) != "") { ss.pFechaMod = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[10])); }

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
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION + "." + "SP_GET_COD_COMISION";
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


        public clbeAuditReportConcil Agregar(clbeComision i)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDCOM", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDENTIDAD", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDSERVICIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_TIPOMEDIOPAGO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_VALORCOM", DbType.Decimal, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = i.pIdCom;
            arrParam[1].Value = i.pIdEntidad;
            arrParam[2].Value = i.pIdServicio;
            arrParam[3].Value = i.pIdMedioPago;
            arrParam[4].Value = i.pValorComision;
            arrParam[5].Value = i.pEstado;
            arrParam[6].Value = i.pUsuario;

            cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = objSIOPDatos.CreaRequest();
            obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION + "." + "SIOPSI_INSERT_COMISION";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar comision.");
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


        public clbeAuditReportConcil Modificar(clbeComision i)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDCOM", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDENTIDAD", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDSERVICIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_TIPOMEDIOPAGO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_VALORCOM", DbType.Decimal, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = i.pIdCom;
            arrParam[1].Value = i.pIdEntidad;
            arrParam[2].Value = i.pIdServicio;
            arrParam[3].Value = i.pIdMedioPago;
            arrParam[4].Value = i.pValorComision;            
            arrParam[5].Value = i.pUsuario;
            arrParam[6].Value = i.pEstado;

            cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = objSIOPDatos.CreaRequest();
            obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION + "." + "SIOPSI_UPDATE_COMISION";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar comision.");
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
                                                new DAABRequest.Parameter("PI_IDCOM", DbType.Int32, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = id;

            cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = objSIOPDatos.CreaRequest();
            obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION + "." + "SIOPSI_DELETE_COMISION";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar comision.");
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
