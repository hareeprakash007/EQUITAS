<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Liability_Manual_Upload.aspx.cs" Inherits="StarRECON.Liability_Manual_Upload" MasterPageFile="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function Checkfiles() {
            var messagereturn = '';

            var selection = document.querySelector("#<%= fileUpload1.ClientID %>");
            for (var i = 0; i < selection.files.length; i++) {
                var extfilename = selection.files[i].name;
                var rawFileName = selection.files[i].name.split("()", 1).pop().split(".");
                var ext = rawFileName[1];
                if (ext == "xls" || ext == "xlsx") {


                }

                else {
                    selection.value = "";
                    alert('File Should be .xls or .xlsx Format');
                    messagereturn = false;

                }

            }
            return messagereturn;
        }
        function pageLoad() {
            $("#<%= btnProcess.ClientID %>").click(function () {
                var file = $("#<%= fileUpload1.ClientID %>").prop('files')[0];

                if (!file) {
                    alert('The file is required.');
                    event.preventDefault();
                    return;
                }
            });
            $("#<%= btnDownloadExcl.ClientID %>").click(function () {
                var Msg = '';

                var Count = 1;

              
                 if ($("#<%= ddlEntityName.ClientID %>").val() == "0") {
                    Msg = ' Please select Recon Type' + '\n';

                }
                else if ($("#<%= ddlexceltype.ClientID %>").val() == "0" || $('#<%= ddlexceltype.ClientID %>').val() == null) {
                    Msg = ' Please select Excel Type' + '\n';

                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });

        }

    
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lblAlert"></asp:Label>
                    </td>
                </tr>
            </table>
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Manual Upload Files
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" style="width: 100%; height: 100%;"
                            border="0">
                            <tr>
                                <td align="center">
                                    <table style="width: 40%; height: 100%;" border="0" cellpadding="0" cellspacing="0"
                                        bgcolor="#FFFFFF">
                                        <tr>
                                            <td>
                                                <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                            </td>
                                            <td width="100%" background="Images/cureve_03.jpg" align="left">
                                            </td>
                                            <td>
                                                <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                            </td>
                                            <td align="center" valign="middle">
                                                <table cellpadding="0" cellspacing="4" style="width: 100%; height: 100%;" border="0">
                                                    <tbody>
                                                    
                                                        <tr style="width:100%;">
                                                   <td style="width:20%;">
                                                   </td>
                                                      <td style="width:20%; ">
                                                                  <asp:Label ID="lblSelectFile" runat="server" ToolTip="Select Files" Text="Select Files"
                                                                    CssClass="lbl"></asp:Label>                                           
                                                          </td>
                                                            <td style="width:50%; height:15px">
                                                                  <asp:FileUpload ID="fileUpload1" runat="server"   Enabled="true" ClientIDMode="Static" multiple="multiple" accept=".xlsx" onchange=" return Checkfiles()"/>
                                                             
                                                              </td>
                                                        </tr>
                                                        <tr style="width:100%;">
                                                       
                                                   <td style="width:20%;">
                                                   </td>
                                                           <td style="width:20%; ">
                                                                  <asp:Label ID="lblReconType" runat="server" ToolTip="Recon Type" Text="Recon Type"
                                                                    CssClass="lbl"></asp:Label>                                           
                                                          </td>
                                                            <td style="width:50%; height:15px">
                                                             <asp:DropDownList ID="ddlEntityName" AutoPostBack="true"  runat="server" OnSelectedIndexChanged="ddl_Entity" CssClass="ddl"
                                                                    Width="160px" Height="20px">
                                                                    <asp:ListItem Text="Select Recon Type" Value="0"></asp:ListItem>
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                                 <%-- <asp:FileUpload ID="fileUpload1" runat="server"   Enabled="true" ClientIDMode="Static" multiple="multiple" accept=".xlsx" onchange=" return Checkfiles()"/>
                                                             --%>
                                                              </td>
                                                        </tr>

                                                                          <tr style="width:100%;">
                                                   <td style="width:20%;">
                                                   </td>
                                                            <td style="width:20%; ">
                                                             <asp:Label ID="Label1" runat="server" CssClass="lbl" Text="Excel Type" ToolTip="Excel Type"></asp:Label>
                               
                                                            </td>
                                                                 <td style="width:50%; height:25px">
                                                                   <asp:DropDownList ID="ddlexceltype" AutoPostBack="true" runat="server" CssClass="ddl" Width="160px" Height="20px">
                                                               <%-- <asp:ListItem Text="Select Excel Type" Value="0"></asp:ListItem>
                                                                <asp:ListItem Text="Manual" Value="1"></asp:ListItem>
                                                                <asp:ListItem Text="Contra" Value="2"></asp:ListItem>--%>

                                                                </asp:DropDownList>
                                                                  <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                           </td>
                                                                <%--  <asp:Button ID="btnDownloadExcl" runat="Server" Text="Download Sample File" CssClass="bluebtn135" BackColor="transparent" OnClientClick="return manualupload()"
                                                                    BorderStyle="None" BorderColor="transparent" OnClick="btnDownloadExcl_Click">
                                                                </asp:Button>--%>
                                                                   </tr>
                                                   
                                                        <tr>
                                                  
                                                            <td colspan="5" align="center">
                                                                <asp:Button ID="btnProcess" runat="Server" Text="Process" CssClass="bluebtn" BackColor="transparent"
                                                                    BorderStyle="None" BorderColor="transparent" OnClick="btnProcess_Click" >
                                                               </asp:Button>
                                                                   <asp:Button ID="btnDownloadExcl" runat="Server" Text="Download Sample File" CssClass="bluebtn135" BackColor="transparent"  AutoPostBack="true" 
                                                                    BorderStyle="None" BorderColor="transparent" OnClick="btnDownloadExcl_Click" >
                                                                </asp:Button>
                                                            </td>
                                                        </tr>
                                                        <tr>

                                                          </td>
                                                        </tr>
                                                        <tr style="display: none" id="tdProgress">
                                                            <td colspan="2" align="center">
                                                                <img src="Images/HorizandalProgress.gif" alt="Progress" />
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <td background="Images/cureve_08.jpg">
                                                &nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <img src="Images/cureve_11.jpg" width="10" height="15" alt="">
                                            </td>
                                            <td background="Images/cureve_12.jpg">
                                                <img src="Images/cureve_12.jpg" width="1" height="15">
                                            </td>
                                            <td>
                                                <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnProcess" />
             <asp:PostBackTrigger ControlID="btnDownloadExcl"></asp:PostBackTrigger>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>