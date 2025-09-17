using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Xml.Linq;
using System.Collections; 

namespace Utility
{
    public static class GeneralExtension
    {
        public static Hashtable ConvertHashTable(this object Value)
        {

            return (Hashtable)Value;

        }
        public static double ConvertDouble(this object Value)
        {
            double i = 0;
            if (Value == null || Value.ToString() == "")
            {
                return 0;
            }
            else
            {
                double.TryParse(Value.ToString(), out i);
            }
            return i;
        }
        public static Boolean ConvertBoolean(this object Value)
        {

            return Convert.ToBoolean(Value);

        }
        public static string ConvertString(this object Value)
        {

            return Convert.ToString(Value);

        }
        public static byte ConvertByte(this object Value)
        {

            return Convert.ToByte(Value);

        }
        public static char ConvertChar(this object Value)
        {

            return Convert.ToChar(Value);

        }
        public static DateTime ConvertDateTime(this object Value)
        {

            return Convert.ToDateTime(Value);

        }
        public static decimal ConvertDecimal(this object Value)
        {
            decimal i = 0;
            if (Value == null || Value.ToString() == "")
            {
                return 0;
            }
            else
            {
                decimal.TryParse(Value.ToString(), out i);
            }
            return i;
        }
        public static short ConvertShort(this object Value)
        {
            short i = 0;
            if (Value == null || Value.ToString() == "")
            {
                return 0;
            }
            else
            {
                short.TryParse(Value.ToString(), out i);
            }
            return i;
        }
        public static int ConvertInteger(this object Value)
        {
            int i = 0;
            if (Value == null || Value.ToString() == "")
            {
                return 0;
            }
            else
            {
                int.TryParse(Value.ToString(),out i);
            }
            return i;
        }
        public static long ConvertLong(this object Value)
        {
            long i = 0;
            if (Value == null || Value.ToString() == "")
            {
                return 0;
            }
            else
            {
                long.TryParse(Value.ToString(), out i);
                
            }
            return i;
        }
        public static float ConvertFloat(this object Value)
        {
            float i=0;
            if (Value == null || Value.ToString() == "")
            {
                return 0;
            }
            else
            {
                float.TryParse(Value.ToString(), out i);
                
            }
            return i;
        }
        public static ushort ConvertUShort(this object Value)
        {
            ushort i = 0;
            if (Value == null || Value.ToString() == "")
            {
                return 0;
            }
            else
            {
                ushort.TryParse(Value.ToString(), out i);
            }
            return i;
        }
        public static uint ConvertUInteger(this object Value)
        {
            uint i = 0;
            if (Value == null || Value.ToString() == "")
            {
                return 0;
            }
            else
            {
                uint.TryParse(Value.ToString(), out i);
            }
            return i;
        }
        public static ulong ConvertULong(this object Value)
        {
            ulong i = 0;
            if (Value == null || Value.ToString() == "")
            {
                return 0;
            }
            else
            {
                ulong.TryParse(Value.ToString(), out i);
                
            }
            return i;
        }
    }
}
