<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.Master"
    CodeBehind="DB_Window.aspx.cs" Inherits="StarRecon.DB_Window" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
 <script type="text/javascript" language="javascript">
     function pageLoad() {

         $("#<%= txtStartTransactionDate.ClientID %>").unbind();
         $("#<%= txtStartTransactionDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtEndTransactionDate.ClientID %>").datepicker("option", "minDate", selectedDate);
                }
            });
         $("#<%= txtStartTransactionDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
         $("#<%= txtEndTransactionDate.ClientID %>").unbind();
         $("#<%= txtEndTransactionDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtStartTransactionDate.ClientID %>").datepicker("option", "maxDate", selectedDate);
                }
            });
         $("#<%= txtEndTransactionDate.ClientID %>").keypress(function (event) { event.preventDefault(); });



         $("#<%= btnEnter.ClientID %>").click(function () {
             var Msg = '';
             var Count = 1;

             if ($("#<%= txtQuery.ClientID %>").val() == "") {
                 Msg = Msg + Count + '. Please Enter the Query...!' + '\n';
                 Count++;
             }
             if ($("#<%= ddlStatementType.ClientID %>").val() == "--Choose--") {
                 Msg = Msg + Count + '. Pls Select the Statement...!' + '\n';
                 Count++;
             }
             if (Msg != '') {
                 alert(Msg);
                 return false;
             }
             else
                 return true;
         });



     }

     $(document).ready(function () {
         $('ImageBtnview').click(function () {
             alert(1);
             document.getElementById("Uprogress").style.display = "block";
         });
     });

     function loading() {

        // alert(1);
         document.getElementById("Uprogress").style.display = "block";

     }

 



     function disableautocompletion(id) {
         var catchControl = document.getElementById(id);
         catchControl.setAttribute("autocomplete", "off");
     }


      
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="ContainerWrapper" style="height: 100%; width: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        DB Window
                    </td>
                </tr>
                   <tr>
                 <td background="Images/cureve_06.jpg" id="tdLeft" runat="server" height="100%" valign="top"></td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                            <tr>
                                <td align="center">
                                    <table style="height: 100%; width: 95%;">
                                        <tr>
                                            <td style="width: 80%;" align="center">
                                                <div style="width: 120%; height: 50%;">
                                                    <table width="100%" border="0" cellpadding="0" cellspacing="0">
                                                        <tr>
                                                            <td style="width: 100%;" align="left">
                                                                <table width="60%" border="0" cellpadding="0" cellspacing="0">
                                                                    <tr>
                                                                        <td>
                                                                            <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                        </td>
                                                                        <td background="Images/cureve_03.jpg" align="left">
                                                                        </td>
                                                                        <td>
                                                                            <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td background="Images/cureve_06.jpg" valign="top">
                                                                            <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                                        </td>
                                                                        <td style="height: 100%; width: 30%;">
                                                                            <table>
                                                                                <tbody align="left">
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="Label1" runat="server" Text="Select Statement" CssClass="lbl" ForeColor="Black"></asp:Label>
                                                                                        </td>
                                                                                        <td align="left">
                                                                                            <asp:Label ID="lblStartDate" runat="server" CssClass="lbl" Text="Select Date" ToolTip="Select Date"></asp:Label>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="ddlStatementType" runat="server" OnSelectedIndexChanged="ddlStatementType_SelectedIndexChanged"
                                                                                                Width="155px" CssClass="ddl" AutoPostBack="True">
                                                                                                <asp:ListItem>--Choose--</asp:ListItem>
                                                                                                <asp:ListItem>SELECT</asp:ListItem>
                                                                                                <asp:ListItem>UPDATE</asp:ListItem>
                                                                                                <asp:ListItem>Others</asp:ListItem>
                                                                                            </asp:DropDownList>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                * </font>
                                                                                        </td>
                                                                                        <td align="left" valign="top">
                                                                                            <table>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtStartTransactionDate" Enabled="true" AutoCompleteType="Disabled"
                                                                                                            onfocus="disableautocompletion(this.id);" runat="server" Width="70px" CssClass="txtReports"
                                                                                                            placeholder="From"></asp:TextBox>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtEndTransactionDate" Enabled="true" AutoCompleteType="Disabled"
                                                                                                            onfocus="disableautocompletion(this.id);" runat="server" Width="70px" CssClass="txtReports"
                                                                                                            placeholder="To"></asp:TextBox>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="lblEnterQuery" runat="server" Text="Enter Query" CssClass="lbl" ForeColor="Black"></asp:Label>
                                                                                        </td>
                                                                                        <td align="left">
                                                                                            <asp:Button ID="Btnexport" runat="Server" Text="Search" OnClick="Btnexport_Click"
                                                                                                CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                            </asp:Button>
                                                                                        </td>
                                                                                    </tr>
                                                                                </tbody>
                                                                            </table>
                                                                            <table>
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtQuery" runat="server" ToolTip="Query" CssClass="txt" AutoCompleteType="Disabled"
                                                                                                MaxLength="1000" TextMode="MultiLine" Width="450px" Height="250px"></asp:TextBox><font
                                                                                                    style="color: Red; font-weight: bold; font-size: 15px; text-transform: uppercase;
                                                                                                    font-family: Verdana;"> * </font>
                                                                                        </td>
                                                                                        <tr>
                                                                                            <td align="center">
                                                                                                <asp:Button ID="btnEnter" OnClick="btnEnter_Click" runat="Server" Text="Validate"
                                                                                                    CssClass="bluebtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                                                                </asp:Button>
                                                                                                <asp:Button ID="BtnExecute" runat="Server" Text="Execute" OnClick="BtnExecute_Click"
                                                                                                    CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                                </asp:Button>
                                                                                            </td>
                                                                                        </tr>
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
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td align="right">
                                    <div id="div5" style="overflow: auto; position: relative; width: 760px; height: 430px;
                                        text-align: left;">
                                        <asp:GridView ID="gvfile" CssClass="mGrid" Style="text-align: center"  AllowSorting="True" AutoGenerateColumns="False"
                                            Width="749px" CellPadding="5" CellSpacing="0" GridLines="Vertical" runat="server"
                                            EmptyDataText="No Records Found" OnRowCommand="gvfile_RowCommand">
                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                            <Columns>
                                                <asp:BoundField DataField="S_NO" HeaderText="S.No" />
                                                <asp:TemplateField HeaderText="Download">
                                                    <ItemTemplate>
                                                        <asp:ImageButton Width="12" runat="server"  ImageUrl="~/Images/download-icon-3.png"
                                                            ID="ImageBtnDwld" CommandName="DownloadFile" CommandArgument='<%#Eval("FILE_NAME") %>'
                                                            ToolTip="Download File" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                     <asp:TemplateField HeaderText="View">
                                                    <ItemTemplate>
                                                        <asp:ImageButton Width="18" runat="server" OnClientClick="return loading();" ImageUrl="~/Images/view.jpg"
                                                            ID="ImageBtnview" CommandName="ViewFile" CommandArgument='<%#Eval("FILE_NAME") %>'
                                                            ToolTip="View File" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="OPERATION" HeaderText="Operation" />
                                                <asp:TemplateField HeaderText="Activity">
                                                    <ItemTemplate>
                                                        <asp:Label ID="Label20" runat="server" Text='<%#Eval("USER_ACTIVITY")==DBNull.Value ? string.Empty :(((string)Eval("USER_ACTIVITY")).Length<40?Eval("USER_ACTIVITY"):((string)Eval("USER_ACTIVITY")).Substring(0,40)+"...")  %>'
                                                             ToolTip='<%#Eval("USER_ACTIVITY") %>' ></asp:Label>
                                                        <asp:LinkButton ID="LinkButton1" runat="server" Visible='<%# Eval("USER_ACTIVITY")==DBNull.Value ? false :SetVisibility(Eval("USER_ACTIVITY"),40) %>'
                                                            OnClick="ReadMore_Click">Read More...</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="FILE_NAME" HeaderText="File Name" />
                                                <asp:BoundField DataField="USER_ACTIVITY_DATE" HeaderText="Activity Date" DataFormatString="{0:dd-MMM-yyyy}" />
                                                <asp:BoundField DataField="STATUS" HeaderText="Status" />
                                            </Columns>
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="True" />
                                            <RowStyle CssClass="td" Wrap="True" />
                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <div id="Div1" runat="server" style="position: absolute; top: 112px; left: 300px;
                width: 1000px; height: 40px;">
                <center>
                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr align="left">
                            <td style="float: left; width: 65%; text-align: center;">
                                <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </center>
            </div>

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
                    <tr style="background-color: #247F9A; width: 100%; height: 95%;">
                        <td colspan="3">
                              <div id="div2" style="overflow: auto; position: relative; width: 800px; height: 500px;
                                        text-align: left;">
                                        <asp:GridView ID="GridView1" CssClass="mGrid" Style="text-align: center"  AllowSorting="True" AutoGenerateColumns="False"
                                            Width="749px" CellPadding="5" CellSpacing="0" GridLines="Vertical" runat="server"
                                            EmptyDataText="No Records Found" OnRowCommand="gvfile_RowCommand">
                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />

                                                 <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="True" />
                                            <RowStyle CssClass="td" Wrap="True" />
                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                        </asp:GridView>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </ContentTemplate>
       <Triggers>
            <asp:PostBackTrigger ControlID="gvfile"></asp:PostBackTrigger>
            <%--       <asp:AsyncPostBackTrigger ControlID="btnFilter" EventName="btnFilter_Click" />--%>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
