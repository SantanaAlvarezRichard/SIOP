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
    public class cldalcReprocConcilCajas
    {
        public clbeReprocConcilCajas Existe_CacSrv(clbeReprocConcilCajas s)
        {
            clbeReprocConcilCajas objOut = new clbeReprocConcilCajas();

            DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_IDCACS", DbType.Int32, ParameterDirection.Input),
												 new DAABRequest.Parameter("PI_IDSERVICIO", DbType.String, ParameterDirection.Input),
                                                 new DAABRequest.Parameter("PI_FECHAINI", DbType.String, ParameterDirection.Input),
                                                 new DAABRequest.Parameter("PI_FECHAFIN", DbType.String, ParameterDirection.Input),
                                                
                                                 new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                 new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };
            arrParam[0].Value = Convert.ToInt32(s.pIdCacs);
            arrParam[1].Value = s.pIdServicio;
            arrParam[2].Value = s.pFechaInicio;
            arrParam[3].Value = s.pFechaFin;

            cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = objSIOPDatos.CreaRequest();
            //obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCIL_CAJAS + "." + "SIOPSI_EXISTE_CACSRV";
            obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_EXISTE_CACSRV";

            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al verificar Cac y Servicio.");
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();

                objOut.pMsgError = parSalida2.Value.ToString();
                objOut.pCodError = Convert.ToInt32(parSalida1.Value.ToString());
            }

            return objOut;
        }


        public clbeReprocConcilCajas Agregar_DatosCab(clbeReprocConcilCajas i)
        {
            clbeReprocConcilCajas objOut = new clbeReprocConcilCajas();

            DAABRequest.Parameter[] arrParam = {
												new DAABRequest.Parameter("PI_FECHAINI", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_FECHAFIN", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_ESTADOPROC", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                
                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };

            arrParam[0].Value = i.pFechaInicio;
            arrParam[1].Value = i.pFechaFin;
            arrParam[2].Value = i.pEstadoProcCab;
            arrParam[3].Value = i.pEstado;
            arrParam[4].Value = i.pUsuario;

            cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = objSIOPDatos.CreaRequest();
            //obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCIL_CAJAS + "." + "SIOPSI_INSERT_DATOSCAB";
            obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_INSERT_DATOSCAB";

            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);                
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar Datos en la cabecera.");
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();

                objOut.pMsgError = parSalida2.Value.ToString();
                objOut.pCodError = Convert.ToInt32(parSalida1.Value.ToString());
            }

            return objOut;
        }


        public clbeReprocConcilCajas Agregar_DatosDet(clbeReprocConcilCajas i)
        {
            clbeReprocConcilCajas objOut = new clbeReprocConcilCajas();

            DAABRequest.Parameter[] arrParam = {
												new DAABRequest.Parameter("PI_IDCACS", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_IDSERVICIO", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_ESTADOPROCDET", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                
                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };

            arrParam[0].Value = i.pIdCacs;
            arrParam[1].Value = i.pIdServicio;
            arrParam[2].Value = i.pEstadoProcDet;
            arrParam[3].Value = i.pEstado;
            arrParam[4].Value = i.pUsuario;

            cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = objSIOPDatos.CreaRequest();
            //obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCIL_CAJAS + "." + "SIOPSI_INSERT_DATOSDET";
            obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_INSERT_DATOSDET";

            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar Datos en el detalle.");
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();

                objOut.pMsgError = parSalida2.Value.ToString();
                objOut.pCodError = Convert.ToInt32(parSalida1.Value.ToString());
            }

            return objOut;
        }


        public clbeReprocConcilCajas Modificar_DatosDet(clbeReprocConcilCajas i)
        {
            clbeReprocConcilCajas objOut = new clbeReprocConcilCajas();

            DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("PI_IDPROCESO", DbType.Int32, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_IDDET", DbType.Int32, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_IDCACS", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_IDSERVICIO", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_ESTADOPROCDET", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                
                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };
            arrParam[0].Value = i.pIdProceso;
            arrParam[1].Value = i.pIdDet;
            arrParam[2].Value = i.pIdCacs;
            arrParam[3].Value = i.pIdServicio;
            arrParam[4].Value = i.pEstadoProcDet;
            arrParam[5].Value = i.pEstado;
            arrParam[6].Value = i.pUsuario;

            cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = objSIOPDatos.CreaRequest();
            //obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCIL_CAJAS + "." + "SIOPSI_UPDATE_DATOSDET";
            obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_UPDATE_DATOSDET";

            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar Datos en el detalle.");
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();

                objOut.pMsgError = parSalida2.Value.ToString();
                objOut.pCodError = Convert.ToInt32(parSalida1.Value.ToString());
            }

            return objOut;
        }


        public clbeReprocConcilCajas Eliminar_DatosDet(clbeReprocConcilCajas i)
        {
            clbeReprocConcilCajas objOut = new clbeReprocConcilCajas();

            DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("PI_IDPROCESO", DbType.Int32, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_IDDET", DbType.Int32, ParameterDirection.Input),												
												new DAABRequest.Parameter("PI_ESTADOPROCDET", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                
                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };
            arrParam[0].Value = i.pIdProceso;
            arrParam[1].Value = i.pIdDet;            
            arrParam[2].Value = i.pEstadoProcDet;
            arrParam[3].Value = i.pEstado;
            arrParam[4].Value = i.pUsuario;

            cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = objSIOPDatos.CreaRequest();
            //obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCIL_CAJAS + "." + "SIOPSI_DELETE_DATOSDET";
            obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_DELETE_DATOSDET";

            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar Datos en el detalle.");
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();

                objOut.pMsgError = parSalida2.Value.ToString();
                objOut.pCodError = Convert.ToInt32(parSalida1.Value.ToString());
            }

            return objOut;
        }


        public List<clbeReprocConcilCajas> ListaDatosCab(clbeReprocConcilCajas s)
        {
            List<clbeReprocConcilCajas> listado = new List<clbeReprocConcilCajas>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_ESTADOPROCDET", DbType.String, ParameterDirection.Input),                                                     
                                                     
                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = s.pEstadoProcDet;

                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();
                //obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCIL_CAJAS + "." + "SIOPSI_SELECT_LISTADATOSCAB";
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_SELECT_LISTADATOSCAB";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeReprocConcilCajas ss = new clbeReprocConcilCajas();
                        ss.pIdProceso = Funciones.CheckStr(dr[0]);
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


        public List<clbeReprocConcilCajas> BusquedaDatosReprocCajas(clbeReprocConcilCajas s)
        {
            List<clbeReprocConcilCajas> listado = new List<clbeReprocConcilCajas>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_IDPROCESO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDCAC", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDSERVICIO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_ESTADOPROCDET", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_ESTADO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_FECHAINI", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_FECHAFIN", DbType.String, ParameterDirection.Input),
                                                     
                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = s.pIdProceso;
                arrParam[1].Value = s.pIdCacs;
                arrParam[2].Value = s.pIdServicio;
                arrParam[3].Value = s.pEstadoProcDet;
                arrParam[4].Value = s.pEstadoReg;
                arrParam[5].Value = s.pFechaInicio;
                arrParam[6].Value = s.pFechaFin;

                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();
                //obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCIL_CAJAS + "." + "SIOPSI_SELECT_DATOSCAJASREPROC";
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_SELECT_DATOSCAJASREPROC";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeReprocConcilCajas ss = new clbeReprocConcilCajas();

                        ss.pIdProceso = Funciones.CheckStr(dr[0]);
                        ss.pIdDet = Funciones.CheckStr(dr[1]);
                        ss.pIdCacs = Funciones.CheckStr(dr[2]);
                        ss.pDescripCacs = Funciones.CheckStr(dr[3]);
                        ss.pIdServicio = Funciones.CheckStr(dr[4]);
                        ss.pDescripServicio = Funciones.CheckStr(dr[5]);
                        ss.pFechaInicio = Funciones.CheckStr(dr[6]);
                        ss.pFechaFin = Funciones.CheckStr(dr[7]);
                        ss.pEstadoProcDet = Funciones.CheckInt(dr[8]);
                        ss.pDescripEstadoProc = Funciones.CheckStr(dr[9]);
                        ss.pEstado = Funciones.CheckInt(dr[10]);
                        ss.pUsuario = Funciones.CheckStr(dr[11]);
                        ss.pFechaMod = "";
                        if (Funciones.CheckStr(dr[12]) != "") { ss.pFechaMod = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[12])); }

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
    }
}
