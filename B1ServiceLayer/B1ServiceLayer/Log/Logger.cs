using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace B1ServiceLayer.Log
{
    public static class Logger
    {
        //private static readonly log4net.ILog log =
        //    log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        static log4net.ILog log = null;
        public static void LogError(String message, Type type)
        {
            //log4net.Config.XmlConfigurator.Configure();
            log = log4net.LogManager.GetLogger(type);
            log4net.Config.XmlConfigurator.ConfigureAndWatch(new System.IO.FileInfo(AppDomain.CurrentDomain.BaseDirectory + "log4net.config"));
            log.Info(message);
        }
    }
}
