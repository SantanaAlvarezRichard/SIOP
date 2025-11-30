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
    public class cldalcReporteSeguimiento
    {
        public List<clbeEstado> ListaEstados()
        {
            List<clbeEstado> listado = new List<clbeEstado>();

            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_LIS_EST_SEG_CONTR";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeEstado e = new clbeEstado();

                        e.pIdEstado = Funciones.CheckInt(dr[0]);
                        e.pDescripEstado = Funciones.CheckStr(dr[1]);
                        e.pEstado = Funciones.CheckInt(dr[2]);

                        listado.Add(e);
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

        public List<clbeReporteSeguimiento> BusquedaSeguimiento(clbeReporteSeguimiento m)
        {
            List<clbeReporteSeguimiento> listado = new List<clbeReporteSeguimiento>();
            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_FECHA_INICIO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_FECHA_FIN", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                var pFechaInicio = "";
                var pFechaFin = "";
                if (m.pFechaInicio != null)
                {
                    string[] pListFechaInicio = m.pFechaInicio.Split('/');
                    pFechaInicio = pListFechaInicio[2] + pListFechaInicio[1] + pListFechaInicio[0];
                }
                if (m.pFechaFin != null)
                {
                    string[] pListFechaFin = m.pFechaFin.Split('/');
                    pFechaFin = pListFechaFin[2] + pListFechaFin[1] + pListFechaFin[0];
                }

                arrParam[0].Value = pFechaInicio;
                arrParam[1].Value = pFechaFin;
                arrParam[2].Value = m.pEstadoID;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_LIST_SEGUIMIENTO";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeReporteSeguimiento e = new clbeReporteSeguimiento();

                        e.pLote = Funciones.CheckStr(dr[0]);
                        e.pTipoProceso = Funciones.CheckStr(dr[1]);
                        e.pEntidad = Funciones.CheckStr(dr[2]);
                        e.pTipoPago = Funciones.CheckStr(dr[3]);
                        e.pFechaRegistro = "";
                        if (Funciones.CheckStr(dr[4]) != "") { e.pFechaRegistro = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[4])); }
                        e.pFechaInicio = "";
                        if (Funciones.CheckStr(dr[5]) != "") { e.pFechaInicio = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[5])); }
                        e.pFechaFin = "";
                        if (Funciones.CheckStr(dr[6]) != "") { e.pFechaFin = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[6])); }
                        e.pEstado = Funciones.CheckStr(dr[7]);
                        e.pCodigoReproceso = int.Parse(Funciones.CheckStr(dr[8]));
                        if (Funciones.CheckStr(dr[9]).ToString() != "")
                        {
                            e.pEntidadID = int.Parse(Funciones.CheckStr(dr[9]));
                        }
                        else {
                            e.pEntidadID = 0;
                        }
                        
                        listado.Add(e);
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

        public List<clbeReporteSeguimientoDet> BusquedaSeguimientoDetalle(clbeReporteSeguimiento m)
        {
            List<clbeReporteSeguimientoDet> listado = new List<clbeReporteSeguimientoDet>();
            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_LOTE", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_REPROCESO", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDENTIDAD", DbType.Int32, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };

                arrParam[0].Value = m.pLote;
                arrParam[1].Value = m.pCodigoReproceso;
                arrParam[2].Value = m.pEntidadID;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_SEGUIMIENTO_DET";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeReporteSeguimientoDet e = new clbeReporteSeguimientoDet();

                        e.pOrden = Funciones.CheckStr(dr[0]);
                        e.pActividad = Funciones.CheckStr(dr[1]);

                        e.pFechaInicioDetalle = "";
                        if (Funciones.CheckStr(dr[2]) != "") { e.pFechaInicioDetalle = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[2])); }
                        e.pFechaFinDetalle = "";
                        if (Funciones.CheckStr(dr[3]) != "") { e.pFechaFinDetalle = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[3])); }
                        e.pEstado = Funciones.CheckStr(dr[4]);
                        e.pObservacion = Funciones.CheckStr(dr[5]);

                        listado.Add(e);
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
