using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.addon
{
    public class ProvisionReporteDto
    {
        public static SAPTabla MSSIC_PREPOR
        {
            get
            {
                return new SAPTabla(nameof(MSSIC_PREPOR), "Provision IC Reporte",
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
                    nombreTabla = MSSIC_PREPOR.nombre,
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
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_CCLPR),
                    descripcionColumna = "Codigo Socio",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_DCLPR
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_DCLPR),
                    descripcionColumna = "Rason Social Socio",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 200
                };
            }
        }

        public static SAPColumna MSSIC_FEDOC
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_FEDOC),
                    descripcionColumna = "Fecha Documento",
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
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_MONED),
                    descripcionColumna = "Moneda",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    //valoresValidos = ListValues.LstMonedas
                };
            }
        }

        public static SAPColumna MSSIC_MONTO
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_MONTO),
                    descripcionColumna = "Monto",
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
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_SALDO),
                    descripcionColumna = "Saldo",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Float,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_Price
                };
            }
        }

        public static SAPColumna MSSIC_NASIE
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_NASIE),
                    descripcionColumna = "Asiento",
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
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_NASIER),
                    descripcionColumna = "Asiento Reversion",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_PROCE
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_PROCE),
                    descripcionColumna = "Procesar",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    valoresValidos = ListValues.LstCheck,
                    valorPorDefecto = ListValues.C_NO
                };
            }
        }

        public static SAPColumna MSSIC_COMEN
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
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
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_TDOCU),
                    descripcionColumna = "Tipo Documento",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_None,
                    valoresValidos = ListValues.LstTipoDocumento
                };
            }
        }

        public static SAPColumna MSSIC_ESTAD
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_ESTAD),
                    descripcionColumna = "Estado",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    valoresValidos = ListValues.LstEstadosOC,
                    valorPorDefecto = ListValues.EST_SINP
                };
            }
        }

        public static SAPColumna MSSIC_COMEN2
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_COMEN2),
                    descripcionColumna = "Comentario 2",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 250
                };
            }
        }

        //public static SAPColumna Codesb
        //{
        //    get
        //    {
        //        return new SAPColumna()
        //        {
        //            nombreTabla = MSSIC_PREPOR.nombre,
        //            nombreColumna = nameof(Codesb),
        //            descripcionColumna = "Filtro",
        //            tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
        //            tamano = 50
        //        };
        //    }
        //}

        public static SAPColumna MSSIC_DOCNUM
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_DOCNUM),
                    descripcionColumna = "Num. Documento",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_USUARIO
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_USUARIO),
                    descripcionColumna = "Usu. Negocio",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 100
                };
            }
        }

        public static SAPColumna MSSIC_DSCRIP
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_DSCRIP),
                    descripcionColumna = "Referencia3",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 150
                };
            }
        }

        public static SAPColumna MSSIC_CTAMAY
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_CTAMAY),
                    descripcionColumna = "Cta. Mayor",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_FECONT
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_FECONT),
                    descripcionColumna = "Fec. Contable",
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
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_FEDEV),
                    descripcionColumna = "Fec. Devolución",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Date
                };
            }
        }

        public static SAPColumna MSSIC_OCRCD
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_OCRCD),
                    descripcionColumna = "Dimensión 1",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_OCRCD2
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_OCRCD2),
                    descripcionColumna = "Dimensión 2",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_OCRCD3
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_OCRCD3),
                    descripcionColumna = "Dimensión 3",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_OCRCD4
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_OCRCD4),
                    descripcionColumna = "Dimensión 4",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_OCRCD5
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_OCRCD5),
                    descripcionColumna = "Dimensión 5",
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
                    nombreTabla = MSSIC_PREPOR.nombre,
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
                    nombreTabla = MSSIC_PREPOR.nombre,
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
                    nombreTabla = MSSIC_PREPOR.nombre,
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
                    nombreTabla = MSSIC_PREPOR.nombre,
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
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_DESDIM5),
                    descripcionColumna = "Dimensión 5 Descripción",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 250
                };
            }
        }
        public static SAPColumna MSSIC_PROJC
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_PROJC),
                    descripcionColumna = "Proyecto",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_REF1
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_REF1),
                    descripcionColumna = "Referencia 1",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 100
                };
            }
        }

        public static SAPColumna MSSIC_REF2
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_REF2),
                    descripcionColumna = "Referencia 2",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 100
                };
            }
        }

        public static SAPColumna MSSIC_REF3
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_REF3),
                    descripcionColumna = "Referencia 3",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 100
                };
            }
        }

        public static SAPColumna MSSIC_NRECOM
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_NRECOM),
                    descripcionColumna = "Numero Reconciliacion",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }
        public static SAPColumna MSSIC_NRARV
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_NRARV),
                    descripcionColumna = "[PIC] Asiento Rev",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Numeric,
                    tamano = 10
                };
            }
        }
        
        public static SAPColumna MSSIC_NRATC
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_NRATC),
                    descripcionColumna = "[PIC] Asiento TC",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Numeric,
                    tamano = 10
                };
            }
        }


        public static SAPColumna MSSIC_CODFA
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_CODFA),
                    descripcionColumna = "DocEntry Factura",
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
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_FOLFA),
                    descripcionColumna = "Folio Factura",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 20
                };
            }
        }

        public static SAPColumna MSSIC_FECFA
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_FECFA),
                    descripcionColumna = "Fecha Factura",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Date
                };
            }
        }

        public static SAPColumna MSSIC_USUFA
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_USUFA),
                    descripcionColumna = "Usuario Factura",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_CODART
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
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
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_DESART),
                    descripcionColumna = "Descripcion Articulo",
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
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_TIPMOV),
                    descripcionColumna = "Tipo Movimiento",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSIC_FECPRO
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_FECPRO),
                    descripcionColumna = "Fecha Provision",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Date
                };
            }
        }

        public static SAPColumna MSSIC_PERIO
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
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
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_PROIC),
                    descripcionColumna = "Provision Ingreso/Costo",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    valoresValidos = ListValues.LstProvision
                };
            }
        }

        public static SAPColumna MSSIC_ERROR
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSIC_PREPOR.nombre,
                    nombreColumna = nameof(MSSIC_ERROR),
                    descripcionColumna = "Mensaje Error",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Memo,
                    subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_None
                };
            }
        }
        #endregion

        #region UDO
        public static SAPUDO UDO_MSSIC_PREPOR
        {
            get
            {
                return new SAPUDO()
                {
                    codigo = nameof(MSSIC_PREPOR),
                    nombre = "UDO Report Prov IC",
                    nombreTabla = MSSIC_PREPOR.nombre,
                    tipoObjeto = SAPbobsCOM.BoUDOObjType.boud_MasterData,
                    nombreTablasDetalle = new string[] {  },
                    habilitarBuscar = SAPbobsCOM.BoYesNoEnum.tYES,
                    habilitarEliminar = SAPbobsCOM.BoYesNoEnum.tYES
                };
            }
        }
        #endregion
    }
}
