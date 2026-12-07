using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormSistemaCore.entidades
{
    public class ResponseET<T>
    {
        public string ResponseStatus { get; set; }
        public string ResponseType { get; set; }
        public int ResponseCount { get; set; }
        public List<T> Response { get; set; }
    }
}
