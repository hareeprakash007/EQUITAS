<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RptViewer.aspx.cs" Inherits="StarRecon.RptViewer" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <link href="Style/Style.css" rel="stylesheet" type="text/css" />
    <title></title>
    <style type="text/css">
        body
        {
            margin-left: 0px;
            margin-top: 0px;
            margin-right: 0px;
            margin-bottom: 0px;
        }
    </style>
    <script type="text/javascript" language="javascript">
        
    </script>
    <script language="Javascript" type="text/javascript" src="Scripts/FusionCharts.js"></script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="smRptViewer" runat="server">
    </asp:ScriptManager>
    <div class="reports-head">
        <div class="reports-rgtimg">
            <img src="images/reports-head-left.jpg" alt="image" align="left"></div>
        <div class="reports-lftimg">
            <img src="images/reports-head-right.jpg" alt="image" align="left"></div>
    </div>
    <table width="100%" border="0" cellpadding="0" cellspacing="0">
        <%--<tr style="height: 62px;">
            <td style="width: 100%;" colspan="3">
                <table style="width: 100%;height:62px;">
                    <tr>
                        <td style="background-image: url(images/reports-head-left.jpg);background-repeat:no-repeat; width: 214px;">
                        </td>
                        <td style="background-image: url(images/reports-head-pix.jpg); background-repeat: repeat-x;">
                        </td>
                        <td style="background-image: url(images/reports-head-right.jpg); width: 60px;">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>--%>
        <tr>
            <td>
                <img src="Images/box-top-right.jpg">
            </td>
            <td width="100%" background="Images/box-top-pix.jpg" valign="top" width="1" height="14">
            </td>
            <td>
                <img src="Images/box-top-left.jpg">
            </td>
        </tr>
        <tr>
            <td background="Images/box-left-pix.jpg" width="15" height="1">
            </td>
            <td style="height: 100%; width: 100%;">
                <center>
                    <div id="DivMasterContent" runat="server" style="text-align: center; height: 100%;
                        width: 100%;">
                        <table style="height: 100%; width: 100%;">
                            <tr>
                                <td style="height: 100%; width: 100%;" align="center">
                                    <div id="divSSRS" style="display: none;" runat="server">
                                        <center>
                                            <rsweb:ReportViewer ID="RptsViewer" BorderStyle="Double" runat="server" Height="100%"
                                                Width="100%">
                                            </rsweb:ReportViewer>
                                        </center>
                                    </div>
                                    <div id="divCrystal" runat="server" style="display: none;">
                                        <CR:CrystalReportViewer ID="CryViewer" runat="server" Height="100%" Width="100%"
                                            AutoDataBind="true" ReportSourceID="CryReportSource" EnableDatabaseLogonPrompt="False"
                                            HasRefreshButton="True" />
                                        <CR:CrystalReportSource ID="CryReportSource" runat="server">
                                        </CR:CrystalReportSource>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </div>
                </center>
            </td>
            <td background="Images/box-right-pix.jpg" width="15" height="1">
            </td>
        </tr>
        <tr>
            <td>
                <img src="Images/box-bot-left.jpg">
            </td>
            <td background="Images/box-bot-bix.jpg">
                <img src="Images/spacer.gif" width="1" height="14">
            </td>
            <td>
                <img src="Images/box-bot-right.jpg">
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
