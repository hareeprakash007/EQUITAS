<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" 
    CodeBehind="OutFileGeneration.aspx.cs" Inherits="StarRecon.OutFileGeneration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">
    function Search_Gridview(strKey) {
        var strGV = '<%= gvGeneratedResult.ClientID %>'
        var strData = strKey.value.toLowerCase().split(" ");
        var tblData = document.getElementById(strGV);

        var rowData;
        for (var i = 1; i < tblData.rows.length; i++) {
            rowData = tblData.rows[i].innerHTML;
            var styleDisplay = 'none';
            for (var j = 0; j < strData.length; j++) {
                if (rowData.toLowerCase().indexOf(strData[j]) >= 0)
                    styleDisplay = '';
                else {
                    styleDisplay = 'none';
                    break;
                }
            }
            tblData.rows[i].style.display = styleDisplay;
        }
    }    
    </script>
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtFromDate.ClientID %>").unbind();
            $("#<%= txtFromDate.ClientID %>").datepicker();
            $("#<%= txtFromDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txtToDate.ClientID %>").unbind();
            $("#<%= txtToDate.ClientID %>").datepicker();
            $("#<%= txtToDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
        }
        function Validate() {
            var Msg = '';
            var Count = 1;
            if (document.getElementById('<%= ddlFileType.ClientID %>').value == "0") {
                Msg = Msg + Count + '. Select File Type\n';
                Count++;
            }            
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else
                return true;
        }
        function OpenFile(FileName) {

            document.getElementById('<%= hfFileName.ClientID%>').value = FileName;

        }

        function setLayerPosition() {
            var PopUp = document.getElementById('<%= PopUp.ClientID %>');
            PopUp.style.left = '100px';
            PopUp.style.top = '120px';
            PopUp.style.width = '620px';
            PopUp.style.height = '350px';
            PopUp = null;
        }

        function showLayer() {
            setLayerPosition();
            var PopUp = document.getElementById('<%= PopUp.ClientID %>');
            PopUp.style.display = 'block';
            PopUp = null;
            return false;
        }

        function hideLayer() {
            var PopUp = document.getElementById('<%= PopUp.ClientID %>');
            PopUp.style.display = 'none';
            PopUp = null;
        }
        window.onresize = setLayerPosition;
    </script>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="ContainerWrapper" style="height: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        OutFile Generation
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                            <tr>
                                <td align="center">
                                    <table width="40%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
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
                                            <td align="center" style="padding-left: 10px;">
                                                <table>
                                                    <tbody>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblFileType" runat="server" Text="File Type" CssClass="lbl" />
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:DropDownList ID="ddlFileType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlFileType_SelectedIndexChanged" CssClass="ddl">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="Label1" runat="server" Text="Device Type" CssClass="lbl" />
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:DropDownList ID="ddldevicetype" runat="server"   CssClass="ddl">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="Label2" runat="server" Text="Txn Type" CssClass="lbl" />
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:DropDownList ID="ddltxntype" runat="server"   CssClass="ddl">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="Label3" runat="server" Text="Network Name" CssClass="lbl" />
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:DropDownList ID="ddlnetworkname" runat="server"   CssClass="ddl">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="Label4" runat="server" Text="ACQ_ISS Type" CssClass="lbl" />
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:DropDownList ID="ddlacqisstype" runat="server"   CssClass="ddl">
                                                                <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                                <asp:ListItem Text="Acquier" Value="A"></asp:ListItem>
                                                                <asp:ListItem Text="Issuer" Value="I"></asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="Label5" runat="server" Text="Branch Name" CssClass="lbl" />
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:DropDownList ID="ddlbranch" runat="server"   CssClass="ddl">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblDateFormat" runat="server"  Visible="false" Text="Date Format" CssClass="lbl" />
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:DropDownList ID="ddlDateFormat" Visible="false" runat="server" CssClass="ddl">
                                                                <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblFromDate" runat="server" Text="From Date" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="txtFromDate" runat="server" CssClass="txt" ToolTip="From Date"
                                                                    MaxLength="100"></asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px;
                                                                        font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblTodate" runat="server" Text="To Date" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="txtToDate" runat="server" CssClass="txt" ToolTip="To Date"
                                                                    MaxLength="100"></asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px;
                                                                        font-family: Verdana;"> * </font>
                                                            </td>
                                                            
                                                        </tr>                                                      
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblFinID" runat="server" Visible="false" Text="Financial ID" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="txtFinID" runat="server" Visible="false" Width="150px" CssClass="txt" ReadOnly="true"
                                                                    ToolTip="Financial ID"></asp:TextBox>
                                                                    <asp:HiddenField ID="HReason" runat="server"/>
                                                                    <asp:HiddenField ID="HRemarks" runat="server"/>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblReason" runat="server" Visible="false" Text="Reason" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                 <asp:DropDownList ID="ddlReason" Visible="false" runat="server" CssClass="ddl"
                                                                    Width="156px">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblRemarks" runat="server" Visible="false" Text="Remarks" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                  <asp:TextBox ID="txtRemarks" runat="server" Visible="false" Style="text-transform: uppercase;" autocomplete="off"
                                                                    CssClass="txt" ToolTip="Remarks" onkeypress="return isAlphabetic(this,event);"
                                                                    MaxLength="300" TextMode="MultiLine" Height="20px"></asp:TextBox>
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
                                                <img src="Images/cureve_12.jpg" width="1" height="15" alt="">
                                            </td>
                                            <td>
                                                <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="3" align="center">
                                                <asp:Button ID="btnGenerateTTUM" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn90" Text="Generate" ToolTip="Generate" OnClick="btnGenerateTTUM_Click"
                                                    OnClientClick="return Validate();" />
                                                <asp:Button ID="btnCancel" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="redbtn" Text="Cancel" ToolTip="Cancel" OnClick="btnCancel_Click" />
                                            </td>
                                        </tr>
                                        <tr>
                                                                    <td colspan="4" align="center">
                                                                    <asp:Label ID="Lblsearch" CssClass="search" Font-Bold="true" Font-Size="Medium" ForeColor="Brown" Text="Search" runat="server" ></asp:Label>
                                                                    <asp:TextBox ID="txtSearch" runat="server"  CssClass="search" onkeyup="Search_Gridview(this)"></asp:TextBox><br />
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
                                <td align="center">
                                    <div id="divTTUM" style="overflow: auto; position: relative; width: 800px; height: 300px;
                                        text-align: left;">
                                        <asp:GridView ID="gvGeneratedResult" runat="server" Width="700px" OnRowDataBound="gvGeneratedResult_RowDataBound"
                                            AutoGenerateColumns="true" GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnRowCommand="gvGeneratedResult_RowCommand" EmptyDataText="No Records Found" OnRowDeleting="gvGeneratedResult_RowDeleting" DataKeyNames="FILE_NAME">
                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                            <RowStyle CssClass="td" Wrap="true" />
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                            <Columns>
                                            <asp:TemplateField HeaderText="Download File">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkDOWNLOAD" runat="server" CommandName="Outfile">Download</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>                                                 
                                            <asp:TemplateField  Visible="false" HeaderText="Send to CBS">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkSFTP" Visible="false" runat="server" CommandName="CBSSFTP" >Send_to_CBS</asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Delete">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkdelete" runat="server" CommandName="Delete" >Delete</asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>                                                  
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <div id="PopUp" class="PopUpDiv" runat="server" style="display: none;">
                                        <table style="height: 100%; width: 100%;">
                                            <tr>
                                                <td align="right" style="height: 1%; width: 100%;">
                                                    <img id="Close" src="Images/close.png" title="Click to close" onclick="hideLayer();"
                                                        style="cursor: hand;" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="height: 99%; width: 100%;">
                                                    <asp:Panel ID="PnlTTUMViewer" runat="server" Width="100%" Height="100%" ScrollBars="Auto"
                                                        GroupingText="File Details" Style="margin-top: 0px">
                                                        <asp:TextBox ID="txtTTUMViewer" runat="server" Wrap="false" Width="560px" Height="280px"
                                                            TextMode="MultiLine" AutoPostBack="True"></asp:TextBox>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>

            <div id="Div2" runat="server" style="position: absolute; top: 130px; left: 140px;
                width: 700px; height: 40px;" align="center">
                <table>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblOutfileGenerationVal" runat="server" Text="" CssClass="lbl" Height="30px"
                                Width="461px" Font-Bold="True" Font-Size="13pt"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
         <Triggers>
            <asp:PostBackTrigger ControlID="gvGeneratedResult" />
        </Triggers>
    </asp:UpdatePanel>    
    <asp:HiddenField ID="hfFileName" runat="server" />
</asp:Content>
