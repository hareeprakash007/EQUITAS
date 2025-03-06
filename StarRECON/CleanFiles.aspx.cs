using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StarRECON
{
    public partial class CleanFiles : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
             string ExtractFilesPath = Server.MapPath(@"Files\Extraction\");
             string UploadFilesPath = Server.MapPath(@"Files\Upload\");

             if (Directory.Exists(ExtractFilesPath))
             {
                 Directory.Delete(ExtractFilesPath, true);
             }

             if (Directory.Exists(UploadFilesPath))
             {
                 Directory.Delete(UploadFilesPath, true);
             }
            
             
        }
    }
}