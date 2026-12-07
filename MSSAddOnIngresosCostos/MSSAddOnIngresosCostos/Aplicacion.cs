using MSSAddOnIngresosCostos.funciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MSSAddOnIngresosCostos
{
    public class Aplicacion
    {
        private static SAPbouiCOM.SboGuiApi _GuiApi { get; set; }
        public static readonly log4net.ILog log = 
            log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public static SAPbouiCOM.Application SBO_Application;
        public static SAPbobsCOM.Company SBO_Company;
        public static readonly Dictionary<string, IForm> addonForms;

        static Aplicacion()
        {
            addonForms = new Dictionary<string, IForm>();
        }

        public bool iniciarConexion()
        {
            var res = true;
            try
            {
                String[] args = System.Environment.GetCommandLineArgs();
                String connectionString = String.Empty;

                if (args.Count() > 1)
                {
                    _GuiApi = new SAPbouiCOM.SboGuiApi();
                    _GuiApi.Connect(args[1]);
                    SBO_Application = _GuiApi.GetApplication(-1);
                }

                SBO_Company = SBO_Application.Company.GetDICompany();

                EventosAplicacion.inicializarFiltros();
                SBO_Application.AppEvent += new SAPbouiCOM._IApplicationEvents_AppEventEventHandler(EventosAplicacion.application_AppEvent);
                SBO_Application.MenuEvent += new SAPbouiCOM._IApplicationEvents_MenuEventEventHandler(EventosAplicacion.application_MenuEvent);
                SBO_Application.ItemEvent += new SAPbouiCOM._IApplicationEvents_ItemEventEventHandler(EventosAplicacion.application_ItemEvent);
                SBO_Application.FormDataEvent += new SAPbouiCOM._IApplicationEvents_FormDataEventEventHandler(EventosAplicacion.application_FormDataEvent);
                SBO_Application.RightClickEvent += new SAPbouiCOM._IApplicationEvents_RightClickEventEventHandler(EventosAplicacion.application_RightClickEvent);
               

                var oCulture = (System.Globalization.CultureInfo)System.Threading.Thread.CurrentThread.CurrentCulture.Clone();
                oCulture.NumberFormat.NumberDecimalSeparator = SBO_Company.GetCompanyService().GetAdminInfo().DecimalSeparator;
                oCulture.NumberFormat.NumberGroupSeparator = SBO_Company.GetCompanyService().GetAdminInfo().ThousandsSeparator;
                System.Threading.Thread.CurrentThread.CurrentCulture = oCulture;

                // Una vez obtenida la conexión se inicia la verificación de la versión y estructura de datos
                BarraEstado.mostrarMensajeExito("Conexión establecida. Verificando estructura de datos...");
                new EstructuraDatos();
                BarraEstado.mostrarMensajeExito("Registrando elementos de menú...");
                new MenuAddOn();
                BarraEstado.mostrarMensajeExito("AddOn Iniciado correctamente.");
            }
            catch (Exception ex)
            {
                res = false;
                log.Error(ex);
                MessageBox.Show(ex.Message);
            }

            return res;
        }

    }
}
