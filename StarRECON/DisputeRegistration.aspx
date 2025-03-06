<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="DisputeRegistration.aspx.cs" Inherits="StarRECON.DisputeRegistration" %>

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
    <script language="javascript" type="text/javascript">
        function SelectSingleRadiobutton(rdbtnid) {
            var rdBtn = document.getElementById(rdbtnid);
            var rdBtnList = document.getElementsByTagName("input");
            for (i = 0; i < rdBtnList.length; i++) {
                if (rdBtnList[i].type == "radio" && rdBtnList[i].id != rdBtn.id) {
                    rdBtnList[i].checked = false;
                }
            }
        }
    </script>
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txttxnDate.ClientID %>").unbind();
            $("#<%= txttxnDate.ClientID %>").datepicker();
            $("#<%= txttxnDate.ClientID %>").keypress(function (event) { event.preventDefault(); });

            $("#<%= btnregister.ClientID %>").click(function () {
                var Msg = '';
                var count = 1;
                if ($('#<%=txtDispensedAmt.ClientID%>').val() == "") {
                    Msg = Msg + count + '.Enter Dispensed Amount..!' + '\n';
                    count++;
                }
                if ($('#<%=txtDispensedAmt.ClientID%>').val() != "") {
                    if ($('#<%= btnregister.ClientID %>').val() == "Register") {
                        if (confirm("Are you Sure want to register Transcation ?")) {
                            return true;
                        }
                        else {
                            return false;
                        }
                    }
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });

            $("#<%= btnSearch.ClientID %>").click(function () {
                var Msg = '';
                var count = 1;

                //             if ($('#<%=ddlBranchname.ClientID %>').val() == "0") {
                //                 Msg = Msg + count + '.Select Branch..!' + '\n';
                //                 count++;
                //             }
                if ($('#<%=txtcustname.ClientID%>').val() == "") {
                    Msg = Msg + count + '.Enter Customer Name..!' + '\n';
                    count++;
                }
                if ($('#<%=txtmobile.ClientID%>').val() == "") {
                    Msg = Msg + count + '.Enter Mobile Number..!' + '\n';
                    count++;
                }
                if ($('#<%=txttxnDate.ClientID%>').val() == "") {
                    Msg = Msg + count + '.Enter Transaction date..!' + '\n';
                    count++;
                }
                if ($('#<%=txtAccNo.ClientID%>').val() == "" && $('#<%=txtPan.ClientID%>').val() == "") {
                    Msg = Msg + count + '.Enter The Account or PAN Number..!' + '\n';
                    count++;
                }
                if ($('#<%=Txtamount.ClientID%>').val() == "") {
                    Msg = Msg + count + '.Enter Transaction Amount..!' + '\n';
                    count++;
                }
                if ($('#<%=ddlbankname.ClientID %>').val() == "0") {
                    Msg = Msg + count + '.Select Bank Name..!' + '\n';
                    count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });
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
                        Dispute Registration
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
                                                                <asp:Label ID="Label6" runat="server" Text="Branch Name" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:DropDownList ID="ddlBranchname" runat="server" AutoPostBack="true" CssClass="ddl">
                                                                </asp:DropDownList>
                                                                <%--<font
                                                                    style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                </font>--%>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="Label4" runat="server" Text="Customer Name" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="txtcustname" runat="server" CssClass="txt" ToolTip="Txn Date" MaxLength="100"></asp:TextBox><font
                                                                    style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="Label5" runat="server" Text="Customer Mobile" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="txtmobile" runat="server" CssClass="txt" ToolTip="Txn Date" MaxLength="100"></asp:TextBox><font
                                                                    style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="Label7" runat="server" Text="Bank Name" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:DropDownList ID="ddlbankname" runat="server"  CssClass="ddl">
                                                                </asp:DropDownList><font
                                                                    style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                </font>                                                                
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblDate" runat="server" Text="Txn Date" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="txttxnDate" runat="server" CssClass="txt" ToolTip="Txn Date" MaxLength="100"></asp:TextBox><font
                                                                    style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblAccNo" runat="server" Text="Account Number" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="txtAccNo" runat="server" CssClass="txt" ToolTip="AccNO" MaxLength="100"></asp:TextBox><font
                                                                    style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblPAN" runat="server" Text="PAN" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="txtPan" runat="server" CssClass="txt" ToolTip="Pan" MaxLength="100"></asp:TextBox><font
                                                                    style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="Label3" runat="server" Text="Txn Amount" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="Txtamount" runat="server" CssClass="txt" ToolTip="Amount" MaxLength="100"></asp:TextBox><font
                                                                    style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="Label1" runat="server" Text="Dispensed Amount" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="txtDispensedAmt" runat="server" CssClass="txt" ToolTip="Amount"   Text="0"
                                                                    MaxLength="100"></asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px;
                                                                        font-family: Verdana;"> * </font>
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
                                                <asp:Button ID="btnSearch" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn90" Text="Search" ToolTip="Generate" OnClick="btnSearch_Click" />
                                                <asp:Button ID="btnCancel" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="redbtn" Text="Cancel" ToolTip="Cancel" OnClick="btnCancel_Click" />
                                            </td>
                                        </tr>
                                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Always">
                                            <ContentTemplate>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label2" ForeColor="Brown" Font-Size="Medium" Font-Bold="true" Text="Search"
                                            runat="server"></asp:Label>
                                        <asp:TextBox ID="Txtsearchfee" runat="server" Width="200px" Height="20px" onkeyup="Search_Gridview(this)"></asp:TextBox>
                                    </td>
                                </tr>
                            </tr>
                            <tr>
                                <td align="center">
                                    <div id="divTTUM" style="overflow: auto; position: relative; width: 1000px; height: 150px;
                                        text-align: left;">
                                        <asp:GridView ID="gvGeneratedResult" runat="server" Width="1000px" OnRowDataBound="gvGeneratedResult_RowDataBound"
                                            OnRowCommand="gvGeneratedResult_RowCommand" GridLines="Vertical" CellPadding="4"
                                            CssClass="mGrid" OnSelectedIndexChanged="gvGeneratedResult_SelectedIndexChanged">
                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                            <RowStyle CssClass="td" Wrap="true" />
                                            <Columns>
                                                <asp:CommandField HeaderText="Select" Visible="false" ShowHeader="True" ShowSelectButton="True" />
                                                <asp:TemplateField HeaderText="Select Transcation">
                                                    <ItemTemplate>
                                                        <%--          <asp:LinkButton ID="lnkDOWNLOAD" runat="server" CommandName="DownloadBaseIIFile">Download</asp:LinkButton>--%>
                                                        <asp:RadioButton ID="rbselecttxn" ToolTip="select transcation" runat="server" OnClick="javascript:SelectSingleRadiobutton(this.id)" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3" align="center">
                                    <asp:Button ID="btnregister" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                        BorderStyle="None" CssClass="bluebtn90" Text="Register" ToolTip="Generate" OnClick="btnregister_Click" />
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
            <div id="Div1" runat="server" style="position: absolute; top: 130px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <center>
                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr align="center">
                            <td align="center">
                                <asp:Label ID="lblOutfileGenerationVal" runat="server" Text="" CssClass="lblAlert"
                                    ForeColor="Green"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </center>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="gvGeneratedResult" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:HiddenField ID="hfFileName" runat="server" />
    <asp:HiddenField ID="Fdate" runat="server" />
</asp:Content>
