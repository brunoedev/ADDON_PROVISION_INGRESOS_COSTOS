using MSSAddOnIngresosCostos.entity;
using System;
using System.Collections.Generic;
using System.Deployment.Application;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.funciones
{
    // Funciones que se comparten entre Formularios, Clases y métodos
    public class Comunes
    {
        public static string mVersionAddOn
        {
            get
            {
                return Assembly.GetExecutingAssembly().GetName().Version.ToString();
            }
        }

        public static string mNombreAddOn
        {
            get
            {
                return FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).ProductName;
            }
        }

        public static string mDescripcionAddOn
        {
            get
            {
                return FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).Comments;
            }
        }

        public static SAPbouiCOM.Form createForm(string resource, string formName)
        {
            SAPbouiCOM.Form mForm = null;

            try
            {
                SAPbouiCOM.FormCreationParams fCreationParams = Aplicacion.SBO_Application.CreateObject(SAPbouiCOM.BoCreatableObjectType.cot_FormCreationParams);
                fCreationParams.XmlData = resource;
                fCreationParams.FormType = formName;
                fCreationParams.UniqueID = formName + DateTime.Now.ToString("hhmmssfff");

                mForm = Aplicacion.SBO_Application.Forms.AddEx(fCreationParams);
                mForm.Settings.Enabled = true;
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError("Error creando formulario " + formName + ". Excepción :" + ex.Message);
            }

            return mForm;
        }

        public static void LiberarObjetoGenerico(Object objeto)
        {
            try
            {
                if (objeto != null)
                {
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(objeto);
                    GC.Collect();
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
                Aplicacion.log.Error(ex);
            }
        }

        public static DateTime SetFechaHora(string fecha, string hora)
        {
            DateTime resutl = DateTime.Now;

            if (fecha != "" && hora != "")
            {
                resutl = DateTime.ParseExact(fecha + " " + hora.PadLeft(4, '0'), "yyyyMMdd HHmm", null);
            }

            return resutl;
        }

        public static Decimal SetDecimal(string numero)
        {
            Decimal resultado = 0;

            if (numero != "")
            {
                resultado = Convert.ToDecimal(numero);
            }

            return resultado;
        }

        public static Int32 SetInteger(string numero)
        {
            Int32 resultado = 0;

            if (numero != "")
            {
                resultado = Convert.ToInt32(numero);
            }

            return resultado;
        }

        public static string SetCentroCostoDescripcion(List<CentroCostoDE> lstCentroCosto, string code)
        {
            string descripcion = "";
            try
            {
                if(lstCentroCosto.Count > 0 && code != "")
                {
                    descripcion = lstCentroCosto.Where(o => o.code == code).Select(x => x.descripcion).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
                Aplicacion.log.Error(ex);
            }
            return descripcion;
        }
    }
}
