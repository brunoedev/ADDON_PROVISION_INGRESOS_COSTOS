using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity
{
    public class ProvisionIngresoCostoBean
    {

            public string Code { get; set; }
            public object Name { get; set; }
            public int DocEntry { get; set; }
            public string Canceled { get; set; }
            public string Object { get; set; }
            public object LogInst { get; set; }
            public int UserSign { get; set; }
            public string Transfered { get; set; }
            public string CreateDate { get; set; }
            public string CreateTime { get; set; }
            public string UpdateDate { get; set; }
            public string UpdateTime { get; set; }
            public string DataSource { get; set; }
            public string U_MSSIC_PERIO { get; set; }
            public string U_MSSIC_PROIC { get; set; }
            public string U_MSSIC_ESREG { get; set; }
            public string U_MSSIC_NUMDO { get; set; }
            public string U_MSSIC_NUMOP { get; set; }
            public string U_MSSIC_CCLPR { get; set; }
            public string U_MSSIC_FEDOC { get; set; }
            public string U_MSSIC_MONED { get; set; }
            public float U_MSSIC_MONTON { get; set; }
            public float U_MSSIC_MOIGVN { get; set; }
            public float U_MSSIC_SALDON { get; set; }
            public float U_MSSIC_MONTOE { get; set; }
            public float U_MSSIC_MOIGVE { get; set; }
            public float U_MSSIC_SALDOE { get; set; }
            public string U_MSSIC_PROCE { get; set; }
            public string U_MSSIC_ESTAD { get; set; }
            public string U_MSSIC_NASIE { get; set; }
            public object U_MSSIC_NASIER { get; set; }
            public object U_MSSIC_NRECOM { get; set; }
            public string U_MSSIC_COMEN { get; set; }
            public string U_MSSIC_TDOCU { get; set; }
            public string U_MSSIC_VENCI { get; set; }
            public object U_MSSIC_FVENC { get; set; }
            public object U_MSSIC_FREVE { get; set; }
            public object U_MSSIC_CODFA { get; set; }
            public object U_MSSIC_NROFA { get; set; }
            public object U_MSSIC_FOLFA { get; set; }
            public object U_MSSIC_FECFA { get; set; }
            public object U_MSSIC_USUFA { get; set; }
            public string U_MSSIC_CANCEL { get; set; }
            public string U_MSSIC_FECONT { get; set; }
            public string U_MSSIC_FEDEV { get; set; }
            public float U_MSSIC_SAIGVN { get; set; }
            public float U_MSSIC_SAIGVE { get; set; }
            public float U_MSSIC_BASEIN { get; set; }
            public float U_MSSIC_BASEIE { get; set; }
            public string U_MSSIC_USUDO { get; set; }
            public object U_MSSIC_FECAN { get; set; }
            public float U_MSSIC_MFSOL { get; set; }
            public float U_MSSIC_MFUSD { get; set; }
            public List<MSSIC_PINGCOS1Collection> MSSIC_PINGCOS1Collection { get; set; }        
    }

    public class MSSIC_PINGCOS1Collection
    {
        public string U_MSSIC_CODFA { get; set; }
        public string U_MSSIC_NASIER { get; set; }
    }


}
