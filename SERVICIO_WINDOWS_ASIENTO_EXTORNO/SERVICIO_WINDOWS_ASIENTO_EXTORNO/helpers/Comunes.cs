using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.helpers
{
    public class Comunes
    {
        public static bool ValidaIncluyeIGV(string campoinc, string tdoc)
        {
            bool incluyeIGV = false;

            if (campoinc != null)
            {
                incluyeIGV = campoinc == "Y" ? true : false;
            }
            else
            {
                //version base
                if (tdoc == "CEM")
                {
                    incluyeIGV = true;
                }
                else if (tdoc == "CSD")
                {
                    incluyeIGV = true;
                }
                else if (tdoc == "IEM")
                {
                    incluyeIGV = false;
                }
                else if (tdoc == "ISD")
                {
                    incluyeIGV = false;
                }
            }            

            return incluyeIGV;
        }
    }
}
