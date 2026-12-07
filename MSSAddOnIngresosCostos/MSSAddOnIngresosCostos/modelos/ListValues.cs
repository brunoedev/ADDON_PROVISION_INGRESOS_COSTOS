using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos
{
    public class ListValues
    {
        //XSJS
        public static string RUTA_XSJS_DOCUMENTOS = "http://ecs-dbs-atsa:8000/MSS_PROV/service/addon/selectDocumentos.xsjs?";
        public static string RUTA_XSJS_DOCUMENTOSENTRADA = "http://ecs-dbs-atsa:8000/MSS_PROV/service/addon/selectDocumentosEntrada.xsjs?";
        public static string RUTA_XSJS_FACTURAS = "http://ecs-dbs-atsa:8000/MSS_PROV/service/addon/selectFacturas.xsjs?";

        public static string STATUS_SUCCESS = "Success";
        public static string STATUS_ERROR = "Error";

        public static string C_SI = "Y";
        public static string C_NO = "N";
        public static string TA_APC = "APC";
        public static string TA_ARC = "ARC";
        public static string TA_API = "API";
        public static string TA_ARI = "ARI";
        public static string EST_SINP = "S";
        public static string EST_PROC = "P";
        public static string EST_FACT = "F";
        public static string EST_REVE = "R";
        public static string EST_CANC = "C";
        public static string EST_TODO = "T";
        //public static string EST_FPARCIAL = "X";
        //public static string SOL = "SOL";//"S/";
        //public static string USD = "USD";//"US$";
        public static string PI = "I";
        public static string PC = "C";
        public static string REG_N = "N";
        public static string REG_A = "A";
        public static string REG_E = "E";
        public static string TD_ENTRADA = "CEM";
        public static string TD_ENTREGA = "IEM";
        public static string TD_SOLDEV = "CSD";
        public static string TD_DEVOLUCION = "ISD";

        //cta exterior / local relacionado
        public static string P_LOCALREL = "101";
        public static string P_EXTERREL = "102";
        public static string C_LOCALREL = "100";
        public static string C_EXTERREL = "104";

        //Estado Factura Provision
        public static string E_PENDIENTE = "S";
        public static string E_PROCESADO = "P";
        public static string E_CANCELADO = "C";

        public static Dictionary<string, string> LstEstadoFacturaIC = new Dictionary<string, string>
        {
            {E_PENDIENTE, "Pendiente" },
            {E_PROCESADO, "Procesado" },
            {E_CANCELADO, "Cancelado" }
        };


        public static Dictionary<string, string> LstTipoDocumento = new Dictionary<string, string>
        {
            {TD_ENTRADA, "Entrada Merc." },
            {TD_ENTREGA, "Entrega Merc." },
            {TD_SOLDEV, "Sol. Devolucion" },
            {TD_DEVOLUCION, "Sol. Devolucion" }
        };

        public static Dictionary<string, string> LstCheck = new Dictionary<string, string>
        {
            {C_SI, "Si" },
            {C_NO, "No" }
        };

        public static Dictionary<string, string> LstTipoAsientoIC = new Dictionary<string, string>
        {
            {TA_APC, "Asiento de Provisión de Costo" },
            {TA_ARC, "Extorno de Provisión de Costo" },
            {TA_API, "Asiento de Provisión de Ingreso" },
            {TA_ARI, "Extorno de Provisión de Ingreso" }
        };

        public static Dictionary<string, string> LstEstadosOC = new Dictionary<string, string>
        {
            {EST_SINP, "Pendiente" },
            {EST_PROC, "Procesado" },
            {EST_FACT, "Pendiente Revertir" },
            {EST_REVE, "Revertido" },
            {EST_CANC, "Cancelado" },
            {EST_TODO, "Todos" }
        };
        //public static Dictionary<string, string> LstMonedas = new Dictionary<string, string>
        //{
        //    {SOL, "SOL" },
        //    {USD, "USD" }
        //};

        public static Dictionary<string, string> LstProvision = new Dictionary<string, string>
        {
            {PI, "Ingresos" },
            {PC, "Costos" }            
        };

        public static Dictionary<string, string> LstEstadoReg = new Dictionary<string, string>
        {
            {REG_N, "Nuevo" },
            {REG_A, "Actualizar" },
            {REG_E, "Eliminar" }
        };
    }
}
