using MSSAddOnIngresosCostos.modelos;
using MSSAddOnIngresosCostos.modelos.sap;
using System;

namespace MSSAddOnIngresosCostos.funciones
{
    public class MenuAddOn
    {
        public const string MENU_PRINCIPAL_SAP = "43520";
        public const string MENU_GESTION_SAP = "3328";
        public const string MENU_VENTAS_SAP = "2048";
        public const string MENU_VENTAS_INFORMES_SAP = "12800";
        public const string MENU_SOCIOS_NEGOCIO_SAP = "43535";
        public const string MENU_PRINCIPAL_ADDON = "MnuAddOnICD";
        public const string SUB_MENU_CONFIGURACION = "SMnuConf";

        public const string Menu_Buscar = "1281";
        public const string Menu_Crear = "1282";
        public const string Registro_Datos_Siguiente = "1288";
        public const string Registro_Datos_Anterior = "1289";
        public const string Primer_Registro_Datos = "1290";
        public const string Ultimo_Registro_Datos = "1291";
        public const string Actualizar_Registro = "1304";

        //Menú click derecho
        public const string Menu_AgregarLinea = "mnu_AgregarLinea";
        public const string Menu_EliminarLinea = "mnu_EliminarLinea";
        public const string Menu_AgregarLineaDescripcion = "Agregar fila";
        public const string Menu_EliminarLineaDescripcion = "Eliminar fila";

        public MenuAddOn()
        {
            MenuFinal.lstMenus().ForEach(m => CrearMenu(m));
        }

        public static void CrearMenu(SAPMenu menu)
        {
            SAPbouiCOM.MenuItem oMenuItem = null;
            SAPbouiCOM.Menus oMenus = null;

            try
            {
                string uniqueId = menu.menuUID;
                oMenuItem = Aplicacion.SBO_Application.Menus.Item(menu.menuPadreUID);
                oMenus = oMenuItem.SubMenus;

                if (oMenus.Exists(uniqueId))
                    oMenus.RemoveEx(uniqueId);

                SAPbouiCOM.MenuCreationParams oCreationPackage = null;
                oCreationPackage = ((SAPbouiCOM.MenuCreationParams)(Aplicacion.SBO_Application.CreateObject(SAPbouiCOM.BoCreatableObjectType.cot_MenuCreationParams)));
                oCreationPackage.Type = menu.tipo;
                oCreationPackage.UniqueID = uniqueId;
                oCreationPackage.String = menu.decripcion;
                oCreationPackage.Enabled = menu.habilitado;

                if (!string.IsNullOrEmpty(menu.imagePath))
                    oCreationPackage.Image = string.Format("{0}recursos\\{1}",
                        System.AppDomain.CurrentDomain.BaseDirectory, menu.imagePath);

                oMenus.AddEx(oCreationPackage);
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                Comunes.LiberarObjetoGenerico(oMenuItem);
                Comunes.LiberarObjetoGenerico(oMenus);
            }
        }
    }
}
