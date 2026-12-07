using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.helpers
{
    public class Util
    {
        public static string castURL(string url, string finalChar)
        {
            string finalUrl = url;
            try
            {
                if (url.Length > 0)
                {
                    string lastChar = url.Substring(url.Length - 1);
                    if (!lastChar.Equals(finalChar))
                        finalUrl += finalChar;
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("Util > castURL() > " + ex.Message);
            }

            return finalUrl;
        }

        public static string replaceEscChar(string data)
        {
            string newData = data;

            if (newData.Length > 0)
            {
                newData = newData.Replace("\"", "");
                newData = newData.Replace(@"\", "");
                newData = newData.Replace("\r\\", "");
                newData = newData.Replace("\\", "");
                newData = newData.Replace("{", "");
                newData = newData.Replace("}", "");
                newData = newData.Replace("[", "");
                newData = newData.Replace("]", "");
                newData = newData.Replace("'", "");
                newData = Regex.Replace(newData, @"\t|\n|\r", "");
            }

            return newData.Trim();
        }

        public static int convertInt32(string valor)
        {
            int num = 0;
            try
            {
                num = Convert.ToInt32(valor);
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("Util > castURL() > " + ex.Message);
            }

            return num;
        }
    }
}
