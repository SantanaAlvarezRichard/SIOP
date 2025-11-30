using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Configuracion
{
    public class ClaroBDConfiguracion : IClaroBDConfiguracion
    {
        string mServidor;
        string mBaseDatos;
        string mUsuario;
        string mPassWord;
        string mProvider;
        string mIdioma;
        string mSistema;
        string mMaxPoolSize;
        string mMinPoolSize;
        string mConnectionLifetime;
        string mPooling;

        public string Servidor
        {
            get
            {
                return mServidor;
            }
            set
            {
                mServidor = value;
            }
        }

        public string BaseDatos
        {
            get
            {
                return mBaseDatos;
            }
            set
            {
                mBaseDatos = value;
            }
        }

        public string Usuario
        {
            get
            {
                return mUsuario;
            }
            set
            {
                mUsuario = value;
            }
        }

        public string Password
        {
            get
            {
                return mPassWord;
            }
            set
            {
                mPassWord = value;
            }
        }

        public string Provider
        {
            get
            {
                return mProvider;
            }
            set
            {
                mProvider = value;
            }
        }

        public string MaxPoolSize
        {
            get
            {
                return mMaxPoolSize;
            }
            set
            {
                mMaxPoolSize = value;
            }
        }

        public string MinPoolSize
        {
            get
            {
                return mMinPoolSize;
            }
            set
            {
                mMinPoolSize = value;
            }
        }

        public string ConnectionLifetime
        {
            get
            {
                return mConnectionLifetime;
            }
            set
            {
                mConnectionLifetime = value;
            }
        }

        public string Pooling
        {
            get
            {
                return mPooling;
            }
            set
            {
                mPooling = value;
            }
        }

        public string CadenaConexion
        {
            get
            {
                string cadena = string.Empty;

                if (mProvider.IndexOf("ORA") > 0 || mProvider == string.Empty)
                {

                    cadena = "User Id=" + ((mUsuario == null) ? string.Empty : mUsuario) + ";Data Source=" + ((mBaseDatos == null) ? string.Empty : mBaseDatos) + ";password=" + ((mPassWord == null) ? string.Empty : mPassWord);
                    cadena += ((mPooling == string.Empty) ? string.Empty : string.Format(";Pooling='{0}';", mPooling));
                    cadena += ((mMaxPoolSize == string.Empty) ? string.Empty : string.Format("Max Pool Size={0};", mMaxPoolSize));
                    cadena += ((mMinPoolSize == string.Empty) ? string.Empty : string.Format("Min Pool Size={0};", mMinPoolSize));
                    cadena += ((mConnectionLifetime == string.Empty) ? string.Empty : string.Format("Connection Lifetime={0};", mConnectionLifetime));
                    return cadena;
                }
                else
                {
                    cadena = "User Id=" + ((mUsuario == null) ? string.Empty : mUsuario) + ";Data Source=" + ((Servidor == null) ? string.Empty : Servidor) + ";password=" + ((mPassWord == null) ? string.Empty : mPassWord) + ";Initial Catalog=" + ((mBaseDatos == null) ? string.Empty : mBaseDatos);
                    cadena += ((mPooling == string.Empty) ? string.Empty : string.Format(";Pooling='{0}';", mPooling));
                    cadena += ((mMaxPoolSize == string.Empty) ? string.Empty : string.Format("Max Pool Size={0};", mMaxPoolSize));
                    cadena += ((mMinPoolSize == string.Empty) ? string.Empty : string.Format("Min Pool Size={0};", mMinPoolSize));
                    cadena += ((mConnectionLifetime == string.Empty) ? string.Empty : string.Format("Connection Lifetime={0};", mConnectionLifetime));
                    return cadena;
                }
            }
        }

        public string Idioma
        {
            get
            {
                return mIdioma;
            }
            set
            {
                mIdioma = value;
            }
        }

        public string Sistema
        {
            get
            {
                return mSistema;
            }
            set
            {
                mSistema = value;
            }
        }
    }
}
