<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="RejectionReport.aspx.cs" Inherits="StarRECON.RejectionReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">



        function FireServerClick() {
            document.getElementById('tdProgress').style.display = 'inline';

        }
        function pageLoad() {


            $("#<%= txtStartSettlementDate.ClientID %>").unbind();
            $("#<%= txtStartSettlementDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtEndSettlementDate.ClientID %>").datepicker("option", "minDate", selectedDate);
                }
            });
            $("#<%= txtStartSettlementDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txtEndSettlementDate.ClientID %>").unbind();
            $("#<%= txtEndSettlementDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtStartSettlementDate.ClientID %>").datepicker("option", "maxDate", selectedDate);
                }
            });
            $("#<%= txtEndSettlementDate.ClientID %>").keypress(function (event) { event.preventDefault(); });



            $("#<%= txtFileDtFrom.ClientID %>").unbind();
            $("#<%= txtFileDtFrom.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtFileDtTo.ClientID %>").datepicker("option", "minDate", selectedDate);
                }
            });
            $("#<%= txtFileDtFrom.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txtFileDtTo.ClientID %>").unbind();
            $("#<%= txtFileDtTo.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtFileDtFrom.ClientID %>").datepicker("option", "maxDate", selectedDate);
                }
            });
            $("#<%= txtFileDtTo.ClientID %>").keypress(function (event) { event.preventDefault(); });
        }

        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }

    </script>
    <style type="text/css">
        .txtReports
        {
            font-size: 11px;
            font-family: Verdana;
            width: 150px;
            height: 17px;
            border: 1px solid #000001;
        }
    </style>
    
    <contenttemplate>
        <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblMsg" Visible="false" runat="server" Text="alert" CssClass="lbl"
                            Height="30px" Width="861px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            <table cellpadding="0" cellspacing="0" border="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblExtractVal" runat="server" Text="" CssClass="lbl" Font-Bold="True"
                            Font-Size="13pt"></asp:Label>
                    </td>
                </tr>
            </table>
            <table bgcolor="#ffffff" border="0" cellpadding="5" cellspacing="5" style="width: 100%;
                height: 95%;">
                <tbody>
                    <tr>
                        <td>
                            <table class="ContainerWrapper" border="0px solid #000001;" cellpadding="2" cellspacing="0"
                                width="100%">
                                <tr class="ContainerHeader">
                                    <td align="center">
                                        Extraction Process Filters
                                    </td>
                                </tr>
                                <tr>
                                    <td class="ContainerMargin">
                                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                                            <tr>
                                                <td style="height: 100%; width: 35%;">
                                                    <table bgcolor="#ffffff" border="0" cellpadding="0" cellspacing="0">
                                                        <tbody>
                                                            <tr>
                                                                <td>
                                                                    <img alt="" height="25" src="Images/cureve_01.jpg" width="10" style="vertical-align: top" />
                                                                </td>
                                                                <td align="left" background="Images/cureve_03.jpg" width="100%">
                                                                    <div class="subTitle">
                                                                        Settlement Date Filter</div>
                                                                </td>
                                                                <td>
                                                                    <img alt="" height="25" src="Images/cureve_05.jpg" width="14" style="vertical-align: top;" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td background="Images/cureve_06.jpg" id="tdLeft" runat="server" height="100%" valign="top">
                                                                    <img alt="" height="1" src="Images/cureve_06.jpg" width="10" style="vertical-align: top;" />
                                                                </td>
                                                             <td align="center">
                                                                    <div id="divExtUplProcess" runat="server" style="position: relative; border: 0px solid #000001;
                                                                        background-color: White; width: 350px;" align="left">
                                                            
                                                                <asp:Label ID="lblExtdt" runat="server" Text="Settlement Date" CssClass="lbl"></asp:Label>
                                                            
                                                    <asp:TextBox ID="txtStartSettlementDate" Enabled="true" AutoCompleteType="Disabled"
                                                        onfocus="disableautocompletion(this.id);" runat="server" Width="70px" CssClass="txtReports"
                                                        placeholder="From"></asp:TextBox>
                                                
                                                    <asp:TextBox ID="txtEndSettlementDate" Enabled="true" AutoCompleteType="Disabled"
                                                        onfocus="disableautocompletion(this.id);" runat="server" Width="70px" CssClass="txtReports"
                                                        placeholder="To"></asp:TextBox>
                                                        <asp:Button ID="btnRejectFiles" runat="Server" Text="Filter" CssClass="bluebtn" 
                                                    BackColor="transparent" BorderStyle="None" OnClick="btnRejectFiles_Click" BorderColor="transparent"></asp:Button>
                                               </div>
                                                </td>
                                                           
                                                           <td background="Images/cureve_08.jpg" style="vertical-align: top;">
                                                                    &nbsp;
                                                                </td>
                                                        </tr>
                                                       
                                                            <tr>
                                                                <td>
                                                                    <img alt="" height="15" src="Images/cureve_11.jpg" width="10" style="vertical-align: top;" />
                                                                </td>
                                                                <td background="Images/cureve_12.jpg">
                                                                    <img height="15" src="Images/cureve_12.jpg" width="1" style="vertical-align: top;" />
                                                                </td>
                                                                <td>
                                                                    <img alt="" height="15" src="Images/cureve_14.jpg" width="14" style="vertical-align: top;" />
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </td>
                                                <td style="height: 100%; width: 38%;">
                                                    <table bgcolor="#ffffff" border="0" cellpadding="0" cellspacing="0" style="height: 100%;
                                                        width: 100%;">
                                                        <tbody>
                                                            <tr>
                                                                <td>
                                                                    <img alt="" height="25" src="Images/cureve_01.jpg" width="10" style="vertical-align: top" />
                                                                </td>
                                                                <td align="left" background="Images/cureve_03.jpg" width="100%" style="vertical-align: top;">
                                                                    <div class="subTitle">
                                                                        File Date Filter</div>
                                                                </td>
                                                                <td>
                                                                    <img alt="" height="25" src="Images/cureve_05.jpg" width="14" style="vertical-align: top;" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td background="Images/cureve_06.jpg" height="100%" valign="top">
                                                                    <img alt="" height="1" src="Images/cureve_06.jpg" width="10" style="vertical-align: top;" />
                                                                </td>
                                                                <td align="center">
                                                                    <div id="div1" runat="server" style="position: relative; border: 0px solid #000001;
                                                                        background-color: White; width: 350px;" align="left">
                                                                       
                                                                       <asp:Label ID="lblFileDate" runat="server" Text="File Date" CssClass="lbl"></asp:Label>
                                                            
                                                    <asp:TextBox ID="txtFileDtFrom" Enabled="true" AutoCompleteType="Disabled"
                                                        onfocus="disableautocompletion(this.id);" runat="server" Width="70px" CssClass="txtReports"
                                                        placeholder="From"></asp:TextBox>
                                                
                                                    <asp:TextBox ID="txtFileDtTo" Enabled="true" AutoCompleteType="Disabled"
                                                        onfocus="disableautocompletion(this.id);" runat="server" Width="70px" CssClass="txtReports"
                                                        placeholder="To"></asp:TextBox>
                                                        <asp:Button ID="btnFileDtFilter" runat="Server" Text="Filter" CssClass="bluebtn" 
                                                    BackColor="transparent" BorderStyle="None" OnClick="btnRejectFilesFD_Click" BorderColor="transparent"></asp:Button>

                                                                    </div>
                                                                </td>
                                                                <td background="Images/cureve_08.jpg" style="vertical-align: top;">
                                                                    &nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <img alt="" height="15" src="Images/cureve_11.jpg" width="10" style="vertical-align: top;" />
                                                                </td>
                                                                <td background="Images/cureve_12.jpg">
                                                                    <img height="15" src="Images/cureve_12.jpg" width="1" style="vertical-align: top;" />
                                                                </td>
                                                                <td>
                                                                    <img alt="" height="15" src="Images/cureve_14.jpg" width="14" style="vertical-align: top;" />
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </td>
                                                
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    
                    <tr>
                        <td>
                            <table class="ContainerWrapper" border="0" cellpadding="2" cellspacing="0" width="100%">
                                <tr class="ContainerHeader">
                                    <td align="center">
                                        <asp:Label ID="lblListFile" runat="server" Text="List of Rejected Files"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="ContainerMargin">
                                        <asp:HiddenField ID="hdRefereshGrid" runat="server" />
                                        <table class="Container" id="tblGrid" runat="server" cellpadding="0" cellspacing="0"
                                            width="100%" border="0">
                                            <tr class="GridHeader">
                                                <td class="Separator" style="width: 20%" align="left">
                                                    File Name
                                                </td>
                                                
                                                
                                                <td class="Separator" style="width: 9%" align="center">
                                                    Total Count
                                                </td>
                                                <td class="Separator" runat="server" id="tdSuccessCnt" style="width: 11%" align="center">
                                                    Extracted Count
                                                </td>
                                                <td class="Separator" style="width: 11%" align="center">
                                                    Rejected Count
                                                </td>
                                                <td class="Separator" style="width: 9%" align="center">
                                                    File Date
                                                </td>
                                                 <td class="Separator" style="width: 9%" align="center">
                                                    Process Date
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="10">
                                                    <div style="height: 230px; overflow: auto;">
                                                        <asp:GridView ID="gvFiles" AllowPaging="false" runat="server" PagerStyle-HorizontalAlign="Center"
                                                            AutoGenerateColumns="false" Width="100%" 
                                                            EmptyDataText="No Records Found" CellPadding="0" BorderWidth="0" GridLines="None"
                                                            ShowHeader="false" OnRowCommand="gvFiles_RowCommand">
                                                            <AlternatingRowStyle CssClass="GridAlternate" />
                                                            <RowStyle CssClass="GridNormalRow" />
                                                            <Columns>
                                                                <asp:TemplateField ItemStyle-HorizontalAlign="Right">
                                                                    <ItemTemplate>
                                                                        <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                                                            <tr>
                                                                                <td style="width: 20%; padding-left: 2px;" align="left">
                                                                                         <%#Eval("FileName")%>                                                                      
                                                                                </td>
                                                                             
                                                                                 
                                                                                <td style="width: 9%" align="center">
                                                                                    <%#Eval("TotalCount")%>
                                                                                </td>
                                                                                <td style="width: 11%" align="center">
                                                                                <%#Eval("SuccessCount") %>
                                                                                    
                                                                                </td>
                                                                                
                                                                                <td style="width: 11%" align="center">
                                                                                    <asp:LinkButton ToolTip="View Rejected File" runat="server" ID="lbtnRejectedCount"
                                                                                        Text='<%#Eval("RejectedCount") %>' CommandArgument='<%#Eval("FileName") %>' CommandName="DownloadRejectFile"></asp:LinkButton>
                                                                                </td>
                                                                                <td style="width: 9%" align="center">
                                                                                    <%#Eval("FileDate")%>
                                                                                </td>
                                                                                  <td style="width: 9%" align="center">
                                                                                    <%#Eval("ProcessDate")%>
                                                                                </td>
                                                                            
                                                                            </tr>
                                                                        </table>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="display: none;">
                                    <td colspan="3">
                                        <table cellpadding="0" cellspacing="9" width="100%" border="0">
                                            <tr>
                                                <td style="width: 100px; text-align: left;">
                                                    Progress
                                                </td>
                                                <td style="width: auto">
                                                    <table cellpadding="0" cellspacing="0" width="100%">
                                                        <tr>
                                                            <td align="left">
                                                                <div id="dvProgressContainer" style="border: 2px solid #2F90AF;">
                                                                    <div id="dvProgress">
                                                                    </div>
                                                                </div>
                                                            </td>
                                                            <td>
                                                                <div id="dvProgressPrcent">
                                                                    0%
                                                                </div>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: left">
                                                    Download Bytes
                                                </td>
                                                <td align="right">
                                                    <div id="dvDownload">
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: left">
                                                    File Name
                                                </td>
                                                <td align="right">
                                                    <div id="dvFileName">
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="display: none;" id="tdProgress">
                                    <td colspan="3">
                                        <img src="Images/HorizandalProgress.gif" alt="Progress" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                   
                </tbody>
            </table>
            <ajaxToolkit:ModalPopupExtender ID="ModalPopupViewFile" runat="server" TargetControlID="tdLeft"
                PopupControlID="PnlFileContent" CancelControlID="imgbtnCancel" BackgroundCssClass="modalBackground">
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="PnlFileContent" runat="server" BackColor="White" Height="500" Width="800px"
                Style="display: none">
                <table width="100%" style="width: 100%; height: 100%; border: 2px solid #247F9A;"
                    cellpadding="0" cellspacing="0">
                    <tr style="width: 100%; height: 5%; background-color: #247F9A;">
                        <td align="left">
                            &nbsp;&nbsp;&nbsp;<asp:Label ID="lblFileNameCaption" runat="server" CssClass="lbl"></asp:Label>
                        </td>
                        <td align="right">
                            <asp:ImageButton ID="imgbtnCancel" runat="server" AlternateText="Close" ImageUrl="~/Images/Close.png" />
                        </td>
                    </tr>
                    <tr style="background-color: #247F9A; width: 100%; height: 95%;">
                        <td colspan="3">
                            <asp:TextBox ID="txtFileContent" EnableViewState="false" Wrap="false" runat="server"
                                Height="460" Width="800px" TextMode="MultiLine"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </contenttemplate>
       
    <asp:HiddenField ID="hfFilePath" runat="server" />
</asp:Content>
