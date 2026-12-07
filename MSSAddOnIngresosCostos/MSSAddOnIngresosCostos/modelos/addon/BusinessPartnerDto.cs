using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.addon
{
    public class BusinessPartnerDto
    {
        public const string BUSINESS_PARTNER_TABLE = "OCRD";
        public static SAPColumna MSS_IDB89
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = BUSINESS_PARTNER_TABLE,
                    nombreColumna = nameof(MSS_IDB89),
                    descripcionColumna = "ID del sistema Core de B89",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 20
                };
            }
        }

        public static SAPColumna MSS_IDCOND
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = BUSINESS_PARTNER_TABLE,
                    nombreColumna = nameof(MSS_IDCOND),
                    descripcionColumna = "ID del sistema Conductor",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 20
                };
            }
        }

        public static SAPColumna MSS_IDONB
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = BUSINESS_PARTNER_TABLE,
                    nombreColumna = nameof(MSS_IDONB),
                    descripcionColumna = "ID estado OnBoarding",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 20
                };
            }
        }

        public static SAPColumna MSS_REF
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = BUSINESS_PARTNER_TABLE,
                    nombreColumna = nameof(MSS_REF),
                    descripcionColumna = "Estado referido",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    //valoresValidos = ListValues.LstEstadoReferidos,
                    //valorPorDefecto = ListValues.ESTADO_REFERIDO_NINGUNO,
                    tamano = 5
                };
            }
        }

        public static SAPColumna MSS_TIRE
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = BUSINESS_PARTNER_TABLE,
                    nombreColumna = nameof(MSS_TIRE),
                    descripcionColumna = "ID B89 del Titular de referido",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 20
                };
            }
        }

        public static SAPColumna MSS_NOCA
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = BUSINESS_PARTNER_TABLE,
                    nombreColumna = nameof(MSS_NOCA),
                    descripcionColumna = "Nombre de campaña",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 100
                };
            }
        }
    }
}
