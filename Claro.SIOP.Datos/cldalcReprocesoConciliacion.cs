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

using Claro.SIOP.Configuracion;
using System.Configuration;   

namespace Claro.SIOP.Datos
{
    public class cldalcReprocesoConciliacion
    {
        public List<clbeReprocesoConciliacion> Lista_SIOPSI_LEE_CONFIGARCHIVO(int _idEntidad, string _idServicio, string _fecha)
        {
            List<clbeReprocesoConciliacion> listado = new List<clbeReprocesoConciliacion>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_IDENTIDAD", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDSERVICIO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_FECHA", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PO_CUR_RESULTADO", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_RESULTADO", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = _idEntidad;
                arrParam[1].Value = _idServicio;
                arrParam[2].Value = _fecha;

                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();
                //obRequest.Command = "PKG_SIOP_REPROC_CONCILIACION" + "." + "SIOPSI_LEE_CONFIGARCHIVO";
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION  + "." + "SIOPSI_LEE_CONFIGARCHIVO";
                    
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeReprocesoConciliacion rc = new clbeReprocesoConciliacion();

                        if (Funciones.CheckStr(dr[0]) != null || Funciones.CheckStr(dr[0]) != "") { rc.pNombreArchivo = Funciones.CheckStr(dr[0]); } else { rc.pNombreArchivo = string.Empty; }
                        if (Funciones.CheckStr(dr[1]) != null || Funciones.CheckStr(dr[1]) != "") { rc.pRutaArchivo = Funciones.CheckStr(dr[1]); } else { rc.pRutaArchivo = string.Empty; }
                        if (dr[2] != null || Funciones.CheckInt(dr[2]) != 0) { rc.pIdArchivo = Funciones.CheckInt(dr[2]); } else { rc.pIdArchivo = 0; }
                        
                        listado.Add(rc);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                //log.Error(string.Concat("", " | ", ex.Message.ToString()));
                //result = null;
                throw ex;
            }

            return listado;
        }


        public string ObtenerRuta(int _idEntidad, string _idServicio)
        {
            string _rutaArchivo = String.Empty;

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_IDENTIDAD", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDSERVICIO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PO_NOMBREARCH", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_RUTARCH", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_DESERROR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = _idEntidad;
                arrParam[1].Value = _idServicio;

                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();
                //obRequest.Command = "PKG_SIOP_REPROC_CONCILIACION" + "." + "SIOPSI_LEE_RUTA_ARCHIVO";
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_LEE_RUTA_ARCHIVO";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                obRequest.Factory.ExecuteReader(ref obRequest);

                dynamic _nombre = obRequest.Parameters[2];
                dynamic _ruta = obRequest.Parameters[3];

                _rutaArchivo = _nombre.Value + " <==> " + _ruta.Value;
            }
            catch (Exception ex)
            {
                //log.Error(string.Concat("", " | ", ex.Message.ToString()));
                //result = null;
                throw ex;
            }

            return _rutaArchivo;
        }


        public List<clbeReprocesoConciliacion> ListarRutaArchivos(int _idEntidad, string _idServicio)
        {
            List<clbeReprocesoConciliacion> listado = new List<clbeReprocesoConciliacion>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_IDENTIDAD", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDSERVICIO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PO_CUR_RESULTADO", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_DESERROR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = _idEntidad;
                arrParam[1].Value = _idServicio;

                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();
                //obRequest.Command = "PKG_SIOP_REPROC_CONCILIACION" + "." + "SIOPSI_SELEC_RUTA_ARCHIVO";
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_SELEC_RUTA_ARCHIVO";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeReprocesoConciliacion rc = new clbeReprocesoConciliacion();

                        if (dr[0] != null || Funciones.CheckInt(dr[0]) != 0) { rc.pIdArchivo = Funciones.CheckInt(dr[0]); } else { rc.pIdArchivo = 0; }

                        if (dr[1] != null || Funciones.CheckInt(dr[1]) != 0) { rc.pIdEntidad = Funciones.CheckInt(dr[1]); } else { rc.pIdEntidad = 0; }
                        if (Funciones.CheckStr(dr[2]) != null || Funciones.CheckStr(dr[2]) != "") { rc.pDescripEntidad = Funciones.CheckStr(dr[2]); } else { rc.pDescripEntidad = string.Empty; }

                        if (Funciones.CheckStr(dr[3]) != null || Funciones.CheckStr(dr[3]) != "") { rc.pIdServicio = Funciones.CheckStr(dr[3]); } else { rc.pIdServicio = string.Empty; }
                        if (Funciones.CheckStr(dr[4]) != null || Funciones.CheckStr(dr[4]) != "") { rc.pDescripServicio = Funciones.CheckStr(dr[4]); } else { rc.pDescripServicio = string.Empty; }

                        if (Funciones.CheckStr(dr[5]) != null || Funciones.CheckStr(dr[5]) != "") { rc.pNombreArchivo = Funciones.CheckStr(dr[5]); } else { rc.pNombreArchivo = string.Empty; }
                        if (Funciones.CheckStr(dr[6]) != null || Funciones.CheckStr(dr[6]) != "") { rc.pRutaArchivo = Funciones.CheckStr(dr[6]); } else { rc.pRutaArchivo = string.Empty; }
                        if (Funciones.CheckStr(dr[7]) != null || Funciones.CheckStr(dr[7]) != "") { rc.pExtensionArchivo = Funciones.CheckStr(dr[7]); } else { rc.pExtensionArchivo = string.Empty; }
                        if (Funciones.CheckStr(dr[8]) != null || Funciones.CheckStr(dr[8]) != "") { rc.pCNCAV_FORFEC = Funciones.CheckStr(dr[8]); } else { rc.pCNCAV_FORFEC = string.Empty; }


                        listado.Add(rc);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                //log.Error(string.Concat("", " | ", ex.Message.ToString()));
                //result = null;
                throw ex;
            }

            return listado;
        }

        public List<clbeReprocesoConciliacion> ConsultarArchivosConciliacion(string _fechaIni, string _fechaFin, string _servicio, string _entidad, Int32 _indexCombo)
        {
            List<clbeReprocesoConciliacion> listado = new List<clbeReprocesoConciliacion>();

            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_FECHINICIO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_FECHFINAL", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_DESCRIPSERVICIO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_DESCRIPENTIDAD", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_INDEX", DbType.String, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CUR_RESULTADO", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_DESERROR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = _fechaIni;
                arrParam[1].Value = _fechaFin;
                arrParam[2].Value = _servicio;
                arrParam[3].Value = _entidad;
                arrParam[4].Value = _indexCombo;

                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();
                //obRequest.Command = "PKG_SIOP_REPROC_CONCILIACION" + "." + "SIOPSI_SELEC_CONSULTA";
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_SELEC_CONSULTA";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;
                Int32 i = 0;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        i = i + 1;
                        clbeReprocesoConciliacion r = new clbeReprocesoConciliacion();

                        r.pItemGrilla = i;
                        r.pFechaCargaArchivo = Funciones.CheckStr(dr[0]);
                        r.pNombreArchivo = Funciones.CheckStr(dr[1]);
                        r.pDescripServicio = Funciones.CheckStr(dr[2]);
                        r.pDescripEntidad = Funciones.CheckStr(dr[3]);
                        r.pDescripEstadoArchivo = Funciones.CheckStr(dr[4]);

                        r.pIdArchivo = Funciones.CheckInt(dr[5]);
                        r.pIdEntidad = Funciones.CheckInt(dr[6]);
                        r.pIdServicio = Funciones.CheckStr(dr[7]);

                        r.pIdArchivoCarga = Funciones.CheckInt(dr[8]);
                        r.pLote = Funciones.CheckInt(dr[9]);
                        r.pIdEstadoArchivo = Funciones.CheckInt(dr[10]);

                        r.pIdArchivoCarga_pIdEstado = Funciones.CheckStr(dr[8]) + "-" + Funciones.CheckStr(dr[10]); 
                        
                        listado.Add(r);
                    }
                    dr.Close();
                }
            }

            catch (Exception ex)
            {
                //log.Error(string.Concat("", " | ", ex.Message.ToString()));
                //result = null;
                throw ex;
            }

            return listado;
        }


        public void INSERT_ARCHIVOCARGA(clbeReprocesoConciliacion r)
        {            
            DAABRequest.Parameter[] arrParam = {
												new DAABRequest.Parameter("PI_SIOPTV_NOMBREARCH", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_SIOPTV_IDSERVICIO", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_SIOPTN_IDENTIDADES", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_SIOPTD_FECHARCH", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_SIOPTN_IDESTADO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_SIOPTV_DETALLE", DbType.String, ParameterDirection.Input),                                                
                                                new DAABRequest.Parameter("PI_SIOPTV_IDORIGEN", DbType.Int32, ParameterDirection.Input),                                               
                                                new DAABRequest.Parameter("PI_SIOPTV_USUCREACION", DbType.String, ParameterDirection.Input),
                                                
                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_DESERROR", DbType.String, ParameterDirection.Output)
				                               };
                        
            arrParam[0].Value = r.pNombreArchivo;
            arrParam[1].Value = r.pIdServicio;
            arrParam[2].Value = r.pIdEntidad;
            arrParam[3].Value = r.pFechaCargaArchivo;            
            arrParam[4].Value = r.pIdEstadoArchivo;
            arrParam[5].Value = r.pDetalleError;
            arrParam[6].Value = r.pIdOrigenArchivo;
            arrParam[7].Value = r.pUsuarioCreacion;
                        
            cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = objSIOPDatos.CreaRequest();            
            //obRequest.Command = "PKG_SIOP_REPROC_CONCILIACION" + "." + "SIOPSI_INSERT_ARCHIVOCARGA";
            obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_INSERT_ARCHIVOCARGA";
            
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                //log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ProcesoCargaTablaBSCS() Error: ", ex)));
                throw ex;
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();
            }
        }


        public void INSERT_ARCHIVOCARGA_RV(clbeReprocesoConciliacion r)
        {
            DAABRequest.Parameter[] arrParam = {
												new DAABRequest.Parameter("PI_SIOPTV_NOMBREARCH", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_SIOPTV_IDSERVICIO", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_SIOPTN_IDENTIDADES", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_SIOPTD_FECHARCH", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_SIOPTN_IDESTADO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_SIOPTV_DETALLE", DbType.String, ParameterDirection.Input),                                                
                                                new DAABRequest.Parameter("PI_SIOPTV_IDORIGEN", DbType.Int32, ParameterDirection.Input),                                               
                                                new DAABRequest.Parameter("PI_SIOPTV_USUCREACION", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_SIOPTV_IDARCHIVO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_DESERROR", DbType.String, ParameterDirection.Output)
				                               };
                        
            arrParam[0].Value = r.pNombreArchivo;
            arrParam[1].Value = r.pIdServicio;
            arrParam[2].Value = r.pIdEntidad;
            arrParam[3].Value = r.pFechaCargaArchivo;            
            arrParam[4].Value = r.pIdEstadoArchivo;
            arrParam[5].Value = r.pDetalleError;
            arrParam[6].Value = r.pIdOrigenArchivo;
            arrParam[7].Value = r.pUsuarioCreacion;
            arrParam[8].Value = r.pIdArchivo;       
    
            cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = objSIOPDatos.CreaRequest();
            obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_RECVIRT + ".SIOPSI_INSERT_ARCHIVOCARGA";

            //obRequest.Command = "PKG_SIOP_REPRO_CONCILIACION_G2" + ".SIOPSI_INSERT_ARCHIVOCARGA";
            //obRequest.Command = ConfigurationManager.AppSettings["constNombrePaqueteBD"] + "." + ConfigurationManager.AppSettings["constINSERT_ARCHIVOCARGA"];

            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                //log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ProcesoCargaTablaBSCS() Error: ", ex)));
                throw ex;
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();
            }
        }


        public List<clbeReprocesoConciliacion> ConsultarDetalleArchivos_POPUP(string _nombreArch, string _descripServicio, string _descripEntidad, string _descripEstado)
        {
            List<clbeReprocesoConciliacion> listado = new List<clbeReprocesoConciliacion>();

            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_NOMBREARCH", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_DESCRIPSERVICIO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_DESCRIPENTIDAD", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_DESCRIPESTADO", DbType.String, ParameterDirection.Input),                                                     

                                                     new DAABRequest.Parameter("PO_CUR_RESULTADO", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_DESERROR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = _nombreArch;
                arrParam[1].Value = _descripServicio;
                arrParam[2].Value = _descripEntidad;
                arrParam[3].Value = _descripEstado;
                //arrParam[4].Value = _indexCombo;

                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();
                //obRequest.Command = "PKG_SIOP_REPROC_CONCILIACION" + "." + "SIOPSI_DET_ARCH_POPUPCONSULTA";
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_DET_ARCH_POPUPCONSULTA";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;
                Int32 i = 0;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        i = i + 1;
                        clbeReprocesoConciliacion r = new clbeReprocesoConciliacion();

                        r.pItemGrilla = i;
                        r.pRegistroArchivo = Funciones.CheckStr(dr[0]);
                        r.pFechaCargaArchivo = Funciones.CheckStr(dr[1]);
                        r.pDescripEstadoArchivo = Funciones.CheckStr(dr[2]);
                        //r.pDescripOrigenArchivo = Funciones.CheckStr(dr[3]);
                        
                        listado.Add(r);
                    }
                    dr.Close();
                }
            }

            catch (Exception ex)
            {
                //log.Error(string.Concat("", " | ", ex.Message.ToString()));
                //result = null;
                throw ex;
            }

            return listado;
        }


        public List<clbeReprocesoConciliacion> ExportaComparacion(Int32 _idArchivo, Int32 _idEntidad, string _idServicio, string _fechaPag)
        {
            List<clbeReprocesoConciliacion> listado = new List<clbeReprocesoConciliacion>();

            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_ID_ARCHIVO", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_ID_IDENTIDAD", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_ID_SERVICIO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_FECPAGO", DbType.String, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CUR_RESULTADO", DbType.Object, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = _idArchivo;
                arrParam[1].Value = _idEntidad;
                arrParam[2].Value = _idServicio;                
                arrParam[3].Value = _fechaPag;


                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();                
                //obRequest.Command = "PKG_SIOP_REPROC_CONCILIACION" + "." + "SIOPSI_REPROC_GENERA_REPORTE";
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_REPROC_GENERA_REPORTE";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;
                Int32 i = 0;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeReprocesoConciliacion r = new clbeReprocesoConciliacion();

                        r.pDescripServicio = Funciones.CheckStr(dr[0]);
                        r.pDescripEntidad = Funciones.CheckStr(dr[1]);
                        r.pIdCliente = Funciones.CheckStr(dr[2]);
                        r.pMonto = Funciones.CheckStr(dr[3]);
                        r.pFechaPag = Funciones.CheckStr(dr[4]);
                        r.pEstComparativo = Funciones.CheckStr(dr[5]);

                        listado.Add(r);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                //log.Error(string.Concat("", " | ", ex.Message.ToString()));
                //result = null;
                throw ex;
            }

            return listado;
        }


        public void EliminarArchivoCargaPendiente(Int32 _idArchivoCarga, Int32 _idEstado, Int32 _idOrigen, string _user)
        {            
            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_SIOPTN_IDARCHIVOCARGA", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_SIOPTN_IDESTADO_NEW", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_SIOPTV_IDORIGEN", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_SIOPTV_USUARIO", DbType.String, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_DESERROR", DbType.String, ParameterDirection.Output),
                                                   };
                arrParam[0].Value = _idArchivoCarga;
                arrParam[1].Value = _idEstado;
                arrParam[2].Value = _idOrigen;
                arrParam[3].Value = _user;

                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();                
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_ELIM_ARCH_PENDIENTE";
                //obRequest.Command = "PKG_SIOP_REPROC_CONCILIACION" + ".SIOPSI_ELIM_ARCH_PENDIENTE";                

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                try
                {
                    obRequest.Factory.ExecuteNonQuery(ref obRequest);
                }
                catch (Exception ex)
                {
                    //log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ProcesoCargaTablaBSCS() Error: ", ex)));
                    throw ex;
                }
                finally
                {
                    IDataParameter parSalida1, parSalida2;
                    parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                    parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                    obRequest.Factory.Dispose();
                }
            }
            catch (Exception ex)
            {                
                throw ex;
            }
        }              


        public List<clbeReprocesoConciliacion> GenaraListaReporte(Int32 _pIdEntidad, string _pIdServicio, string _pFechaInicial, string _pFechaFinal, Int32 _pLote, string _pEstComp)
        {
            List<clbeReprocesoConciliacion> listado = new List<clbeReprocesoConciliacion>();

            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_ID_IDENTIDAD", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_ID_SERVICIO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_FECPAGO_INI", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_FECPAGO_FIN", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_LOTE", DbType.Int32, ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("PI_ESTADO_COMP", DbType.String, ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("PO_CUR_RESULTADO", DbType.Object, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = _pIdEntidad;
                arrParam[1].Value = _pIdServicio;
                arrParam[2].Value = _pFechaInicial;
                arrParam[3].Value = _pFechaFinal;
                arrParam[4].Value = _pLote;
                arrParam[5].Value = _pEstComp;

                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_REPROC_GENERA_REPORTE";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;
                Int32 i = 0;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        i = i + 1;
                        clbeReprocesoConciliacion r = new clbeReprocesoConciliacion();

                        r.pItemGrilla = i;
                        r.pDescripServicio = Funciones.CheckStr(dr[0]);
                        r.pDescripEntidad = Funciones.CheckStr(dr[1]);
                        r.pIdCliente = Funciones.CheckStr(dr[2]);
                        r.pMonto = Funciones.CheckStr(dr[3]);
                        r.pFechaPag = Funciones.CheckStr(dr[4]);
                        r.pEstComparativo = Funciones.CheckStr(dr[5]);
                        r.pNumeroCtaCte = Funciones.CheckStr(dr[6]);
                        r.pNombreCliente = Funciones.CheckStr(dr[7]);
                        r.pNumeroRecibo = Funciones.CheckStr(dr[8]);
                        r.pMoneda = Funciones.CheckStr(dr[9]);
                        r.pLote = Funciones.CheckInt(dr[10]);
                        r.pDescripProducto = Funciones.CheckStr(dr[11]);  

                        r.pCuentaBSCS = Funciones.CheckStr(dr[12]); // GIANFRANCO 31-01-2013

                        listado.Add(r);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                //log.Error(string.Concat("", " | ", ex.Message.ToString()));
                //result = null;
                throw ex;
            }

            return listado;
        }

        public List<clbeReprocesoConciliacion> ExisteArchivoCargado(string _idServicio, Int32 _idEntidad, string _nomArchivo, Int32 _idOrigen, Int32 _idEstado)
        {
            
            List<clbeReprocesoConciliacion> listado = new List<clbeReprocesoConciliacion>();

            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_SIOPTV_IDSERVICIO", DbType.String, ParameterDirection.Input),                                                     
                                                     new DAABRequest.Parameter("PI_SIOPTN_IDENTIDADES", DbType.Int32 , ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_SIOPTV_NOMBREARCH", DbType.String , ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_SIOPTV_IDORIGEN", DbType.Int32 , ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_SIOPTN_IDESTADO", DbType.Int32 , ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CUR_RESULTADO", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_DESERROR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = _idServicio;
                arrParam[1].Value = _idEntidad;
                arrParam[2].Value = _nomArchivo;
                arrParam[3].Value = _idOrigen;
                arrParam[4].Value = _idEstado;


                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();
                //obRequest.Command = "PKG_SIOP_REPROC_CONCILIACION" + "." + "SIOPSI_REPROC_GENERA_REPORTE";
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_EXISTEARCHIVOCARGADO";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeReprocesoConciliacion r = new clbeReprocesoConciliacion();
                        r.pNombreArchivo = Funciones.CheckStr(dr[0]);
                        listado.Add(r);
                    }
                    dr.Close();
                }
                //obRequest.Parameters.AddRange(arrParam);
                //obRequest.CommandType = CommandType.StoredProcedure;

                //using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                //{
                //    while (dr.Read())
                //    {
                //        clbeReprocesoConciliacion r = new clbeReprocesoConciliacion();
                //        r.pNombreArchivo  = Funciones.CheckStr(dr[0]);
                //        listado.Add(r);
                //    }
                //    dr.Close();
                //}
            }
            catch (Exception ex)
            {
                //log.Error(string.Concat("", " | ", ex.Message.ToString()));
                //result = null;
                throw ex;
            }

            return listado;
        }


        public void EliminarArchivoCargado(string _idServicio, Int32 _idEntidad, string _nomArchivo, Int32 _idOrigen, Int32 _idEstado, string _user)
        {
            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_SIOPTV_IDSERVICIO", DbType.String, ParameterDirection.Input),                                                     
                                                     new DAABRequest.Parameter("PI_SIOPTN_IDENTIDADES", DbType.Int32 , ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_SIOPTV_NOMBREARCH", DbType.String , ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_SIOPTV_IDORIGEN", DbType.Int32 , ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_SIOPTN_IDESTADO", DbType.Int32 , ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_SIOPTV_USUARIO", DbType.String , ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_DESERROR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = _idServicio;
                arrParam[1].Value = _idEntidad;
                arrParam[2].Value = _nomArchivo;
                arrParam[3].Value = _idOrigen;
                arrParam[4].Value = _idEstado;
                arrParam[5].Value = _user;

                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPROC_CONCILIACION + "." + "SIOPSI_ELIM_ARCH_CARGADO";
                //obRequest.Command = "PKG_SIOP_REPROC_CONCILIACION" + ".SIOPSI_ELIM_ARCH_PENDIENTE";                

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                try
                {
                    obRequest.Factory.ExecuteNonQuery(ref obRequest);
                }
                catch (Exception ex)
                {
                    //log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ProcesoCargaTablaBSCS() Error: ", ex)));
                    throw ex;
                }
                finally
                {
                    IDataParameter parSalida1, parSalida2;
                    parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                    parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                    obRequest.Factory.Dispose();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        
#region "OAC"

        public List<clbeReprocesoConciliacion> ConsultarArchivosConciliacionOAC(string _fechaIni, string _fechaFin, string _entidad, string _estado)
        {
            List<clbeReprocesoConciliacion> listado = new List<clbeReprocesoConciliacion>();
            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_FECHINICIO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_FECHFINAL", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDENTIDAD", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_ESTADO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PO_CUR_RESULTADO", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = _fechaIni;
                arrParam[1].Value = _fechaFin;
                arrParam[2].Value = _entidad;
                arrParam[3].Value = _estado;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_ARCHIVOCARGA";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;
                Int32 i = 0;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        i = i + 1;
                        clbeReprocesoConciliacion r = new clbeReprocesoConciliacion();

                        r.pItemGrilla = i;
                        r.pIdArchivoCarga = Funciones.CheckInt(dr[0]);
                        r.pLote = Funciones.CheckInt(dr[1]);
                        r.pNombreArchivo = Funciones.CheckStr(dr[2]);
                        r.pIdEntidad = Funciones.CheckInt(dr[3]);
                        r.pDescripEntidad = Funciones.CheckStr(dr[4]);
                        r.pFechaCargaArchivo = Funciones.CheckStr(dr[5]);
                        r.pIdEstadoArchivo = Funciones.CheckInt(dr[6]);
                        r.pDescripEstadoArchivo = Funciones.CheckStr(dr[7]);
                        r.pDetalleError = Funciones.CheckStr(dr[8]);
                        r.pDescripTipoProceso = Funciones.CheckStr(dr[9]);
                        r.pIdReproceso = Funciones.CheckInt(dr[10]);

                        listado.Add(r);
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

        public List<clbeReprocesoConciliacion> ExisteArchivoCargadoOAC(Int32 _idEntidad, string _nomArchivo, Int32 _idEstado)
        {
            List<clbeReprocesoConciliacion> listado = new List<clbeReprocesoConciliacion>();
            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_IDENTIDAD", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_NOMBREARCH", DbType.String , ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDESTADO", DbType.Int32 , ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CUR_RESULTADO", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };

                arrParam[0].Value = _idEntidad;
                arrParam[1].Value = _nomArchivo;
                arrParam[2].Value = _idEstado;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_EXISTEARCH_CARGA";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeReprocesoConciliacion r = new clbeReprocesoConciliacion();
                        r.pIdArchivoCarga = Funciones.CheckInt(dr[0]);
                        r.pNombreArchivo = Funciones.CheckStr(dr[1]);
                        r.pIdEstadoArchivo = Funciones.CheckInt(dr[2]);
                        r.pCodTipoProceso = Funciones.CheckInt(dr[3]);
                        r.pObservacion = Funciones.CheckStr(dr[4]);
                        listado.Add(r);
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

        public Int32 RegistroArchivoCargadoOAC(clbeReprocesoConciliacion r)
        {
            DAABRequest.Parameter[] arrParam = {
												new DAABRequest.Parameter("PI_LOTE", DbType.Int32, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_IDARCHIVO", DbType.Int32, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_IDENTIDAD", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_NOMBRE", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_CODTIPOPROCESO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_OBSERVACION", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),                                               
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOST", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PO_CODARCHIVO", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };

            arrParam[0].Value = r.pLote;
            arrParam[1].Value = r.pIdArchivo;
            arrParam[2].Value = r.pIdEntidad;
            arrParam[3].Value = r.pNombreArchivo;
            arrParam[4].Value = r.pCodTipoProceso;
            arrParam[5].Value = r.pObservacion;
            arrParam[6].Value = r.pIdEstadoArchivo;
            arrParam[7].Value = r.pUsuarioCreacion;
            arrParam[8].Value = r.pIpCliente;
            arrParam[9].Value = r.pIpHost;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSI_ARCHIVOCARGA";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;
            int codArchivo;


            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                IDataParameter parSalida1, parSalida2 , parSalida3;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                parSalida3 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 3];
                obRequest.Factory.Dispose();
                codArchivo = Funciones.CheckInt(parSalida3.Value);
            }

            return codArchivo;
        }

        public void EliminarArchivoCargadoOAC(Int32 _idCargaArchivo)
        {
            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_IDARCHIVO", DbType.Int32, ParameterDirection.Input),                                                     

                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };

                arrParam[0].Value = _idCargaArchivo;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSD_ARCHIVOCARGA";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                try
                {
                    obRequest.Factory.ExecuteNonQuery(ref obRequest);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    IDataParameter parSalida1, parSalida2;
                    parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                    parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                    obRequest.Factory.Dispose();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public Int32 ValidaArchivo( string _nomArchivo,string _idEntidad,string _tipoProceso)
        {

            DAABRequest.Parameter[] arrParam = {
												new DAABRequest.Parameter("PI_NOMBREARCH", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_IDENTIDAD", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_TIPOPROCESO", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("PO_RESULTADO", DbType.String, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };

            arrParam[0].Value = _nomArchivo;
            arrParam[1].Value = _idEntidad;
            arrParam[2].Value = _tipoProceso;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_VALIDA_CARGAARCH";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;
            Int32 resultado = 0;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                IDataParameter parSalida1, parSalida2,parSalida3;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                parSalida3 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 3];
                resultado = Funciones.CheckInt(parSalida3.Value);
                obRequest.Factory.Dispose();
            }

            return resultado;
        }


        public Int32 RegistraReproceso(clbeReprocesoConciliacion r)
        {
            DAABRequest.Parameter[] arrParam = {
												new DAABRequest.Parameter("PI_IDARCHIVOCARGA", DbType.Int32, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_IDENTIDAD", DbType.Int32, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_FECHACONCILIA", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IPREGISTRO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOST", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PO_CODREPROCESO", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };

            arrParam[0].Value = r.pIdArchivoCarga;
            arrParam[1].Value = r.pIdEntidad;
            arrParam[2].Value = r.pFechaConciliacion;
            arrParam[3].Value = r.pIdEstado;
            arrParam[4].Value = r.pIpCliente;
            arrParam[5].Value = r.pIpHost;
            arrParam[6].Value = r.pUsuarioCreacion;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSI_REPROCESO";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;
            int codArchivo;


            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                IDataParameter parSalida1, parSalida2, parSalida3;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                parSalida3 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 3];
                codArchivo = Funciones.CheckInt(parSalida3.Value);
                obRequest.Factory.Dispose();
            }

            return codArchivo;
        }

        public void RegistraReprocesoTipoPago(clbeReprocesoConciliacion r)
        {
            DAABRequest.Parameter[] arrParam = {
												new DAABRequest.Parameter("PI_IDREPROCESO", DbType.Int32, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_IDTIPOPAGO", DbType.Int32, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_IP_REGISTRO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOST", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PO_CODREPROCESO", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };

            arrParam[0].Value = r.pIdReproceso;
            arrParam[1].Value = r.pIdTipoPago;
            arrParam[2].Value = r.pIpCliente;
            arrParam[3].Value = r.pIpHost;
            arrParam[4].Value = r.pUsuarioCreacion;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSI_REPROCESOTIPOPAGO";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;
            
            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();
            }

        }


        public List<clbeReprocesoConciliacion> ConsultarTiposPagPorReproceso(clbeReprocesoConciliacion r)
        {
            List<clbeReprocesoConciliacion> listado = new List<clbeReprocesoConciliacion>();
            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_IDENTIDAD", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_FECHA", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PO_CUR_RESULTADO", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = r.pIdEntidad;
                arrParam[1].Value = r.pFechaConciliacion;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_LISTA_TIPXREPROC";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeReprocesoConciliacion re = new clbeReprocesoConciliacion();

                        re.pItemGrilla = Funciones.CheckInt(dr[0]);
                        re.pIdTipoPago = Funciones.CheckInt(dr[1]);
                        re.pDescripTipoPago = Funciones.CheckStr(dr[2]);

                        listado.Add(re);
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

        public Int32 generarCodReproceso()
        {
            DAABRequest.Parameter[] arrParam = {
                                                new DAABRequest.Parameter("PO_COD", DbType.Int32, ParameterDirection.Output)
				                               };

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_CODREPROCESO";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;
            int pCodReproceso;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                IDataParameter parSalida1;
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                pCodReproceso = Funciones.CheckInt(parSalida1.Value);
                obRequest.Factory.Dispose();
            }

            return pCodReproceso;
        }

#endregion

    }
}
