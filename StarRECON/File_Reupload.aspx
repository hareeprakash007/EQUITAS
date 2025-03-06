<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="File_Reupload.aspx.cs" Inherits="StarRecon.File_Reupload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {

        }

        function btnSave() {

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
        .indicator-button-yellow
        {
            background-color: #ff9e0c;
            color: black;
        }
    </style>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="ContainerWrapper" style="height: 100%; width: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        File Reupload
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                            <tr>
                                <td align="center">
                                    <table style="height: 100%; width: 95%;">
                                        <tr>
                                            <td style="width: 80%;" align="center">
                                                <div style="width: 100%; height: 50%;">
                                                    <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                        <tr>
                                                            <td style="width: 100%;" align="center">
                                                            </td>
                                                        </tr>
                                                          <tr>
                                                            <td style="width: 100%;" align="center">
                 
                <center>
                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr align="center">
                            <td align="center">
                                <asp:Label ID="lblmsg2" runat="server" Text="" CssClass="lblAlert" ForeColor="Red"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </center>
           
               </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center">
                                                                <div id="divMenuGrid" runat="server" style="overflow: auto; width: 910px; position: relative;">
                                                                    <asp:GridView ID="grvFilesUpload" EmptyDataText="No Records Found" runat="server"
                                                                        CssClass="mGrid" AutoGenerateColumns="False" Width="800px" GridLines="Vertical"
                                                                        OnSelectedIndexChanged="grvFilesUpload_SelectedIndexChanged" OnRowDataBound="grvFilesUpload_RowDataBound">
                                                                        <Columns>
                                                                            <asp:BoundField DataField="ENTRY_DTIME" SortExpression="ENTRY_DTIME" HeaderText="ENTRY DATE">
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="USER_ID" SortExpression="USER_ID" HeaderText="USER_ID">
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="USER_NAME" SortExpression="USER_NAME" HeaderText="USER_NAME">
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="TBL_NAME" SortExpression="TBL_NAME" HeaderText="TABLE NAME">
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="UPLOAD_FILE_NAME" SortExpression="UPLOAD_FILE_NAME" HeaderText="UPLOAD_FILE_NAME" />
                                                                            <asp:TemplateField HeaderText="Reupload">
                                                                                <ItemTemplate>
                                                                                    <asp:Button ID="btnreupload" runat="server" Text="Reupload" CssClass="bluebtn" BackColor="transparent"
                                                                                        BorderStyle="None" BorderColor="transparent" CommandArgument="btnreupload" OnClick="btn_reupload_Click" />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                        </Columns>
                                                                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                        <RowStyle CssClass="td" Wrap="True" />
                                                                        <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="False" />
                                                                    </asp:GridView>
                                                                </div>
                                                            </td>
                                                        </tr>
                                                    </table>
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
            <div id="Div1" runat="server" style="position: absolute; top: 112px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <center>
                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr align="center">
                            <td align="center">
                                <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </center>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
