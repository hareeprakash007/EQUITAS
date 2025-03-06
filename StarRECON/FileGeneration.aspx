<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="FileGeneration.aspx.cs" Inherits="StarRecon.FileGeneration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <contenttemplate>
        <table class="ContainerWrapper" style="height: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Out Generation
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                        <tr><td align="center">
                <table width="40%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                        <tr>
                            <td>
                                <img alt="" height="25" src="Images/cureve_01.jpg" width="10" />
                            </td>
                            <td align="left" background="Images/cureve_03.jpg" style="width: 99%">
                               
                            </td>
                            <td>
                                <img alt="" height="25" src="Images/cureve_05.jpg" width="14" />
                            </td>
                        </tr>
                        <tr>
                            <td background="Images/cureve_06.jpg" height="100%" valign="top">
                                <img alt="" height="1" src="Images/cureve_06.jpg" width="10" />
                            </td>
                            <td align="left" style="width: 99%">
                                <asp:CheckBoxList ID="rblCHBK" runat="server" AutoPostBack="True" 
                                    CssClass="cbl" Height="16px" Width="500px" RepeatDirection="Horizontal">
                                </asp:CheckBoxList>
                            </td>
                            <td background="Images/cureve_08.jpg">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td>
                                <img alt="" height="15" src="Images/cureve_11.jpg" width="10" />
                            </td>
                            <td background="Images/cureve_12.jpg" style="width: 99%">
                                <img height="15" src="Images/cureve_12.jpg" width="1" />
                            </td>
                            <td>
                                <img alt="" height="15" src="Images/cureve_14.jpg" width="14" />
                            </td>
                        </tr>
                        <tr>
                        <td>
                            <asp:RadioButtonList ID="rblSelectUnselect" runat="server" CssClass="rbl" RepeatDirection="Horizontal"
                                OnSelectedIndexChanged="rblSelectUnselect_SelectedIndexChanged" AutoPostBack="True">
                                <asp:ListItem>Select All</asp:ListItem>
                                <asp:ListItem>Unselect All</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                        <tr>
                        <td>
                            <asp:Button ID="btnGenerate" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                BorderStyle="None" CssClass="bluebtn" OnClick="btnGenerate_Click" Text="Generate"
                                ToolTip="Generate" />
                        </td>
                        <td>
                            <asp:Button ID="btnCancel" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                BorderStyle="None" CssClass="redbtn" OnClick="btnCancel_Click" Text="Cancel"
                                ToolTip="Cancel" />
                        </td>
                    </tr>
                        <tr><td>
                <asp:GridView ID="grdRejectReason" runat="server" AutoGenerateColumns="False" 
                    CellPadding="4" CssClass="gridStyle" DataSourceID="SqlDataSource1" 
                    GridLines="Vertical" 
                    OnSelectedIndexChanged="grdRejectReason_SelectedIndexChanged" Visible="False" 
                    Width="921px">
                    <Columns>
                        <asp:BoundField DataField="FNAME" HeaderText="File Name" SortExpression="FNAME">
                        </asp:BoundField>
                        <asp:BoundField DataField="UPLOADDATE" HeaderText="Upload Date" 
                            SortExpression="UPLOADDATE"></asp:BoundField>
                        <asp:BoundField DataField="TOTAL_REC_COUNT" HeaderText="File Count" 
                            SortExpression="TOTAL_REC_COUNT"></asp:BoundField>
                        <asp:BoundField DataField="UPLOAD_REC_COUNT" HeaderText="Uploaded Count" 
                            SortExpression="UPLOAD_REC_COUNT"></asp:BoundField>
                        <asp:BoundField DataField="REJECT_REC_COUNT" HeaderText="Rejected count" 
                            SortExpression="REJECT_REC_COUNT"></asp:BoundField>
                        <asp:BoundField DataField="STATUS" HeaderText="Status" SortExpression="STATUS">
                        </asp:BoundField>
                        <asp:CommandField HeaderText="Select to Know the Rejected Reason" 
                            ShowSelectButton="True">
                            <controlstyle forecolor="Black" />
                        </asp:CommandField>
                    </Columns>
                    <RowStyle CssClass="gridRowStyle" />
                    <SelectedRowStyle CssClass="gridSelectedRowStyle" />
                    <HeaderStyle CssClass="gridHeaderRowStyle" />
                    <AlternatingRowStyle CssClass="girdAlternatingRowStyle" />
                </asp:GridView>
                <asp:SqlDataSource ID="SqlDataSource1" runat="server" SelectCommand="SELECT FNAME, UPLOADDATE, TOTAL_REC_COUNT, UPLOAD_REC_COUNT, REJECT_REC_COUNT, STATUS FROM RECON_UPLOADINFO"
                    ProviderName="<%$ ConnectionStrings:ReconConnection.ProviderName %>" ConnectionString="<%$ ConnectionStrings:ReconConnection %>">
                </asp:SqlDataSource></tr>
               </table>
               </td>
               </tr>
               </table>
          
            <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                <ProgressTemplate>
                    <div id="IMGDIV" align="center" valign="middle" runat="server" style="position: absolute;
                        left: 40%; top: 25%; visibility: visible; vertical-align: middle; border-style: none;
                        border-color: Aqua;">
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>
            </td>
            </tr>
            </table>
        </contenttemplate>
    </asp:UpdatePanel>
</asp:Content>
