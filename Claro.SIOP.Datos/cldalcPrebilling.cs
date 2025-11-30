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
using Claro.SIOP.Configuracion;
using log4net;

namespace Claro.SIOP.Datos
{
    public class cldalcPrebilling
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcPrebilling));

        public List<clbePrebilling> ListaCiclo(clbePrebilling rpt)
        {
            List<clbePrebilling> result = null;
            if (rpt == null)
                return result;

            result = new List<clbePrebilling>();
            try
            {
                DAABRequest.Parameter[] arrParam = {                                                   
												    new DAABRequest.Parameter("c_ref_cusor" ,DbType.Object,ParameterDirection.Output)
						 						   };

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_CONSULTAS + ".sp_getall_ciclos";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _ciclo = dr.GetOrdinal("CICLO");

                    while (dr.Read())
                    {
                        clbePrebilling ent = new clbePrebilling();

                        if (!(dr.IsDBNull(_ciclo)))
                            ent.CICLO = dr.GetString(_ciclo);

                        result.Add(ent);
                    }

                    if (dr != null) dr.Close();
                }
                
            }
            catch (Exception ex)
            {
                result = null;
                throw ex;
            }

            return result;
        }

       public List<clbePrebilling> ListaServicios(clbePrebilling rpt)
        {
            List<clbePrebilling> result = null;
            if (rpt == null)
                return result;

            result = new List<clbePrebilling>();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("ponCodError" ,DbType.Double  ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("povDesError" ,DbType.String ,ParameterDirection.Output),
												    new DAABRequest.Parameter("p_Cursor" ,DbType.Object,ParameterDirection.Output)
												   };
                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_CONSULTAS_PREBILLING + ".SP_Sercicios_Muestra";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    dynamic _ponCodError = obRequest.Parameters[0];
                    dynamic _povDesError = obRequest.Parameters[1];
                    int _sncode = dr.GetOrdinal("sncode");
                    int _des = dr.GetOrdinal("des");
                    
                    while (dr.Read())
                    {

                        clbePrebilling item = new clbePrebilling();

                        item.CODERR = _ponCodError.Value;
                        item.MSGERR = _povDesError.Value;

                        if (!(dr.IsDBNull(_sncode)))
                        item.CODIGO = Convert.ToString(dr.GetFloat(_sncode));

                        if (!(dr.IsDBNull(_des)))
                            item.DESCRIPCION = dr.GetString(_des);

                        result.Add(item);
                    }

                    if (dr != null) dr.Close();
                }
                
            }
            catch (Exception ex)
            {
                result = null;
                throw ex;
            }

            return result;
        }

       public List<clbePrebilling> ListaOcc(clbePrebilling rpt)
       {
           List<clbePrebilling> result = null;
           if (rpt == null)
               return result;

           result = new List<clbePrebilling>();
           try
           {
               DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("ponCodError" ,DbType.Double  ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("povDesError" ,DbType.String ,ParameterDirection.Output),
												    new DAABRequest.Parameter("p_Cursor" ,DbType.Object,ParameterDirection.Output)
												   };
               cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
               DAABRequest obRequest = obj.CreaRequest();
               obRequest.CommandType = CommandType.StoredProcedure;
               obRequest.Command = cldalcBSCS.PKG_BSCS_CONSULTAS_PREBILLING + ".SP_Occs_Muestra";
               obRequest.Parameters.AddRange(arrParam);

               using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
               {

                   dynamic _ponCodError = obRequest.Parameters[0];
                   dynamic _povDesError = obRequest.Parameters[1];
                   int _sncode = dr.GetOrdinal("sncode");
                   int _des = dr.GetOrdinal("des");

                   while (dr.Read())
                   {

                       clbePrebilling item = new clbePrebilling();

                       item.CODERR = _ponCodError.Value;
                       item.MSGERR = _povDesError.Value;

                       if (!(dr.IsDBNull(_sncode)))
                           item.CODIGO = Convert.ToString(dr.GetFloat(_sncode));

                       if (!(dr.IsDBNull(_des)))
                           item.DESCRIPCION = dr.GetString(_des);

                       result.Add(item);
                   }

                   if (dr != null) dr.Close();
               }

           }
           catch (Exception ex)
           {
               result = null;
               throw ex;
           }

           return result;
       }

       public List<clbePrebilling> ListaPlanes(clbePrebilling rpt)
       {
           List<clbePrebilling> result = null;
           if (rpt == null)
               return result;

           result = new List<clbePrebilling>();
           try
           {
               DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("ponCodError" ,DbType.Double  ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("povDesError" ,DbType.String ,ParameterDirection.Output),
												    new DAABRequest.Parameter("p_Cursor" ,DbType.Object,ParameterDirection.Output)
												   };
               cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
               DAABRequest obRequest = obj.CreaRequest();
               obRequest.CommandType = CommandType.StoredProcedure;
               obRequest.Command = cldalcBSCS.PKG_BSCS_CONSULTAS_PREBILLING + ".SP_Planes_Muestra";
               obRequest.Parameters.AddRange(arrParam);

               using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
               {

                   dynamic _ponCodError = obRequest.Parameters[0];
                   dynamic _povDesError = obRequest.Parameters[1];
                   int _tmcode = dr.GetOrdinal("tmcode");
                   int _des = dr.GetOrdinal("des");

                   while (dr.Read())
                   {

                       clbePrebilling item = new clbePrebilling();

                       item.CODERR = _ponCodError.Value;
                       item.MSGERR = _povDesError.Value;

                       if (!(dr.IsDBNull(_tmcode)))
                           item.CODIGO = Convert.ToString(dr.GetFloat(_tmcode));

                       if (!(dr.IsDBNull(_des)))
                           item.DESCRIPCION = dr.GetString(_des);

                       result.Add(item);
                   }

                   if (dr != null) dr.Close();
               }

           }
           catch (Exception ex)
           {
               result = null;
               throw ex;
           }

           return result;
       }

       public List<clbePrebilling> ListaCampanas15(clbePrebilling rpt)
       {
           List<clbePrebilling> result = null;
           if (rpt == null)
               return result;

           result = new List<clbePrebilling>();
           try
           {
               DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("ponCodError" ,DbType.Double  ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("povDesError" ,DbType.String ,ParameterDirection.Output),
												    new DAABRequest.Parameter("p_Cursor" ,DbType.Object,ParameterDirection.Output)
												   };
               cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
               DAABRequest obRequest = obj.CreaRequest();
               obRequest.CommandType = CommandType.StoredProcedure;
               obRequest.Command = cldalcBSCS.PKG_BSCS_CONSULTAS_PREBILLING + ".SP_Campaña15_Muestra";
               obRequest.Parameters.AddRange(arrParam);

               using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
               {

                   dynamic _ponCodError = obRequest.Parameters[0];
                   dynamic _povDesError = obRequest.Parameters[1];
                   int _seq_nr = dr.GetOrdinal("seq_nr");
                   int _combo_value = dr.GetOrdinal("combo_value");

                   while (dr.Read())
                   {

                       clbePrebilling item = new clbePrebilling();

                       item.CODERR = _ponCodError.Value;
                       item.MSGERR = _povDesError.Value;

                       if (!(dr.IsDBNull(_seq_nr)))
                           item.CODIGO = Convert.ToString(dr.GetFloat(_seq_nr));

                       if (!(dr.IsDBNull(_combo_value)))
                           item.DESCRIPCION = dr.GetString(_combo_value);

                       result.Add(item);
                   }

                   if (dr != null) dr.Close();
               }

           }
           catch (Exception ex)
           {
               result = null;
               throw ex;
           }

           return result;
       }

       public List<clbePrebilling> ListaCampanas09(clbePrebilling rpt)
       {
           List<clbePrebilling> result = null;
           if (rpt == null)
               return result;

           result = new List<clbePrebilling>();
           try
           {
               DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("ponCodError" ,DbType.Double  ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("povDesError" ,DbType.String ,ParameterDirection.Output),
												    new DAABRequest.Parameter("p_Cursor" ,DbType.Object,ParameterDirection.Output)
												   };
               cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
               DAABRequest obRequest = obj.CreaRequest();
               obRequest.CommandType = CommandType.StoredProcedure;
               obRequest.Command = cldalcBSCS.PKG_BSCS_CONSULTAS_PREBILLING + ".SP_Campaña09_Muestra";
               obRequest.Parameters.AddRange(arrParam);

               using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
               {

                   dynamic _ponCodError = obRequest.Parameters[0];
                   dynamic _povDesError = obRequest.Parameters[1];
                   int _seq_nr = dr.GetOrdinal("seq_nr");
                   int _combo_value = dr.GetOrdinal("combo_value");

                   while (dr.Read())
                   {

                       clbePrebilling item = new clbePrebilling();

                       item.CODERR = _ponCodError.Value;
                       item.MSGERR = _povDesError.Value;

                       if (!(dr.IsDBNull(_seq_nr)))
                           item.CODIGO = Convert.ToString(dr.GetFloat(_seq_nr));

                       if (!(dr.IsDBNull(_combo_value)))
                           item.DESCRIPCION = dr.GetString(_combo_value);

                       result.Add(item);
                   }

                   if (dr != null) dr.Close();
               }

           }
           catch (Exception ex)
           {
               result = null;
               throw ex;
           }

           return result;
       }

       public List<clbePrebilling> ListaTickler(clbePrebilling rpt)
       {
           List<clbePrebilling> result = null;
           if (rpt == null)
               return result;

           result = new List<clbePrebilling>();
           try
           {
               DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("ponCodError" ,DbType.Double  ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("povDesError" ,DbType.String ,ParameterDirection.Output),
												    new DAABRequest.Parameter("p_Cursor" ,DbType.Object,ParameterDirection.Output)
												   };
               cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
               DAABRequest obRequest = obj.CreaRequest();
               obRequest.CommandType = CommandType.StoredProcedure;
               obRequest.Command = cldalcBSCS.PKG_BSCS_CONSULTAS_PREBILLING + ".SP_Tickler_Muestra";
               obRequest.Parameters.AddRange(arrParam);

               using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
               {

                   dynamic _ponCodError = obRequest.Parameters[0];
                   dynamic _povDesError = obRequest.Parameters[1];
                   int _VALOR1 = dr.GetOrdinal("VALOR1");

                   while (dr.Read())
                   {

                       clbePrebilling item = new clbePrebilling();

                       item.CODERR = _ponCodError.Value;
                       item.MSGERR = _povDesError.Value;

                       if (!(dr.IsDBNull(_VALOR1)))
                           item.DESCRIPCION = dr.GetString(_VALOR1);

                       result.Add(item);
                   }

                   if (dr != null) dr.Close();
               }

           }
           catch (Exception ex)
           {
              result = null;
              throw ex;
           }

           return result;
       }

       public List<clbePrebilling> ListaMotivo(clbePrebilling rpt)
       {
           List<clbePrebilling> result = null;
           if (rpt == null)
               return result;

           result = new List<clbePrebilling>();
           try
           {
               DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("ponCodError" ,DbType.Double  ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("povDesError" ,DbType.String ,ParameterDirection.Output),
												    new DAABRequest.Parameter("p_Cursor" ,DbType.Object,ParameterDirection.Output)
												   };
               cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
               DAABRequest obRequest = obj.CreaRequest();
               obRequest.CommandType = CommandType.StoredProcedure;
               obRequest.Command = cldalcBSCS.PKG_BSCS_CONSULTAS_PREBILLING + ".SP_MotivosAct_Muestra";
               obRequest.Parameters.AddRange(arrParam);

               using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
               {

                   dynamic _ponCodError = obRequest.Parameters[0];
                   dynamic _povDesError = obRequest.Parameters[1];
                   int _rs_id = dr.GetOrdinal("rs_id");
                   int _rs_desc = dr.GetOrdinal("rs_desc");

                   while (dr.Read())
                   {

                       clbePrebilling item = new clbePrebilling();

                       item.CODERR = _ponCodError.Value;
                       item.MSGERR = _povDesError.Value;

                       if (!(dr.IsDBNull(_rs_id)))
                           item.CODIGO = Convert.ToString(dr.GetFloat(_rs_id));

                       if (!(dr.IsDBNull(_rs_desc)))
                           item.DESCRIPCION = dr.GetString(_rs_desc);

                       result.Add(item);
                   }

                   if (dr != null) dr.Close();
               }

           }
           catch (Exception ex)
           {               
               result = null;
               throw ex;
           }

           return result;
       }      

        public clbePrebilling InsertarDatos(clbePrebilling rpt)
        {
            clbePrebilling result = null;
            if (rpt == null)
                return result;
            result = new clbePrebilling();

            try
            {
                DAABRequest.Parameter[] arrParam = {                                                
                                                    new DAABRequest.Parameter("p_servicios", DbType.String,5000,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_occ", DbType.String,5000,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_planes", DbType.String,5000,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_campanasco", DbType.String,5000,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_campanasbu", DbType.String,5000,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_tickler", DbType.String,5000,ParameterDirection.Input),                                                
                                                    new DAABRequest.Parameter("p_motivo", DbType.String,5000,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_ciclo", DbType.String,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_porcentaje", DbType.String,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_rpta", DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("p_msg", DbType.String,ParameterDirection.Output)
                                                    };

                arrParam[0].Value = rpt.SERVICIOS;
                arrParam[1].Value = rpt.OCC;
                arrParam[2].Value = rpt.PLANES;
                arrParam[3].Value = rpt.CAMPANAS;
                arrParam[4].Value = rpt.CAMPANASBU;
                arrParam[5].Value = rpt.TICKLER;            
                arrParam[6].Value = rpt.MOTIVO;
                arrParam[7].Value = rpt.CICLO;
                arrParam[8].Value = rpt.PORCENTAJE;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_TRANSACCIONES + ".SIOPSI_INSERTAPREBILLING"; //poner nombre sp correcto
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _p_rpta = obRequest.Parameters[9];
                dynamic _p_msg = obRequest.Parameters[10];

                result.MSG  = _p_rpta.Value;

                if (result.MSG == "NO OK")
                {
                    result.MSGERR = _p_msg.value;
                    throw new System.Exception(result.MSGERR.ToString());
                }
                else {
                    log.Info(String.Format(String.Concat("[", rpt.cadenaLog4Net, "] - Generación de Muestra - Prebilling")));
                }

            }

            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", rpt.cadenaLog4Net, "] - Generación de Muestra - Prebilling Error: ", ex.Message.ToString())));
                result = new clbePrebilling();
            }
            return result;
        }

    }
}