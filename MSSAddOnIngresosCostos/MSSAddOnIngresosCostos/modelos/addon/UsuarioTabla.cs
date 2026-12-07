using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.addon
{
    public class UsuarioTabla
    {
        public static SAPTabla MSSRG_USUARIO
        {
            get
            {
                return new SAPTabla(nameof(MSSRG_USUARIO), "MSSRG Usuario",
                    SAPbobsCOM.BoUTBTableType.bott_MasterData);
            }
        }

        public static SAPTabla MSSRG_USUARIO1
        {
            get
            {
                return new SAPTabla(nameof(MSSRG_USUARIO1), "MSSRG Usuario Almacen",
                    SAPbobsCOM.BoUTBTableType.bott_MasterDataLines);
            }
        }

        #region Columnas
        public static SAPColumna MSSRG_PWD
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSRG_USUARIO.nombre,
                    nombreColumna = nameof(MSSRG_PWD),
                    descripcionColumna = "Password",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Numeric,
                    tamano = 6
                };
            }
        }

        public static SAPColumna MSSRG_PERFIL
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSRG_USUARIO.nombre,
                    nombreColumna = nameof(MSSRG_PERFIL),
                    descripcionColumna = "Perfil",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSRG_SERIE
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSRG_USUARIO.nombre,
                    nombreColumna = nameof(MSSRG_SERIE),
                    descripcionColumna = "Serie",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSRG_CODALM
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSRG_USUARIO1.nombre,
                    nombreColumna = nameof(MSSRG_CODALM),
                    descripcionColumna = "Codigo Almacen",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 50
                };
            }
        }

        public static SAPColumna MSSRG_DESALM
        {
            get
            {
                return new SAPColumna()
                {
                    nombreTabla = MSSRG_USUARIO1.nombre,
                    nombreColumna = nameof(MSSRG_DESALM),
                    descripcionColumna = "Descripcion Almacen",
                    tipoColumna = SAPbobsCOM.BoFieldTypes.db_Alpha,
                    tamano = 100
                };
            }
        }
        #endregion

        #region UDO
        public static SAPUDO UDO_MSSRG_USU
        {
            get
            {
                return new SAPUDO()
                {
                    codigo = nameof(MSSRG_USUARIO),
                    nombre = "UDO Vehiculos",
                    nombreTabla = MSSRG_USUARIO.nombre,
                    tipoObjeto = SAPbobsCOM.BoUDOObjType.boud_MasterData,
                    nombreTablasDetalle = new string[] { MSSRG_USUARIO1.nombre },
                    habilitarBuscar = SAPbobsCOM.BoYesNoEnum.tYES,
                    habilitarEliminar = SAPbobsCOM.BoYesNoEnum.tYES
                };
            }
        }
        #endregion
    }
}
