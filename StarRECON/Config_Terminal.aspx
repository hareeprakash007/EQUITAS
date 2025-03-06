<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_Terminal.aspx.cs" Inherits="StarRecon.Config_TerminalConfig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
 <style type="text/css">
#txtSearch
{
 font-size:12px;
 font-family:Calibri;
 width:200px;
 height:20px;
 color:Green;
 }
 .search
 {
     left:500px;
 }
</style>
<script type="text/javascript">
    function Search_Gridview(strKey) {
        var strGV = '<%= grvTermID.ClientID %>'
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
            $("#<%= txtTerminalName.ClientID %>").attr('maxlength', '10');
            $("#<%= txtTerminalDesc.ClientID %>").attr('maxlength', '15');
            $("#<%= txtCashLiveDate.ClientID %>").unbind();
            $("#<%= txtCashLiveDate.ClientID %>").datepicker();
            $("#<%= txtCashLiveDate.ClientID %>").keypress(function (event) { event.preventDefault(); });

            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtTerminalName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Terminal Make Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtTerminalDesc.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Terminal Description.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlDeviceType.ClientID %>").val() == "--Select--") {
                    Msg = Msg + Count + '. Please select the Device Name.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });
            $("#<%= btnSaveTC.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select the Financial Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtTermSno.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Terminal SerialNo.' + '\n';
                    Count++;
                }
                if ($("#<%= txtTermName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Terminal Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtTermID.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Terminal ID.' + '\n';
                    Count++;
                }
//                if ($("#<%= txtTermAcct.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter the Terminal Account.' + '\n';
//                    Count++;
//                }
//                if ($("#<%= txtTermLoc.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter the Terminal Location.' + '\n';
//                    Count++;
//                }
                if ($("#<%= ddlTermBranchName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select the Terminal Branch Name.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlTermType.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select the Terminal Type.' + '\n';
                    Count++;
                }
                if ($("#<%= txtCashLiveDate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Cashlive Date.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlNoOfCassette.ClientID %>").val() == "--Select--") {
                    Msg = Msg + Count + '. Please select the No of Cassette.' + '\n';
                    Count++;
                }
                //                if ($("#<%= ddlCassette1.ClientID %>").val() == "0") {
                //                    Msg = Msg + Count + '. Please select the No of Cassette1.' + '\n';
                //                    Count++;
                //                }
                //                if ($("#<%= ddlCassette2.ClientID %>").val() == "0") {
                //                    Msg = Msg + Count + '. Please select the No of Cassette2.' + '\n';
                //                    Count++;
                //                }
                //                if ($("#<%= ddlCassette3.ClientID %>").val() == "0") {
                //                    Msg = Msg + Count + '. Please select the No of Cassette3.' + '\n';
                //                    Count++;
                //                }
                //                if ($("#<%= ddlCassette4.ClientID %>").val() == "0") {
                //                    Msg = Msg + Count + '. Please select the No of Cassette4.' + '\n';
                //                    Count++;
                //    }
                if ($("#<%= ddlNoOfCassette.ClientID %>").val() == "1") {
                    if ($("#<%= ddlCassette1.ClientID %>").val() == "0") {
                        Msg = Msg + Count + '. Please select the No of Cassette1.' + '\n';
                        Count++;
                    }
                }
                if ($("#<%= ddlNoOfCassette.ClientID %>").val() == "2") {
                    if ($("#<%= ddlCassette1.ClientID %>").val() == "0") {
                        Msg = Msg + Count + '. Please select the No of Cassette1.' + '\n';
                        Count++;
                    }
                    if ($("#<%= ddlCassette2.ClientID %>").val() == "0") {
                        Msg = Msg + Count + '. Please select the No of Cassette2.' + '\n';
                        Count++;
                    }
                }
                if ($("#<%= ddlNoOfCassette.ClientID %>").val() == "3") {
                    if ($("#<%= ddlCassette1.ClientID %>").val() == "0") {
                        Msg = Msg + Count + '. Please select the No of Cassette1.' + '\n';
                        Count++;
                    }
                    if ($("#<%= ddlCassette2.ClientID %>").val() == "0") {
                        Msg = Msg + Count + '. Please select the No of Cassette2.' + '\n';
                        Count++;
                    }
                    if ($("#<%= ddlCassette3.ClientID %>").val() == "0") {
                        Msg = Msg + Count + '. Please select the No of Cassette3.' + '\n';
                        Count++;
                    }
                }
                if ($("#<%= ddlNoOfCassette.ClientID %>").val() == "4") {
                    if ($("#<%= ddlCassette1.ClientID %>").val() == "0") {
                        Msg = Msg + Count + '. Please select the No of Cassette1.' + '\n';
                        Count++;
                    }
                    if ($("#<%= ddlCassette2.ClientID %>").val() == "0") {
                        Msg = Msg + Count + '. Please select the No of Cassette2.' + '\n';
                        Count++;
                    }
                    if ($("#<%= ddlCassette3.ClientID %>").val() == "0") {
                        Msg = Msg + Count + '. Please select the No of Cassette3.' + '\n';
                        Count++;
                    }
                    if ($("#<%= ddlCassette4.ClientID %>").val() == "0") {
                        Msg = Msg + Count + '. Please select the No of Cassette4.' + '\n';
                        Count++;
                    }
                }
                //                if (!$("input[name='RadioTerminal']:checked").val())
                //                {
                //                    Msg = Msg + Count + '. Please select ' + '\n';
                //                    Count++;
                //                }

//                var checkedRadio = $("#RadioTerminal.ClientID");
//                if (checkedRadio.length > 0) {
//                    var selectedValue = checkedRadio.val();
//                    var selectedText = checkedRadio.next().html();
//                    alert("Selected Text: " + selectedText + " Selected Value: " + selectedValue);
//                } else {
//                    alert(checkedRadio);
//                    alert("Item not selected.");
//                }

                if ($("#<%= rblSelectProcess.ClientID %>").is() == "No") {
                    aler("Hi");
                    $('#<%=ddlAgent.ClientID %>').attr("disabled", true);
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });


            $("#<%= txtTerminalName.ClientID %>").keypress(function (event) {
                return isAlphaNumeric("#<%= txtTerminalName.ClientID %>", event);
            });
            $("#<%= txtTerminalDesc.ClientID %>").keypress(function (event) {
                return isAlphaNumeric("#<%= txtTerminalDesc.ClientID %>", event);
            });
        }
    </script>
         <script type="text/javascript" language="javascript">
             $("#btnSaveTC").live("click", function () {
                 var checkedRadio = $("#RadioTerminal input[type=radio]:checked");
                 if (checkedRadio.length > 0) {
                     var selectedValue = checkedRadio.val();
                     var selectedText = checkedRadio.next().html();
                     alert("Selected Text: " + selectedText + " Selected Value: " + selectedValue);
                 } else {
                     alert("Item not selected.");
                 }
             });
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="True">
        <ContentTemplate>
<%--            <table border="0" cellpadding="2" cellspacing="2" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblTerminalMakeVal" runat="server" Text="" CssClass="lblAlert" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                    </td>
                    <td align="center">
                        <asp:Label ID="lblTerminalVal" runat="server" Text="" CssClass="lblAlert"></asp:Label>
                    </td>
                </tr>
            </table>--%>
            <div style="left: 5px; overflow: auto; position: relative;" id="divMain">
                <table style="height: 100%; width: 100%;">
                    <tr>
                        <td style="width: 100%;" align="center">
                            <div style="width: 100%; height: 100%;">
                                <ajaxToolkit:TabContainer ID="ajaxTabContainer" runat="server" CssClass="fancy fancy-blue">
                                    <ajaxToolkit:TabPanel ID="AjaxTabPanelTerMake" runat="server">
                                        <HeaderTemplate>
                                            Terminal Make Configuration
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="pnlTerminalMakeConfig" Height="450px" Width="900px" runat="server">
                                                <table width="80%" border="0" cellpadding="3" cellspacing="0" bgcolor="#FFFFFF" align="center">
                                                    <tr>
                                                        <td align="center">
                                                            <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                        <div class="subTitle">
                                                                            TerminalMake Configuration</div>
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
                                                                        <table cellpadding="3" cellspacing="3" border="0" align="center">
                                                                            <tbody>
                                                                                <tr>
                                                                                    <td valign="top">
                                                                                        <table cellpadding="0px" cellspacing="2px">
                                                                                            <tbody>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblTerminalName" runat="server" Text="Terminal Name" Width="105px"
                                                                                                            CssClass="lbl" ForeColor="Black"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtTerminalName" runat="server" Width="166px" CssClass="txt" ToolTip="Terminal Name"
                                                                                                            AutoComplete="off" MaxLength="500" Height="14px"></asp:TextBox>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                            * </font>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblTerminalDesc" runat="server" ToolTip="Terminal Desc" Text="Terminal Description"
                                                                                                            CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtTerminalDesc" runat="server" Width="166px" CssClass="txt" ToolTip="Terminal Desc"
                                                                                                            AutoComplete="off" Height="14px"></asp:TextBox>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                            * </font>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblDeviceType" runat="server" ToolTip="DeviceType" Text="DeviceType"
                                                                                                            CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:DropDownList ID="ddlDeviceType" runat="server" Width="168px" CssClass="ddl"
                                                                                                            ToolTip="Device Type" AutoPostBack="True" OnSelectedIndexChanged="ddlDeviceType_SelectedIndexChanged">
                                                                                                            <asp:ListItem>--Select--</asp:ListItem>
                                                                                                            <asp:ListItem>ATM</asp:ListItem>
                                                                                                            <asp:ListItem>POS</asp:ListItem>
                                                                                                        </asp:DropDownList>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                            * </font>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr style="display: none">
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblFinIDMake" runat="server" Text="Financial ID" Width="70px" CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtFinIDMake" runat="server" Width="150px" CssClass="txt" ReadOnly="True"
                                                                                                            ToolTip="Financial ID"></asp:TextBox>
                                                                                                        <asp:HiddenField ID="HReason" runat="server" />
                                                                                                        <asp:HiddenField ID="HRemarks" runat="server" />
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblReasonMake" runat="server" Text="Reason" Width="70px" CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:DropDownList ID="ddlReasonMake" runat="server" CssClass="ddl" Width="156px">
                                                                                                        </asp:DropDownList>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblRemarksMake" runat="server" Text="Remarks" Width="70px" CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtRemarksMake" runat="server" Style="text-transform: uppercase;"
                                                                                                            autocomplete="off" CssClass="txt" ToolTip="Remarks" onkeypress="return isAlphabetic(this,event);"
                                                                                                            MaxLength="300" TextMode="MultiLine" Height="20px" 
                                                                                                            ontextchanged="txtRemarksMake_TextChanged" AutoPostBack="True" 
                                                                                                           ></asp:TextBox>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </tbody>
                                                                                        </table>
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
                                                                        <img src="Images/cureve_12.jpg" width="1" height="15">
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="2" align="center">
                                                                        <asp:Button ID="btnNew" OnClick="btnNew_Click" runat="server" Text="New" CssClass="bluebtn"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                        <asp:Button ID="btnEdit" OnClick="btnEdit_Click" runat="server" Text="Edit" CssClass="bluebtn"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                        <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="server" Text="Save" CssClass="bluebtn"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                        <asp:Button ID="btnDelete" OnClick="btnDelete_Click" runat="server" Text="Delete"
                                                                            CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                        </asp:Button>
                                                                        <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                                            CssClass="redbtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"
                                                                             Height="26px" Width="66px">
                                                                        </asp:Button>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                   
                                                        <tr>
                                                            <td>
                                                                <div ID="div4" style="overflow: auto; position: relative; width: 750px; height: 200px;
                                                                text-align: left;">
                                                                    <asp:GridView ID="grvTerminalID" runat="server" AutoGenerateColumns="False" 
                                                                        CellPadding="5" CssClass="mGrid" GridLines="Vertical" 
                                                                        OnRowDataBound="grvTerminalID_RowDataBound" 
                                                                        OnSelectedIndexChanged="grvTerminalID_SelectedIndexChanged" Width="720px">
                                                                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                        <Columns>
                                                                            <asp:BoundField DataField="FIN_NAME" HeaderText="FINANCIAL NAME" 
                                                                                SortExpression="FIN_NAME">
                                                                            <ItemStyle Wrap="True" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="TERMINAL_NAME" HeaderText="TERMINAL NAME" 
                                                                                SortExpression="TERMINAL_NAME" />
                                                                            <asp:BoundField DataField="TERMINAL_DESC" HeaderText="TERMINAL DESC" 
                                                                                SortExpression="TERMINAL_DESC" />
                                                                            <asp:BoundField DataField="DEVICE_TYPE" HeaderText="DEVICETYPE" 
                                                                                SortExpression="DEVICE_TYPE" />
                                                                            <asp:BoundField DataField="SNO" HeaderText="SNO" SortExpression="SNO" />
                                                                            <asp:BoundField DataField="STATUS" HeaderText="Status" SortExpression="STATUS">
                                                                            <ItemStyle Wrap="True" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="MAKER_ID" HeaderText="Maker User" 
                                                                                SortExpression="MAKER_ID">
                                                                            <ItemStyle Wrap="True" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="CHECKER_ID" HeaderText="Checker User" 
                                                                                SortExpression="CHECKER_ID">
                                                                            <ItemStyle Wrap="True" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="CREATED_DATE" HeaderText="Created Date" 
                                                                                SortExpression="CREATED_DATE">
                                                                            <ItemStyle Wrap="True" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="AUTHORIZE_DATE" HeaderText="Authorized Date" 
                                                                                SortExpression="AUTHORIZE_DATE">
                                                                            <ItemStyle Wrap="True" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="REASON_CODE" HeaderText="Reject Reason" 
                                                                                SortExpression="REASON_CODE">
                                                                            <ItemStyle Wrap="True" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" 
                                                                                SortExpression="REMARKS">
                                                                           
                                                                            <ItemStyle Wrap="True" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="DELETE_STATUS" HeaderText="Delete_Status" 
                                                                                SortExpression="Delete_Status">
                                                                           
                                                                            <ItemStyle Wrap="True" />
                                                                            </asp:BoundField>
                                                                            <asp:CommandField HeaderText="Select For Edit/Delete" ShowSelectButton="True">
                                                                            <ItemStyle ForeColor="Black" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                            </asp:CommandField>
                                                                        </Columns>
                                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="True" />
                                                                        <RowStyle CssClass="td" Wrap="True" />
                                                                        <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                    </asp:GridView>
                                                                </div>
                                                            </td>
                                                        </tr>
                                                       
                                                </table>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>
                                    <ajaxToolkit:TabPanel ID="AjaxTerminalConfig" runat="server">
                                        <HeaderTemplate>
                                            Terminal Detail Configuration
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="PnlTerminalConfig" Height="470px" Width="900px" runat="server">
                                                <table width="100%" border="0" cellpadding="3" cellspacing="0" bgcolor="#FFFFFF"
                                                    align="center">
                                                    <tr>
                                                        <td align="center">
                                                            <table width="820px" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                        <div class="subTitle">
                                                                            Terminal Detail Configuration</div>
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
                                                                        <table width="100%" border="0" cellpadding="3" cellspacing="3" bgcolor="#FFFFFF"
                                                                            align="center">
                                                                            <tbody>                                                                           
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblTermSno" runat="server" ToolTip="Terminal Sno" Text="Sno" CssClass="lbl"
                                                                                            Visible="False"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtTermSno" runat="server" CssClass="txt" ToolTip="Terminal Sno"
                                                                                            ReadOnly="True" Visible="False" Width="180px"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <%--=============================1===============================================--%>
                                                                                    <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblFinName" runat="server" Text="Financial Name" Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlFinName" runat="server" Width="185px" CssClass="ddl" ToolTip="Financial Name"
                                                                                            AutoPostBack="true" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                   <td>
                                                                                        <asp:Label ID="lblTermName" runat="server" ToolTip="Terminal Name" Text="Name" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtTermName" runat="server" CssClass="txt" ToolTip="Terminal Name"
                                                                                            AutoComplete="off" MaxLength="30" Width="180px"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <%--=============================2===============================================--%>
                                                                                <tr>                                                                          
                                                                                    <td>
                                                                                        <asp:Label ID="lblTermID" runat="server" ToolTip="Terminal ID" Text="ID" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtTermID" runat="server" CssClass="txt" ToolTip="Terminal ID" MaxLength="10"
                                                                                            AutoComplete="off" Width="180px" AutoPostBack="true" ontextchanged="txtTermID_TextChanged"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblTermAcct" runat="server" ToolTip="Terminal Account" Text="Account"
                                                                                            CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtTermAcct" runat="server" CssClass="txt" ToolTip="Terminal Account"
                                                                                            MaxLength="19" Width="180px" AutoComplete="off"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                 <%--=============================3===============================================--%>
                                                                                <tr>                                                  
                                                                                    <td>
                                                                                        <asp:Label ID="lblTermLoc" runat="server" ToolTip="Terminal Location" Text="Location"
                                                                                            CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtTermLoc" runat="server" CssClass="txt" ToolTip="Terminal Location"
                                                                                            Height="13px" MaxLength="280" TextMode="MultiLine" Width="180px" AutoCompleteType="Disabled"
                                                                                            onfocus="disableautocompletion(this.id);"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblTermBranchName" runat="server" Text="Branch Name" Width="180px"
                                                                                            CssClass="lbl" ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlTermBranchName" runat="server" Width="185px" CssClass="ddl"
                                                                                            ToolTip="Branch Name" AutoComplete="off">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <%--=============================4===============================================--%>
                                                                                <tr>
                                                                                    
                                                                                    <td>
                                                                                        <asp:Label ID="lblTermType" runat="server" Text="Terminal Make" Width="180px" CssClass="lbl"
                                                                                            ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlTermType" runat="server" Width="185px" CssClass="ddl" ToolTip="Terminal Type">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label5" runat="server" ToolTip="Terminal Account" Text="No of Cassette"
                                                                                            CssClass="lbl" ></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlNoOfCassette" runat="server" Width="185px" CssClass="ddl"
                                                                                            ToolTip="Financial Name" AutoPostBack="true" OnSelectedIndexChanged="ddlNoOfCassette_SelectedIndexChanged">
                                                                                            <asp:ListItem>--Select--</asp:ListItem>
                                                                                            <asp:ListItem>0</asp:ListItem>
                                                                                            <asp:ListItem>1</asp:ListItem>
                                                                                            <asp:ListItem>2</asp:ListItem>
                                                                                            <asp:ListItem>3</asp:ListItem>
                                                                                            <asp:ListItem>4</asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <%--=============================visiable False===============================================--%>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblCashLiveDt" runat="server" Text="CashLive Date" Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black" Visible="false"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtCashLiveDate" runat="server" ToolTip="CashLive Date" Width="180px" Visible="false"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label3" runat="server" Text="Out Sourcing" CssClass="lbl" Visible="false"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:RadioButtonList ID="rblSelectProcess" runat="server" CssClass="rbl" RepeatDirection="Horizontal"
                                                                                            AutoPostBack="True" OnTextChanged="rblSelectProcess_OnTextChanged" Width="185px"
                                                                                            RepeatColumns="2" Visible="false">
                                                                                            <asp:ListItem Selected="True">Yes</asp:ListItem>
                                                                                            <asp:ListItem>No</asp:ListItem>
                                                                                        </asp:RadioButtonList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="Label1" runat="server" Text="Terminal Group" Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black" Visible="false"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlGroupName" runat="server" Width="185px" CssClass="ddl" ToolTip="Financial Name" Visible="false">
                                                                                        </asp:DropDownList >
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label2" runat="server" Text="Terminal Region" CssClass="lbl" Visible="false"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlRegion" runat="server" Width="185px" CssClass="ddl" ToolTip="Region Name" Visible="false">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="Label4" runat="server" Text="Terminal Agent" CssClass="lbl" Visible="false"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlAgent" runat="server" Width="185px" CssClass="ddl" ToolTip="Terminal Agent" Visible="false">
                                                                                        </asp:DropDownList>
                                                                                    </td>                                                            
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="Label6" runat="server" ToolTip="Terminal Location" Text="Cassette 1"
                                                                                            CssClass="lbl" ></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlCassette1" runat="server" Width="185px" CssClass="ddl" ToolTip="Cassette 1">                                                                                         
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label7" runat="server" Text="Cassette 2" Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black" ></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlCassette2" runat="server" Width="185px" CssClass="ddl" ToolTip="Cassette 2">                                                                                           
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="Label8" runat="server" Text="Cassette 3" Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black" ></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlCassette3" runat="server" Width="185px" CssClass="ddl" ToolTip="Cassette 3">                                                                                           
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label9" runat="server" Text="Cassette 4" Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlCassette4" runat="server" Width="185px" CssClass="ddl" ToolTip="Cassette 4" >                                            
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                 <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="Label10" runat="server" Text="Outsource" Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black" ></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                     <asp:RadioButtonList ID="RadioOutsource" runat="server" Width="185px" RepeatDirection="Horizontal" AutoPostBack="true"  onselectedindexchanged="RadioOutsource_SelectedIndexChanged" Font-Size="Small">
                                                                                                <asp:ListItem Value="1" Text="YES"  />
                                                                                                <asp:ListItem Value="2" Text="NO"  />
                                                                                      </asp:RadioButtonList> 
                                                                    
                                                                                    </td>
                                                                                       <td>
                                                                                        <asp:Label ID="Label11" runat="server" Text="Terminal Type" Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black" ></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlterminaltype" runat="server" Width="185px" CssClass="ddl" ToolTip="Terminal Type">                                                                                           
                                                                                        </asp:DropDownList>
                                                                                    </td>  
<%--                                                                                    <td>
                                                                                        <asp:Label ID="Label11" runat="server" Text="Terminal Type" Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                     <asp:RadioButtonList ID="RadioTerminal" runat="server" Width="185px" RepeatDirection="Horizontal">
                                                                                                <asp:ListItem Value="1" Text="CDM"  />
                                                                                                <asp:ListItem Value="2" Text="BNA"  />
                                                                                      </asp:RadioButtonList>                                             
                                                                                    </td>--%>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="Label12" runat="server" Text="Outsourcing Agent" Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black" ></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="Dropoutsource" runat="server" Width="185px" CssClass="ddl" ToolTip="Outsource">                                                                                           
                                                                                        </asp:DropDownList>
                                                                                    </td>                                                  
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblReasonDetail" runat="server" Text="Reason" Width="70px" CssClass="lbl" Visible="false"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlReasonDetail" runat="server" CssClass="ddl" Width="156px" Visible="false">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblRemarksDetail" runat="server" Text="Remarks" Width="70px" CssClass="lbl" Visible="false"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtRemarksDetail" runat="server" Style="text-transform: uppercase;"
                                                                                            autocomplete="off" CssClass="txt" ToolTip="Remarks" onkeypress="return isAlphabetic(this,event);"
                                                                                            MaxLength="300" TextMode="MultiLine" Height="20px" Visible="false"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblFinIDDetail" runat="server" Text="Financial ID" Width="70px" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtFinIDDetail" runat="server" Width="150px" CssClass="txt" ReadOnly="true"
                                                                                            ToolTip="Financial ID"></asp:TextBox>
                                                                                        <asp:HiddenField ID="HiddenField1" runat="server" />
                                                                                        <asp:HiddenField ID="HiddenField2" runat="server" />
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
                                                                        <img src="Images/cureve_12.jpg" width="1" height="15">
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="4" align="center">
                                                                        <asp:Button ID="btnNewTC" OnClick="btnNewTC_Click" runat="Server" Text="New" CssClass="bluebtn"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                        <asp:Button ID="btnEditTC" OnClick="btnEditTC_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                        <asp:Button ID="btnSaveTC" OnClick="btnSaveTC_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                        <asp:Button ID="btnDeleteTC" OnClick="btnDeleteTC_Click" runat="Server" Text="Delete"
                                                                            CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                        </asp:Button>
                                                                        <asp:Button ID="btnCancelTC" OnClick="btnCancelTC_Click" runat="server" Text="Cancel"
                                                                            CssClass="redbtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"
                                                                            Height="26px" Width="66px">
                                                                        </asp:Button>
                                                                         <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Always">
                                                                        <ContentTemplate>
                                                                        <asp:Button ID="Btnexport" runat="Server" OnClick="Btnexport_Click" Text="Export" CssClass="bluebtn"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button> 
                                                                        </ContentTemplate>
                                                                        <Triggers>
                                                                        <asp:PostBackTrigger ControlID="Btnexport" />
                                                                        </Triggers>
                                                                        </asp:UpdatePanel>                                                                                                                                                
                                                                    </td>
                                                                    <tr>
                                                                    <td colspan="4" align="center">
                                                                    <asp:Label ID="Lblsearch" CssClass="search" Font-Bold="true" Font-Size="Medium" ForeColor="Brown" Text="Search" runat="server" ></asp:Label>
                                                                    <asp:TextBox ID="txtSearch" runat="server"  CssClass="search" onkeyup="Search_Gridview(this)"></asp:TextBox><br />
                                                                    </td>
                                                                    </tr>
                                                                </tr>                                  
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center">
                                                            <div id="TerminalGrid" style="overflow: auto; position: relative; left: 2PX; width: 820px;
                                                                height: 185px; text-align: left;">
                                                                <asp:GridView ID="grvTermID" runat="server" Width="800px" AutoGenerateColumns="False"
                                                                    GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grvTermID_SelectedIndexChanged"
                                                                    OnRowDataBound="grvTermID_RowDataBound" EmptyDataText="No Record Found">
                                                                    <Columns>
                                                                        <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="Finacial Name">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="TERMINAL_NAME" SortExpression="TERMINAL_NAME" HeaderText="Name">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="TERMINAL_ID" SortExpression="TERMINAL_ID" HeaderText="ID"
                                                                            ReadOnly="True">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="TERMINAL_LOC" SortExpression="TERMINAL_LOC" HeaderText="Location">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="TERMINAL_ACCOUNT_NO" SortExpression="TERMINAL_ACCOUNT_NO"
                                                                            HeaderText="Account No">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="BRANCH_ID" SortExpression="BRANCH_ID" HeaderText="Branch Id">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="TERMINAL_MAKE" SortExpression="TERMINAL_TYPE" HeaderText="Terminal Make">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>                                                                       
                                                                        <asp:BoundField DataField="NO_OF_CASSETTE" SortExpression="NO_OF_CASSETTE" HeaderText="No Of Cassette">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="CASSET1" SortExpression="CASSET1" HeaderText="Cassette 1">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="CASSET2" SortExpression="CASSET2" HeaderText="Cassette 2">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="CASSET3" SortExpression="CASSET3" HeaderText="Cassette 3">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="CASSET4" SortExpression="CASSET4" HeaderText="Cassette 4">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="TERMINAL_SNO" SortExpression="TERMINAL_SNO" HeaderText="Sno">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="MAKER_ID" SortExpression="MAKER_ID" HeaderText="Maker User">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="CHECKER_ID" SortExpression="CHECKER_ID" HeaderText="Checker User">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="Created Date">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="Authorized Date">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="REASON_CODE" SortExpression="REASON_CODE" HeaderText="Reject Reason">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="REMARKS" SortExpression="REMARKS" HeaderText="Remarks">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="DELETE_STATUS" SortExpression="DELETE_STATUS" HeaderText="DELETE_STATUS">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                         <asp:BoundField DataField="OUTSOURCING" SortExpression="OUTSOURCING" HeaderText="OUTSOURCING">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                         <asp:BoundField DataField="TERMINAL_TYPE" SortExpression="TERMINAL_TYPE" HeaderText="TERMINAL_TYPE">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                         <asp:BoundField DataField="AGENCY_ID" SortExpression="AGENCY_ID" HeaderText="AGENCY_ID">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:CommandField ShowSelectButton="true" HeaderText="Select For Edit/Delete ">
                                                                            <ItemStyle Wrap="true" ForeColor="black" HorizontalAlign="Center" VerticalAlign="Middle">
                                                                            </ItemStyle>
                                                                        </asp:CommandField>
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

                                            </asp:Panel>
                                        </ContentTemplate>                                                         
                                    </ajaxToolkit:TabPanel>
                                </ajaxToolkit:TabContainer>
                                <table align="right">
                                        <tr style="top:10px">
                                        <td>
                                        
                                        </td>
                                        </tr>
                                        </table>                                      
                            </div>
                        </td>
                    </tr>
                </table>              
            </div>
            <div id="Div1" runat="server" style="position: absolute; top: 190px; left: 250px;
                width: 1000px; height: 40px;" align="center">
                <center>
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr align="center">
                    <td align="center">
                        <asp:Label ID="lblTerminalVal" runat="server" Text=""  CssClass="lblAlert" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            </center>
            </div>             
        </ContentTemplate>         
        
    </asp:UpdatePanel> 
    <asp:HiddenField ID="hfUpdateId" runat="server" />
    <asp:HiddenField ID="SrcIsSuccess" runat="server" />
    <asp:HiddenField ID="DesIsSuccess" runat="server" />
</asp:Content>
