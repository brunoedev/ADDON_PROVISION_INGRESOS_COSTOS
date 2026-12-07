using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.addon
{
    public class ComentarioDto
    {
        public static SAPTabla MSSIC_COMENT
        {
            get
            {
                return new SAPTabla(nameof(MSSIC_COMENT), "Provision Comentario",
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
                    nombreTabla = MSSIC_COMENT.nombre,
                    nombreColumna = nameof(MSSIC_NUMOP),
                    descripcionColumna = "Nro Operacion",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_CCLPR
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_COMENT.nombre,
                    nombreColumna = nameof(MSSIC_CCLPR),
                    descripcionColumna = "Codigo Cliente Proveedor",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_FEDOC
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_COMENT.nombre,
                    nombreColumna = nameof(MSSIC_FEDOC),
                    descripcionColumna = "Fecha Documento",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Date
                };
            }
        }

        public static SAPColumna MSSIC_MONTO
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_COMENT.nombre,
                    nombreColumna = nameof(MSSIC_MONTO),
                    descripcionColumna = "Monto",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }

        public static SAPColumna MSSIC_BASEI
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_COMENT.nombre,
                    nombreColumna = nameof(MSSIC_BASEI),
                    descripcionColumna = "Base Imponible",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }

        public static SAPColumna MSSIC_IGV
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_COMENT.nombre,
                    nombreColumna = nameof(MSSIC_IGV),
                    descripcionColumna = "IGV",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }

        public static SAPColumna MSSIC_SALDO
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_COMENT.nombre,
                    nombreColumna = nameof(MSSIC_SALDO),
                    descripcionColumna = "Saldo",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }

        public static SAPColumna MSSIC_COMEN
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_COMENT.nombre,
                    nombreColumna = nameof(MSSIC_COMEN),
                    descripcionColumna = "Comentario",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 250
                };
            }
        }

        public static SAPColumna MSSIC_TDOCU
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_COMENT.nombre,
                    nombreColumna = nameof(MSSIC_TDOCU),
                    descripcionColumna = "Tipo Documento",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_None,
                    valoresValidos = ListValues.LstTipoDocumento
                };
            }
        }
        #endregion

        #region UDO
        public static SAPUDO UDO_MSSIC_COMENT
        {
            get
            {
                return new SAPUDO()
                {
                    codigo = nameof(MSSIC_COMENT),
                    nombre = "UDO Prov. Costo",
                    nombreTabla = MSSIC_COMENT.nombre,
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
