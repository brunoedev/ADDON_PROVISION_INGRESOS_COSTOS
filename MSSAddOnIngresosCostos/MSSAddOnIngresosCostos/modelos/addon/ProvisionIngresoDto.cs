using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.addon
{
    public class ProvisionIngresoDto
    {
        public static SAPTabla MSSIC_PINGRE
        {
            get
            {
                return new SAPTabla(nameof(MSSIC_PINGRE), "Provision Ingreso",
                    SAPbobsCOM.BoUTBTableType.bott_MasterData);
            }
        }

        public static SAPTabla MSSIC_PINGRE1
        {
            get
            {
                return new SAPTabla(nameof(MSSIC_PINGRE1), "Provision Ingreso Oper.",
                    SAPbobsCOM.BoUTBTableType.bott_MasterDataLines);
            }
        }

        public static SAPTabla MSSIC_PINGRE2
        {
            get
            {
                return new SAPTabla(nameof(MSSIC_PINGRE2), "Provision Ingreso Coment.",
                    SAPbobsCOM.BoUTBTableType.bott_MasterDataLines);
            }
        }

        public static SAPTabla MSSIC_PINGRE3
        {
            get
            {
                return new SAPTabla(nameof(MSSIC_PINGRE3), "Provision Ingreso Asientos",
                    SAPbobsCOM.BoUTBTableType.bott_MasterDataLines);
            }
        }

        #region Columnas
        //CABECERA
        public static SAPColumna MSSIC_MONE
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE.nombre,
                    nombreColumna = nameof(MSSIC_MONE),
                    descripcionColumna = "Moneda",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    //valoresValidos = ListValues.LstMonedas,
                    //valorPorDefecto = ListValues.SOL
                };
            }
        }

        public static SAPColumna MSSIC_TCAM
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE.nombre,
                    nombreColumna = nameof(MSSIC_TCAM),
                    descripcionColumna = "Tipo Cambio",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }

        //public static SAPColumna MSSIC_CTAG
        //{
        //    get
        //    {
        //        return new SAPColumna()
        //        {
        //            nombreTabla = MSSIC_PINGRE.nombre,
        //            nombreColumna = nameof(MSSIC_CTAG),
        //            descripcionColumna = "Cuenta Gasto",
        //            tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
        //            tamano = 50
        //        };
        //    }
        //}

        public static SAPColumna MSSIC_FASI
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE.nombre,
                    nombreColumna = nameof(MSSIC_FASI),
                    descripcionColumna = "Fecha Asiento",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Date
                };
            }
        }
        //OPERACIONES
        public static SAPColumna MSSIC_NUMOP
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_NUMOP),
                    descripcionColumna = "Nro Operacion",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_CCLIE
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_CCLIE),
                    descripcionColumna = "Codigo Proveedor",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 250
                };
            }
        }

        public static SAPColumna MSSIC_FEDOC
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_FEDOC),
                    descripcionColumna = "Fecha Documento",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Date
                };
            }
        }

        public static SAPColumna MSSIC_CURRE
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_CURRE),
                    descripcionColumna = "Moneda",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    //valoresValidos = ListValues.LstMonedas
                };
            }
        }

        public static SAPColumna MSSIC_MONTO1
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_MONTO1),
                    descripcionColumna = "Monto Moneda 1",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }

        public static SAPColumna MSSIC_MOIGV1
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_MOIGV1),
                    descripcionColumna = "Impuesto Moneda 1",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }

        public static SAPColumna MSSIC_SALDO1
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_SALDO1),
                    descripcionColumna = "Saldo Moneda 1",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }

        public static SAPColumna MSSIC_MONTO2
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_MONTO2),
                    descripcionColumna = "Monto Moneda 2",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }

        public static SAPColumna MSSIC_MOIGV2
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_MOIGV2),
                    descripcionColumna = "Impuesto Moneda 2",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }

        public static SAPColumna MSSIC_SALDO2
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_SALDO2),
                    descripcionColumna = "Saldo Moneda 2",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }

        public static SAPColumna MSSIC_PROCE
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_PROCE),
                    descripcionColumna = "Procesar",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    valoresValidos = ListValues.LstCheck,
                    valorPorDefecto = ListValues.C_NO
                };
            }
        }

        public static SAPColumna MSSIC_NASIE
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_NASIE),
                    descripcionColumna = "Numero Asiento",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_NASIER
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_NASIER),
                    descripcionColumna = "Numero Asiento Reversion",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_TOPER
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_TOPER),
                    descripcionColumna = "Tipo Operacion",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_None,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_ESTAD
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_ESTAD),
                    descripcionColumna = "Estado",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    valoresValidos = ListValues.LstEstadosOC,
                    valorPorDefecto = ListValues.EST_SINP
                };
            }
        }

        public static SAPColumna MSSIC_CCOS1
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_CCOS1),
                    descripcionColumna = "Centro Costo 1",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_CCOS2
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_CCOS2),
                    descripcionColumna = "Centro Costo 2",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_CCOS3
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_CCOS3),
                    descripcionColumna = "Centro Costo 3",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_CCOS4
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_CCOS4),
                    descripcionColumna = "Centro Costo 4",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_CCOS5
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_CCOS5),
                    descripcionColumna = "Centro Costo 5",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_PROYE
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE1.nombre,
                    nombreColumna = nameof(MSSIC_PROYE),
                    descripcionColumna = "Proyecto",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }
        //NO PROVISIONADOS
        public static SAPColumna MSSIC_NNUMOP
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE2.nombre,
                    nombreColumna = nameof(MSSIC_NNUMOP),
                    descripcionColumna = "Nro Operacion",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_NCCLIE
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE2.nombre,
                    nombreColumna = nameof(MSSIC_NCCLIE),
                    descripcionColumna = "Codigo Proveedor",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 250
                };
            }
        }

        public static SAPColumna MSSIC_NFEDOC
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE2.nombre,
                    nombreColumna = nameof(MSSIC_NFEDOC),
                    descripcionColumna = "Fecha Documento",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Date
                };
            }
        }

        public static SAPColumna MSSIC_NMONTO
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE2.nombre,
                    nombreColumna = nameof(MSSIC_NMONTO),
                    descripcionColumna = "Monto",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }

        public static SAPColumna MSSIC_NSALDO
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE2.nombre,
                    nombreColumna = nameof(MSSIC_NSALDO),
                    descripcionColumna = "Saldo",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }

        public static SAPColumna MSSIC_NCOMEN
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE2.nombre,
                    nombreColumna = nameof(MSSIC_NCOMEN),
                    descripcionColumna = "Comentario",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 250
                };
            }
        }

        //ASIENTOS
        public static SAPColumna MSSIC_ANUMOP
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE3.nombre,
                    nombreColumna = nameof(MSSIC_ANUMOP),
                    descripcionColumna = "Nro Operacion",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }
        public static SAPColumna MSSIC_CUCSN
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PINGRE3.nombre,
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
                    nombreTabla = MSSIC_PINGRE3.nombre,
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
                    nombreTabla = MSSIC_PINGRE3.nombre,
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
                    nombreTabla = MSSIC_PINGRE3.nombre,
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
                    nombreTabla = MSSIC_PINGRE3.nombre,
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
                    nombreTabla = MSSIC_PINGRE3.nombre,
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
                    nombreTabla = MSSIC_PINGRE3.nombre,
                    nombreColumna = nameof(MSSIC_CREMN),
                    descripcionColumna = "Credito MN",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }
        #endregion

        #region UDO
        public static SAPUDO UDO_MSSIC_PINGRE
        {
            get
            {
                return new SAPUDO()
                {
                    codigo = nameof(MSSIC_PINGRE),
                    nombre = "UDO Prov. Ingreso",
                    nombreTabla = MSSIC_PINGRE.nombre,
                    tipoObjeto = SAPbobsCOM.BoUDOObjType.boud_MasterData,
                    nombreTablasDetalle = new string[] { MSSIC_PINGRE1.nombre, MSSIC_PINGRE2.nombre, MSSIC_PINGRE3.nombre },
                    habilitarBuscar = SAPbobsCOM.BoYesNoEnum.tYES,
                    habilitarEliminar = SAPbobsCOM.BoYesNoEnum.tYES
                };
            }
        }
        #endregion
    }
}
