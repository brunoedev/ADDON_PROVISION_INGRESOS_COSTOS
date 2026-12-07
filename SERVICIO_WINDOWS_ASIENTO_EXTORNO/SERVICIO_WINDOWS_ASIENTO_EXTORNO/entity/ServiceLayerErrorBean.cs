using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity
{
    public class ServiceLayerErrorBean
    {

        //public class Rootobject
        //{
        //    public Error error { get; set; }
        //}
        public Error error { get; set; }
        public class Error
        {
            public int code { get; set; }
            public Message message { get; set; }
        }

        public class Message
        {
            public string lang { get; set; }
            public string value { get; set; }
        }

    }
}
