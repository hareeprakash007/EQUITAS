<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_RMU.aspx.cs" Inherits="StarRECON.Config_RMU" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        window.onload = function () {
            adjustButtonWidth();
        };

        function adjustButtonWidth() {
            var btnProcess = document.getElementById('<%= btnProcess.ClientID %>');
            var textLength = btnProcess.textContent.length; // Get the length of the button text
            var minWidth = 150; // Minimum width for the button
            var calculatedWidth = minWidth + (textLength - 13) * 7; // Adjust the width based on the text length
            btnProcess.style.width = calculatedWidth + "px"; // Set the calculated width for the button
        }
    </script>
    <script type="text/javascript">
        window.onload = function () {
            var gridHeight = document.getElementById('<%= grvRoot.ClientID %>').offsetHeight;
            var maxHeight = 500; // Set a maximum height as per your requirement
            if (gridHeight > maxHeight) {
                document.getElementById('<%= grvRoot.ClientID %>').style.height = maxHeight + 'px';
            }
        }
</script>
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtdate.ClientID %>").unbind();
            $("#<%= txtdate.ClientID %>").datepicker();
            $("#<%= txtdate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= btnProcess.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtdate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Select the Date.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    document.getElementById('tdProgress').style.display = 'none';
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });
        }

        function FireServerClick() {
            document.getElementById('tdProgress').style.display = 'inline';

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
                        RMU
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" style="width: 100%; height: 100%;"
                            border="0">
                            <tr>
                                <td align="center">
                                    <table style="width: 40%; height: 35%;" border="0" cellpadding="0" cellspacing="0"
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
                                                        <tr>
                                                            <td style="padding-left: 100px;">
                                                                <asp:Label ID="lblSourcePath" runat="server" Text="Date" CssClass="lbl" />
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtdate" runat="server" CssClass="txt" ToolTip="Date"></asp:TextBox><font
                                                                    style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 100px;">
                                                                <asp:Label ID="lblServiceType" runat="server" Text="Service Type" CssClass="lbl" />
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlServicetype" runat="server" Width="155px" CssClass="ddl"
                                                                    AutoPostBack="True">
                                                                    <asp:ListItem Value="0" Text="----Select----"></asp:ListItem>
                                                                    <asp:ListItem Text="AOF" Value="AOF"></asp:ListItem>
                                                                    <asp:ListItem Text="SR" Value="SR"></asp:ListItem>
                                                                </asp:DropDownList><font
                                                                    style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" align="center">
                                                                <asp:Button ID="btnProcess" runat="Server" Text="Generate" CssClass="bluebtn" 
                                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent" OnClick="btnProcess_Click"
                                                                    OnClientClick="FireServerClick();"></asp:Button>
                                                                <asp:Button ID="btnCancelInt" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                                    CssClass="redbtnbig" BackColor="transparent" BorderStyle="None" BorderColor="transparent"
                                                                    Height="26px" Width="80px"></asp:Button>
                                                            </td>
                                                        </tr>
                                         <%--               <tr style="display: none" id="tdProgress">
                                                            <td colspan="2" align="center">
                                                                <img src="Images/HorizandalProgress.gif" alt="Progress" />
                                                            </td>
                                                        </tr>--%>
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
                </td> </tr>  <tr style="height:auto;"><td align="center">
                                                <div style="height:400px; overflow-x:scroll;">
                                                <asp:GridView ID="grvRoot" runat="server" Width="600px" AutoGenerateColumns="False"
                                                    GridLines="Vertical" CellPadding="5" CssClass="mGrid" EmptyDataText="No Records Found"
                                                    Style="margin: 0 auto; text-align: center; overflow: auto; height:50px; position: relative;  overflow-y: scroll;" OnRowCommand="grvRoot_RowCommand">
                                                    <Columns>
                                                        <asp:BoundField DataField="PROCESSDATE" SortExpression="PROCESSDATE" HeaderText="PROCESS DATE">
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="SERVICETYPE" SortExpression="SERVICETYPE" HeaderText="SERVICE TYPE">
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="FILELOCATION" SortExpression="FILELOCATION" HeaderText="FILE LOCATION">
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="USERNAME" SortExpression="USERNAME" HeaderText="USER NAME">
                                                        </asp:BoundField>
                                                        <asp:TemplateField HeaderText="Download">
                                                            <ItemTemplate>
                                                                <asp:ImageButton Width="12" runat="server" ImageUrl="~/Images/download-icon-3.png"
                                                                    ID="ImageBtnDwld" CommandName="DownloadFile" CommandArgument='<%#Eval("FILELOCATION") %>'
                                                                    ToolTip="Download File" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                    <RowStyle CssClass="td" Wrap="true" />
                                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                    <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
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
        <Triggers>
            <asp:PostBackTrigger ControlID="grvRoot"></asp:PostBackTrigger>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
