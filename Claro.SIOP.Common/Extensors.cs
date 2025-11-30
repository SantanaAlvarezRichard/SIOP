using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Datos
{
    public static class cldalcExtensors
    {
        #region Convertidores

        public static DateTime? ToDateTime(this object Expression)
        {
            DateTime? result = null;
            try
            {
                result = Convert.ToDateTime(Expression);
            }
            catch { }
            return result;
        }

        public static decimal ToDecimal(this object Expression, decimal DefaultValue)
        {
            decimal result = DefaultValue;
            try
            {
                result = Convert.ToDecimal(Expression);
            }
            catch { }
            return result;
        }

        public static decimal ToDecimal(this object Expression)
        {
            return ToDecimal(Expression, 0);
        }

        public static int ToInteger(this object Expression, int DefaultValue)
        {
            int result = DefaultValue;
            try
            {
                result = Convert.ToInt32(Expression);
            }
            catch { }
            return result;
        }

        public static int ToInteger(this object Expression)
        {
            return ToInteger(Expression, 0);
        }

        public static bool ToBoolean(this object Expression)
        {
            bool result = false;
            try
            {
                switch (Expression.GetType().Name)
                {
                    case "Int32":
                        if ((int)Expression == 1)
                            result = true;
                        else
                            result = false;
                        break;
                    case "Int16":
                        if ((short)Expression == 1)
                            result = true;
                        else
                            result = false;
                        break;
                    case "String":
                        string oString = (string)Expression;
                        if (oString.ToLower().Equals("true"))
                            result = true;
                        else
                            result = false;
                        break;
                    default:
                        result = Convert.ToBoolean(Expression);
                        break;
                }
            }
            catch { }
            return result;
        }

        #endregion

        #region Formateadores
        public static string FormatTo2Decimals(this object Expression)
        {
            string oExpression = string.Empty;
            if (Expression != null)
            {
                switch (Expression.GetType().Name)
                {
                    case "Int16":
                    case "Int32":
                    case "Decimal":
                    case "Single":
                        return string.Format("{0:###########0.00##}", Expression);
                    default:
                        return oExpression;
                }
            }
            else return oExpression;
        }

        public static string FormatDateToDDMMYYYY(this object Expression)
        {
            if (Expression != null)
            {
                if (Expression.GetType().Name == "DateTime")
                {
                    DateTime oExpression = Convert.ToDateTime(Expression);
                    if (oExpression == DateTime.MinValue) return string.Empty;
                    return oExpression.ToString("dd/MM/yyyy");
                }
                else
                {
                    string sExpression = Expression.ToString();
                    try
                    {
                        if (sExpression.Contains("1900"))
                        {
                            return string.Empty;
                        }
                        DateTime oExpression = Convert.ToDateTime(Expression);
                        if (oExpression == DateTime.MinValue) sExpression = string.Empty;
                        sExpression = oExpression.ToString("dd/MM/yyyy");
                    }
                    catch { }
                    return sExpression;
                }
            }
            else
            {
                return string.Empty;
            }
        }

        public static string FormatDateToDDMMYYYYHHMM(this object Expression)
        {
            return FormatDateToDDMMYYYYHHMM(Expression, false);
        }

        public static string FormatDateToDDMMYYYYHHMM(this object Expression, bool Hour24)
        {
            if (Expression != null)
            {
                if (Expression.GetType().Name == "DateTime")
                {
                    DateTime oExpression = Convert.ToDateTime(Expression);
                    if (oExpression == DateTime.MinValue) return string.Empty;
                    if (Hour24)
                        return oExpression.ToString("dd/MM/yyyy HH:mm:ss");
                    else
                        return oExpression.ToString("dd/MM/yyyy hh:mm tt");
                }
                else
                {
                    string sExpression = Expression.ToString();
                    try
                    {
                        DateTime oExpression = Convert.ToDateTime(Expression);
                        if (oExpression == DateTime.MinValue) sExpression = string.Empty;
                        if (Hour24)
                            return oExpression.ToString("dd/MM/yyyy HH:mm:ss");
                        else
                            return oExpression.ToString("dd/MM/yyyy hh:mm tt");
                    }
                    catch { }
                    return sExpression;
                }
            }
            else
            {
                return string.Empty;
            }
        }

        public static string FormatDateToYYYYMMDD(this object Expression)
        {

            if (Expression != null)
            {
                if (Expression.GetType().Name == "DateTime")
                {
                    DateTime oExpression = Convert.ToDateTime(Expression);
                    if (oExpression == DateTime.MinValue) return string.Empty;
                    return oExpression.ToString("yyyy-MM-dd");
                }
                else
                {
                    string sExpression = Expression.ToString();
                    try
                    {
                        DateTime oExpression = Convert.ToDateTime(Expression);
                        if (oExpression == DateTime.MinValue) sExpression = string.Empty;
                        sExpression = oExpression.ToString("yyyy-MM-dd");
                    }
                    catch { }
                    return sExpression;
                }
            }
            else
            {
                return string.Empty;
            }
        }
        #endregion
    }
}
