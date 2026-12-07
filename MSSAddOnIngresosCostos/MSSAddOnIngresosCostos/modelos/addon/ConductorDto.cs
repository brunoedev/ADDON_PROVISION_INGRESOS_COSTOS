using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.addon
{
    public class ConductorDto
    {
        public static SAPTabla MSS_CONDUC
        {
            get
            {
                return new SAPTabla(nameof(MSS_CONDUC), "MSS Conductor",
                    SAPbobsCOM.BoUTBTableType.bott_MasterData);
            }
        }

        // por defecto SAP me va a crear una columne Code (Código) y una columna Name (Nombre)
        public static SAPColumna MSS_LICENCIA
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSS_CONDUC.nombre,
                    nombreColumna = nameof(MSS_LICENCIA),
                    descripcionColumna = "Licencia",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 20
                };
            }
        }

        public static SAPUDO UDO_CONDUC
        {
            get
            {
                return new SAPUDO()
                {
                    codigo = MSS_CONDUC.nombre,
                    nombre = "MSS Conductor",
                    nombreTabla = MSS_CONDUC.nombre,
                    tipoObjeto = SAPbobsCOM.BoUDOObjType.boud_MasterData
                };
            }
        }


    }
}
