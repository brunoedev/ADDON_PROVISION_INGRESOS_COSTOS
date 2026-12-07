using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.addon
{
    public class ConfigurationDto
    {
        public static SAPTabla MSSIC_CONFIG
        {
            get
            {
                return new SAPTabla(nameof(MSSIC_CONFIG), "MSS Config. Integracion",
                    SAPbobsCOM.BoUTBTableType.bott_MasterData);
            }
        }

        public static SAPTabla MSSIC_CONFIG1
        {
            get
            {
                return new SAPTabla(nameof(MSSIC_CONFIG1), "MSS Conf. Int. - OnBoarding",
                    SAPbobsCOM.BoUTBTableType.bott_MasterDataLines);
            }
        }

        #region COLUMNAS
        public static SAPColumna MSSIC_CA1_A_CTD
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_CA1_A_CTD),
                    descripcionColumna = "CASO 1 A Cuenta Debe",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 20
                };
            }
        }
        public static SAPColumna MSSIC_CA1_A_CTC
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_CA1_A_CTC),
                    descripcionColumna = "CASO 1 A Cuenta Haber",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 20
                };
            }
        }
        public static SAPColumna MSSIC_CA1_B_CT9D
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_CA1_B_CT9D),
                    descripcionColumna = "CASO 1 B Cuenta 9 Debe",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 20
                };
            }
        }
        public static SAPColumna MSSIC_CA1_B_CT9C
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_CA1_B_CT9C),
                    descripcionColumna = "CASO 1 B Cuenta 9 Haber",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 20
                };
            }
        }
        public static SAPColumna MSSIC_CA1_B_CT6D
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_CA1_B_CT6D),
                    descripcionColumna = "CASO 1 B Cuenta 6 Debe",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 20
                };
            }
        }
        public static SAPColumna MSSIC_CA1_B_CT6C
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_CA1_B_CT6C),
                    descripcionColumna = "CASO 1 B Cuenta 6 Haber",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 20
                };
            }
        }
        public static SAPColumna MSSIC_CA1_D_CTD
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_CA1_D_CTD),
                    descripcionColumna = "CASO 1 D Cuenta Debe",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 20
                };
            }
        }
        public static SAPColumna MSSIC_CA1_D_CTC
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_CA1_D_CTC),
                    descripcionColumna = "CASO 1 D Cuenta Haber",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 20
                };
            }
        }
        public static SAPColumna MSSIC_CA1_E_CTD
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_CA1_E_CTD),
                    descripcionColumna = "CASO 1 E Cuenta Debe",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 20
                };
            }
        }
        public static SAPColumna MSSIC_CA1_E_CTC
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_CA1_E_CTC),
                    descripcionColumna = "CASO 1 E Cuenta Haber",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 20
                };
            }
        }

        public static SAPColumna MSSIC_IDEST
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG1.nombre,
                    nombreColumna = nameof(MSSIC_IDEST),
                    descripcionColumna = "ID Estado OnBoarding",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Numeric
                };
            }
        }
        public static SAPColumna MSSIC_ESTO
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG1.nombre,
                    nombreColumna = nameof(MSSIC_ESTO),
                    descripcionColumna = "Estado OnBoarding",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }
        public static SAPColumna MSSIC_ACCION
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG1.nombre,
                    nombreColumna = nameof(MSSIC_ACCION),
                    descripcionColumna = "Acción OnBoarding",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }
        public static SAPColumna MSSIC_PROV
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG1.nombre,
                    nombreColumna = nameof(MSSIC_PROV),
                    descripcionColumna = "Proveedor",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }
        public static SAPColumna MSSIC_CTAOB
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG1.nombre,
                    nombreColumna = nameof(MSSIC_CTAOB),
                    descripcionColumna = "Cuenta contable",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 20
                };
            }
        }
        public static SAPColumna MSSIC_CTACTOB
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG1.nombre,
                    nombreColumna = nameof(MSSIC_CTACTOB),
                    descripcionColumna = "Cuenta contable contrapartida",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 20
                };
            }
        }
        public static SAPColumna MSSIC_DESCRIP
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG1.nombre,
                    nombreColumna = nameof(MSSIC_DESCRIP),
                    descripcionColumna = "Descripción asiento",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 100
                };
            }
        }
        public static SAPColumna MSSIC_TARI
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG1.nombre,
                    nombreColumna = nameof(MSSIC_TARI),
                    descripcionColumna = "Tarifa",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }
        #endregion

        public static SAPUDO UDO_MSSIC_CONFIG
        {
            get
            {
                return new SAPUDO()
                {
                    codigo = MSSIC_CONFIG.nombre,
                    nombre = "Configuracion CONDUCTOR",
                    nombreTabla = MSSIC_CONFIG.nombre,
                    tipoObjeto = SAPbobsCOM.BoUDOObjType.boud_MasterData,
                    nombreTablasDetalle = new string[] { MSSIC_CONFIG1.nombre }
                };
            }
        }
    }
}
