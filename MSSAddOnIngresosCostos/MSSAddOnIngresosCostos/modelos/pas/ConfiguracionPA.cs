using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.pas
{
    public class ConfiguracionPA
    {
        //public static SAPProcAlmacenado MSS_IC_LST_PROV_COSTO { get {
        //        return new SAPProcAlmacenado(nameof(MSS_IC_LST_PROV_COSTO),
        //            Properties.Resources.MSS_IC_LST_PROV_COSTO,
        //            Properties.Resources.MSS_IC_LST_PROV_COSTO);
        //}}

        //public static SAPProcAlmacenado MSS_IC_LST_PROV_INGRESO
        //{
        //    get
        //    {
        //        return new SAPProcAlmacenado(nameof(MSS_IC_LST_PROV_INGRESO),
        //            Properties.Resources.MSS_IC_LST_PROV_INGRESO,
        //            Properties.Resources.MSS_IC_LST_PROV_INGRESO);
        //    }
        //}

        public static SAPProcAlmacenado MSS_IC_REP_PROV_ING_COS
        {
            get
            {
                return new SAPProcAlmacenado(nameof(MSS_IC_REP_PROV_ING_COS),
                    Properties.Resources.MSS_IC_REP_PROV_ING_COS,
                    Properties.Resources.MSS_IC_REP_PROV_ING_COS);
            }
        }

        public static SAPProcAlmacenado MSS_IC_REP_DET_PROV_ING_COS
        {
            get
            {
                return new SAPProcAlmacenado(nameof(MSS_IC_REP_DET_PROV_ING_COS),
                    Properties.Resources.MSS_IC_REP_DET_PROV_ING_COS,
                    Properties.Resources.MSS_IC_REP_DET_PROV_ING_COS);
            }
        }

        public static SAPProcAlmacenado MSS_IC_LST_ASIENTOS_FACT
        {
            get
            {
                return new SAPProcAlmacenado(nameof(MSS_IC_LST_ASIENTOS_FACT),
                    Properties.Resources.MSS_IC_LST_ASIENTOS_FACT,
                    Properties.Resources.MSS_IC_LST_ASIENTOS_FACT);
            }
        }

        public static SAPProcAlmacenado MSS_IC_LST_OPER_FACTURADO
        {
            get
            {
                return new SAPProcAlmacenado(nameof(MSS_IC_LST_OPER_FACTURADO),
                    Properties.Resources.MSS_IC_LST_OPER_FACTURADO,
                    Properties.Resources.MSS_IC_LST_OPER_FACTURADO);
            }
        }

        public static SAPProcAlmacenado MSS_IC_ACT_OPER_FACTURADO
        {
            get
            {
                return new SAPProcAlmacenado(nameof(MSS_IC_ACT_OPER_FACTURADO),
                    Properties.Resources.MSS_IC_ACT_OPER_FACTURADO,
                    Properties.Resources.MSS_IC_ACT_OPER_FACTURADO);
            }
        }

        public static SAPProcAlmacenado MSS_IC_LST_OPERACIONES
        {
            get
            {
                return new SAPProcAlmacenado(nameof(MSS_IC_LST_OPERACIONES),
                    Properties.Resources.MSS_IC_LST_OPERACIONES,
                    Properties.Resources.MSS_IC_LST_OPERACIONES);
            }
        }

        public static SAPProcAlmacenado MSS_IC_LST_OPERACIONES_PROV
        {
            get
            {
                return new SAPProcAlmacenado(nameof(MSS_IC_LST_OPERACIONES_PROV),
                    Properties.Resources.MSS_IC_LST_OPERACIONES_PROV,
                    Properties.Resources.MSS_IC_LST_OPERACIONES_PROV);
            }
        }

        public static SAPProcAlmacenado MSS_IC_LST_FACTURAS_OPERACIONES
        {
            get
            {
                return new SAPProcAlmacenado(nameof(MSS_IC_LST_FACTURAS_OPERACIONES),
                    Properties.Resources.MSS_IC_LST_FACTURAS_OPERACIONES,
                    Properties.Resources.MSS_IC_LST_FACTURAS_OPERACIONES);
            }
        }

        public static SAPProcAlmacenado MSS_IC_REP_DET_ERROR
        {
            get
            {
                return new SAPProcAlmacenado(nameof(MSS_IC_REP_DET_ERROR),
                    Properties.Resources.MSS_IC_REP_DET_ERROR,
                    Properties.Resources.MSS_IC_REP_DET_ERROR);
            }
        }

        public static SAPProcAlmacenado MSS_IC_REP_DET_PROVISION
        {
            get
            {
                return new SAPProcAlmacenado(nameof(MSS_IC_REP_DET_PROVISION),
                    Properties.Resources.MSS_IC_REP_DET_PROVISION,
                    Properties.Resources.MSS_IC_REP_DET_PROVISION);
            }
        }


        public static SAPProcAlmacenado MSS_IC_LST_OPERACIONES_PROVXENTRADA
        {
            get
            {
                return new SAPProcAlmacenado(nameof(MSS_IC_LST_OPERACIONES_PROVXENTRADA),
                    Properties.Resources.MSS_IC_LST_OPERACIONES_PROVXENTRADA,
                    Properties.Resources.MSS_IC_LST_OPERACIONES_PROVXENTRADA);
            }
        }

        //public static SAPProcAlmacenado MSS_IC_LST_OPER_DETALLE
        //{
        //    get
        //    {
        //        return new SAPProcAlmacenado(nameof(MSS_IC_LST_OPER_DETALLE),
        //            Properties.Resources.MSS_IC_LST_OPER_DETALLE,
        //            Properties.Resources.MSS_IC_LST_OPER_DETALLE);
        //    }
        //}
    }
}
