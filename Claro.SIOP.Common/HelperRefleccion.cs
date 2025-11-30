using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;

namespace Claro.SIOP.Common
{
    public class HelperRefleccion
    {
        public HelperRefleccion()
        {
        }
        public const BindingFlags MemberAccess =
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Static | BindingFlags.Instance | BindingFlags.IgnoreCase;

        public static object GetProperty(object vObject, string vPropertyName)
        {


            bool hasProperty = false;
            PropertyInfo[] properties = vObject.GetType().GetProperties();
            for (int i = 0; i < properties.Length; i++)
            {
                if (properties[i].Name.ToUpper() == vPropertyName.ToUpper())
                {
                    hasProperty = true;
                    break;
                }
            }
            if (hasProperty == true)
            {
                return vObject.GetType().GetProperty(vPropertyName, MemberAccess).GetValue(vObject, null);
            }
            return null;
        }

       
        public static object GetField(object Object, string Property)
        {
            return Object.GetType().GetField(Property, MemberAccess).GetValue(Object);
        }

      
        public static object GetPropertyEx(object Parent, string Property)
        {
            MemberInfo Member = null;
            Type Type = Parent.GetType();
            int lnAt = Property.IndexOf(".");
            if (lnAt < 0)
            {
                if (Property == "this" || Property == "me")
                    return Parent;

                // *** Get the member
                Member = Type.GetMember(Property, MemberAccess)[0];
                if (Member.MemberType == MemberTypes.Property)
                    return ((PropertyInfo)Member).GetValue(Parent, null);
                else
                    return ((FieldInfo)Member).GetValue(Parent);
            }


            // *** Walk the . syntax - split into current object (Main) and further parsed objects (Subs)
            string Main = Property.Substring(0, lnAt);
            string Subs = Property.Substring(lnAt + 1);
            // *** Retrieve the current property

            Member = Type.GetMember(Main, MemberAccess)[0];

            object Sub;

            if (Member.MemberType == MemberTypes.Property)
            {
                // *** Get its value
                Sub = ((PropertyInfo)Member).GetValue(Parent, null);
            }
            else
            {
                Sub = ((FieldInfo)Member).GetValue(Parent);
            }
            // *** Recurse further into the sub-properties (Subs)
            return GetPropertyEx(Sub, Subs);
        }

        public static void SetProperty(object vObject, string vPropertyName, object vValue)
        {
            bool hasProperty = false;
            PropertyInfo[] properties = vObject.GetType().GetProperties();
            for (int i = 0; i < properties.Length; i++)
            {
                if (properties[i].Name.ToUpper() == vPropertyName.ToUpper())
                {
                    hasProperty = true;
                    break;
                }
            }
            if (hasProperty == true)
            {
                vObject.GetType().GetProperty(vPropertyName, MemberAccess).SetValue(vObject, vValue, null);
            }
        }

        
        public static void SetField(object Object, string Property, object Value)
        {
            Object.GetType().GetField(Property, MemberAccess).SetValue(Object, Value);
        }
        
        public static string GetType(object vObject, string vPropertyName)
        {

            bool hasProperty = false;
            PropertyInfo[] properties = vObject.GetType().GetProperties();
            for (int i = 0; i < properties.Length; i++)
            {
                if (properties[i].Name.ToUpper() == vPropertyName.ToUpper())
                {
                    hasProperty = true;
                    break;
                }
            }
            if (hasProperty == true)
            {
                return vObject.GetType().GetProperty(vPropertyName, MemberAccess).PropertyType.Name;
            }
            return string.Empty;
        }


        public static object SetPropertyEx(object Parent, string Property, object Value)
        {
            Type Type = Parent.GetType();
            MemberInfo Member = null;

            // *** no more .s - we got our final object
            int lnAt = Property.IndexOf(".");
            if (lnAt < 0)
            {
                Member = Type.GetMember(Property, MemberAccess)[0];
                if (Member.MemberType == MemberTypes.Property)
                {
                    ((PropertyInfo)Member).SetValue(Parent, Value, null);
                    return null;
                }
                else
                {
                    ((FieldInfo)Member).SetValue(Parent, Value);
                    return null;
                }
            }

            // *** Walk the . syntax
            string Main = Property.Substring(0, lnAt);
            string Subs = Property.Substring(lnAt + 1);
            Member = Type.GetMember(Main, MemberAccess)[0];
            object Sub;
            if (Member.MemberType == MemberTypes.Property)
                Sub = ((PropertyInfo)Member).GetValue(Parent, null);
            else
                Sub = ((FieldInfo)Member).GetValue(Parent);
            // *** Recurse until we get the lowest ref
            SetPropertyEx(Sub, Subs, Value);
            return null;
        }

       
        public static object CallMethod(object Object, string Method, params object[] Params)
        {

            return Object.GetType().InvokeMember(Method, MemberAccess | BindingFlags.InvokeMethod, null, Object, Params);
        }

    }
}
