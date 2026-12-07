using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.addon
{
    public class VehiculoDto
    {
        //tablas
        public static SAPTabla MSS_VEHI
        {
            get
            {
                return new SAPTabla(nameof(MSS_VEHI), "MSS Vehiculo",
                    SAPbobsCOM.BoUTBTableType.bott_MasterData);
            }
        }

        public static SAPTabla MSS_VEHI1
        {
            get
            {
                return new SAPTabla(nameof(MSS_VEHI1), "MSS Vehiculo - Det1",
                    SAPbobsCOM.BoUTBTableType.bott_MasterDataLines);
            }
        }

        //campos
        public static SAPColumna MSS_NROSERIE
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSS_VEHI.nombre,
                    nombreColumna = nameof(MSS_NROSERIE),
                    descripcionColumna = "Serie",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSS_ARTICULO
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = nameof(MSS_VEHI),
                    nombreColumna = nameof(MSS_ARTICULO),
                    descripcionColumna = "Artículo SAP",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSS_COD_DUENIO
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = nameof(MSS_VEHI1),
                    nombreColumna = nameof(MSS_COD_DUENIO),
                    descripcionColumna = "Código dueño",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSS_NOM_DUENIO
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = nameof(MSS_VEHI1),
                    nombreColumna = nameof(MSS_NOM_DUENIO),
                    descripcionColumna = "Nombre dueño",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 100
                };
            }
        }

        //udo
        public static SAPUDO UDO_MSS_VEHI
        {
            get
            {
                return new SAPUDO()
                {
                    codigo = nameof(MSS_VEHI),
                    nombre = "UDO Vehiculos",
                    nombreTabla = MSS_VEHI.nombre,
                    tipoObjeto = SAPbobsCOM.BoUDOObjType.boud_MasterData,
                    nombreTablasDetalle = new string[] { MSS_VEHI1.nombre }
                };
            }
        }
    }
}
