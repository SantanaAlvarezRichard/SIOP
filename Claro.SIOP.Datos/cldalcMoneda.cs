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
    public class cldalcMoneda
    {
        // GB - MARZO 2014 ****************************************
        public List<clbeMoneda> BusquedaMonedasActivos(clbeMoneda m)
        {
            List<clbeMoneda> listado = new List<clbeMoneda>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_IDMONEDA", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_DESCRIPCORTO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = m.pMonedaID;
                arrParam[1].Value = m.pNombreLargo;
                arrParam[2].Value = m.pNombreCorto;
                arrParam[3].Value = (m.pEstado != null) ? Convert.ToInt32(m.pEstado) : -1;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSI_LISTA_MONEDAS";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeMoneda mm = new clbeMoneda();

                        mm.pMonedaID = Funciones.CheckStr(dr[0]);
                        mm.pNombreLargo = Funciones.CheckStr(dr[1]);
                        mm.pNombreCorto = Funciones.CheckStr(dr[2]);
                        mm.pSimbolo = Funciones.CheckStr(dr[3]);
                        mm.pCodSAP = Funciones.CheckStr(dr[4]);
                        mm.pCodOAC = Funciones.CheckStr(dr[5]);
                        mm.pCodSGA = Funciones.CheckStr(dr[6]);
                        mm.pEstado = Funciones.CheckStr(dr[7]);
                        mm.pFechaMod = "";
                        if (Funciones.CheckStr(dr[8]) != "") { mm.pFechaMod = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[8])); }
                        mm.pUsuarioMod = Funciones.CheckStr(dr[9]);
                        mm.pFechaCre = "";
                        if (Funciones.CheckStr(dr[10]) != "") { mm.pFechaCre = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[10])); }
                        mm.pUsuario = Funciones.CheckStr(dr[11]);

                        listado.Add(mm);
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
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_LIST_COD_MONEDAS";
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


        public clbeAuditReportConcil Agregar(clbeMoneda i, String ip, String hostname)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDMONEDA", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_NOMBRECORTO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_SIMBOLO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_CODSAP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_CODOAC", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_CODSGA", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),                                               
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOSTNAME", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = Convert.ToInt32(i.pMonedaID);
            arrParam[1].Value = i.pNombreLargo;
            arrParam[2].Value = i.pNombreCorto;
            arrParam[3].Value = i.pSimbolo;
            arrParam[4].Value = i.pCodSAP;
            arrParam[5].Value = i.pCodOAC;
            arrParam[6].Value = i.pCodSGA;
            arrParam[7].Value = Convert.ToInt32(i.pEstado);
            arrParam[8].Value = i.pUsuario;
            arrParam[9].Value = ip;
            arrParam[10].Value = hostname;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSI_REG_MONEDAS";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar moneda.");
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


        public clbeAuditReportConcil Modificar(clbeMoneda u, String ip, String hostname)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDMONEDA", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_DESCRIPCION", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_NOMBRECORTO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_SIMBOLO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_CODSAP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_CODOAC", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_CODSGA", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),                                               
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOSTNAME", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = Convert.ToInt32(u.pMonedaID);
            arrParam[1].Value = u.pNombreLargo;
            arrParam[2].Value = u.pNombreCorto;
            arrParam[3].Value = u.pSimbolo;
            arrParam[4].Value = u.pCodSAP;
            arrParam[5].Value = u.pCodOAC;
            arrParam[6].Value = u.pCodSGA;
            arrParam[7].Value = Convert.ToInt32(u.pEstado);
            arrParam[8].Value = u.pUsuario;
            arrParam[9].Value = ip;
            arrParam[10].Value = hostname;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSU_ACT_MONEDAS";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar moneda.");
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


        public clbeAuditReportConcil Eliminar(Int32 idMoneda)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDMONEDA", DbType.Int32, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = idMoneda;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSD_ELIM_MONEDAS";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar moneda.");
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
