using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;

namespace StarRECON.App_Class
{
    public class AppLog
    {
        // [dd-MM-yyyy hh:mm:ss aa][LOG_TYPE][LOG_SEVERITY][PAGE][SHORT ERROR MSG]: FULL DESCRIPTION OR CUSTOM
        private string logPath;
        private string logFullPath;
        private string logUserFileName;
        private string logB4FileName;
        private string logAppFileName;
        private string userId;
        private string userName;
        private string onPageName;
        private string onPageFileName;
        private string shortMsg;
        private string descOrCustomMsg;

        private string logString = "";

        public AppLog()
        {
            logPath = HttpContext.Current.Request.PhysicalApplicationPath + "Log\\";
            logB4FileName = DateTime.Now.ToString("dd-MMM-yyyy") + "_B4Logon.log";
            logAppFileName = DateTime.Now.ToString("dd-MMM-yyyy") + "_StarRECON_App.log";
            userId = "";
            userName = "";
        }

        public AppLog(string _userId, string _userName)
        {
            logPath = HttpContext.Current.Request.PhysicalApplicationPath + "Log\\";
            logUserFileName = DateTime.Now.ToString("dd-MMM-yyyy") + "_" + _userName + ".log";
            logB4FileName = DateTime.Now.ToString("dd-MMM-yyyy") + "_B4Logon.log";
            logAppFileName = DateTime.Now.ToString("dd-MMM-yyyy") + "_StarRECON_App.log";
        }

        public void Log(string logType, string logSeverity, string pageName, string shortMsg, string detail,  string _logFullPath=null)
        {
            logFullPath = (_logFullPath==null)?(logPath + ((userName == "") ? logB4FileName : logUserFileName)):_logFullPath;

            logString = "[" + DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt") + "][" + logType + "]["+logSeverity+"][" + pageName + "][" + shortMsg + "]: " + detail.Replace("\r\n", " ").Replace("\n", " ");

            if (IsFileLocked(new FileInfo(logFullPath)))
            {
                SystemLog(LogType.LOG_LOCKED, LogSeverity.L_SERVERITY_MEDIUM, "SystemLvl", "File Locked by Process", "The log file " + logFullPath + " is locked by some other process");
                Log(logType, logSeverity, pageName, shortMsg, detail, logFullPath + "_log");
            }
            else
            {
                File.AppendAllLines(logFullPath, new string[] { logString });
            }
        }

        public void SystemLog(string logType, string logSeverity, string pageName, string shortMsg, string detail, string _logFullPath = null)
        {
            logFullPath = (_logFullPath == null) ? (logPath + logAppFileName) : _logFullPath;

            logString = "[" + DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt") + "][" + logType + "][" + logSeverity + "][" + pageName + "][" + shortMsg + "]: " + detail.Replace("\r\n", " ").Replace("\n", " ");

            if (IsFileLocked(new FileInfo(logFullPath)))
            {
                SystemLog(logType, logSeverity, pageName, shortMsg, detail, logFullPath + "_log");
            }
            else
            {
                File.AppendAllLines(logFullPath, new string[] { logString });
            }
        }

        public class LogType
        {
            public static string LOG_UNKNOWN = "LOG_UNKNOWN";
            public static string LOG_NOTFOUND = "LOG_NOTFOUND";
            public static string LOG_HARDWARE = "LOG_HARDWARE";
            public static string LOG_UNAVAILABLE = "LOG_UNAVAILABLE";
            public static string LOG_LOCKED = "LOG_LOCKED"; // this is not related to user locked status.
            public static string LOG_ERROR = "LOG_ERROR";
            public static string LOG_WARNING = "LOG_WARNING";
            public static string LOG_DEBUG = "LOG_DEBUG";
            public static string LOG_TRACE = "LOG_TRACE";
        }

        public class LogSeverity
        {
            public static string L_SERVERITY_HIGH = "L_SERVERITY_HIGH";
            public static string L_SERVERITY_MEDIUM = "L_SERVERITY_MEDIUM";
            public static string L_SERVERITY_LOW = "L_SERVERITY_LOW";
            public static string L_SERVERITY_NONE = "L_SERVERITY_NONE";
        }

        private bool IsFileLocked(FileInfo file)
        {
            try
            {
                if (file.Exists)
                {
                    using (FileStream stream = file.Open(FileMode.Open, FileAccess.Read, FileShare.None))
                    {
                        stream.Close();
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (IOException)
            {
                return true;
            }
            return false;
        }

    }
}