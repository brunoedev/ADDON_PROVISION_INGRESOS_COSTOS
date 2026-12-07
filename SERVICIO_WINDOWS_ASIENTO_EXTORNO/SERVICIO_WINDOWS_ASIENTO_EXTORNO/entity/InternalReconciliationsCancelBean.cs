using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity
{
    public class InternalReconciliationsCancelBean
    {        
        public Internalreconciliationparams InternalReconciliationParams { get; set; }                
    }

    public class Internalreconciliationparams
    {
        public string ReconNum { get; set; }
    }
}
