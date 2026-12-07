using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.addon
{
    public class InvoiceCreditMemoDto
    {
        public const string INVOICE_TABLE = "OPCH";

        public static SAPColumna MSS_IC_CODIC
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = INVOICE_TABLE,
                    nombreColumna = nameof(MSS_IC_CODIC),
                    descripcionColumna = "[PIC] Code IC",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 10
                };
            }
        }

        public static SAPColumna MSS_IC_NRAEE
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = INVOICE_TABLE,
                    nombreColumna = nameof(MSS_IC_NRAEE),
                    descripcionColumna = "[PIC] Asiento Entrada",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Numeric,
                    tablasapvinculada = SAPbobsCOM.UDFLinkedSystemObjectTypesEnum.ulJournalEntries,
                    tamano = 10
                };
            }
        }
        public static SAPColumna MSS_IC_NRARV
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = INVOICE_TABLE,
                    nombreColumna = nameof(MSS_IC_NRARV),
                    descripcionColumna = "[PIC] Asiento Reverso",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Numeric,
                    tablasapvinculada = SAPbobsCOM.UDFLinkedSystemObjectTypesEnum.ulJournalEntries,
                    tamano = 10
                };
            }
        }
        public static SAPColumna MSS_IC_NRAPI
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = INVOICE_TABLE,
                    nombreColumna = nameof(MSS_IC_NRAPI),
                    descripcionColumna = "[PIC] Asiento Prov. Ingreso",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Numeric,
                    tablasapvinculada = SAPbobsCOM.UDFLinkedSystemObjectTypesEnum.ulJournalEntries,
                    tamano = 10
                };
            }
        }

        public static SAPColumna MSS_IC_NASIER
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = INVOICE_TABLE,
                    nombreColumna = nameof(MSS_IC_NASIER),
                    descripcionColumna = "[PIC] Asiento Reversion",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 10
                };
            }
        }

        public static SAPColumna MSS_IC_NRECOM
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = INVOICE_TABLE,
                    nombreColumna = nameof(MSS_IC_NRECOM),
                    descripcionColumna = "[PIC] Nro Reconcilidacion",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 10
                };
            }
        }
        public static SAPColumna MSS_IC_NRATC
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = INVOICE_TABLE,
                    nombreColumna = nameof(MSS_IC_NRATC),
                    descripcionColumna = "[PIC] Asiento TC",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Numeric,
                    tablasapvinculada = SAPbobsCOM.UDFLinkedSystemObjectTypesEnum.ulJournalEntries,
                    tamano = 10
                };
            }
        }


        public static SAPColumna MSS_IC_ESTADO
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = INVOICE_TABLE,
                    nombreColumna = nameof(MSS_IC_ESTADO),
                    descripcionColumna = "[PIC] Estado Documento",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    valoresValidos = ListValues.LstEstadoFacturaIC,
                    tamano = 1
                };
            }
        }
    }
}
