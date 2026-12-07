using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO
{
    public partial class Main : ServiceBase
    {
        private const double STARTUP_TIME = 9000;
        private const double CYCLE_INTERVAL = 9000;
        private Timer timer;
        private MainProcess main;

        public Main()
        {
            InitializeComponent();

            //if (main == null)
            //    main = new MainProcess();
            //main.ejecutarProcesos();
        }

        protected override void OnStart(string[] args)
        {
            timer = new Timer(STARTUP_TIME);
            timer.Interval = CYCLE_INTERVAL;
            timer.AutoReset = false;
            timer.Elapsed += new ElapsedEventHandler(timer_Elapsed);
            timer.Enabled = true;
        }

        public void timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {

                if (sender != null)
                    timer.Enabled = false;


                if (main == null)
                    main = new MainProcess();

                main.ejecutarProcesos();
            }
            catch (Exception ex)
            {
                MainProcess.log.Error(ex.Message);
            }
            finally
            {
                if (sender != null)
                    timer.Enabled = true;

            }


         
        }

        protected override void OnStop()
        {
            timer.Dispose();
            main = null;
        }
    }
}
