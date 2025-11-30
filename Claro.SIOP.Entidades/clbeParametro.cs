using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;

namespace Claro.SIOP.Entidades
{

#region "atributos"
    public class clbeParametro
    {

    private  int      _COD_PARAMETRO         ;
    private  int      _COD_PARAMETRO_DET     ;
    private string    _DES_PARAMETRO_DET     ;
    private string    _VALOR                 ;
    private string    _DES_COMENTARIO;

    private int       _respuesta             ;
    private string    _msgError              ;
    private string    _cadenaLog4Net         ;
        
    //configuracion de modulo - SISREC
    private string _nombre_modulo;
    private string _url_modulo;
        

#endregion

#region "metodos"

    public clbeParametro()
        {

        _COD_PARAMETRO      =   0    ;
        _COD_PARAMETRO_DET  =   0    ;
        _DES_PARAMETRO_DET  =   String.Empty;
        _VALOR              =   String.Empty;
        _DES_COMENTARIO     = String.Empty;
        _respuesta          =   0;
        _msgError           =   String.Empty;
        _cadenaLog4Net      = String.Empty;

        //configuracion de modulo - SISREC
        _nombre_modulo = String.Empty;
        _url_modulo = String.Empty;

       }
#endregion


#region "propiedades"
    public int COD_PARAMETRO
    {
        set { _COD_PARAMETRO = value; }
        get { return _COD_PARAMETRO; }
    }


    public int COD_PARAMETRO_DET
    {
        set { _COD_PARAMETRO_DET = value; }
        get { return _COD_PARAMETRO_DET; }
    }


    public string DES_PARAMETRO_DET
    {
        set { _DES_PARAMETRO_DET = value; }
        get { return _DES_PARAMETRO_DET; }
    }

    public string DES_COMENTARIO
    {
        set { _DES_COMENTARIO = value; }
        get { return _DES_COMENTARIO; }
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


   public string cadenaLog4Net
    {
        set { _cadenaLog4Net = value; }
        get { return _cadenaLog4Net; }
    }


   public string VALOR
    {
        set { _VALOR = value; }
        get { return _VALOR; }
    }
   //SISREC
   public string nombre_modulo
   {
       set { _nombre_modulo = value; }
       get { return _nombre_modulo; }
   }
        
   public string url_modulo
   {
       set { _url_modulo  = value; }
       get { return _url_modulo; }
   }      
#endregion



    }
}
