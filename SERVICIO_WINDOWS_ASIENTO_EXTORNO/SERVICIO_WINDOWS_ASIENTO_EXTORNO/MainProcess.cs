using RestSharp;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.bl;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.connection;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.dao;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO
{
    public class MainProcess
    {
        public static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public static Connection mConn;

        public void ejecutarProcesos()
        {
            try
            {
                log.Info("[INI] Inicio");
                mConn = Connection.Instance;
                if (mConn.datosValidos)
                {
                    DirectoryDAO.createDirectoryLocal(mConn.pathJSONLog);
                    log.Info("[INI] cargar sociedades");
                    List<CompanyBean> lstsociedades = CompanyDAO.obtenerSociedades();
                    foreach (CompanyBean sociedad in lstsociedades)
                    {
                        AdministrationBean decimalessap = AdministrationDAO.obtenerDecimalesSAP(sociedad);

                        log.Info("[INI] Obtener Periodos" + sociedad.base_datos);
                        string periodos = ProvisionICBL.ObtenerPeriodos(sociedad);
                        if (periodos != "")
                        {
                            log.Info("[INI] Iniciar Sesion" + sociedad.base_datos);
                            string SessionId = string.Empty, RouteId = string.Empty;
                            IRestResponse loginResp = LoginDAO.iniciarSesion(sociedad, MainProcess.mConn.urlServiceLayer);

                            if (loginResp.StatusCode == HttpStatusCode.OK)
                            {                                
                                sociedad.inSession = true;
                                SessionId = loginResp.Cookies[0].Value.ToString();
                                RouteId = loginResp.Cookies[1].Value.ToString();
                                sociedad.sessionId = SessionId;
                                sociedad.routeId = RouteId;

                                log.Info("[INI] Proceso" + sociedad.base_datos);                                

                                AddOnConfigBean addonconfig = AddOnConfigDAO.obtenerConfiguracion(MainProcess.mConn.urlGetAddOnConfig + "?database=" + sociedad.base_datos);

                                //proceso Cancelaciones y Vencidos
                                ProcesarOperacionesCanceladasVencidas(sociedad, periodos, decimalessap, addonconfig);

                                //proceso Factura
                                ProcesarOperacionesFacturadas(sociedad, periodos, decimalessap, addonconfig);

                            }
                            else
                            {
                                log.Error("Login Failed >" + sociedad.descripcion + " > " + loginResp.Content);
                            }
                        }

                        log.Info("[FIN]Cerrar sesion" + sociedad.base_datos);
                        if (sociedad.inSession && !string.IsNullOrEmpty(sociedad.sessionId)
                                   && !string.IsNullOrEmpty(sociedad.routeId))
                        {
                            LoginDAO.cerrarSesion(sociedad.sessionId, sociedad.routeId, mConn.BaseUrl);
                            sociedad.inSession = false;
                        }
                    }

                    //SocioNegocio.registrarSociosEnSAP(sociedad);
                    //OrdenVenta.registrarOrdenesEnSAP(sociedad);
                    //PagoRecibido.registrarPagosEnSAP(sociedad);
                    //Incidencia.registrarIncidenciasEnSAP(sociedad);
                    //Devolucion.registrarDevolucionesEnSAP(sociedad);
                    //NotaCredito.registrarNotasCreditoEnSAP(sociedad);

                    //if (sociedad.inSession && !string.IsNullOrEmpty(sociedad.sessionId)
                    //    && !string.IsNullOrEmpty(sociedad.routeId))
                    //{
                    //    LoginDAO.cerrarSesion(sociedad.sessionId, sociedad.routeId, mConn.BaseUrl);
                    //    sociedad.inSession = false;
                    //}
                    //    }
                    //}
                }
                else
                {
                    log.Info("[INI] No se pudo cargar el archivo de conexion");
                }
            }
            catch (Exception e)
            {
                log.Error("MainProcess > " + e.Message);
            }
        }

        public bool ProcesarOperacionesFacturadas(CompanyBean sociedad, string periodos, AdministrationBean decimalessap, AddOnConfigBean addonconfig)
        {
            bool respuesta = true;
            try
            {
                log.Info("[INI] Actualizar - Procesar Operaciones Facturadas");
                ProvisionICBL.ProcesarOperacionFact(sociedad, periodos, decimalessap, addonconfig);

                respuesta = true;
            }
            catch (Exception e)
            {
                log.Error("MainProcess > " + e.Message);
                respuesta = false;
            }

            return respuesta;
        }

        public bool ProcesarOperacionesCanceladasVencidas(CompanyBean sociedad, string periodos, AdministrationBean decimalessap, AddOnConfigBean addonconfig)
        {
            bool respuesta = true;
            try
            {
                log.Info("[INI] Validar Facturas Historicas Canceladas");
                ProvisionICBL.ValidarFacturasHistoricasPrepProvision(sociedad, periodos); ;

                log.Info("[INI] Actualizar Facturas Canceladas");
                ProvisionICBL.CancelarAsientoReconciliacionFactura(sociedad, periodos, decimalessap);

                log.Info("[INI] Actualizar Operaciones Canceladas");
                ProvisionICBL.ActualizarOperacionCanceladas(sociedad, periodos);

                log.Info("[INI] Crear Asientos Cancelado Vencido");
                ProvisionICBL.CrearAsientoRevVencidoSAP(sociedad, periodos, decimalessap, addonconfig);

                respuesta = true;
            }
            catch (Exception e)
            {
                log.Error("MainProcess > " + e.Message);
                respuesta = false;
            }

            return respuesta;
        }
    }
}
