using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.addon
{
    public class AsientoContableDto
    {
        public static SAPTabla MSSIC_ASIENTO
        {
            get
            {
                return new SAPTabla(nameof(MSSIC_ASIENTO), "Provision Asientos",
                    SAPbobsCOM.BoUTBTableType.bott_MasterData);
            }
        }

        #region Columnas
        public static SAPColumna MSSIC_NUMOP
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_ASIENTO.nombre,
                    nombreColumna = nameof(MSSIC_NUMOP),
                    descripcionColumna = "Nro Operacion",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }
        public static SAPColumna MSSIC_TDOCU
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_ASIENTO.nombre,
                    nombreColumna = nameof(MSSIC_TDOCU),
                    descripcionColumna = "Tipo Documento",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_None,
                    valoresValidos = ListValues.LstTipoDocumento
                };
            }
        }
        public static SAPColumna MSSIC_CUCSN
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_ASIENTO.nombre,
                    nombreColumna = nameof(MSSIC_CUCSN),
                    descripcionColumna = "Cuenta / Codigo SN",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 100
                };
            }
        }

        public static SAPColumna MSSIC_CUASO
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_ASIENTO.nombre,
                    nombreColumna = nameof(MSSIC_CUASO),
                    descripcionColumna = "Cuenta Asociado",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 100
                };
            }
        }

        public static SAPColumna MSSIC_MONED
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_ASIENTO.nombre,
                    nombreColumna = nameof(MSSIC_MONED),
                    descripcionColumna = "Moneda",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    //valoresValidos = ListValues.LstMonedas
                };
            }
        }

        public static SAPColumna MSSIC_DEBME
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_ASIENTO.nombre,
                    nombreColumna = nameof(MSSIC_DEBME),
                    descripcionColumna = "Debito ME",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }

        public static SAPColumna MSSIC_CREME
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_ASIENTO.nombre,
                    nombreColumna = nameof(MSSIC_CREME),
                    descripcionColumna = "Credito ME",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }

        public static SAPColumna MSSIC_DEBMN
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_ASIENTO.nombre,
                    nombreColumna = nameof(MSSIC_DEBMN),
                    descripcionColumna = "Debito MN",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }

        public static SAPColumna MSSIC_CREMN
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_ASIENTO.nombre,
                    nombreColumna = nameof(MSSIC_CREMN),
                    descripcionColumna = "Credito MN",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }
        #endregion

        #region UDO
        public static SAPUDO UDO_MSSIC_ASIENTO
        {
            get
            {
                return new SAPUDO()
                {
                    codigo = nameof(MSSIC_ASIENTO),
                    nombre = "UDO Prov. Costo",
                    nombreTabla = MSSIC_ASIENTO.nombre,
                    tipoObjeto = SAPbobsCOM.BoUDOObjType.boud_MasterData,
                    nombreTablasDetalle = new string[] { },
                    habilitarBuscar = SAPbobsCOM.BoYesNoEnum.tYES,
                    habilitarEliminar = SAPbobsCOM.BoYesNoEnum.tYES
                };
            }
        }
        #endregion
    }
}
