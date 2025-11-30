using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.DAAB;
using Claro.SIOP.Common;
using System.Data;
using System.Collections;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using log4net;

namespace Claro.SIOP.Datos
{
    public class clDataAccess
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(clDataAccess));


        #region "public"

        private static string verificarCadenaConexion(string pc_cadConexion)
        {
            char[] delimit = new char[] { ';' };
            string newcad = pc_cadConexion.Trim();
            int Posicion;
            pc_cadConexion = string.Empty;
            foreach (string substr in newcad.Split(delimit))
            {
                Posicion = 0;
                Posicion = substr.IndexOf("Pooling");
                if (Posicion == -1 && !(string.IsNullOrEmpty(substr)))
                {
                    pc_cadConexion = string.Concat(pc_cadConexion, substr, ";");
                }
            }
            pc_cadConexion = pc_cadConexion.Trim();
            return pc_cadConexion;
        }

        public clbeCliente ingresoPagosLdi(clbeCliente rpt)
        {
            clbeCliente result = null;
            if (rpt == null)
                return result;

                result = new clbeCliente();


                cldalcCOBILDatos obj = new cldalcCOBILDatos(cldalcCOBIL.BD_BDCOBIL);
                DAABRequest obRequest = obj.CreaRequestAccess();

                OracleConnection con = new OracleConnection();
                con.ConnectionString = verificarCadenaConexion(obRequest.ConnectionString);
                con.Open();

                OracleCommand cmd = new OracleCommand();

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = cldalcCOBIL.BM_INTERFACE_PKG + ".SP_REGISTER_PAYMENT_19XX";

                cmd.Connection = con;

                //---------------

                OracleParameter P_CUSTOMER_ID = new OracleParameter();
                P_CUSTOMER_ID.OracleDbType = OracleDbType.Int32;
                P_CUSTOMER_ID.CollectionType = OracleCollectionType.None;
                P_CUSTOMER_ID.Value = rpt.codigo;
                P_CUSTOMER_ID.Size = 10;
                P_CUSTOMER_ID.Direction = ParameterDirection.Input;
                P_CUSTOMER_ID.ParameterName = "P_CUSTOMER_ID";
                cmd.Parameters.Add(P_CUSTOMER_ID);

                //---------------

                OracleParameter P_CLARO_BILL_ID = new OracleParameter();
                P_CLARO_BILL_ID.OracleDbType = OracleDbType.Varchar2;
                P_CLARO_BILL_ID.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
                P_CLARO_BILL_ID.Value = new string[1] { rpt.nroFacturaClaro };
                P_CLARO_BILL_ID.Size = 1;
                P_CLARO_BILL_ID.ArrayBindSize = new int[1] { 40 };
                P_CLARO_BILL_ID.Direction = ParameterDirection.Input;
                P_CLARO_BILL_ID.ParameterName = "P_CLARO_BILL_ID";
                cmd.Parameters.Add(P_CLARO_BILL_ID);

                //---------------

                OracleParameter P_LEDGER_ACCOUNT = new OracleParameter();
                P_LEDGER_ACCOUNT.OracleDbType = OracleDbType.Varchar2;
                P_LEDGER_ACCOUNT.CollectionType = OracleCollectionType.None;
                P_LEDGER_ACCOUNT.Value = rpt.cuentaContable;
                P_LEDGER_ACCOUNT.Size = 20;
                P_LEDGER_ACCOUNT.Direction = ParameterDirection.Input;
                P_LEDGER_ACCOUNT.ParameterName = "P_LEDGER_ACCOUNT";
                cmd.Parameters.Add(P_LEDGER_ACCOUNT);

                ////---------------

                OracleParameter P_TS_ID = new OracleParameter();
                P_TS_ID.OracleDbType = OracleDbType.Varchar2;
                P_TS_ID.CollectionType = OracleCollectionType.None;
                P_TS_ID.Value = rpt.idTransaccion;
                P_TS_ID.Size = 20;
                P_TS_ID.Direction = ParameterDirection.Input;
                P_TS_ID.ParameterName = "P_TS_ID";
                cmd.Parameters.Add(P_TS_ID);
                ////---------------

                OracleParameter P_BANK = new OracleParameter();
                P_BANK.OracleDbType = OracleDbType.Varchar2;
                P_BANK.CollectionType = OracleCollectionType.None;
                P_BANK.Value = rpt.nombreBanco;
                P_BANK.Size = 20;
                P_BANK.Direction = ParameterDirection.Input;
                P_BANK.ParameterName = "P_BANK";
                cmd.Parameters.Add(P_BANK);
                ////---------------

                OracleParameter P_USER = new OracleParameter();
                P_USER.OracleDbType = OracleDbType.Varchar2;
                P_USER.CollectionType = OracleCollectionType.None;
                P_USER.Value = rpt.usuario;
                P_USER.Size = 20;
                P_USER.Direction = ParameterDirection.Input;
                P_USER.ParameterName = "P_USER";
                cmd.Parameters.Add(P_USER);
                //---------------

                OracleParameter P_PAYMENT_DATE = new OracleParameter();
                P_PAYMENT_DATE.OracleDbType = OracleDbType.Date;
                P_PAYMENT_DATE.CollectionType = OracleCollectionType.None;
                P_PAYMENT_DATE.Value = Convert.ToDateTime(rpt.fechaPago);
                P_PAYMENT_DATE.Size = 20;
                P_PAYMENT_DATE.Direction = ParameterDirection.Input;
                P_PAYMENT_DATE.ParameterName = "P_PAYMENT_DATE";
                cmd.Parameters.Add(P_PAYMENT_DATE);

                //-----------------

                OracleParameter P_VALUE = new OracleParameter();
                P_VALUE.OracleDbType = OracleDbType.Double;
                P_VALUE.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
                P_VALUE.Value = new double[1] { Convert.ToDouble(rpt.importePago) };
                P_VALUE.Size = 1;
                P_VALUE.Direction = ParameterDirection.Input;
                P_VALUE.ParameterName = "P_VALUE";
                cmd.Parameters.Add(P_VALUE);

                //-----------------

                OracleParameter P_PAYMENT_ID = new OracleParameter();
                P_PAYMENT_ID.OracleDbType = OracleDbType.Int32;
                P_PAYMENT_ID.CollectionType = OracleCollectionType.None;
                P_PAYMENT_ID.Value = DBNull.Value;
                P_PAYMENT_ID.Size = 10;
                P_PAYMENT_ID.Direction = ParameterDirection.Output;
                P_PAYMENT_ID.ParameterName = "P_PAYMENT_ID";
                cmd.Parameters.Add(P_PAYMENT_ID);

                //-----------------

                OracleParameter P_RESULT = new OracleParameter();
                P_RESULT.OracleDbType = OracleDbType.Int32;
                P_RESULT.CollectionType = OracleCollectionType.None;
                P_RESULT.Value = DBNull.Value;
                P_RESULT.Size = 10;
                P_RESULT.Direction = ParameterDirection.Output;
                P_RESULT.ParameterName = "P_RESULT";
                cmd.Parameters.Add(P_RESULT);

                //-----------------

                OracleParameter P_MSGERR = new OracleParameter();
                P_MSGERR.OracleDbType = OracleDbType.Varchar2;
                P_MSGERR.CollectionType = OracleCollectionType.None;
                P_MSGERR.Value = DBNull.Value;
                P_MSGERR.Size = 200;
                P_MSGERR.Direction = ParameterDirection.Output;
                P_MSGERR.ParameterName = "P_MSGERR";
                cmd.Parameters.Add(P_MSGERR);

                //-----------------
                cmd.ExecuteNonQuery();
                //-----------------

                dynamic _P_PAYMENT_ID = P_PAYMENT_ID.Value;
                dynamic _P_RESULT = P_RESULT.Value;
                dynamic _P_MSGERR = P_MSGERR.Value;

                result.respuesta = Convert.ToInt32(Convert.ToString(_P_RESULT));

                if (result.respuesta != 0)
                    result.msgError = _P_MSGERR.ToString();
                else
                    result.referenciaPago = _P_PAYMENT_ID.ToString();

                con.Close();
                con.Dispose();

            return result;
        }

      
        //nhuaringa acc cobranza
        public clbeCliente CambioOFFSETmanuala0(clbeCliente rpt)
        {
            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();

            //cldalcCOBILDatos obj = new cldalcCOBILDatos(cldalcCOBIL.BD_BDCOBIL);
            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();
            //DAABRequest obRequest = obj.CreaRequestAccess();

            OracleConnection con = new OracleConnection();
            con.ConnectionString = verificarCadenaConexion(obRequest.ConnectionString);
            con.Open();

            OracleCommand cmd = new OracleCommand();

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = cldalcSIOP.PKG_SIOP_TRANSACCIONES + ".SIOP_INSERTAPROCESOCOBRANZA";

            cmd.Connection = con;

            //---------------

            OracleParameter P_CODSEGMENTO = new OracleParameter();
            P_CODSEGMENTO.OracleDbType = OracleDbType.Varchar2;
            P_CODSEGMENTO.CollectionType = OracleCollectionType.None;
            P_CODSEGMENTO.Value = rpt.CodSegmento;
            P_CODSEGMENTO.Size = 50;
            P_CODSEGMENTO.Direction = ParameterDirection.Input;
            P_CODSEGMENTO.ParameterName = "P_CODSEGMENTO";
            cmd.Parameters.Add(P_CODSEGMENTO);

            //---------------

            OracleParameter P_USUARIO = new OracleParameter();
            P_USUARIO.OracleDbType = OracleDbType.Varchar2;
            P_USUARIO.CollectionType = OracleCollectionType.None;
            P_USUARIO.Value = rpt.usuario;
            P_USUARIO.Size = 20;
            P_USUARIO.Direction = ParameterDirection.Input;
            P_USUARIO.ParameterName = "P_USUARIO";
            cmd.Parameters.Add(P_USUARIO);
            //---------------

            OracleParameter P_FLAGINS = new OracleParameter();
            P_FLAGINS.OracleDbType = OracleDbType.Varchar2;
            P_FLAGINS.CollectionType = OracleCollectionType.None;
            P_FLAGINS.Value = rpt.flag;
            P_FLAGINS.Size = 20;
            P_FLAGINS.Direction = ParameterDirection.Input;
            P_FLAGINS.ParameterName = "P_FLAGINS";
            cmd.Parameters.Add(P_FLAGINS);

            //-----------------

            OracleParameter P_RPTA = new OracleParameter();
            P_RPTA.OracleDbType = OracleDbType.Varchar2;
            P_RPTA.CollectionType = OracleCollectionType.None;
            P_RPTA.Value = DBNull.Value;
            P_RPTA.Size = 50;
            P_RPTA.Direction = ParameterDirection.Output;
            P_RPTA.ParameterName = "P_RPTA";
            cmd.Parameters.Add(P_RPTA);

            //-----------------

            OracleParameter P_MSG = new OracleParameter();
            P_MSG.OracleDbType = OracleDbType.Varchar2;
            P_MSG.CollectionType = OracleCollectionType.None;
            P_MSG.Value = DBNull.Value;
            P_MSG.Size = 200;
            P_MSG.Direction = ParameterDirection.Output;
            P_MSG.ParameterName = "P_MSG";
            cmd.Parameters.Add(P_MSG);

            //-----------------
            cmd.ExecuteNonQuery();
            //-----------------

            dynamic _P_RPTA = P_RPTA.Value;
            dynamic _P_MSG = P_MSG.Value;

            result.rpta = Convert.ToString(_P_RPTA);
            result.msgError = _P_MSG.ToString();

            con.Close();
            con.Dispose();

            return result;
        }

        public clbeCliente EscaleraCobranzaMigracionEsp(clbeCliente rpt)
        {
            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();

            //cldalcCOBILDatos obj = new cldalcCOBILDatos(cldalcCOBIL.BD_BDCOBIL);
            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();
            //DAABRequest obRequest = obj.CreaRequestAccess();
            OracleConnection con = new OracleConnection();
            con.ConnectionString = verificarCadenaConexion(obRequest.ConnectionString);
            con.Open();
            OracleCommand cmd = new OracleCommand();

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = cldalcSIOP.PKG_SIOP_TRANSACCIONES + ".SIOP_INSERTAESCALERAM_ESPECIAL";
            log.Info("cmd.CommandText :: " + cmd.CommandText);
            cmd.Connection = con;

            //---------------

            OracleParameter P_CAMPANA = new OracleParameter();
            P_CAMPANA.OracleDbType = OracleDbType.Varchar2;
            P_CAMPANA.CollectionType = OracleCollectionType.None;
            P_CAMPANA.Value = rpt.campana;
            P_CAMPANA.Size = 50;
            P_CAMPANA.Direction = ParameterDirection.Input;
            P_CAMPANA.ParameterName = "P_CAMPANA";
            cmd.Parameters.Add(P_CAMPANA);

            //---------------

            OracleParameter P_FECEMIINI = new OracleParameter();
            P_FECEMIINI.OracleDbType = OracleDbType.Varchar2;
            P_FECEMIINI.CollectionType = OracleCollectionType.None;
            P_FECEMIINI.Value = rpt.fechaInicio;
            P_FECEMIINI.Size = 50;
            P_FECEMIINI.Direction = ParameterDirection.Input;
            P_FECEMIINI.ParameterName = "P_FECEMIINI";
            cmd.Parameters.Add(P_FECEMIINI);

            //---------------

            OracleParameter P_FECEMIFIN = new OracleParameter();
            P_FECEMIFIN.OracleDbType = OracleDbType.Varchar2;
            P_FECEMIFIN.CollectionType = OracleCollectionType.None;
            P_FECEMIFIN.Value = rpt.fechaFinal;
            P_FECEMIFIN.Size = 50;
            P_FECEMIFIN.Direction = ParameterDirection.Input;
            P_FECEMIFIN.ParameterName = "P_FECEMIFIN";
            cmd.Parameters.Add(P_FECEMIFIN);

            //---------------

            OracleParameter P_USUARIO = new OracleParameter();
            P_USUARIO.OracleDbType = OracleDbType.Varchar2;
            P_USUARIO.CollectionType = OracleCollectionType.None;
            P_USUARIO.Value = rpt.usuario;
            P_USUARIO.Size = 20;
            P_USUARIO.Direction = ParameterDirection.Input;
            P_USUARIO.ParameterName = "P_USUARIO";
            cmd.Parameters.Add(P_USUARIO);

            //---------------

            OracleParameter P_FLAGINS = new OracleParameter();
            P_FLAGINS.OracleDbType = OracleDbType.Varchar2;
            P_FLAGINS.CollectionType = OracleCollectionType.None;
            P_FLAGINS.Value = rpt.flag;
            P_FLAGINS.Size = 20;
            P_FLAGINS.Direction = ParameterDirection.Input;
            P_FLAGINS.ParameterName = "P_FLAGINS";
            cmd.Parameters.Add(P_FLAGINS);

            //-----------------

            OracleParameter P_RPTA = new OracleParameter();
            P_RPTA.OracleDbType = OracleDbType.Varchar2;
            P_RPTA.CollectionType = OracleCollectionType.None;
            P_RPTA.Value = DBNull.Value;
            P_RPTA.Size = 50;
            P_RPTA.Direction = ParameterDirection.Output;
            P_RPTA.ParameterName = "P_RPTA";
            cmd.Parameters.Add(P_RPTA);

            //-----------------

            OracleParameter P_MSG = new OracleParameter();
            P_MSG.OracleDbType = OracleDbType.Varchar2;
            P_MSG.CollectionType = OracleCollectionType.None;
            P_MSG.Value = DBNull.Value;
            P_MSG.Size = 200;
            P_MSG.Direction = ParameterDirection.Output;
            P_MSG.ParameterName = "P_MSG";
            cmd.Parameters.Add(P_MSG);

            //-----------------
            cmd.ExecuteNonQuery();
            //-----------------

            dynamic _P_RPTA = P_RPTA.Value;
            dynamic _P_MSG = P_MSG.Value;

            result.rpta = Convert.ToString(_P_RPTA);
            result.msgError = _P_MSG.ToString();
            con.Close();
            con.Dispose();
            return result;
        }

        public clbeCliente mailsmasivos(clbeCliente rpt)
        {
            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();

            //cldalcCOBILDatos obj = new cldalcCOBILDatos(cldalcCOBIL.BD_BDCOBIL);
            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();
            //DAABRequest obRequest = obj.CreaRequestAccess();

            OracleConnection con = new OracleConnection();
            con.ConnectionString = verificarCadenaConexion(obRequest.ConnectionString);
            con.Open();

            OracleCommand cmd = new OracleCommand();

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = cldalcSIOP.PKG_SIOP_TRANSACCIONES + ".SIOP_INSERTAMAILSMASIVOS";

            cmd.Connection = con;

            //---------------

            OracleParameter P_TIPOCLIENTE = new OracleParameter();
            P_TIPOCLIENTE.OracleDbType = OracleDbType.Varchar2;
            P_TIPOCLIENTE.CollectionType = OracleCollectionType.None;
            P_TIPOCLIENTE.Value = rpt.tipoCliente;
            P_TIPOCLIENTE.Size = 50;
            P_TIPOCLIENTE.Direction = ParameterDirection.Input;
            P_TIPOCLIENTE.ParameterName = "P_TIPOCLIENTE";
            cmd.Parameters.Add(P_TIPOCLIENTE);

            //---------------

            OracleParameter P_DIASVENCI = new OracleParameter();
            P_DIASVENCI.OracleDbType = OracleDbType.Varchar2;
            P_DIASVENCI.CollectionType = OracleCollectionType.None;
            P_DIASVENCI.Value = rpt.fechaVencimiento;
            P_DIASVENCI.Size = 50;
            P_DIASVENCI.Direction = ParameterDirection.Input;
            P_DIASVENCI.ParameterName = "P_DIASVENCI";
            cmd.Parameters.Add(P_DIASVENCI);

            //---------------

            OracleParameter P_SALDO = new OracleParameter();
            P_SALDO.OracleDbType = OracleDbType.Varchar2;
            P_SALDO.CollectionType = OracleCollectionType.None;
            P_SALDO.Value = rpt.saldodoc;
            P_SALDO.Size = 50;
            P_SALDO.Direction = ParameterDirection.Input;
            P_SALDO.ParameterName = "P_SALDO";
            cmd.Parameters.Add(P_SALDO);

            //---------------

            OracleParameter P_SEGMENTO = new OracleParameter();
            P_SEGMENTO.OracleDbType = OracleDbType.Varchar2;
            P_SEGMENTO.CollectionType = OracleCollectionType.None;
            P_SEGMENTO.Value = rpt.CodSegmento;
            P_SEGMENTO.Size = 50;
            P_SEGMENTO.Direction = ParameterDirection.Input;
            P_SEGMENTO.ParameterName = "P_SEGMENTO";
            cmd.Parameters.Add(P_SEGMENTO);

            //---------------

            OracleParameter P_FECEMIINI = new OracleParameter();
            P_FECEMIINI.OracleDbType = OracleDbType.Varchar2;
            P_FECEMIINI.CollectionType = OracleCollectionType.None;
            P_FECEMIINI.Value = rpt.fechaInicio;
            P_FECEMIINI.Size = 50;
            P_FECEMIINI.Direction = ParameterDirection.Input;
            P_FECEMIINI.ParameterName = "P_FECEMIINI";
            cmd.Parameters.Add(P_FECEMIINI);

            //---------------

            OracleParameter P_FECEMIFIN = new OracleParameter();
            P_FECEMIFIN.OracleDbType = OracleDbType.Varchar2;
            P_FECEMIFIN.CollectionType = OracleCollectionType.None;
            P_FECEMIFIN.Value = rpt.fechaFinal;
            P_FECEMIFIN.Size = 50;
            P_FECEMIFIN.Direction = ParameterDirection.Input;
            P_FECEMIFIN.ParameterName = "P_FECEMIFIN";
            cmd.Parameters.Add(P_FECEMIFIN);

            //---------------

            OracleParameter P_USUARIO = new OracleParameter();
            P_USUARIO.OracleDbType = OracleDbType.Varchar2;
            P_USUARIO.CollectionType = OracleCollectionType.None;
            P_USUARIO.Value = rpt.usuario;
            P_USUARIO.Size = 20;
            P_USUARIO.Direction = ParameterDirection.Input;
            P_USUARIO.ParameterName = "P_USUARIO";
            cmd.Parameters.Add(P_USUARIO);

            //---------------

            OracleParameter P_FLAGINS = new OracleParameter();
            P_FLAGINS.OracleDbType = OracleDbType.Varchar2;
            P_FLAGINS.CollectionType = OracleCollectionType.None;
            P_FLAGINS.Value = rpt.flag;
            P_FLAGINS.Size = 20;
            P_FLAGINS.Direction = ParameterDirection.Input;
            P_FLAGINS.ParameterName = "P_FLAGINS";
            cmd.Parameters.Add(P_FLAGINS);

            //-----------------

            OracleParameter P_RPTA = new OracleParameter();
            P_RPTA.OracleDbType = OracleDbType.Varchar2;
            P_RPTA.CollectionType = OracleCollectionType.None;
            P_RPTA.Value = DBNull.Value;
            P_RPTA.Size = 50;
            P_RPTA.Direction = ParameterDirection.Output;
            P_RPTA.ParameterName = "P_RPTA";
            cmd.Parameters.Add(P_RPTA);

            //-----------------

            OracleParameter P_MSG = new OracleParameter();
            P_MSG.OracleDbType = OracleDbType.Varchar2;
            P_MSG.CollectionType = OracleCollectionType.None;
            P_MSG.Value = DBNull.Value;
            P_MSG.Size = 200;
            P_MSG.Direction = ParameterDirection.Output;
            P_MSG.ParameterName = "P_MSG";
            cmd.Parameters.Add(P_MSG);

            //-----------------
            cmd.ExecuteNonQuery();
            //-----------------

            dynamic _P_RPTA = P_RPTA.Value;
            dynamic _P_MSG = P_MSG.Value;

            result.rpta = Convert.ToString(_P_RPTA);
            result.msgError = _P_MSG.ToString();

            con.Close();
            con.Dispose();

            return result;
        }

         
        #endregion

       


    }
}
