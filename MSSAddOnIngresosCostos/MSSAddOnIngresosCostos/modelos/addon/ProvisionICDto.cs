using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.addon
{
    public class ProvisionICDto
    {
        public static SAPTabla MSSIC_PINGCOS
        {
            get
            {
                return new SAPTabla(nameof(MSSIC_PINGCOS), "Provision Ingreso/Costo",
                    SAPbobsCOM.BoUTBTableType.bott_MasterData);
            }
        }

        //public static SAPTabla MSSIC_PINGCOS1
        //{
        //    get
        //    {
        //        return new SAPTabla(nameof(MSSIC_PINGCOS1), "Provision IC Detalle",
        //            SAPbobsCOM.BoUTBTableType.bott_MasterDataLines);
        //    }
        //}

        #region Columnas
        public class COLUMNAS_CABECERA
        {
            public static SAPColumna MSSIC_PERIO
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_PERIO),
                        descripcionColumna = "Periodo",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 50
                    };
                }
            }

            public static SAPColumna MSSIC_PROIC
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_PROIC),
                        descripcionColumna = "Provision Ingreso/Costo",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        valoresValidos = ListValues.LstProvision
                    };
                }
            }

            public static SAPColumna MSSIC_ESREG
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_ESREG),
                        descripcionColumna = "Estado Registro",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        valoresValidos = ListValues.LstEstadoReg
                    };
                }
            }

            public static SAPColumna MSSIC_NUMDO
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_NUMDO),
                        descripcionColumna = "Nro Documento",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 50
                    };
                }
            }

            public static SAPColumna MSSIC_NUMOP
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_NUMOP),
                        descripcionColumna = "ID Documento",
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
                        nombreTabla = MSSIC_PINGCOS.nombre,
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
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_FEDOC),
                        descripcionColumna = "Fecha Documento",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Date
                    };
                }
            }

            public static SAPColumna MSSIC_FEVUE
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_FEVUE),
                        descripcionColumna = "Fecha de vuelo",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Date
                    };
                }
            }

            public static SAPColumna MSSIC_FECONT
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_FECONT),
                        descripcionColumna = "Fecha Contabilizacion",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Date
                    };
                }
            }

            public static SAPColumna MSSIC_FEDEV
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_FEDEV),
                        descripcionColumna = "Fecha entrega/devol.",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Date
                    };
                }
            }

            public static SAPColumna MSSIC_MONED
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_MONED),
                        descripcionColumna = "Moneda",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        //valoresValidos = ListValues.LstMonedas
                    };
                }
            }

            public static SAPColumna MSSIC_BASEIN
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_BASEIN),
                        descripcionColumna = "Base Imp. Mon. Nacional",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                        subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                    };
                }
            }

            public static SAPColumna MSSIC_MONTON
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_MONTON),
                        descripcionColumna = "Monto Mon. Nacional",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                        subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                    };
                }
            }

            public static SAPColumna MSSIC_MOIGVN
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_MOIGVN),
                        descripcionColumna = "Impuesto Mon. Nacional",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                        subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                    };
                }
            }

            public static SAPColumna MSSIC_SAIGVN
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_SAIGVN),
                        descripcionColumna = "Impuesto Saldo Nacional",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                        subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                    };
                }
            }

            public static SAPColumna MSSIC_SALDON
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_SALDON),
                        descripcionColumna = "Saldo Mon. Nacional",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                        subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                    };
                }
            }

            public static SAPColumna MSSIC_BASEIE
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_BASEIE),
                        descripcionColumna = "Base Imp. Mon. Extrangera",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                        subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                    };
                }
            }

            public static SAPColumna MSSIC_MONTOE
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_MONTOE),
                        descripcionColumna = "Monto Mon. Extrangera",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                        subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                    };
                }
            }

            public static SAPColumna MSSIC_MOIGVE
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_MOIGVE),
                        descripcionColumna = "Impuesto Mon. Extrangera",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                        subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                    };
                }
            }

            public static SAPColumna MSSIC_SAIGVE
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_SAIGVE),
                        descripcionColumna = "Impuesto Saldo Extrangera",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                        subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                    };
                }
            }

            public static SAPColumna MSSIC_SALDOE
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_SALDOE),
                        descripcionColumna = "Saldo Mon. Extrangera",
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
                        nombreTabla = MSSIC_PINGCOS.nombre,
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
                        nombreTabla = MSSIC_PINGCOS.nombre,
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
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_NASIER),
                        descripcionColumna = "Numero Asiento Reversion",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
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
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_ESTAD),
                        descripcionColumna = "Estado",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        valoresValidos = ListValues.LstEstadosOC,
                        valorPorDefecto = ListValues.EST_SINP
                    };
                }
            }

            public static SAPColumna MSSIC_TDOCU
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_TDOCU),
                        descripcionColumna = "Tipo Documento",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_None,
                        valoresValidos = ListValues.LstTipoDocumento
                    };
                }
            }


            public static SAPColumna MSSIC_COMEN
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_COMEN),
                        descripcionColumna = "Comentario",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 250
                    };
                }
            }

            public static SAPColumna MSSIC_FECAN
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_FECAN),
                        descripcionColumna = "Fecha Cancelacion",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Date
                    };
                }
            }

            public static SAPColumna MSSIC_NRECOM
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_NRECOM),
                        descripcionColumna = "Numero Reconciliacion",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 50
                    };
                }
            }

            public static SAPColumna MSSIC_CODFA
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_CODFA),
                        descripcionColumna = "DocEntry Factura",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 20
                    };
                }
            }

            public static SAPColumna MSSIC_NROFA
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_NROFA),
                        descripcionColumna = "Numero Factura",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 20
                    };
                }
            }

            public static SAPColumna MSSIC_FOLFA
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_FOLFA),
                        descripcionColumna = "Folio Factura",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 50
                    };
                }
            }

            public static SAPColumna MSSIC_FECFA
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_FECFA),
                        descripcionColumna = "Fecha Factura",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Date
                    };
                }
            }

            public static SAPColumna MSSIC_USUDO
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_USUDO),
                        descripcionColumna = "Usuario Documento",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 50
                    };
                }
            }

            public static SAPColumna MSSIC_USUFA
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_USUFA),
                        descripcionColumna = "Usuario Factura",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 50
                    };
                }
            }

            public static SAPColumna MSSIC_VENCI
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_VENCI),
                        descripcionColumna = "Vencido",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        valoresValidos = ListValues.LstCheck,
                        valorPorDefecto = ListValues.C_NO
                    };
                }
            }

            public static SAPColumna MSSIC_CANCEL
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_CANCEL),
                        descripcionColumna = "Cancelado",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        valoresValidos = ListValues.LstCheck,
                        valorPorDefecto = ListValues.C_NO
                    };
                }
            }

            public static SAPColumna MSSIC_FREVE
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_FREVE),
                        descripcionColumna = "Fecha Reversion",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Date
                    };
                }
            }

            public static SAPColumna MSSIC_TPCAM
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_TPCAM),
                        descripcionColumna = "Tipo de Cambio",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                        subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Rate
                    };
                }
            }

            //public static SAPColumna MSSIC_MFSOL
            //{
            //    get
            //    {
            //        return new SAPColumna()
            //        {
            //            nombreTabla = MSSIC_PINGCOS.nombre,
            //            nombreColumna = nameof(MSSIC_MFSOL),
            //            descripcionColumna = "Monto Facturado SOL",
            //            tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
            //            subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
            //        };
            //    }
            //}

            //public static SAPColumna MSSIC_MFUSD
            //{
            //    get
            //    {
            //        return new SAPColumna()
            //        {
            //            nombreTabla = MSSIC_PINGCOS.nombre,
            //            nombreColumna = nameof(MSSIC_MFUSD),
            //            descripcionColumna = "Monto Facturado USD",
            //            tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
            //            subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
            //        };
            //    }
            //}

            public static SAPColumna MSSIC_DATFAC
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_DATFAC),
                        descripcionColumna = "Datos en Factura",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        valoresValidos = ListValues.LstCheck,
                        valorPorDefecto = ListValues.C_NO,
                        tamano = 1
                    };
                }
            }

            public static SAPColumna MSSIC_ASICAN
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_ASICAN),
                        descripcionColumna = "Asiento Provision Cancelada",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        valoresValidos = ListValues.LstCheck,
                        valorPorDefecto = ListValues.C_NO,
                        tamano = 1
                    };
                }
            }

            public static SAPColumna MSSIC_NCLPR
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_NCLPR),
                        descripcionColumna = "Nombre Socio Negocio",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 250
                    };
                }
            }

            public static SAPColumna MSSIC_CODART
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_CODART),
                        descripcionColumna = "Codigo Articulo",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 50
                    };
                }
            }

            public static SAPColumna MSSIC_DESART
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_DESART),
                        descripcionColumna = "Descripcion Articulo",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 250
                    };
                }
            }

            public static SAPColumna MSSIC_DIMEN1
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_DIMEN1),
                        descripcionColumna = "Dimension 1",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 50
                    };
                }
            }

            public static SAPColumna MSSIC_DIMEN2
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_DIMEN2),
                        descripcionColumna = "Dimension 2",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 50
                    };
                }
            }

            public static SAPColumna MSSIC_DIMEN3
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_DIMEN3),
                        descripcionColumna = "Dimension 3",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 50
                    };
                }
            }

            public static SAPColumna MSSIC_DIMEN4
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_DIMEN4),
                        descripcionColumna = "Dimension 4",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 50
                    };
                }
            }

            public static SAPColumna MSSIC_DIMEN5
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_DIMEN5),
                        descripcionColumna = "Dimension 5",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 50
                    };
                }
            }
            public static SAPColumna MSSIC_DESDIM
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_DESDIM),
                        descripcionColumna = "Dimensión 1 Descripción",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 250
                    };
                }
            }

            public static SAPColumna MSSIC_DESDIM2
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_DESDIM2),
                        descripcionColumna = "Dimensión 2 Descripción",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 250
                    };
                }
            }

            public static SAPColumna MSSIC_DESDIM3
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_DESDIM3),
                        descripcionColumna = "Dimensión 3 Descripción",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 250
                    };
                }
            }

            public static SAPColumna MSSIC_DESDIM4
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_DESDIM4),
                        descripcionColumna = "Dimensión 4 Descripción",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 250
                    };
                }
            }

            public static SAPColumna MSSIC_DESDIM5
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_DESDIM5),
                        descripcionColumna = "Dimensión 5 Descripción",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 250
                    };
                }
            }
            public static SAPColumna MSSIC_TIPMOV
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_TIPMOV),
                        descripcionColumna = "Tipo Movimiento",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 50
                    };
                }
            }

            public static SAPColumna MSSIC_CTACON
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_CTACON),
                        descripcionColumna = "Cuenta Contable",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 50
                    };
                }
            }

            public static SAPColumna MSSIC_COMDOC
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_COMDOC),
                        descripcionColumna = "Comentario Documento",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 250
                    };
                }
            }

            public static SAPColumna MSSIC_INCIGV
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_INCIGV),
                        descripcionColumna = "Incluye IGV?",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        valoresValidos = ListValues.LstCheck
                    };
                }
            }

            public static SAPColumna MSSIC_ERROR
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_ERROR),
                        descripcionColumna = "Mensaje Error",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Memo,
                        subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_None
                    };
                }
            }

            public static SAPColumna MSSIC_FACHIS
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_FACHIS),
                        descripcionColumna = "Factura Historica",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        tamano = 250
                    };
                }
            }

            public static SAPColumna MSSIC_REPROV
            {
                get
                {
                    return new SAPColumna()
                    {
                        nombreTabla = MSSIC_PINGCOS.nombre,
                        nombreColumna = nameof(MSSIC_REPROV),
                        descripcionColumna = "Reprovisionar?",
                        tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                        valoresValidos = ListValues.LstCheck,
                        valorPorDefecto = ListValues.C_NO,
                        tamano = 1
                    };
                }
            }
        }


        //public class COLUMNAS_DETALLE1
        //{
        //    public static SAPColumna MSSIC_CODFA
        //    {
        //        get
        //        {
        //            return new SAPColumna()
        //            {
        //                nombreTabla = MSSIC_PINGCOS1.nombre,
        //                nombreColumna = nameof(MSSIC_CODFA),
        //                descripcionColumna = "DocEntry Factura",
        //                tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
        //                tamano = 20
        //            };
        //        }
        //    }

        //    public static SAPColumna MSSIC_NROFA
        //    {
        //        get
        //        {
        //            return new SAPColumna()
        //            {
        //                nombreTabla = MSSIC_PINGCOS1.nombre,
        //                nombreColumna = nameof(MSSIC_NROFA),
        //                descripcionColumna = "Numero Factura",
        //                tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
        //                tamano = 20
        //            };
        //        }
        //    }

        //    public static SAPColumna MSSIC_FOLFA
        //    {
        //        get
        //        {
        //            return new SAPColumna()
        //            {
        //                nombreTabla = MSSIC_PINGCOS1.nombre,
        //                nombreColumna = nameof(MSSIC_FOLFA),
        //                descripcionColumna = "Folio Factura",
        //                tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
        //                tamano = 50
        //            };
        //        }
        //    }

        //    public static SAPColumna MSSIC_FECFA
        //    {
        //        get
        //        {
        //            return new SAPColumna()
        //            {
        //                nombreTabla = MSSIC_PINGCOS1.nombre,
        //                nombreColumna = nameof(MSSIC_FECFA),
        //                descripcionColumna = "Fecha Factura",
        //                tipoColumna = SAPbobsCOM.BoFieldTypes.db_Date
        //            };
        //        }
        //    }

        //    public static SAPColumna MSSIC_USUFA
        //    {
        //        get
        //        {
        //            return new SAPColumna()
        //            {
        //                nombreTabla = MSSIC_PINGCOS1.nombre,
        //                nombreColumna = nameof(MSSIC_USUFA),
        //                descripcionColumna = "Usuario Factura",
        //                tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
        //                tamano = 50
        //            };
        //        }
        //    }

        //    public static SAPColumna MSSIC_NASIER
        //    {
        //        get
        //        {
        //            return new SAPColumna()
        //            {
        //                nombreTabla = MSSIC_PINGCOS1.nombre,
        //                nombreColumna = nameof(MSSIC_NASIER),
        //                descripcionColumna = "Numero Asiento Reversion",
        //                tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
        //                tamano = 50
        //            };
        //        }
        //    }

        //    public static SAPColumna MSSIC_FREVE
        //    {
        //        get
        //        {
        //            return new SAPColumna()
        //            {
        //                nombreTabla = MSSIC_PINGCOS1.nombre,
        //                nombreColumna = nameof(MSSIC_FREVE),
        //                descripcionColumna = "Fecha Reversion",
        //                tipoColumna = SAPbobsCOM.BoFieldTypes.db_Date
        //            };
        //        }
        //    }            
        //}        

        #endregion

        #region UDO
        public static SAPUDO UDO_MSSIC_PINGCOS
        {
            get
            {
                return new SAPUDO()
                {
                    codigo = nameof(MSSIC_PINGCOS),
                    nombre = "UDO Prov. Costo",
                    nombreTabla = MSSIC_PINGCOS.nombre,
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
