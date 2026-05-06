using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace SalesManagerNetCore.Models
{
    public static class ExtensionModels
    {
        public static string RemoveCharInjection(this string sValue)
        {
            string result = sValue.Trim();
            string sChar = " ',;?~!=\\/";
            foreach (char c in sChar)
                result = result.Replace(c.ToString(), string.Empty);
            return result;
        }
        public static bool ToBoolean(this DataRow dr, string fName)
        {
            bool r = false;
            if (bool.TryParse(dr[fName].ToString().Trim(), out r))
                return r;
            return false;
        }
        public static DateTime? ToDateTime(this DataRow dr, string fName)
        {
            object obj = dr[fName];
            if (obj == null || obj == DBNull.Value)
                return null;
            if (DateTime.TryParse(obj.ToString(), out DateTime r))
                return DateTime.Parse(obj.ToString());
            return null;
        }
    }
}
