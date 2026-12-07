using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.addon
{
    public class PerfilTabla
    {
        public static SAPTabla MSSRG_PERFIL
        {
            get
            {
                return new SAPTabla(nameof(MSSRG_PERFIL), "MSSRG Perfil",
                    SAPbobsCOM.BoUTBTableType.bott_MasterData);
            }
        }

        #region UDO
        public static SAPUDO UDO_MSSRG_PERF
        {
            get
            {
                return new SAPUDO()
                {
                    codigo = nameof(MSSRG_PERFIL),
                    nombre = "UDO Perfil",
                    nombreTabla = MSSRG_PERFIL.nombre,
                    tipoObjeto = SAPbobsCOM.BoUDOObjType.boud_MasterData
                };
            }
        }
        #endregion
    }
}
