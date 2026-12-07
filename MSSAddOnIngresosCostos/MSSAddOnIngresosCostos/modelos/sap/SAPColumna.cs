using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos
{
    public class SAPColumna
    {
        public SAPColumna()
        {
            nombreTabla = string.Empty;
            nombreColumna = string.Empty;
            valoresValidos = new Dictionary<string, string>();
            valorPorDefecto = string.Empty;
            tablaVinculada = string.Empty;
            subtipoColumna = SAPbobsCOM.BoFldSubTypes.st_None;
            obligatorio = SAPbobsCOM.BoYesNoEnum.tNO;
            tablasapvinculada = SAPbobsCOM.UDFLinkedSystemObjectTypesEnum.ulNone;
            tamano = 10;
        }

        public string nombreTabla { get; set; }
        public string nombreColumna { get; set; }
        public string descripcionColumna { get; set; }
        public SAPbobsCOM.BoFieldTypes tipoColumna { get; set; }
        public int tamano { get; set; }
        public SAPbobsCOM.UDFLinkedSystemObjectTypesEnum tablasapvinculada { get; set; }
        public SAPbobsCOM.BoFldSubTypes subtipoColumna { get; set; }
        public SAPbobsCOM.BoYesNoEnum obligatorio { get; set; }
        public Dictionary<string, string> valoresValidos { get; set; }
        public string valorPorDefecto { get; set; }
        public string tablaVinculada { get; set; }
    }
}
