using MSSAddOnIngresosCostos.formularios;
using MSSAddOnIngresosCostos.funciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.bfs
{
    public class ConfiguracionBF
    {
        public static string CATEGORIA = string.Format("{0} - {1}", Comunes.mNombreAddOn, "Configuración");
        public static SAPBusquedaFormateada MSST_CONSULTA_TEST { get {
            return new SAPBusquedaFormateada()
            {
                nombreQuery = nameof(MSST_CONSULTA_TEST),
                categoriaQuery = CATEGORIA,
                scriptQueryHANA = Properties.Resources.BF_HANA_QUERY_EJEMPLO,
                scriptQuerySQL = Properties.Resources.BF_SQL_QUERY_EJEMPLO,
                formularioUID = FrmConfiguracion.FORM_CONFIGURACION_ID,
                elementoUID = FrmConfiguracion.TXT_INFO1
            };}
        }
    }
}
