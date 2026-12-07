using MSSAddOnIngresosCostos.funciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MSSAddOnIngresosCostos
{
    static class Program
    {
        [STAThread]
        static void Main()
        {  
            try
            {
                Aplicacion application = new Aplicacion();
                application.iniciarConexion();

                GC.KeepAlive(application);
                Application.Run();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Application.Exit();
            }
        }
    }
}
