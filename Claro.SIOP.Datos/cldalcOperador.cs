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

namespace Claro.SIOP.Datos
{
    public class cldalcOperador
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcOperador));

        public List<clbeCuentaCorriente> consultarOperadorLdi(clbeCliente rpt)
            {
                List<clbeCuentaCorriente> result = null;
                if (rpt == null)
                    return result;

                result = new List<clbeCuentaCorriente>();

                try
                    {
                        DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("p_operador_ldi" ,DbType.Object , ParameterDirection.Output)};

                        cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                        DAABRequest obRequest = obj.CreaRequest();
                        obRequest.CommandType = CommandType.StoredProcedure;
                        obRequest.Command = cldalcBSCS.PKG_BSCS705_CONSULTAS_COBRANZA + ".sp_obtiene_operador_ldi";
                        obRequest.Parameters.AddRange(arrParam);

                        using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                            {

                                int _ID_OLD = dr.GetOrdinal("ID_OLD");
                                int _OPERADOR_LDI = dr.GetOrdinal("OPERADOR_LDI");

                                while (dr.Read())
                                    {
                                        clbeCuentaCorriente ent = new clbeCuentaCorriente();

                                        ent.OperadorLdi = Convert.ToString(dr.GetInt32(_ID_OLD));
                                        ent.nombreOperadorLdi = dr.GetString(_OPERADOR_LDI);
                 
                                        result.Add(ent);
                                    }

                                if (dr != null) dr.Close();
                            }
                    }

                catch (Exception ex)
                {
                    log.Info(String.Format(String.Concat("[", rpt.cadenaLog4Net, "] - Operador Local Error: ", ex.Message)));
                    result = null;
                }

                return result;
            }

        public List<clbeCuentaCorriente> consultarOperadorLocal(clbeCliente rpt)
            {
                List<clbeCuentaCorriente> result = null;

                result = new List<clbeCuentaCorriente>();

                try
                    {
                        DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("p_cur_salida" ,DbType.Object , ParameterDirection.Output)};

                        cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                        DAABRequest obRequest = obj.CreaRequest();
                        obRequest.CommandType = CommandType.StoredProcedure;
                        obRequest.Command = cldalcSIOP.PKG_COBOPE_CONSULTA + ".SP_LISTA_OPERADORES_LOCALES";
                        obRequest.Parameters.AddRange(arrParam);

                        using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                            {

                                int _NAME = dr.GetOrdinal("NAME");
                                int _CARRIER_CODE = dr.GetOrdinal("operator_id");
                    
                                while (dr.Read())
                                    {
                                        clbeCuentaCorriente entidad = new clbeCuentaCorriente();

                                        if (!(dr.IsDBNull(_NAME)))
                                            entidad.OperadorLdi = dr.GetValue(_CARRIER_CODE).ToString();

                                        if (!(dr.IsDBNull(_NAME)))
                                            entidad.nombreOperadorLdi = dr.GetValue(_NAME).ToString();

                                        result.Add(entidad);
                                    }

                                if (dr != null) dr.Close();
                            }
                    }
                catch (Exception ex)
                    {
                        log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                        result = null;
                    }

                return result;
            }

        public List<clbeCuentaCorriente> consultarOperadorLocalIdOperador(clbeCliente rpt)
        {
            List<clbeCuentaCorriente> result = null;

            result = new List<clbeCuentaCorriente>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("p_cur_salida", DbType.Object, ParameterDirection.Output) };

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_COBOPE_CONSULTA + ".SP_LISTA_OPERADORES_LOCALES";
                obRequest.Parameters.AddRange(arrParam);
                               
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _NAME = dr.GetOrdinal("NAME");
                    int _OPERATOR_ID = dr.GetOrdinal("OPERATOR_ID");

                    while (dr.Read())
                    {
                        clbeCuentaCorriente entidad = new clbeCuentaCorriente();

                        if (!(dr.IsDBNull(_OPERATOR_ID)))
                            entidad.OperadorLdi = dr.GetValue(_OPERATOR_ID).ToString();

                        if (!(dr.IsDBNull(_NAME)))
                            entidad.nombreOperadorLdi = dr.GetValue(_NAME).ToString();

                        result.Add(entidad);
                    }

                    if (dr != null) dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }
        
        public List<clbeCuentaCorriente> consultarOperadorCobil(clbeCliente rpt)
        {
            List<clbeCuentaCorriente> result = null;

            result = new List<clbeCuentaCorriente>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("p_cur_salida", DbType.Object, ParameterDirection.Output) };

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_COBOPE_CONSULTA + ".SP_LISTA_OPERADORES_LOCALES";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _NAME = dr.GetOrdinal("NAME");
                    int _CARRIER_CODE = dr.GetOrdinal("CARRIER_CODE");

                    while (dr.Read())
                    {
                        clbeCuentaCorriente entidad = new clbeCuentaCorriente();

                        if (!(dr.IsDBNull(_NAME)))
                            entidad.OperadorLdi = dr.GetValue(_CARRIER_CODE).ToString();

                        if (!(dr.IsDBNull(_NAME)))
                            entidad.nombreOperadorLdi = dr.GetValue(_NAME).ToString();

                        result.Add(entidad);
                    }

                    if (dr != null) dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " [Error] :", ex.Message.ToString()));
                result = null;
            }

            return result;
        }

//nhuaringa 21092012 Recarga Virtual

        public List<clbeCliente> consultarEntidadRec(clbeCliente rpt)
        {
            List<clbeCliente> result = null;

            result = new List<clbeCliente>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("CUR_REP", DbType.Object, ParameterDirection.Output) };


                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_RECVIRT + ".SP_CONSULTA_ENTIDADREC";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _CODIGOBANCO_BSCS = dr.GetOrdinal("CODIGOBANCO_BSCS");
                    int _CNENI_IDENTIDADES = dr.GetOrdinal("CNENI_IDENTIDADES");                    
                    int _CNENV_DESCRIPCION = dr.GetOrdinal("CNENV_DESCRIPCION");
                    int _CANTARCHIVOS = dr.GetOrdinal("CANTARCHIVOS");

                    while (dr.Read())
                    {
                        clbeCliente entidad = new clbeCliente();

                        if (!(dr.IsDBNull(_CODIGOBANCO_BSCS)))
                            entidad.CODIGOBANCO_BSCS = dr.GetValue(_CODIGOBANCO_BSCS).ToString();

                        if (!(dr.IsDBNull(_CNENI_IDENTIDADES)))
                            entidad.codigo = dr.GetValue(_CNENI_IDENTIDADES).ToString();

                        if (!(dr.IsDBNull(_CNENV_DESCRIPCION)))
                            entidad.descripcion = dr.GetValue(_CNENV_DESCRIPCION).ToString();

                        if (!(dr.IsDBNull(_CANTARCHIVOS)))
                            entidad.flag = dr.GetValue(_CANTARCHIVOS).ToString();

                        result.Add(entidad);
                    }

                    if (dr != null) dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }

        public List<clbeCliente> PagoxFechaEntidad(clbeCliente rpt)
        {
            List<clbeCliente> result = null;

            result = new List<clbeCliente>();

            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_FECHATRANS" ,DbType.String , ParameterDirection.Input), 
                                                    new DAABRequest.Parameter("P_ENTIDAD" ,DbType.String , ParameterDirection.Input), 
                                                    new DAABRequest.Parameter("P_ACCION" ,DbType.String , ParameterDirection.Input), 
                                                    new DAABRequest.Parameter("CUR_REP" ,DbType.Object , ParameterDirection.Output) };


                arrParam[0].Value = rpt.FecPago;
                arrParam[1].Value = rpt.Banco;
                arrParam[2].Value = rpt.Accion;
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_RECVIRT + ".SP_PAGOXFECHAENTIDAD";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {


                    if (rpt.Accion == "I")
                    {

                        int _RESPUESTA = dr.GetOrdinal("RESPUESTA");
                        
                        while (dr.Read())
                        {
                            clbeCliente entidad = new clbeCliente();

                            if (!(dr.IsDBNull(_RESPUESTA)))
                                entidad.rpta = dr.GetValue(_RESPUESTA).ToString();

                            result.Add(entidad);
                        }

                    }
                    else
                    {

                        int _ADQUIRIENTE = dr.GetOrdinal("ADQUIRIENTE");
                        int _VENDEDOR = dr.GetOrdinal("VENDEDOR");
                        int _COMERCIO = dr.GetOrdinal("COMERCIO");
                        int _CODIGOTRANSACCION = dr.GetOrdinal("CODIGOTRANSACCION");
                        int _STATUS = dr.GetOrdinal("STATUS");
                        int _REVERSAL = dr.GetOrdinal("REVERSAL");
                        int _CODIGORESPUESTA = dr.GetOrdinal("CODIGORESPUESTA");
                        int _FECHATRANSACCION = dr.GetOrdinal("FECHATRANSACCION");
                        int _HORATRANSACCION = dr.GetOrdinal("HORATRANSACCION");
                        int _MONEDA = dr.GetOrdinal("MONEDA");
                        int _MONTO = dr.GetOrdinal("MONTO");
                        int _TELEFONO = dr.GetOrdinal("TELEFONO");
                        int _CANAL = dr.GetOrdinal("CANAL");
                        int _NUMDOC_TELCO = dr.GetOrdinal("NUMDOC_TELCO");
                        int _NUMEROREFERENCIA = dr.GetOrdinal("NUMEROREFERENCIA");
                        int _NUMDOCAUTORIZADO = dr.GetOrdinal("NUMDOCAUTORIZADO");
                        int _NUMDOCAUTANULADO = dr.GetOrdinal("NUMDOCAUTANULADO");
                        int _TRACE = dr.GetOrdinal("TRACE");
                        int _TIEMPOSISTEMA = dr.GetOrdinal("TIEMPOSISTEMA");
                        int _DESCMOTIVOREC = dr.GetOrdinal("DESCMOTIVOREC");
                        
                        while (dr.Read())
                        {
                            clbeCliente entidad = new clbeCliente();

                            if (!(dr.IsDBNull(_ADQUIRIENTE)))
                                entidad.ADQUIRIENTE = dr.GetValue(_ADQUIRIENTE).ToString();

                            if (!(dr.IsDBNull(_VENDEDOR)))
                                entidad.VENDEDOR = dr.GetValue(_VENDEDOR).ToString();

                            if (!(dr.IsDBNull(_COMERCIO)))
                                entidad.COMERCIO = dr.GetValue(_COMERCIO).ToString();

                            if (!(dr.IsDBNull(_CODIGOTRANSACCION)))
                                entidad.CODIGOTRANSACCION = dr.GetValue(_CODIGOTRANSACCION).ToString();

                            if (!(dr.IsDBNull(_STATUS)))
                                entidad.STATUSPPV = dr.GetValue(_STATUS).ToString();

                            if (!(dr.IsDBNull(_REVERSAL)))
                                entidad.REVERSAL = dr.GetValue(_REVERSAL).ToString();

                            if (!(dr.IsDBNull(_CODIGORESPUESTA)))
                                entidad.CODIGORESPUESTA = dr.GetValue(_CODIGORESPUESTA).ToString();

                            if (!(dr.IsDBNull(_FECHATRANSACCION)))
                                entidad.FECHATRANSACCION = dr.GetValue(_FECHATRANSACCION).ToString();

                            if (!(dr.IsDBNull(_HORATRANSACCION)))
                                entidad.HORATRANSACCION = dr.GetValue(_HORATRANSACCION).ToString();

                            if (!(dr.IsDBNull(_MONEDA)))
                                entidad.MONEDAPPV = dr.GetValue(_MONEDA).ToString();

                            if (!(dr.IsDBNull(_MONTO)))
                                entidad.MONTO = dr.GetValue(_MONTO).ToString();

                            if (!(dr.IsDBNull(_TELEFONO)))
                                entidad.telefono = dr.GetValue(_TELEFONO).ToString();

                            if (!(dr.IsDBNull(_CANAL)))
                                entidad.CANAL = dr.GetValue(_CANAL).ToString();

                            if (!(dr.IsDBNull(_NUMDOC_TELCO)))
                                entidad.NUMDOC_TELCO = dr.GetValue(_NUMDOC_TELCO).ToString();

                            if (!(dr.IsDBNull(_NUMEROREFERENCIA)))
                                entidad.NUMEROREFERENCIA = dr.GetValue(_NUMEROREFERENCIA).ToString();

                            if (!(dr.IsDBNull(_NUMDOCAUTORIZADO)))
                                entidad.NUMDOCAUTORIZADO = dr.GetValue(_NUMDOCAUTORIZADO).ToString();

                            if (!(dr.IsDBNull(_NUMDOCAUTANULADO)))
                                entidad.NUMDOCAUTANULADO = dr.GetValue(_NUMDOCAUTANULADO).ToString();

                            if (!(dr.IsDBNull(_TRACE)))
                                entidad.TRACE = dr.GetValue(_TRACE).ToString();

                            if (!(dr.IsDBNull(_TIEMPOSISTEMA)))
                                entidad.TIEMPOSISTEMA = dr.GetValue(_TIEMPOSISTEMA).ToString();

                            if (!(dr.IsDBNull(_DESCMOTIVOREC)))
                                entidad.DESCMOTIVOREC = dr.GetValue(_DESCMOTIVOREC).ToString();
                            
                            result.Add(entidad);
                        }

                    }
                    
                    if (dr != null) dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }

        public List<clbeCliente> SelRutaFTPxEntidad(clbeCliente rpt)
        {
            List<clbeCliente> result = null;

            result = new List<clbeCliente>();

            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_DESENTIDAD" ,DbType.String , ParameterDirection.Input), 
                                                    new DAABRequest.Parameter("CUR_REP" ,DbType.Object , ParameterDirection.Output) };


                arrParam[0].Value = rpt.Banco;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_RECVIRT + ".SP_SELFTPXENTIDAD";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int _CODIGOBANCO_BSCS = dr.GetOrdinal("CODIGOBANCO_BSCS");
                    int _CNENV_DESCRIPCION = dr.GetOrdinal("CNENV_DESCRIPCION");
                    int _CNCAV_NOMBRE = dr.GetOrdinal("CNCAV_NOMBRE");
                    int _CNCAV_RUTA = dr.GetOrdinal("CNCAV_RUTA");
                    int _CNCAI_IDARCHIVO = dr.GetOrdinal("CNCAI_IDARCHIVO");

                        while (dr.Read())
                        {
                            clbeCliente entidad = new clbeCliente();

                            if (!(dr.IsDBNull(_CODIGOBANCO_BSCS)))
                                entidad.CODIGOBANCO_BSCS = dr.GetValue(_CODIGOBANCO_BSCS).ToString();

                            if (!(dr.IsDBNull(_CNENV_DESCRIPCION)))
                                entidad.CNENV_DESCRIPCION = dr.GetValue(_CNENV_DESCRIPCION).ToString();

                            if (!(dr.IsDBNull(_CNCAV_NOMBRE)))
                                entidad.CNCAV_NOMBRE = dr.GetValue(_CNCAV_NOMBRE).ToString();

                            if (!(dr.IsDBNull(_CNCAV_RUTA)))
                                entidad.CNCAV_RUTA = dr.GetValue(_CNCAV_RUTA).ToString();

                            if (!(dr.IsDBNull(_CNCAI_IDARCHIVO)))
                                entidad.CNCAI_IDARCHIVO = dr.GetValue(_CNCAI_IDARCHIVO).ToString();

                            result.Add(entidad);
                        }

                    

                    if (dr != null) dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }

        public List<clbeCliente> ReporteTotalxMes(clbeCliente rpt)
        {
            List<clbeCliente> result = null;

            result = new List<clbeCliente>();

            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_FECINICIO" ,DbType.String , ParameterDirection.Input), 
                                                    new DAABRequest.Parameter("P_FECFINAL" ,DbType.String , ParameterDirection.Input), 
                                                    new DAABRequest.Parameter("CUR_REP" ,DbType.Object , ParameterDirection.Output) };


                arrParam[0].Value = rpt.fecinicio;
                arrParam[1].Value = rpt.fecfinal;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_RECVIRT + ".SP_SELRECARGAPAGOXDIA";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int _CODIGOBANCO_BSCS = dr.GetOrdinal("CODIGOBANCO_BSCS");
                    int _CNENV_DESCRIPCION = dr.GetOrdinal("CNENV_DESCRIPCION");
                    int _TOTALOPERAC = dr.GetOrdinal("TOTALOPERAC");
                    int _MONTOTOTAL = dr.GetOrdinal("MONTOTOTAL");

                    while (dr.Read())
                    {
                        clbeCliente entidad = new clbeCliente();

                        if (!(dr.IsDBNull(_CODIGOBANCO_BSCS)))
                            entidad.CODIGOBANCO_BSCS = dr.GetValue(_CODIGOBANCO_BSCS).ToString();

                        if (!(dr.IsDBNull(_CNENV_DESCRIPCION)))
                            entidad.CNENV_DESCRIPCION = dr.GetValue(_CNENV_DESCRIPCION).ToString();

                        if (!(dr.IsDBNull(_TOTALOPERAC)))
                            entidad.TOTALOPERAC = dr.GetValue(_TOTALOPERAC).ToString();

                        if (!(dr.IsDBNull(_MONTOTOTAL)))
                            entidad.MONTOTOTALPPV = dr.GetValue(_MONTOTOTAL).ToString();

                        result.Add(entidad);
                    }



                    if (dr != null) dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }

        public List<clbeCliente> ConsultaComparacion(clbeCliente rpt)
        {
            List<clbeCliente> result = null;


            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_PAGOINI" ,DbType.String , ParameterDirection.Input), 
                                                    new DAABRequest.Parameter("P_PAGOFIN" ,DbType.String , ParameterDirection.Input), 
                                                    new DAABRequest.Parameter("P_ENTIDAD" ,DbType.String , ParameterDirection.Input), 
                                                    new DAABRequest.Parameter("P_TIPOBUSQ" ,DbType.String , ParameterDirection.Input), 
                                                    new DAABRequest.Parameter("CUR_REP" ,DbType.Object , ParameterDirection.Output) };


                arrParam[0].Value = rpt.fecinicio;
                arrParam[1].Value = rpt.fecfinal;
                arrParam[2].Value = rpt.Banco;
                arrParam[3].Value = rpt.TipoAccion;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_RECVIRT + ".SP_CONSULTA_COMPARACION";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int _erfijv_idcliente = dr.GetOrdinal("erfijv_idcliente"); //telefono
                    int _erfijf_monto = dr.GetOrdinal("erfijf_monto"); //importe
                    int _erfijd_fecpago = dr.GetOrdinal("erfijd_fecpago"); //fecha pago
                    int _erfijv_estcomparativo = dr.GetOrdinal("erfijv_estcomparativo"); //Estado
                    int _ERFIJV_NROREC = dr.GetOrdinal("ERFIJV_NROREC"); //nro. autoriza.  nhuaringa cambio
                    int _ERFIJV_NROTRAN = dr.GetOrdinal("ERFIJV_NROTRAN"); //NRO TRAN
                    //PGF=> 15/02/2013 - Agregar dos columnas nuevas
                    int _ERFIJV_TRACE = dr.GetOrdinal("ERFIJV_TRACE"); //trace
                    int _ERFIJV_CANAL = dr.GetOrdinal("ERFIJV_CANAL"); //canal

                    //Se Agrego la Columna para el Tipo de Producto IDEA:10249 Josè Palomino Lèvano
                    int _ERFIJV_PRODUCTO = dr.GetOrdinal("ERFIJV_PRODUCTO"); //Producto

                    result = new List<clbeCliente>();

                    while (dr.Read())
                    {
                        clbeCliente entidad = new clbeCliente();

                        if (!(dr.IsDBNull(_erfijv_idcliente)))
                            entidad.telefono = dr.GetValue(_erfijv_idcliente).ToString();

                        if (!(dr.IsDBNull(_erfijf_monto)))
                            entidad.MONTOTOTALPPV = dr.GetValue(_erfijf_monto).ToString();
                        //nhuaringa cambio
                        if ((rpt.Banco == "2") || (rpt.Banco == "3")) //bcp, scotia
                        {
                            if (!(dr.IsDBNull(_erfijd_fecpago)))
                                entidad.FECHATRANSACCION = dr.GetValue(_erfijd_fecpago).ToString();
                        }
                        else
                        {
                        if (!(dr.IsDBNull(_erfijd_fecpago)))
                            entidad.FECHATRANSACCION = dr.GetValue(_erfijd_fecpago).ToString().Substring(0, 10);

                        }



                        
                        if (!(dr.IsDBNull(_erfijv_estcomparativo)))
                            entidad.estado = dr.GetValue(_erfijv_estcomparativo).ToString();

                        //nhuaringa cambio
                        if (!(dr.IsDBNull(_ERFIJV_NROREC)))
                            entidad.NUMDOCAUTORIZADO = dr.GetValue(_ERFIJV_NROREC).ToString();

                        if (!(dr.IsDBNull(_ERFIJV_NROTRAN)))
                            entidad.TRACE = dr.GetValue(_ERFIJV_NROTRAN).ToString(); //PGF => Nro Transaccion

                        //PFG =>  15/02/2013 - Nuevas columnas TRACE y CANAL
                        if (!(dr.IsDBNull(_ERFIJV_TRACE)))
                            entidad.TRACE = dr.GetValue(_ERFIJV_TRACE).ToString();

                        if (!(dr.IsDBNull(_ERFIJV_CANAL)))
                            entidad.CANAL = dr.GetValue(_ERFIJV_CANAL).ToString();

                        if (!(dr.IsDBNull(_ERFIJV_PRODUCTO)))
                        {
                            entidad.PRODUCTO = dr.GetValue(_ERFIJV_PRODUCTO).ToString();
                        }

                        result.Add(entidad);
                    }

                    if (dr != null) dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }

//nhuaringa acc cobranza
        public List<clbeCliente> consultarTipoAccion(clbeCliente rpt)
        {
            List<clbeCliente> result = null;

            result = new List<clbeCliente>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("P_FLAG" ,DbType.String , ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("P_COD_PARAMETRO_DET" ,DbType.String , ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("P_VALOR" ,DbType.String , ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object , ParameterDirection.Output)};

                arrParam[0].Value = rpt.flag;
                arrParam[1].Value = rpt.TipoAccionId;
                arrParam[2].Value = rpt.ValorAccion;
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_COBOPE_CONSULTA + ".SP_CONSULTA_ACCCOBRANZA";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _COD_PARAMETRO_DET = dr.GetOrdinal("COD_PARAMETRO_DET");
                    int _DES_PARAMETRO_DET = dr.GetOrdinal("DES_PARAMETRO_DET");
                    int _COM_PARAMETRO_DET = dr.GetOrdinal("COM_PARAMETRO_DET");

                    while (dr.Read())
                    {
                        clbeCliente entidad = new clbeCliente();

                        if (!(dr.IsDBNull(_COD_PARAMETRO_DET)))
                            entidad.TipoAccionId = dr.GetValue(_COD_PARAMETRO_DET).ToString();

                        if (!(dr.IsDBNull(_DES_PARAMETRO_DET)))
                            entidad.TipoAccion = dr.GetValue(_DES_PARAMETRO_DET).ToString();

                        if (!(dr.IsDBNull(_COM_PARAMETRO_DET)))
                            entidad.FormatoArchivo = dr.GetValue(_COM_PARAMETRO_DET).ToString();

                        result.Add(entidad);
                    }

                    if (dr != null) dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }

        public List<clbeCliente> ObtenerRutaFTP(clbeCliente rpt)
        {
            List<clbeCliente> result = null;

            result = new List<clbeCliente>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("P_COD_PARAMETRO_DET" ,DbType.String , ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object , ParameterDirection.Output)};

                arrParam[0].Value = rpt.TipoAccionId;
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_COBOPE_CONSULTA + ".SP_CONSULTA_FTPRUTA";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _COD_PARAMETRO_DET = dr.GetOrdinal("COD_PARAMETRO_DET");
                    int _DES_PARAMETRO_DET = dr.GetOrdinal("DES_PARAMETRO_DET");
                    int _COM_PARAMETRO_DET = dr.GetOrdinal("COM_PARAMETRO_DET");

                    while (dr.Read())
                    {
                        clbeCliente entidad = new clbeCliente();

                        if (!(dr.IsDBNull(_COD_PARAMETRO_DET)))
                            entidad.TipoAccionId = dr.GetValue(_COD_PARAMETRO_DET).ToString();

                        if (!(dr.IsDBNull(_DES_PARAMETRO_DET)))
                            entidad.TipoAccion = dr.GetValue(_DES_PARAMETRO_DET).ToString();

                        if (!(dr.IsDBNull(_COM_PARAMETRO_DET)))
                            entidad.rutaFTP = dr.GetValue(_COM_PARAMETRO_DET).ToString();

                        result.Add(entidad);
                    }

                    if (dr != null) dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }

        //aotane 07.03.2013 Direccion de Facturacion
        public List<clbeCliente> consultarTipoArchivo(clbeCliente rpt)
        {
            List<clbeCliente> result = null;

            result = new List<clbeCliente>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object , ParameterDirection.Output)};

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_COBOPE_CONSULTA + ".SP_CONSULTA_LOCUCION";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _COD_PARAMETRO_DET = dr.GetOrdinal("COD_PARAMETRO_DET");
                    int _DES_PARAMETRO_DET = dr.GetOrdinal("DES_PARAMETRO_DET");

                    while (dr.Read())
                    {
                        clbeCliente entidad = new clbeCliente();

                        if (!(dr.IsDBNull(_COD_PARAMETRO_DET)))
                            entidad.TipoAccionId = dr.GetValue(_COD_PARAMETRO_DET).ToString();

                        if (!(dr.IsDBNull(_DES_PARAMETRO_DET)))
                            entidad.TipoAccion = dr.GetValue(_DES_PARAMETRO_DET).ToString();

                        result.Add(entidad);
                    }

                    if (dr != null) dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }

    }
}
