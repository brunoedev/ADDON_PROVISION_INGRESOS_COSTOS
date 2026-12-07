using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.addon
{
    public class ConfiguracionDto
    {
        public static SAPTabla MSSIC_CONFIG
        {
            get
            {
                return new SAPTabla(nameof(MSSIC_CONFIG), "Provision Configuracion",
                    SAPbobsCOM.BoUTBTableType.bott_MasterData);
            }
        }

        #region columnas
        public static SAPColumna MSSIC_PCSGAS
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_PCSGAS),
                    descripcionColumna = "Cta Gasto SOL(Costos)",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_PCSGAE
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_PCSGAE),
                    descripcionColumna = "Cta Gasto ExtRel SOL(Costos)",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_PCSIMP
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_PCSIMP),
                    descripcionColumna = "Cta Impuesto SOL(Costos)",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }
        public static SAPColumna MSSIC_PCUGAS
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_PCUGAS),
                    descripcionColumna = "Cta Gasto USD(Costos)",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_PCUGAE
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_PCUGAE),
                    descripcionColumna = "Cta Gasto ExtRel USD(Costos)",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_PCUIMP
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_PCUIMP),
                    descripcionColumna = "Cta Impuesto USD(Costos)",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_PISGAS
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_PISGAS),
                    descripcionColumna = "Cta Gasto SOL(Ingreso)",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_PISGAE
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_PISGAE),
                    descripcionColumna = "Cta Gasto ExtRel SOL(Ingreso)",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_PISIMP
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_PISIMP),
                    descripcionColumna = "Cta Impuesto SOL(Ingreso)",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }
        public static SAPColumna MSSIC_PIUGAS
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_PIUGAS),
                    descripcionColumna = "Cta Gasto USD(Ingreso)",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_PIUGAE
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_PIUGAE),
                    descripcionColumna = "Cta Gasto ExtRel USD(Ingreso)",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_PIUIMP
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_PIUIMP),
                    descripcionColumna = "Cta Impuesto USD(Ingreso)",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }
        public static SAPColumna MSSIC_PCGDT
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_PCGDT),
                    descripcionColumna = "Cta Ganancia TC",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }
        public static SAPColumna MSSIC_PCPDT
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_PCPDT),
                    descripcionColumna = "Cta Pérdida TC",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_DIAVEN
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_DIAVEN),
                    descripcionColumna = "Dias Vencimiento",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Numeric
                };
            }
        }

        public static SAPColumna MSSIC_IGVCOS
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_IGVCOS),
                    descripcionColumna = "IGV Provision Costo",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    valoresValidos = ListValues.LstCheck,
                    valorPorDefecto = ListValues.C_NO
                };
            }
        }

        public static SAPColumna MSSIC_IGVVEN
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_CONFIG.nombre,
                    nombreColumna = nameof(MSSIC_IGVVEN),
                    descripcionColumna = "IGV Provision Venta",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    valoresValidos = ListValues.LstCheck,
                    valorPorDefecto = ListValues.C_NO
                };
            }
        }
        #endregion

        #region UDO
        public static SAPUDO UDO_MSSIC_CONFIG
        {
            get
            {
                return new SAPUDO()
                {
                    codigo = nameof(MSSIC_CONFIG),
                    nombre = "UDO Prov. Costo",
                    nombreTabla = MSSIC_CONFIG.nombre,
                    tipoObjeto = SAPbobsCOM.BoUDOObjType.boud_MasterData,
                    nombreTablasDetalle = new string[] {},
                    habilitarBuscar = SAPbobsCOM.BoYesNoEnum.tYES,
                    habilitarEliminar = SAPbobsCOM.BoYesNoEnum.tYES
                };
            }
        }
        #endregion
    }
}
