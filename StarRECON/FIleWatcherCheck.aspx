<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="FIleWatcherCheck.aspx.cs" Inherits="StarRecon.FIleWatcherCheck" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
 <script type="text/javascript" language="javascript">
     function pageLoad() {

     }

    </script>
    <style>
        .ind-container
        {
             text-align: center;
        }
       .indicator-button
       {
            display: inline-block;
            
            font-weight: bold;
            width: 17px;
            height: 17px;
            text-align: center;
            line-height: 16px;
            border-radius: 50%;
       }
       
       .indicator-button-green
       {
            background-color: green;
            color: white;
       }
       .indicator-button-red
       {
            background-color: red;
            color: white;
       }
       .indicator-button-yellow {
            background-color: #ff9e0c;
            color: black;
        }
        .btnblue-custom{
  background: #1490d8;
 background: linear-gradient(180deg, #5fc7ea 0%, #27829f 73%);
  color:white;
  font-weight: bold;
 padding-left: 20px;
    padding-right: 20px;
  height:22px;
  font-family: Verdana;
  font-size: 10px;
  border-radius: 5px;
}
   .btnred-custom{
  background: #1490d8;
 background: linear-gradient(180deg, #fa837f 0%, #f83e43 73%);
  color:white;
  font-weight: bold;
 padding-left: 20px;
    padding-right: 20px;
  height:22px;
  font-family: Verdana;
  font-size: 10px;
  border-radius: 5px;
}
.btnblue-custom[disabled] , .btnred-custom[disabled]{
    opacity: 0.5;
}
    </style>
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <contenttemplate>
                
             <table class="" cellpadding="0" cellspacing="4" width="100%" border="0">
                            <tr>
                                <td align="center">
                                <table cellspacing="0" cellpadding="0" bgcolor="#ffffff" width="40%" border="0">
                                        <tbody><tr>
                                            <td>
                                                <img height="25" alt="" src="Images/cureve_01.jpg" width="10">
                                            </td>
                                            <td align="left" width="100%" style="background-image: url(Images/cureve_03.jpg);
                                                background-repeat: repeat-x">
                                                <div style="width: auto" class="subTitle">
                                                    FIlewatcher ON/OFF
                                                </div>
                                            </td>
                                            <td style="width: 15px">
                                                <img height="25px" alt="" src="Images/cureve_05.jpg" width="14">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="height: 35px" valign="top" background="Images/cureve_06.jpg">
                                                <img height="1" alt="" src="Images/cureve_06.jpg" width="10">
                                            </td>
                                            <td style="height: 35px" align="center">
                                                <table width="100%" height="60%">
                                                    <tbody>
                                                        <tr>
                                                            <td style="width: 100%;" align="left">
                                                                <table id="ContentPlaceHolder1_rblExtractUpload" title="Select" class="rbl" style="width:100%;">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td>&nbsp;<br /></td>
                                                                        </tr>
                                                                        <tr>
                                                                    		 <td>
                                                                                 <span class="lbl">Freeze Status:</span>
                                                                            </td>
                                                                             <td>
                                                                                <% if (fWStatus == "File System Watcher Already Running")
                                                                                   { %>
                                                                                    <span class="lbl" style="color:Red;font-weight:bold">File System Watcher Already Running</span>
                                                                                <% }
                                                                                   else if (fWStatus == "File System watcher not running")
                                                                                   { %>
                                                                                    <span class="lbl" style="color:green;font-weight:bold">File System watcher not running</span>

                                                                                 <% }

                                                                                   else if (fWStatus == "File System watcher started running")
                                                                                   { %>
                                                                                    <span class="lbl" style="color:green;font-weight:bold">File System watcher started running</span>

                                                                                 <% }

                                                                                   else if (fWStatus == "File System watcher stopped running")
                                                                                   { %>
                                                                                    <span class="lbl" style="color:green;font-weight:bold">File System watcher stopped running</span>

                                                                                 <% } 
                                                                                   
                                                                                   else { %>
                                                                                    <span class="lbl" style="color:grey;font-weight:bold">Unknown</span>
                                                                                <% } %>
                                                                             </td>
                                                                    	</tr>
                                                                        <tr>
                                                                            <td>&nbsp;</td>
                                                                        </tr>
                                                                     
                                                                     
                                                                        <tr>
                                                                            <td>&nbsp;<br /></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td colspan="2" style="text-align:center">
                                                                                 <asp:Button ID="btnFWON" OnClick="btnFWON_Click" runat="Server" Text="FilewatcherOn" CssClass="btnblue-custom"
                                                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent" Height="21px" OnClientClick="return (this.value=='Freeze')?window.confirm('Do you want to proceed? Please confirm'):true">
                                                                                    </asp:Button>
                                                                                 <asp:Button ID="btnFWOFF" OnClick="btnFWOFF_Click" runat="Server" Text="FIlewatcherOff"
                                                                                     OnClientClick="return (this.value=='Release')?window.confirm('Do you want to proceed? Please confirm?'):true"
                                                                                     CssClass="btnred-custom" BackColor="transparent" BorderStyle="None" BorderColor="transparent"
                                                                                     Height="21px"></asp:Button>
                                                                            </td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <td style="width: 15px; height: 35px" background="Images/cureve_08.jpg">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="height: 15px">
                                                <img height="15" alt="" src="Images/cureve_11.jpg" width="10">
                                            </td>
                                            <td style="height: 15px" background="Images/cureve_12.jpg">
                                                <img height="15" src="Images/cureve_12.jpg" width="1">
                                            </td>
                                            <td style="width: 15px; height: 15px">
                                                <img height="15" alt="" src="Images/cureve_14.jpg" width="14">
                                            </td>
                                        </tr>
                                    </tbody>
                                    </table>
                                
                                                                              
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                    </td></tr>
                        </table>
               <div id="Div1" runat="server" style="position: absolute; top: 112px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <center>
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr align="center">
                    <td align="center">
                        <asp:Label ID="lblMsg" runat="server" Text=""  CssClass="lblAlert" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            </center>
            </div>
        </contenttemplate>
    </asp:UpdatePanel>
</asp:Content>

