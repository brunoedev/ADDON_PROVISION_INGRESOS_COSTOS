using SERVICIO_WINDOWS_ASIENTO_EXTORNO.helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.connection
{
    public class Connection
    {
        private string FILE_CONFIG = "\\conexion.xml";
        private static readonly Lazy<Connection> mConnection = new Lazy<Connection>(() => new Connection());

        private Connection()
        {
            initialize();
        }

        public static Connection Instance
        {
            get
            {
                return mConnection.Value;
            }
        }

        private void initialize()
        {
            try
            {
                XDocument connectionXML = XDocument.Load(File.OpenRead(AppDomain.CurrentDomain.BaseDirectory + FILE_CONFIG));

                var xmlURLs = (from op in connectionXML.Descendants("HANA")
                               select new
                               {
                                   BaseUrl = op.Element("BaseUrl").Value,
                                   urlServiceLayer = op.Element("UrlServiceLayer").Value,

                                   //urlGetEmpresa = op.Element("GetEmpresa").Value,
                                   //urlGetOrdenVenta = op.Element("GetOrdenVenta").Value,
                                   //urlGetPagoRecibido = op.Element("GetPagoRecibido").Value,
                                   //urlGetSocioNegocio = op.Element("GetSocioNegocio").Value,
                                   //urlGetIncidencia = op.Element("GetIncidencia").Value,
                                   //urlGetUbicaciones = op.Element("GetUbicaciones").Value,
                                   //urlGetDevolucion = op.Element("GetDevolucion").Value,
                                   //urlGetNotaCredito = op.Element("GetNotaCredito").Value,
                                   //urlGetCotizacion = op.Element("GetCotizacion").Value,

                                   urlGetPeriodo = op.Element("GetPeriodo").Value,
                                   //urlGetProvisionCosto = op.Element("GetProvisionCosto").Value,
                                   //urlGetProvisionIngreso = op.Element("GetProvisionIngreso").Value,
                                   urlGetUpdateAsientoRev = op.Element("GetUpdateAsientoRev").Value,
                                   urlGetUpdateAsiento = op.Element("GetUpdateAsiento").Value,
                                   urlGetUpdateOperFact = op.Element("GetUpdateOperFact").Value,
                                   urlGetUpdateOpeCan = op.Element("GetUpdateOpeCan").Value,
                                   urlGetUpdateOpeCanReprovisionar = op.Element("GetUpdateOpeCanReprovisionar").Value,
                                   urlGetSelectOpeCan = op.Element("GetSelectOpeCan").Value,
                                   urlUpdateOpeCanxCode = op.Element("GetUpdateOpeCanxCode").Value,
                                   urlGetAsientoVencido = op.Element("GetAsientoVencido").Value,
                                   urlGetAsientoExtorno = op.Element("GetAsientoExtorno").Value,
                                   urlGetAsientoDetalle = op.Element("GetAsientoDetalle").Value,
                                   urlGetProvisionIC = op.Element("GetProvisionIC").Value,
                                   urlGetSelectOperFact = op.Element("GetSelectOperFact").Value,
                                   urlGetUpdateFactNota = op.Element("GetUpdateFactNota").Value,
                                   urlGetSelectFactNota = op.Element("GetSelectFactNota").Value,
                                   urlGetselectAdministration = op.Element("GetselectAdministration").Value,
                                   urlGetSelectOperFactCancel = op.Element("GetSelectOperFactCancel").Value,
                                   urlGetselectAccountCode = op.Element("GetselectAccountCode").Value,
                                   urlGetSelectRate = op.Element("GetSelectRate").Value,
                                   urlGetSelectRatexFecha = op.Element("GetSelectRatexFecha").Value,
                                   urlGetAsientoCancelado = op.Element("GetAsientoCancelado").Value,
                                   urlGetAddOnConfig = op.Element("GetAddOnConfig").Value,
                                   urlGetUpdateOperError = op.Element("GetUpdateOperError").Value,
                                   urlGetSelectFactPreProvision = op.Element("GetSelectFactPreProvision").Value,
                                   urlGetSelectItemsFact = op.Element("GetSelectItemsFact").Value,
                                   RevertirXVencimiento = op.Element("RevertirXVencimiento").Value,
                                   //urlPatchOrdenVenta = op.Element("PatchOrdenVenta").Value,
                                   //urlPatchPagoRecibido = op.Element("PatchPagoRecibido").Value,
                                   //urlPatchSocioNegocio = op.Element("PatchSocioNegocio").Value,
                                   //urlPatchIncidencia = op.Element("PatchIncidencia").Value,
                                   //urlPatchUbicacion = op.Element("PatchUbicacion").Value,
                                   //urlPatchDevolucion = op.Element("PatchDevolucion").Value,
                                   //urlPatchNotaCredito = op.Element("PatchNotaCredito").Value,
                                   //urlPatchCotizacion = op.Element("PatchCotizacion").Value,

                                   //urlValidarOV = op.Element("ValidarOrden").Value,
                                   //urlValidarPR = op.Element("ValidarPago").Value,
                                   //urlValidarBP = op.Element("ValidarSocio").Value,
                                   //urlValidarAC = op.Element("ValidarIncidencia").Value,
                                   //urlValidarRT = op.Element("ValidarDevolucion").Value,
                                   //urlValidarNC = op.Element("ValidarNotaCredito").Value,
                                   //urlValidarCT = op.Element("ValidarCotizacion").Value,

                                   jsonLog = op.Element("Json").Value
                               }).Single();

                this.BaseUrl = xmlURLs.BaseUrl;
                this.urlServiceLayer = xmlURLs.urlServiceLayer;

                //this.urlGetEmpresa = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetEmpresa;
                //this.urlGetOrdenVenta = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetOrdenVenta;
                //this.urlGetPagoRecibido = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetPagoRecibido;
                //this.urlGetSocioNegocio = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetSocioNegocio;
                //this.urlGetIncidencia = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetIncidencia;
                //this.urlGetUbicaciones = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetUbicaciones;
                //this.urlGetDevolucion = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetDevolucion;
                //this.urlGetNotaCredito = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetNotaCredito;
                //this.urlGetCotizacion = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetCotizacion;


                this.urlGetPeriodo = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetPeriodo;
                //this.urlGetProvisionCosto = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetProvisionCosto;
                //this.urlGetProvisionIngreso = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetProvisionIngreso;
                this.urlGetUpdateAsientoRev = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetUpdateAsientoRev;
                this.urlGetUpdateAsiento = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetUpdateAsiento;
                this.urlGetUpdateOperFact = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetUpdateOperFact;
                this.urlGetUpdateOpeCan = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetUpdateOpeCan;
                this.urlGetUpdateOpeCanReprovisionar = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetUpdateOpeCanReprovisionar;
                this.urlGetSelectOpeCan = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetSelectOpeCan;
                this.urlUpdateOpeCanxCode = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlUpdateOpeCanxCode;
                this.urlGetAsientoVencido = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetAsientoVencido;
                this.urlGetAsientoExtorno = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetAsientoExtorno;
                this.urlGetAsientoDetalle = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetAsientoDetalle;
                this.urlGetProvisionIC = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetProvisionIC;
                this.urlGetSelectOperFact = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetSelectOperFact;
                this.urlGetUpdateFactNota = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetUpdateFactNota;
                this.urlGetSelectFactNota = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetSelectFactNota;
                this.urlGetselectAdministration = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetselectAdministration;
                this.urlGetSelectOperFactCancel = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetSelectOperFactCancel;
                this.urlGetSelectRate = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetSelectRate;
                this.urlGetSelectRatexFecha = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetSelectRatexFecha;
                this.urlGetselectAccountCode = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetselectAccountCode;
                this.urlGetAsientoCancelado = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetAsientoCancelado;
                this.urlGetSelectItemsFact = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetSelectItemsFact;
                //this.urlPatchOrdenVenta = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlPatchOrdenVenta;
                //this.urlPatchPagoRecibido = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlPatchPagoRecibido;
                //this.urlPatchSocioNegocio = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlPatchSocioNegocio;
                //this.urlPatchIncidencia = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlPatchIncidencia;
                //this.urlPatchUbicacion = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlPatchUbicacion;
                //this.urlPatchDevolucion = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlPatchDevolucion;
                //this.urlPatchNotaCredito = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlPatchNotaCredito;
                //this.urlPatchCotizacion = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlPatchCotizacion;
                this.urlGetAddOnConfig = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetAddOnConfig;
                this.urlGetUpdateOperError = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetUpdateOperError;
                this.urlGetSelectFactPreProvision = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlGetSelectFactPreProvision;
                this.RevertirXVencimiento = xmlURLs.RevertirXVencimiento;
                this.pathJSONLog = xmlURLs.jsonLog;
                //this.urlValidarOrdenVenta = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlValidarOV;
                //this.urlValidarPagoRecibido = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlValidarPR;
                //this.urlValidarSocioNegocio = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlValidarBP;
                //this.urlValidarIncidencia = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlValidarAC;
                //this.urlValidarDevolucion = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlValidarRT;
                //this.urlValidarNotaCredito = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlValidarNC;
                //this.urlValidarCotizacion = Util.castURL(this.BaseUrl, "/") + xmlURLs.urlValidarCT;

                this.datosValidos = true;
            }
            catch (Exception ex)
            {
                this.datosValidos = false;
                MainProcess.log.Error("Error en archivo de conexión", ex);
            }
        }

        public bool datosValidos { get; set; }
        public string BaseUrl { get; set; }
        public string urlServiceLayer { get; set; }
        public string urlGetselectAccountCode { get; set; }
        //public string urlGetEmpresa { get; set; }
        //public string urlGetOrdenVenta { get; set; }
        //public string urlGetPagoRecibido { get; set; }
        //public string urlGetSocioNegocio { get; set; }
        //public string urlGetIncidencia { get; set; }
        //public string urlGetUbicaciones { get; set; }
        //public string urlGetDevolucion { get; set; }
        //public string urlGetNotaCredito { get; set; }
        //public string urlGetCotizacion { get; set; }

        public string urlGetPeriodo { get; set; }
        //public string urlGetProvisionCosto { get; set; }
        //public string urlGetProvisionIngreso { get; set; }
        public string urlGetUpdateAsientoRev { get; set; }
        public string urlGetUpdateAsiento { get; set; }
        public string urlGetUpdateOperFact { get; set; }
        public string urlGetUpdateOpeCan { get; set; }
        public string urlGetSelectOpeCan { get; set; }
        public string urlUpdateOpeCanxCode { get; set; }
        public string urlGetUpdateOpeCanReprovisionar { get; set; }
        public string urlGetAsientoVencido { get; set; }
        public string urlGetAsientoExtorno { get; set; }
        public string urlGetAsientoDetalle { get; set; }
        public string urlGetProvisionIC { get; set; }
        public string urlGetSelectOperFact { get; set; }
        public string urlGetUpdateFactNota { get; set; }
        public string urlGetSelectFactNota { get; set; }
        public string urlGetselectAdministration { get; set; }
        public string urlGetSelectOperFactCancel { get; set; }
        public string urlGetSelectRate { get; set; }
        public string urlGetSelectRatexFecha { get; set; }
        public string urlGetAsientoCancelado { get; set; }
        public string urlGetSelectFactPreProvision { get; set; }
        public string urlGetSelectItemsFact { get; set; }
        //public string urlPatchOrdenVenta { get; set; }
        //public string urlPatchPagoRecibido { get; set; }
        //public string urlPatchSocioNegocio { get; set; }
        //public string urlPatchIncidencia { get; set; }
        //public string urlPatchUbicacion { get; set; }
        //public string urlPatchDevolucion { get; set; }
        //public string urlPatchNotaCredito { get; set; }
        //public string urlPatchCotizacion { get; set; }

        //public string urlValidarOrdenVenta { get; set; }
        //public string urlValidarPagoRecibido { get; set; }
        //public string urlValidarSocioNegocio { get; set; }
        //public string urlValidarIncidencia { get; set; }
        //public string urlValidarDevolucion { get; set; }
        //public string urlValidarNotaCredito { get; set; }
        //public string urlValidarCotizacion { get; set; }
        public string urlGetAddOnConfig { get; set; }
        public string urlGetUpdateOperError { get; set; }
        public string pathJSONLog { get; set; }
        public string RevertirXVencimiento { get; set; }
    }
}
