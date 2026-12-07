using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.funciones
{
    public class BarraEstado
    {
        public static void mostrarMensajeExito(string mensaje)
        {
            try
            {
                Aplicacion.SBO_Application.StatusBar.SetText(string.Format("[{0}] {1}",
                    Comunes.mNombreAddOn, mensaje), 
                    SAPbouiCOM.BoMessageTime.bmt_Medium,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Success);
            }
            catch (Exception ex)
            {
                Aplicacion.log.Error(ex);
            }
        }
        public static void mostrarMensaje(string mensaje)
        {
            try
            {
                Aplicacion.SBO_Application.SetStatusBarMessage(string.Format("[{0}] {1}",
                    Comunes.mNombreAddOn, mensaje), 
                    SAPbouiCOM.BoMessageTime.bmt_Medium, false);
            }
            catch (Exception ex)
            {
                Aplicacion.log.Error(ex);
            }
        }

        public static void mostrarError(string error)
        {
            try
            {
                Aplicacion.log.Error(error);
                Aplicacion.SBO_Application.SetStatusBarMessage(string.Format("[{0}] {1}",
                    Comunes.mNombreAddOn, error),
                    SAPbouiCOM.BoMessageTime.bmt_Medium);
            }
            catch (Exception ex)
            {
                Aplicacion.log.Error(ex);
            }
        }
        public static void mostrarError(Exception excepcion)
        {
            try
            {
                Aplicacion.log.Error(excepcion);
                Aplicacion.SBO_Application.SetStatusBarMessage(string.Format("[{0}] {1}",
                    Comunes.mNombreAddOn, excepcion.Message), 
                    SAPbouiCOM.BoMessageTime.bmt_Medium);
            }
            catch (Exception ex)
            {
                Aplicacion.log.Error(ex);
            }
        }
    }
}
