using MSSAddOnIngresosCostos.formularios;
using MSSAddOnIngresosCostos.funciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.bfs
{
    public class UsuarioBF
    {
        public static string CATEGORIA = string.Format("{0} - {1}", Comunes.mNombreAddOn, "Configuración");
        public static SAPBusquedaFormateada MSST_GET_SERIES
        {
            get
            {
                return new SAPBusquedaFormateada()
                {
                    nombreQuery = nameof(MSST_GET_SERIES),
                    categoriaQuery = CATEGORIA,
                    scriptQueryHANA = Properties.Resources.BF_SQL_HANA_GET_SERIES,
                    scriptQuerySQL = Properties.Resources.BF_SQL_HANA_GET_SERIES,
                    formularioUID = FrmUsuario.frmUsuarioID,
                    elementoUID = "Item_11"
                };
            }
        }
    }
}
