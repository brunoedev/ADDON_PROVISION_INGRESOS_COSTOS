using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.addon
{
    public class ConfiguracionModel
    {
        public static SAPTabla MSST_CONFIGURACION
        {
            get{
                return new SAPTabla(nameof(MSST_CONFIGURACION), "Ejemplo tabla config.", 
                    SAPbobsCOM.BoUTBTableType.bott_MasterData);
            }
        }

        #region COLUMNAS
        public static SAPColumna MSST_CAMPO1 {
            get {
                return new SAPColumna()
                {
                    nombreTabla = MSST_CONFIGURACION.nombre,
                    nombreColumna = nameof(MSST_CAMPO1),
                    descripcionColumna = "Ejemplo campo 1",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSST_CAMPO2
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSST_CONFIGURACION.nombre,
                    nombreColumna = nameof(MSST_CAMPO2),
                    descripcionColumna = "Ejemplo campo 2",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Date
                };
            }
        }

        public static SAPColumna MSST_CAMPO3
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSST_CONFIGURACION.nombre,
                    nombreColumna = nameof(MSST_CAMPO3),
                    descripcionColumna = "Ejemplo campo 3",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Numeric,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Sum
                };
            }
        }
        #endregion

        public static SAPUDO UDO_MSST_CONFIGURACION
        {
            get
            {
                return new SAPUDO()
                {
                    codigo = MSST_CONFIGURACION.nombre,
                    nombre = "Ejemplo UDO",
                    nombreTabla = MSST_CONFIGURACION.nombre,
                    tipoObjeto = SAPbobsCOM.BoUDOObjType.boud_MasterData
                };
            }
        }
    }
}
