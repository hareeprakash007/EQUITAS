<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="SettlementUploadProcess.aspx.cs" Inherits="StarRecon.SettlementUploadProcess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table style="height: 100%; width: 100%;">
                <tr>
                    <td style="height: 90%; width: 100%;">
                        <table class="ContainerWrapper" border="0px solid #000001;" cellpadding="2" cellspacing="0"
                            width="100%" height="500px">
                            <tr class="ContainerHeader">
                                <td align="center">
                                    Settlement File(s) for Upload
                                </td>
                            </tr>
                            <tr>
                                <td class="ContainerMargin">
                                    <table class="Container" style="background-color: #E1F5FC;" cellpadding="0" cellspacing="4" 
                                        width="100%" border="0">
                                        <tr>
                                            <td align="center">
                                                <div id="Div1" runat="server" style="position: relative; height: 65px; left: 0px;
                                                overflow: auto; border: 1;">
                                                <asp:CheckBoxList ID="rblUpload" runat="server" CssClass="cbl" RepeatColumns="2"
                                                    RepeatDirection="Vertical" CellPadding="5" CellSpacing="1">
                                                </asp:CheckBoxList>
                                            </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <div id="div2" style="overflow: auto; width: 250px; position: relative; height: 40px;
                                                    text-align: left; border: 1px solid #2F90AF;" runat="server">
                                                    <table>
                                                        <tr id="tr5" runat="server">
                                                            <td width="100%">
                                                                <asp:RadioButtonList ID="rblSelectUnselect" runat="server" CssClass="rbl" RepeatDirection="Horizontal"
                                                                    OnSelectedIndexChanged="rblSelectUnselect_SelectedIndexChanged" AutoPostBack="True"
                                                                    Font-Bold="true" Width="220px">
                                                                    <asp:ListItem>Select All</asp:ListItem>
                                                                    <asp:ListItem>Unselect All</asp:ListItem>
                                                                </asp:RadioButtonList>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <div id="div3" style="overflow: auto; width: 150px; position: relative; height: 40px;
                                                    text-align: left; border: 1px solid #2F90AF;" runat="server">
                                                    <table>
                                                        <tr id="tr6" runat="server">
                                                            <td>
                                                                <asp:Button ID="btnUpload" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                                    BorderStyle="None" CssClass="bluebtn" OnClick="btnUpload_Click" Text="Upload"
                                                                    ToolTip="Upload" />
                                                            </td>
                                                            <td>
                                                                <asp:Button ID="btnCancel" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                                    BorderStyle="None" CssClass="redbtn" OnClick="btnCancel_Click" Text="Cancel"
                                                                    ToolTip="Cancel" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <div id="divgrdRejectReason" style="overflow: auto; position: relative; height: 160px;
                                                                    text-align: left; border: 1px solid #2F90AF; width: 90%;" runat="server">
                                                    <asp:GridView ID="grdRejectReason" runat="server" Font-Size="11px" Font-Names="Verdana"
                                                        AutoGenerateColumns="False" CellPadding="4" CssClass="mGrid" GridLines="Vertical"
                                                        OnSelectedIndexChanged="grdRejectReason_SelectedIndexChanged" AllowPaging="false"
                                                        Width="770px">
                                                        <Columns>
                                                            <asp:BoundField DataField="FNAME" HeaderText="File Name" SortExpression="FNAME">
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="UPLOADDATE" HeaderText="Upload Date" SortExpression="UPLOADDATE">
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="TOTAL_REC_COUNT" HeaderText="File Count" SortExpression="TOTAL_REC_COUNT">
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="UPLOAD_REC_COUNT" HeaderText="Uploaded Count" SortExpression="UPLOAD_REC_COUNT">
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="REJECT_REC_COUNT" HeaderText="Rejected count" SortExpression="REJECT_REC_COUNT">
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="STATUS" HeaderText="Status" SortExpression="STATUS"></asp:BoundField>
                                                            <asp:CommandField HeaderText="Select to Know the Rejected Reason" ShowSelectButton="True">
                                                                <ControlStyle ForeColor="Black" />
                                                            </asp:CommandField>
                                                        </Columns>
                                                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                        <RowStyle CssClass="td" Wrap="true" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                    </asp:GridView>
                                                </div>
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
    </asp:UpdatePanel>
</asp:Content>
