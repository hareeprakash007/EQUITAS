<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.Master"
    EnableEventValidation="false" CodeBehind="ExtractANDUpload.aspx.cs" Inherits="StarRecon.ExtractANDUpload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">



        function FireServerClick() {
            document.getElementById('tdProgress').style.display = 'inline';
            document.getElementById('<%=btnBrowseClick.ClientID %>').click();
        }
        function pageLoad() {
            $("#<%= chkAllFile.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                var totalCheckboxes = $("#<%=tblGrid.ClientID%> input[id*='chkFiles']:checkbox").size();
                var checkedCheckboxes = $("#<%=tblGrid.ClientID%> input[id*='chkFiles']:checkbox:checked").size();
                $("#<%=tblGrid.ClientID%> input[id*='chkFiles']:checkbox").prop('checked', totalCheckboxes == checkedCheckboxes);
                $("#<%=tblGrid.ClientID%> input[id*='chkFiles']:checkbox").not(":disabled").prop('checked', $(this).is(':checked'));
                console.log('clicked', totalCheckboxes, checkedCheckboxes, $(this).is(':checked'));
            });
        }
    </script>
    <table style="display: none;">
        <tr>
            <td>
                <asp:Button ID="btnDummy" runat="server" Text="abc" OnClick="btnDummy_Click" />
            </td>
        </tr>
    </table>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table cellpadding="0" cellspacing="0" border="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblExtractUploadVal" runat="server" Text="" CssClass="lbl" Font-Bold="True"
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
                                        Extraction and Upload Process
                                    </td>
                                </tr>
                                <tr>
                                    <td class="ContainerMargin">
                                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                                            <tr>
                                                <td style="height: 100%; width: 20%;">
                                                    <table bgcolor="#ffffff" border="0" cellpadding="0" cellspacing="0">
                                                        <tbody>
                                                            <tr>
                                                                <td>
                                                                    <img alt="" height="25" src="Images/cureve_01.jpg" width="10" style="vertical-align: top" />
                                                                </td>
                                                                <td align="left" background="Images/cureve_03.jpg" width="100%">
                                                                    <div class="subTitle">
                                                                        Select Path Type</div>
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
                                                                        background-color: White; width: 250px;" align="left">
                                                                        <asp:RadioButtonList ID="rblExtractUpload" runat="server" AutoPostBack="true" RepeatDirection="Horizontal"
                                                                            Style="width: 250px" OnSelectedIndexChanged="rblExtractUpload_SelectedIndexChanged">
                                                                            <asp:ListItem Selected="True">Extraction</asp:ListItem>
                                                                            <asp:ListItem>Upload</asp:ListItem>
                                                                        <%--    <asp:ListItem>Decryption</asp:ListItem>--%>
                                                                        </asp:RadioButtonList>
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
                                                <td style="height: 100%; width: 25%;">
                                                    <table bgcolor="#ffffff" border="0" cellpadding="0" cellspacing="0">
                                                        <tbody>
                                                            <tr>
                                                                <td>
                                                                    <img alt="" height="25" src="Images/cureve_01.jpg" width="10" style="vertical-align: top" />
                                                                </td>
                                                                <td align="left" background="Images/cureve_03.jpg" width="100%">
                                                                    <div class="subTitle">
                                                                        Select Process Type</div>
                                                                </td>
                                                                <td>
                                                                    <img alt="" height="25" src="Images/cureve_05.jpg" width="14" style="vertical-align: top" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td background="Images/cureve_06.jpg" height="100%" valign="top" style="vertical-align: top;">
                                                                    <img alt="" height="1" src="Images/cureve_06.jpg" width="10" style="vertical-align: top;" />
                                                                </td>
                                                                <td align="center">
                                                                    <div id="divPathType" runat="server" style="position: relative; border: 0px solid #000001;
                                                                        background-color: White; width: 150px;" align="left">
                                                                        <asp:RadioButtonList ID="rbtnPathType" runat="server" AutoPostBack="true" RepeatDirection="Horizontal"
                                                                            Style="width: 190px" OnSelectedIndexChanged="rbtnPathType_SelectedIndexChanged">
                                                                            <asp:ListItem>Default</asp:ListItem>
                                                                            <asp:ListItem Selected="True">Browse</asp:ListItem>
                                                                        </asp:RadioButtonList>
                                                                    </div>
                                                                </td>
                                                                <td background="Images/cureve_08.jpg">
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
                                                                        Select File(s)</div>
                                                                </td>
                                                                <td>
                                                                    <img alt="" height="25" src="Images/cureve_05.jpg" width="14" style="vertical-align: top;" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td background="Images/cureve_06.jpg" height="100%" valign="top">
                                                                    <img alt="" height="1" src="Images/cureve_06.jpg" width="10" style="vertical-align: top;" />
                                                                </td>
                                                                <td align="left" style="vertical-align: middle;" width="100%">
                                                                    <asp:FileUpload ID="BrowseFile" runat="server" multiple="true" Font-Names="Verdana"
                                                                        Font-Size="11px" Width="150px" size="65" onchange="FireServerClick();" />
                                                                    <asp:Button ID="btnBrowseClick" runat="server" Style="display: none;" OnClick="btnBrowseClick_Click" />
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
                                                <%--       <td style="height: 100%; width: 20%;">
                                                    <div id="divReason" runat="server">
                                                        <table width="100%">
                                                            <tr style="display: none">
                                                                <td>
                                                                    <asp:Label ID="lblFinID" runat="server" Text="Financial ID" Width="70px" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtFinID" runat="server" Width="150px" CssClass="txt" ReadOnly="true"
                                                                        ToolTip="Financial ID"></asp:TextBox>
                                                                    <asp:HiddenField ID="HReason" runat="server" />
                                                                    <asp:HiddenField ID="HRemarks" runat="server" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblReason" runat="server" Text="Reason" Width="70px" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:DropDownList ID="ddlReason" runat="server" CssClass="ddl" Width="156px">
                                                                    </asp:DropDownList>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblRemarks" runat="server" Text="Remarks" Width="70px" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtRemarks" runat="server" Style="text-transform: uppercase;" autocomplete="off"
                                                                        CssClass="txt" ToolTip="Remarks" onkeypress="return isAlphabetic(this,event);"
                                                                        MaxLength="300" TextMode="MultiLine" Height="20px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </div>
                                                </td>--%>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table class="ContainerWrapper" border="0" cellpadding="2" cellspacing="0" width="100%">
                                <tr class="ContainerHeader">
                                    <td align="center">
                                        <asp:Label ID="lblListFile" runat="server" Text="List of Extracted/Not Extracted Files"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="ContainerMargin">
                                        <asp:HiddenField ID="hdRefereshGrid" runat="server" />
                                        <table class="Container" id="tblGrid" runat="server" cellpadding="0" cellspacing="0"
                                            width="100%" border="0">
                                            <tr class="GridHeader">
                                                <td class="Separator" style="width: 3%;" align="center">
                                                </td>
                                                <td class="Separator" style="width: 3%;" align="center">
                                                    <asp:CheckBox ID="chkAllFile" runat="server" CssClass="cbl" />
                                                </td>
                                                <td class="Separator" style="width: 20%" align="left">
                                                    File Name
                                                </td>
                                                <td class="Separator" style="width: 10%" align="left">
                                                    Status
                                                </td>
                                                <td class="Separator" style="width: 8%" align="left">
                                                    Size
                                                </td>
                                                <td class="Separator" style="width: 9%" align="right">
                                                    Total Count
                                                </td>
                                                <td class="Separator" runat="server" id="tdSuccessCnt" style="width: 11%" align="right">
                                                    Extracted Count
                                                </td>
                                                <td class="Separator" style="width: 11%" align="right">
                                                    Rejected Count
                                                </td>
                                                <td class="Separator" style="width: 9%" align="right">
                                                    File Date
                                                </td>
                                                <%--<td class="Separator" style="width: 10%" align="right">
                                                    M/C Status
                                                </td>--%>
                                            </tr>
                                            <tr>
                                                <td colspan="10">
                                                    <div style="height: 230px; overflow: auto;">
                                                        <asp:GridView ID="gvFiles" AllowPaging="false" runat="server" PagerStyle-HorizontalAlign="Center"
                                                            AutoGenerateColumns="false" Width="100%" OnRowDataBound="gvFiles_RowDataBound"
                                                            EmptyDataText="No Records Found" CellPadding="0" BorderWidth="0" GridLines="None"
                                                            ShowHeader="false" OnRowCommand="gvFiles_RowCommand">
                                                            <AlternatingRowStyle CssClass="GridAlternate" />
                                                            <RowStyle CssClass="GridNormalRow" />
                                                            <Columns>
                                                                <asp:TemplateField ItemStyle-HorizontalAlign="Right">
                                                                    <ItemTemplate>
                                                                        <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                                                            <tr>
                                                                                <td style="width: 3%" align="center">
                                                                                    <asp:ImageButton Width="10" runat="server" ImageUrl="~/Images/Grid_ActionDelete.gif"
                                                                                        ID="imgBtnDel" CommandName="DeleteFile" CommandArgument='<%#Eval("FileName") %>'
                                                                                        AlternateText="Delete" ToolTip="Delete File" />
                                                                                </td>
                                                                                <td style="width: 3%" align="center">
                                                                                    <asp:CheckBox ID="chkFiles" runat="server" CssClass="cbl" />
                                                                                </td>
                                                                                <td style="width: 20%; padding-left: 2px;" align="left">
                                                                                    <asp:LinkButton ToolTip='<%# String.Format("Download {0}",Eval("FileName")) %>' runat="server"
                                                                                        ID="lbtnFileName" Text='<%#Eval("FileName") %>' CommandArgument='<%#Eval("FileName") %>'
                                                                                        CommandName="ViewFile"></asp:LinkButton>
                                                                                </td>
                                                                                <td style="width: 10%; overflow: auto;" id="tdStatus" runat="server">
                                                                                    <%#Eval("Status")%>
                                                                                </td>
                                                                                <td style="width: 8%" align="left" id="tdSize" runat="server">
                                                                                    <%#Eval("Size")%>
                                                                                </td>
                                                                                <td style="width: 9%" align="center">
                                                                                    <%#Eval("TotalCount")%>
                                                                                </td>
                                                                                <td style="width: 11%" align="center">
                                                                                    <asp:LinkButton ToolTip="View Extracted File" runat="server" ID="lbtnExtractedCount"
                                                                                        Text='<%#Eval("SuccessCount") %>' CommandArgument='<%#Eval("FileName") %>' CommandName="ViewExtractFile"></asp:LinkButton>
                                                                                </td>
                                                                                <td style="width: 11%" align="center">
                                                                                    <asp:LinkButton ToolTip="View Rejected File" runat="server" ID="lbtnRejectedCount"
                                                                                        Text='<%#Eval("RejectedCount") %>' CommandArgument='<%#Eval("FileName") %>' CommandName="ViewRejectFile"></asp:LinkButton>
                                                                                </td>
                                                                                <td style="width: 9%" align="center">
                                                                                    <%#Eval("FileDate")%>
                                                                                </td>
                                                                                <%-- <td style="width: 10%" align="center">
                                                                                    <%#Eval("MC_STATUS")%>
                                                                                </td>--%>
                                                                            </tr>
                                                                        </table>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr class="GridFooter">
                                                <td colspan="10">
                                                    <div style="float: left">
                                                        Total Files:
                                                        <%= gvFiles.Rows.Count%>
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
                    <tr align="center">
                        <td style="height: 5%; width: 100%;" align="center">
                            <asp:Button ID="btnExtract" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                BorderStyle="None" CssClass="bluebtn" Text="Extract" ToolTip="Extract" OnClick="btnExtract_Click" />
                            <asp:Button ID="btnUpload" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                BorderStyle="None" Visible="false" CssClass="bluebtn" Text="Upload" ToolTip="Upload"
                                OnClick="btnUpload_Click" />
                          <%--  <asp:Button ID="btnDecrypt" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                BorderStyle="None" Visible="false" CssClass="bluebtn" Text="Decrypt" ToolTip="Upload"
                                OnClick="btnDecrypt_Click" />--%>
                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                BorderStyle="None" BorderColor="Transparent" OnClick="btnCancel_Click"></asp:Button>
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
                    <%--  <tr style="background-color: #247F9A; width: 100%; height: 95%;">--%>
                    <tr style="background-color: #247F9A; width: 100%; height: 95%;">
                        <td colspan="3">
                            <asp:TextBox ID="txtFileContent" EnableViewState="false" Wrap="false" runat="server"
                                Height="460" Width="800px" TextMode="MultiLine"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnBrowseClick" />
            <asp:AsyncPostBackTrigger ControlID="gvFiles" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:HiddenField ID="hfFilePath" runat="server" />
     <asp:HiddenField ID="hdglfile" runat="server" />
</asp:Content>
