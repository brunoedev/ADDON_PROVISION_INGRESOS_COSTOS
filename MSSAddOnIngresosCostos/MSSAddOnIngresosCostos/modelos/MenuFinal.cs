using MSSAddOnIngresosCostos.funciones;
using MSSAddOnIngresosCostos.modelos.sap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos
{
    public class MenuFinal
    {
        public static List<SAPMenu> lstMenus()
        {
            var lstMenus = new List<SAPMenu>();

            var menuPrincipal = new SAPMenu("menuIC", "1536", "AddOn Prov. Ingresos/Gastos", -1);
            menuPrincipal.tipo = SAPbouiCOM.BoMenuType.mt_POPUP;
            lstMenus.Add(menuPrincipal);

            var menuConfig = new SAPMenu("menuConfig", "menuIC", "Configuración", -2);
            menuConfig.tipo = SAPbouiCOM.BoMenuType.mt_STRING;
            lstMenus.Add(menuConfig);

            //var menuVEN = new SAPMenu("menuRVenc", "menuIC", "Reporte Vencidos", -3);
            //menuVEN.tipo = SAPbouiCOM.BoMenuType.mt_STRING;
            //lstMenus.Add(menuVEN);

            var menuCosto = new SAPMenu("menuCosto", "menuIC", "Provision Gastos", -4);
            menuCosto.tipo = SAPbouiCOM.BoMenuType.mt_POPUP;
            lstMenus.Add(menuCosto);

            var menuIngreso = new SAPMenu("menuIngreso", "menuIC", "Provision Ingresos",-5);
            menuIngreso.tipo = SAPbouiCOM.BoMenuType.mt_POPUP;
            lstMenus.Add(menuIngreso);

            //var menuRE = new SAPMenu("menuRError", "menuIC", "Reporte Errores", -6);
            //menuRE.tipo = SAPbouiCOM.BoMenuType.mt_STRING;
            //lstMenus.Add(menuRE);

            //var menuPC = new SAPMenu("menuPCosto", "menuCosto", "Procesar Costos", -10);
            //menuPC.tipo = SAPbouiCOM.BoMenuType.mt_STRING;
            //lstMenus.Add(menuPC);

            var menuRC = new SAPMenu("menuRCosto", "menuCosto", "Reporte Gastos", -20);
            menuRC.tipo = SAPbouiCOM.BoMenuType.mt_STRING;
            lstMenus.Add(menuRC);

            var menuPI = new SAPMenu("menuPIngreso", "menuIngreso", "Procesar Ingresos", -30);
            menuPI.tipo = SAPbouiCOM.BoMenuType.mt_STRING;
            lstMenus.Add(menuPI);

            //var menuRev = new SAPMenu("menuRevAsi", "menuIngreso", "Revertir Asientos", -40);
            //menuRev.tipo = SAPbouiCOM.BoMenuType.mt_STRING;
            //lstMenus.Add(menuRev);

            //var menuReporte = new SAPMenu("menuReporte", "menuIC", "Reportes", 3);
            //menuReporte.tipo = SAPbouiCOM.BoMenuType.mt_POPUP;
            //lstMenus.Add(menuReporte);

            var menuRI = new SAPMenu("menuRIngreso", "menuIngreso", "Reporte Ingresos", -50);
            menuRI.tipo = SAPbouiCOM.BoMenuType.mt_STRING;
            lstMenus.Add(menuRI);

                        

            return lstMenus;
        }
    }
}
