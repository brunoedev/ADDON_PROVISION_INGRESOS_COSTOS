using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.funciones
{
    public class MaestraMoneda
    {
        public static string USD()
        {
            var mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            mRS.DoQuery("select \"SysCurrncy\" from \"OADM\" ");

            mRS = mRS.Fields.Item("SysCurrncy").Value.ToString().Trim();

            return mRS;
        }

        public static string SOL()
        {
            var mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            mRS.DoQuery("select \"MainCurncy\" from \"OADM\" ");

            mRS = mRS.Fields.Item("MainCurncy").Value.ToString().Trim();

            return mRS;
        }

    }
}
