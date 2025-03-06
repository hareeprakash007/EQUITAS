using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StarRECON
{
    public class AppLog
    {
        private string appLogPath="";

        public AppLog()
        {

        }

        public void SetLogPath(string logPath)
        {
            logPath = appLogPath;
        }

        public void Log(string logType, string errorMsg)
        {

        }

        /* 
         * --  App Log Path 
         *  LOG_TYPE:
         *  
         *  ERROR
         *  WARNING
         *  UNHANDLED
         *  
         * 
         */

        public class LOG_TYPE
        {
            public static string ERROR="ERROR";
            public static string WARNING = "WARNING";
            public static string UNHANDLED = "UNHANDLED";
        }
    }
}