using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;

namespace Claro.SIOP.Entidades
{
    public class clbeFinanciamiento
    {
        
#region "atributos"
        private int         _FIN_ID         ;  
        private int         _CLI_ID         ;  
        private string      _CLI_CUE        ;  
        private string      _CLI_NOM        ;  
        private string      _TIP_SER        ;  
        private string      _CIC_INI        ;  
        private int         _EST_CUE_INI    ;  
        private decimal     _MON_FIN_INI    ;
        private string      _MON_FIN_INI2   ; 
        private decimal     _COS_FIN_INI    ;  
        private int         _CUO_PRO_INI    ;  
        private int         _CUO_DES_INI    ;  
        private decimal     _VAL_CUO_INI    ;  
        private string      _CIC_ACT        ;  
        private int         _EST_CUE_ACT    ;  
        private decimal     _MON_FIN_ACT    ;  
        private decimal     _COS_FIN_ACT    ;  
        private int         _CUO_PRO_ACT    ;  
        private int         _CUO_DES_ACT    ;  
        private decimal     _VAL_CUO_ACT    ;  
        private int         _CUO_CAN_ACT    ;  
        private string      _DOC_REF_ACT    ;  
        private string      _NUM_CLARIFY    ;  
        private string      _TIP_DES        ;  
        private DateTime    _FEC_REG        ;  
        private DateTime    _FEC_ENV_AJU    ;  
        private string      _FEC_BLO        ;  
        private DateTime    _FEC_ENV_CUO_REA;  
        private string      _EST_ENV_CUO    ;  
        private DateTime    _FEC_ENV_CUO_ACT;
        private String      _FEC_ENV_CUO_ACT2;  
        private DateTime    _FEC_ULT_MOD    ;  
        private DateTime    _FEC_ULT_MOD_PRO;  
        private DateTime    _FEC_DES        ;  
        private DateTime    _FEC_CIE        ;  
        private string      _OBS            ;  
        private string      _ETA            ;  
        private string      _EST_ETA        ;  
        private string      _EST_PRE        ;     
        private string      _ETA_EST_PRE    ;      
        private string      _EST            ;

        private string      _TICKLER        ;      
        
        private string      _cadenaLog4Net  ;       
        private int         _respuesta      ;       
        private string      _msgError       ;
        private string      _Codmsg         ;
        private string      _usuario        ;
        private string      _COD_OCC        ;
        private int         _TIP_PRO        ;
        private string      _NUM_CTA        ;

        private string      _FECHA_INI      ;
        private string      _FECHA_FIN;

        private string      _OPC_ESTADO     ;

        private int         _COD_ESTADO_CMB ;
        private string      _DES_ESTADO_CMB ;
        private int         _COD_PARAMETRO  ;
        private int         _ITEM           ;

        private int         _Estado_Blo     ;
        private int         _Estado_Aju     ;

        private string      _Val_Blo        ;
        private string      _Val_Aju        ;

        private string      _Resul_Fecha_blo;
        private string      _Resul_Fecha_Aju;
        private int         _NroLineaDesactiva;
        
  
#endregion

#region "metodos"


        public clbeFinanciamiento()
        {
            _FIN_ID         =   0;       
            _CLI_ID         =   0;    
            _CLI_CUE        =   string.Empty;
            _CLI_NOM        =   string.Empty;
            _TIP_SER        =   string.Empty;
            _CIC_INI        =   string.Empty;
            _EST_CUE_INI    =   0;
            _MON_FIN_INI    =   0;
            _MON_FIN_INI2   =   string.Empty;
            _COS_FIN_INI    =   0;
            _CUO_PRO_INI    =   0;
            _CUO_DES_INI    =   0;
            _VAL_CUO_INI    =   0;
            _CIC_ACT        =   string.Empty;
            _EST_CUE_ACT    =   0;         
            _MON_FIN_ACT    =   0;         
            _COS_FIN_ACT    =   0;         
            _CUO_PRO_ACT    =   0;         
            _CUO_DES_ACT    =   0;         
            _VAL_CUO_ACT    =   0;         
            _CUO_CAN_ACT    =   0;         
            _DOC_REF_ACT    =   string.Empty;
            _NUM_CLARIFY    =   string.Empty;
            _TIP_DES        =   string.Empty;
            _FEC_REG        =   DateTime.Now;
            _FEC_ENV_AJU     =   Convert.ToDateTime("01/01/1001");    
            _FEC_BLO        =   string.Empty;      
            _FEC_ENV_CUO_REA=   DateTime.Now;    
            _EST_ENV_CUO    =   string.Empty;      
            _FEC_ENV_CUO_ACT2=  string.Empty;
            _FEC_ENV_CUO_ACT =  DateTime.Now;
            _FEC_ULT_MOD    =   DateTime.Now;    
            _FEC_ULT_MOD_PRO=   DateTime.Now;    
            _FEC_DES        =   DateTime.Now;    
            _FEC_CIE        =   DateTime.Now;    
            _OBS            =   string.Empty;
            _ETA            =   string.Empty;
            _EST_ETA        =   string.Empty;
            _EST_PRE        =   string.Empty;
            _ETA_EST_PRE    =   string.Empty;
            _EST            =   string.Empty;

            _TICKLER        = string.Empty;
            _cadenaLog4Net  = string.Empty;
            _respuesta      = 0;
            _msgError       = string.Empty;
            _Codmsg         = string.Empty;
            _usuario        = string.Empty;
            _COD_OCC        = string.Empty;
            _TIP_PRO        = 0;

            _FECHA_INI      = string.Empty;
            _FECHA_FIN      = string.Empty;
            _OPC_ESTADO    = string.Empty;
            _NUM_CTA       = string.Empty;

           _COD_ESTADO_CMB =0;
           _DES_ESTADO_CMB =string.Empty;
           _COD_PARAMETRO  = 0;
           _ITEM           = 0;

           _Estado_Blo = 0;
           _Estado_Aju = 0;

           _Val_Blo =string.Empty;
           _Val_Aju = string.Empty;

           _Resul_Fecha_blo = string.Empty; 
           _Resul_Fecha_Aju = string.Empty;
           _NroLineaDesactiva = 0;

     
        }

#endregion

#region "propiedades"

    public int FIN_ID
    {
        set { _FIN_ID = value; }
        get { return _FIN_ID; }
    }

    public int CLI_ID
    {
        set { _CLI_ID = value; }
        get { return _CLI_ID; }
    }

    public string CLI_CUE
    {
        set { _CLI_CUE = value; }
        get { return _CLI_CUE; }
    }

    public string CLI_NOM
    {
        set { _CLI_NOM = value; }
        get { return _CLI_NOM; }
    }

    public string TIP_SER
    {
        set { _TIP_SER = value; }
        get { return _TIP_SER; }
    }

    public string CIC_INI
    {
        set { _CIC_INI = value; }
        get { return _CIC_INI; }
    }

    public int EST_CUE_INI
    {
        set { _EST_CUE_INI = value; }
        get { return _EST_CUE_INI; }
    }

    public decimal MON_FIN_INI
    {
        set { _MON_FIN_INI = value; }
        get { return _MON_FIN_INI; }
    }

    public string MON_FIN_INI2
    {
        set { _MON_FIN_INI2 = value; }
        get { return _MON_FIN_INI2; }
    }

    public decimal COS_FIN_INI
    {
        set { _COS_FIN_INI = value; }
        get { return _COS_FIN_INI; }
    }

    public int CUO_PRO_INI
    {
        set { _CUO_PRO_INI = value; }
        get { return _CUO_PRO_INI; }
    }

    public int CUO_DES_INI
    {
        set { _CUO_DES_INI = value; }
        get { return _CUO_DES_INI; }
    }

    public decimal VAL_CUO_INI
    {
        set { _VAL_CUO_INI = value; }
        get { return _VAL_CUO_INI; }
    }

    public string CIC_ACT
    {
        set { _CIC_ACT = value; }
        get { return _CIC_ACT; }
    }

    public int EST_CUE_ACT
    {
        set { _EST_CUE_ACT = value; }
        get { return _EST_CUE_ACT; }
    }

    public decimal MON_FIN_ACT
    {
        set { _MON_FIN_ACT = value; }
        get { return _MON_FIN_ACT; }
    }

    public decimal COS_FIN_ACT
    {
        set { _COS_FIN_ACT = value; }
        get { return _COS_FIN_ACT; }
    }

    public int CUO_PRO_ACT
    {
        set { _CUO_PRO_ACT = value; }
        get { return _CUO_PRO_ACT; }
    }

    public int CUO_DES_ACT
    {
        set { _CUO_DES_ACT = value; }
        get { return _CUO_DES_ACT; }
    }

    public decimal VAL_CUO_ACT
    {
        set { _VAL_CUO_ACT = value; }
        get { return _VAL_CUO_ACT; }
    }
   
    public int CUO_CAN_ACT
    {
        set { _CUO_CAN_ACT = value; }
        get { return _CUO_CAN_ACT; }
    }

    public string DOC_REF_ACT
    {
        set { _DOC_REF_ACT = value; }
        get { return _DOC_REF_ACT; }
    }

    public string NUM_CLARIFY
    {
        set { _NUM_CLARIFY = value; }
        get { return _NUM_CLARIFY; }
    }

    public string TIP_DES
    {
        set { _TIP_DES = value; }
        get { return _TIP_DES; }
    }

    public DateTime FEC_REG
    {
        set { _FEC_REG = value; }
        get { return _FEC_REG; }
    }

    public DateTime FEC_ENV_AJU
    {
        set { _FEC_ENV_AJU = value; }
        get { return _FEC_ENV_AJU; }
    }

    public string FEC_BLO
    {
        set { _FEC_BLO = value; }
        get { return _FEC_BLO; }
    }

    public DateTime FEC_ENV_CUO_REA
    {
        set { _FEC_ENV_CUO_REA = value; }
        get { return _FEC_ENV_CUO_REA; }
    }

    public string EST_ENV_CUO
    {
        set { _EST_ENV_CUO = value; }
        get { return _EST_ENV_CUO; }
    }

    public DateTime FEC_ENV_CUO_ACT
    {
        set { _FEC_ENV_CUO_ACT = value; }
        get { return _FEC_ENV_CUO_ACT; }
    }

    public String FEC_ENV_CUO_ACT2
    {
        set { _FEC_ENV_CUO_ACT2 = value; }
        get { return _FEC_ENV_CUO_ACT2; }
    }


    public DateTime FEC_ULT_MOD
    {
        set { _FEC_ULT_MOD = value; }
        get { return _FEC_ULT_MOD; }
    }

    public DateTime FEC_ULT_MOD_PRO
    {
        set { _FEC_ULT_MOD_PRO = value; }
        get { return _FEC_ULT_MOD_PRO; }
    }

    public DateTime FEC_DES
    {
        set { _FEC_DES = value; }
        get { return _FEC_DES; }
    }

    public DateTime FEC_CIE
    {
        set { _FEC_CIE = value; }
        get { return _FEC_CIE; }
    }

    public string OBS
    {
        set { _OBS = value; }
        get { return _OBS; }
    }

    public string ETA
    {
        set { _ETA = value; }
        get { return _ETA; }
    }

    public string EST_ETA
    {
        set { _EST_ETA = value; }
        get { return _EST_ETA; }
    }

    public string EST_PRE
    {
        set { _EST_PRE = value; }
        get { return _EST_PRE; }
    }

    public string ETA_EST_PRE
    {
        set { _ETA_EST_PRE = value; }
        get { return _ETA_EST_PRE; }
    }

    public string EST
    {
        set { _EST = value; }
        get { return _EST; }
    }


    public string TICKLER
    {
        set { _TICKLER = value; }
        get { return _TICKLER; }
    }    
           
    public string cadenaLog4Net
    {
        set { _cadenaLog4Net = value; }
        get { return _cadenaLog4Net; }
    }

    public int respuesta
    {
        set { _respuesta = value; }
        get { return _respuesta; }
    }

    public string msgError
    {
        set { _msgError = value; }
        get { return _msgError; }
    }

    public string Codmsg
    {
        set { _Codmsg = value; }
        get { return _Codmsg; }
    }
        

    public string usuario
    {
        set { _usuario = value; }
        get { return _usuario; }
    }

    public string COD_OCC
    {
        set { _COD_OCC = value; }
        get { return _COD_OCC; }
    }

    public int TIP_PRO
    {
        set { _TIP_PRO = value; }
        get { return _TIP_PRO; }
    }


    public string FECHA_INI
    {
        set { _FECHA_INI = value; }
        get { return _FECHA_INI; }
    }


    public string FECHA_FIN
    {
        set { _FECHA_FIN = value; }
        get { return _FECHA_FIN; }
    }


   public string OPC_ESTADO
    {
        set { _OPC_ESTADO = value; }
        get { return _OPC_ESTADO; }
    }
     
        
  public int COD_ESTADO_CMB
    {
        set { _COD_ESTADO_CMB = value; }
        get { return _COD_ESTADO_CMB; }
    }

  public string DES_ESTADO_CMB
    {
        set { _DES_ESTADO_CMB = value; }
        get { return _DES_ESTADO_CMB; }
    }

  public string NUM_CTA
    {
        set { _NUM_CTA = value; }
        get { return _NUM_CTA; }
    }


   public int COD_PARAMETRO
    {
        set { _COD_PARAMETRO = value; }
        get { return _COD_PARAMETRO; }
    }


   public int ITEM
    {
        set { _ITEM = value; }
        get { return _ITEM; }
    }

    public int Estado_Blo
    {
        set { _Estado_Blo = value; }
        get { return _Estado_Blo; }
    }

   public int Estado_Aju
    {
        set { _Estado_Aju = value; }
        get { return _Estado_Aju; }
    }


    public string Val_Blo
    {
        set { _Val_Blo = value; }
        get { return _Val_Blo; }
    }


   public string Val_Aju
    {
        set { _Val_Aju = value; }
        get { return _Val_Aju; }
    }


    public string Resul_Fecha_blo
    {
        set { _Resul_Fecha_blo = value; }
        get { return _Resul_Fecha_blo; }
    }


    public string Resul_Fecha_Aju
    {
        set { _Resul_Fecha_Aju = value; }
        get { return _Resul_Fecha_Aju; }
    }

        public int NroLineaDesactiva
    {
        set { _NroLineaDesactiva = value; }
        get { return _NroLineaDesactiva; }
    }

        


#endregion


        public string SIOPTV_USUA_ANUL { get; set; }
        public string SIOPTV_FECHA_ANUL { get; set; }
        public string SIOPTV_TIPO_ANUL { get; set; }
        public string SIOPTTN_CANTIDAD_ANUL { get; set; }

    }

     
}
