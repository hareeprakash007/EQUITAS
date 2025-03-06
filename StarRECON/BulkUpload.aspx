<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="BulkUpload.aspx.cs" Inherits="StarRecon.BulkUpload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" language="javascript">
        function LoadFiles() {
            document.getElementById('<%=btnBrowseLoad.ClientID%>').click();
        }
        $(document).ready(function () {
            $('#<%= selectAll.ClientID%>').click(
             function () {
                 $("INPUT[type='checkbox']").attr('checked', $('#<%= selectAll.ClientID%>').is(':checked'));
             });
        });
        function windowopen(fn) {
            //alert(fn);
            //alert("hai")
            window.open("Files\\Extraction\\Processedfiles\\" + fn);
        }
        function Enable() {
            document.getElementById('<%= DefaultPath.ClientID%>').disabled = false;
            document.getElementById('<%=Browse.ClientID %>').disabled = false;
        }
        function Disable() {
            //alert("hai");
            document.getElementById('<%=FUExtraction.ClientID %>').disabled = true;
            document.getElementById('<%=txtPath.ClientID %>').disabled = false;
        }
        function browse() {
            //alert("hai");
            //document.getElementById('<%= DefaultPath.ClientID%>').disabled = true;
            document.getElementById('<%=FUExtraction.ClientID %>').disabled = false;
            document.getElementById('<%=txtPath.ClientID %>').disabled = true;
        }
        function hide() {
            document.getElementById('<%= DefaultPath.ClientID%>').disabled = true;
            document.getElementById('<%=FUExtraction.ClientID %>').disabled = true;
            document.getElementById('<%=Browse.ClientID %>').disabled = true;
            document.getElementById('<%=txtPath.ClientID %>').disabled = true;
        }
        
    </script>

    <div style="height: 88%; width: 100%; left: 0px; position: relative;">
        <table style="height: 100%; width: 100%;" class="ContainerWrapper">
            <tr>
                <td style="height: 10%; width: 30%;">
                    <asp:RadioButton ID="Upload" GroupName="Ext"  Text="BulkUpload"
                        align="left" runat="server" onclick="Enable()" />
                       <%-- <asp:RadioButton ID="RadioButton1" GroupName="Ext"  Text="Extract"
                        align="left" runat="server" onclick="Enable()" />--%>
                    <%--<asp:RadioButton ID="Upload"  GroupName="Ext" Text="Upload" align="right"
                        onclick="hide()" runat="server" />--%>
                    <asp:RadioButton ID="DefaultPath" onclick="Disable()"  GroupName="path"
                        Text="Default" align="right" runat="server" />
                    <asp:RadioButton ID="Browse" GroupName="path" Text="Browse"  align="right"
                        onclick="browse()" runat="server" />
                </td>
                               <td><asp:TextBox ID="txtPath" AutoCompleteType="Disabled" runat="server"></asp:TextBox></td>
                <td style="width: 50%;">
                    <asp:FileUpload ID="FUExtraction" onchange="LoadFiles();" runat="server" CssClass="FileUpload"
                        multiple="true" />
                 </td>
                <td style="width: 25%;">
                <%--<asp:AccessDataSource EnableCaching
                    &nbsp;--%>
                </td>
            </tr>
            <tr>
                <td style="height: 55%; width: 100%;" colspan="3">
                    <table style="height: 100%; width: 100%;" class="ContainerWrapper">
                        <tr class="ContainerHeader">
                            <td style="height: 10%; width: 30%;" align="left">
                                Files
                            </td>
                            <td style="height: 10%; width: 35%;" align="left">
                                Processed Files
                            </td>
                            <td style="height: 10%; width: 35%;" align="left">
                                Rejected Files
                            </td>
                        </tr>
                        <tr>
                            <td style="height: 90%; width: 30%;" align="left">
                                <table style="height: 100%; width: 100%;">
                                    <tr>
                                        <td style="height: 90%; width: 100%; vertical-align: top;">
                                            <div style="height: 100%; width: 100%; position: relative; overflow: auto;">
                                                <asp:CheckBoxList ID="chkExtractFiles" CssClass="cbl" CellPadding="2" CellSpacing="2"
                                                    RepeatDirection="Vertical" runat="server">
                                                </asp:CheckBoxList>
                                            </div>
                                            <tr style="height: 5%;">
                                                <td style="width: 10%;">
                                                    <asp:CheckBox ID="selectAll" Text="Select All/Unselect All" onclick="ready();" runat="server" />
                                                </td>
                                            </tr>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="height: 5%; width: 100%;" align="center">
                                            <asp:Button ID="btnUpload" BackColor="Transparent" BorderColor="Transparent" BorderStyle="None"
                                                runat="server" Text="Upload" CssClass="bluebtn" 
                                                onclick="btnUpload_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td style="height: 90%; width: 35%;">
                                <table class="Container" cellpadding="0" cellspacing="0" width="100%" border="0">
                                    <tr class="GridHeaderExt">
                                        <td class="Separator" style="width: 3%;" align="right">
                                        </td>
                                        <td class="Separator" style="width: 69%">
                                            File
                                        </td>
                                        <td class="Separator" style="width: 18%" align="center">
                                            Size
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="5">
                                            <div style="height: 205px; overflow: auto;">
                                                <asp:GridView DataKeyNames="Name" ID="gvExtractProcessedFiles" AllowPaging="false"
                                                    runat="server" PagerStyle-HorizontalAlign="Center" AutoGenerateColumns="false"
                                                    Width="100%" CellPadding="0" BorderWidth="0" GridLines="None" ShowHeader="false"
                                                    OnRowCommand="gvExtractProcessedFiles_RowCommand">
                                                    <AlternatingRowStyle CssClass="GridAlternate" />
                                                    <RowStyle CssClass="GridNormalRow" />
                                                    <Columns>
                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Right">
                                                            <ItemTemplate>
                                                                <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                                                    <tr>
                                                                        <td class="GridNumberRow" style="width: 5%;" align="right">
                                                                            <%# string.Format("{0}",Container.DataItemIndex + 1 +".") %>
                                                                        </td>
                                                                        <td style="width: 63%; padding-left: 2px;" align="left">
                                                                            <asp:LinkButton ToolTip='<%# String.Format("Download {0}",Eval("Name")) %>' runat="server"
                                                                                ID="lbtnFiles" Text='<%#Eval("Name") %>' CommandArgument='<%#Eval("Name") %>'
                                                                                CommandName="downloadFile"></asp:LinkButton>
                                                                        </td>
                                                                        <td style="width: 22%" align="right">
                                                                            <%#Eval("ConvertedSize")%>
                                                                        </td>
                                                                        <td colspan="2" style="width: 5%" align="center">
                                                                            <asp:ImageButton Width="10" runat="server" ImageUrl="~/Images/Grid_ActionDelete.gif"
                                                                                ID="imgBtnDel" CommandName="deleteFile" CommandArgument='<%#Eval("Name") %>'
                                                                                AlternateText="Delete" ToolTip="Delete File" />
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                    <EmptyDataRowStyle CssClass="GridEmptyRow" />
                                                    <EmptyDataTemplate>
                                                        <span>No file processed</span>
                                                    </EmptyDataTemplate>
                                                </asp:GridView>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr class="GridFooter">
                                        <td colspan="5">
                                            <div style="float: left">
                                                Total Files:
                                                <%= gvExtractProcessedFiles.Rows.Count%>
                                                <asp:GridView DataKeyNames="Name" ID="gvRejectedFiles" AllowPaging="false" runat="server"
                                                    PagerStyle-HorizontalAlign="Center" AutoGenerateColumns="false" Width="100%"
                                                    CellPadding="0" BorderWidth="0" GridLines="None" ShowHeader="false" OnRowCommand="gvRejectedFiles_RowCommand">
                                                    <AlternatingRowStyle CssClass="GridAlternate" />
                                                    <RowStyle CssClass="GridNormalRow" />
                                                    <Columns>
                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Right">
                                                            <ItemTemplate>
                                                                <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                                                    <tr>
                                                                        <td class="GridNumberRow" style="width: 5%;" align="right">
                                                                            <%# string.Format("{0}",Container.DataItemIndex + 1 +".") %>
                                                                        </td>
                                                                        <td style="width: 63%; padding-left: 2px;" align="left">
                                                                            <asp:LinkButton ToolTip='<%# String.Format("Download {0}",Eval("Name")) %>' runat="server"
                                                                                ID="lbtnFiles" Text='<%#Eval("Name") %>' CommandArgument='<%#Eval("Name") %>'
                                                                                CommandName="downloadFile"></asp:LinkButton>
                                                                        </td>
                                                                        <td style="width: 22%" align="right">
                                                                            <%#Eval("ConvertedSize")%>
                                                                        </td>
                                                                        <td colspan="2" style="width: 5%" align="center">
                                                                            <asp:ImageButton Width="10" runat="server" ImageUrl="~/Images/Grid_ActionDelete.gif"
                                                                                ID="imgBtnDel" CommandName="deleteFile" CommandArgument='<%#Eval("Name") %>'
                                                                                AlternateText="Delete" ToolTip="Delete File" />
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                    <EmptyDataRowStyle CssClass="GridEmptyRow" />
                                                    <EmptyDataTemplate>
                                                        <span>No file processed</span>
                                                    </EmptyDataTemplate>
                                                </asp:GridView>
                                            </div>
                                            <div style="float: right">
                                                Total Size:
                                                <asp:Label runat="server" ID="lblTotalSizeProcFiles" Text="0 K"></asp:Label>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td style="height: 90%; width: 35%;">
                                <table class="Container" cellpadding="0" cellspacing="0" width="100%" border="0">
                                    <tr class="GridHeaderExt">
                                        <td class="Separator" style="width: 5%;" align="right">
                                        </td>
                                        <td class="Separator" style="width: 69%">
                                            File
                                        </td>
                                        <td class="Separator" style="width: 18%" align="center">
                                            Size
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="5">
                                            <div style="height: 205px; overflow: auto;">
                                            </div>
                                        </td>
                                    </tr>
                                    <tr class="GridFooter">
                                        <td colspan="5">
                                            <div style="float: left">
                                                Total Files:
                                                <%= gvRejectedFiles.Rows.Count%>
                                            </div>
                                            <div style="float: right">
                                                Total Size:
                                                <asp:Label runat="server" ID="lblTotalSizeRejFiles" Text="0 K"></asp:Label>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td style="height: 35%; width: 100%; border: solid 2px blue;" colspan="3">
                    <table style="height: 100%; width: 100%;">
                        <tr>
                            <td>
                                <div id="dvIcon" class="Information">
                                    Please select a file to upload
                                    <div id="dvProgressPrcent">
                                        0%
                                    </div>
                                </div>
                                <div id="dvProgressContainer" style="height: 13px">
                                </div>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <table style="display: none;">
            <tr>
                <td>
                    <asp:Button ID="btnBrowseLoad" runat="server" OnClick="btnBrowseLoad_OnClick" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>