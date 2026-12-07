using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.addon
{
    public class JournalEntryDto
    {
        public const string JOURNAL_TABLE = "OJDT";
        public const string JOURNAL_DETALLE = "JDT1";

        public static SAPColumna MSS_IC_PROIC
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = JOURNAL_TABLE,
                    nombreColumna = nameof(MSS_IC_PROIC),
                    descripcionColumna = "[PIC] Creación",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    valoresValidos = ListValues.LstCheck,
                    valorPorDefecto = ListValues.C_NO
                };
            }
        }

        public static SAPColumna MSS_IC_TASIC
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = JOURNAL_TABLE,
                    nombreColumna = nameof(MSS_IC_TASIC),
                    descripcionColumna = "[PIC] Tipo Asiento",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 3,
                    valoresValidos = ListValues.LstTipoAsientoIC
                };
            }
        }

        public static SAPColumna MSS_IC_CODIC
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = JOURNAL_TABLE,
                    nombreColumna = nameof(MSS_IC_CODIC),
                    descripcionColumna = "[PIC] Code IC",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 10
                };
            }
        }

        public static SAPColumna MSS_IC_LINUM
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = JOURNAL_DETALLE,
                    nombreColumna = nameof(MSS_IC_LINUM),
                    descripcionColumna = "[PIC] Nro linea base",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 10
                };
            }
        }

        //public static SAPColumna MSS_IC_NASIER
        //{
        //    get
        //    {
        //        return new SAPColumna()
        //        {
        //            nombreTabla = JOURNAL_TABLE,
        //            nombreColumna = nameof(MSS_IC_NASIER),
        //            descripcionColumna = "[PIC] Asiento Reversion",
        //            tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
        //            tamano = 10
        //        };
        //    }
        //}

        public static SAPColumna MSS_IC_NRECOM
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = JOURNAL_TABLE,
                    nombreColumna = nameof(MSS_IC_NRECOM),
                    descripcionColumna = "[PIC] Nro Reconcilidacion",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 10
                };
            }
        }

        public static SAPColumna MSS_IC_NFACT
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = JOURNAL_TABLE,
                    nombreColumna = nameof(MSS_IC_NFACT),
                    descripcionColumna = "[PIC] Nro Factura",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 10
                };
            }
        }

        public static SAPColumna MSS_IC_INCIGV
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = JOURNAL_TABLE,
                    nombreColumna = nameof(MSS_IC_INCIGV),
                    descripcionColumna = "[PIC] Incluye IGV?",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    valoresValidos = ListValues.LstCheck,
                    valorPorDefecto = ListValues.C_NO
                };
            }
        }
    }
}
