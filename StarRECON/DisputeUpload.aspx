<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="DisputeUpload.aspx.cs" Inherits="StarRecon.DisputeUpload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            
            <div style="left: 20px; overflow: auto; width: 980px; position: absolute; top: 75px;
                height: 409px" id="divContent">

                <table bgcolor="#ffffff" border="0" cellpadding="0" cellspacing="0" width="420">
                    <tbody>
                        <tr>
                            <td>
                                <img alt="" height="25" src="Images/cureve_01.jpg" width="10" />
                            </td>
                            <td align="left" background="Images/cureve_03.jpg" width="100%">
                                <div class="subTitle">
                                    File(s) for Upload
                                </div>
                            </td>
                            <td>
                                <img alt="" height="25" src="Images/cureve_05.jpg" width="14" />
                            </td>
                        </tr>
                        <tr>
                            <td background="Images/cureve_06.jpg" height="100%" valign="top">
                                <img alt="" height="1" src="Images/cureve_06.jpg" width="10" />
                            </td>
                            <td align="left" width="100%">
                                <asp:CheckBoxList ID="rblUpload" runat="server" CssClass="cbl" Height="16px" 
                                    Width="82px">
                                </asp:CheckBoxList>
                            </td>
                            <td background="Images/cureve_08.jpg">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <img alt="" height="15" src="Images/cureve_11.jpg" width="10" />
                            </td>
                            <td background="Images/cureve_12.jpg">
                                <img height="15" src="Images/cureve_12.jpg" width="1" />
                            </td>
                            <td>
                                <img alt="" height="15" src="Images/cureve_14.jpg" width="14" />
                            </td>
                        </tr>
                    </tbody>
                </table>

                <table>
                    <tr>
                        <td>
                            <asp:RadioButtonList ID="rblSelectUnselect" runat="server" CssClass="rbl" RepeatDirection="Horizontal"
                                 AutoPostBack="True" 
                                onselectedindexchanged="rblSelectUnselect_SelectedIndexChanged">
                                <asp:ListItem>Select All</asp:ListItem>
                                <asp:ListItem>Unselect All</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                </table>
                <table>
                    <tr>
                        <td>
                            <asp:Button ID="btnUpload" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                BorderStyle="None" CssClass="bluebtn" Text="Upload"
                                ToolTip="Upload" onclick="btnUpload_Click" />
                        </td>
                        <td>
                            <asp:Button ID="btnCancel" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                BorderStyle="None" CssClass="redbtn" Text="Cancel"
                                ToolTip="Cancel" onclick="btnCancel_Click" />
                        </td>
                    </tr>
                </table>
                <br />
                <table>
                </table>
                <tr>
                </tr>
                <tr>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                    </td>
                </tr>
                <asp:GridView ID="grdDisputeBulkUpload" runat="server" AutoGenerateColumns="False" 
                    CellPadding="4" CssClass="gridStyle" DataSourceID="sqlDataSourceDisputeUpload" 
                    GridLines="Vertical" Visible="False" Width="921px">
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
                <asp:SqlDataSource ID="sqlDataSourceDisputeUpload" runat="server" SelectCommand="SELECT FNAME, UPLOADDATE, TOTAL_REC_COUNT, UPLOAD_REC_COUNT, REJECT_REC_COUNT, STATUS FROM RECON_UPLOADINFO"
                    ProviderName="<%$ ConnectionStrings:ReconConnection.ProviderName %>" 
                    ConnectionString="<%$ ConnectionStrings:ReconConnection %>">
                    </asp:SqlDataSource>
                <%--<asp:SqlDataSource ID="SqlDataSource1" runat="server" SelectCommand="SELECT FNAME, UPLOADDATE, TOTAL_REC_COUNT, UPLOAD_REC_COUNT, REJECT_REC_COUNT, STATUS FROM RECON_UPLOADINFO"
                    ProviderName="<%$ ConnectionStrings:ReconConnection.ProviderName %>" 
                    ConnectionString="<%$ ConnectionStrings:ReconConnection %>" 
                    onselecting="SqlDataSource1_Selecting">
                </asp:SqlDataSource>--%>
            </div>
            
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

