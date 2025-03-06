<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" 
        CodeBehind="ForecastingProcess.aspx.cs" Inherits="StarRecon.ForecastingProcess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript" language="javascript">
    function pageLoad() {

        $("#<%= txtCashLoadDate.ClientID %>").unbind();
        $("#<%= txtCashLoadDate.ClientID %>").datepicker();
        $("#<%= txtCashLoadDate.ClientID %>").keypress(function (event) { event.preventDefault(); });

        $("#<%= txtPlanUptoDate.ClientID %>").unbind();
        $("#<%= txtPlanUptoDate.ClientID %>").datepicker();
        $("#<%= txtPlanUptoDate.ClientID %>").keypress(function (event) { event.preventDefault(); });


        $("#<%= btnShow.ClientID %>").click(function (event) {
            var Msg = '';
            var Count = 1;
            if ($("#<%= txtCashLoadDate.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Cashload Date.' + '\n';
                Count++;
            }
            if ($("#<%= txtPlanUptoDate.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Plan upto Date.' + '\n';
                Count++;
            }
            if ($("#<%= ddlRegion.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Region.' + '\n';
                Count++;
            }
            if ($("#<%= ddlAgent.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Agent.' + '\n';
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
                                    Forecasting
                                </td>
                            </tr>
                            <tr>
                                <td class="ContainerMargin">
                                    <table class="Container" style="background-color: #E1F5FC;" cellpadding="0" cellspacing="4" 
                                        width="100%" border="0">
                                        <tr>
                                            <td align="center">
                                                <div id="Div1" runat="server" style="position: relative; height: 400px; left: 0px;
                                                    overflow: auto; border: 1;">
                                                    <table style="width: 880px; height: 164px">
                                                        <tr>
                                                            <td>
                                                                <div style="position: relative; top: 5px; left: 5px; width: 70%" id="Div3" runat="server"
                                                                    align="left">
                                                                    <asp:Panel runat="server" ID="PnlATMForecasting" GroupingText="ATMForecasting"
                                                                        BackColor=" #EDEDED" Style="margin-right: 12px" Width="805px">
                                                                        <table align="center" style="width: 80%">
                                                                            <tr>
                                                                                <td>
                                                                                    <table align="center" width="50%">
                                                                                        <tr>
                                                                                            <td align="left">
                                                                                                <table id="tblLblTxt" border="0" align="center" style="width: 70%">
                                                                                                    <tr style="background-color: #2F90AF;">
                                                                                                        <td style="width: 6%">
                                                                                                            <div style="width: 195px; height: 20px;">
                                                                                                                <center>
                                                                                                                    <asp:Label ID="Label7" ForeColor="ActiveCaptionText" runat="server" Text="Cash Load Date"
                                                                                                                        CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                                </center>
                                                                                                            </div>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="Label6" ForeColor="ActiveCaptionText" runat="server" Text="Plan Upto Date"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="Label2" ForeColor="ActiveCaptionText" runat="server" Text="Region"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="Label3" ForeColor="ActiveCaptionText" runat="server" Text="Agent"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Button ID="btnShow" runat="Server" Text="Show" CssClass="bluebtn" BackColor="transparent"
                                                                                                                    OnClick="btnShow_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Button ID="Button1" runat="Server" Text="Report" CssClass="bluebtn" BackColor="transparent"
                                                                                                                    OnClick="btnReport_Click" BorderStyle="None" BorderColor="transparent" Visible="False">
                                                                                                                </asp:Button>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr style="background-color: #2F90AF;">
                                                                                                        <td style="width: 2%">
                                                                                                            <asp:TextBox ID="txtCashLoadDate" runat="server" ToolTip="Cash Load Date" Width="188px"
                                                                                                                AutoPostBack="true"></asp:TextBox>
                                                                                                        </td>
                                                                                                        <td style="width: 2%">
                                                                                                            <asp:TextBox ID="txtPlanUptoDate" runat="server" ToolTip="Plan Upto Date" Width="188px"
                                                                                                                AutoPostBack="true"></asp:TextBox>
                                                                                                        </td>
                                                                                                        <td style="width: 2%">
                                                                                                            <asp:DropDownList ID="ddlRegion" runat="server" Width="188px" CssClass="ddl" Enabled="true">
                                                                                                            </asp:DropDownList>
                                                                                                        </td>
                                                                                                        <td style="width: 2%">
                                                                                                            <asp:DropDownList ID="ddlAgent" runat="server" Width="188px" CssClass="ddl" Enabled="true">
                                                                                                            </asp:DropDownList>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Button ID="btnProcess" runat="Server" Text="Process" CssClass="bluebtn" BackColor="transparent"
                                                                                                                    OnClick="btnProcess_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Button ID="Button2" runat="Server" Text="Sum Rpt" CssClass="bluebtn" BackColor="transparent"
                                                                                                                    OnClick="btnSumRpt_Click" BorderStyle="None" BorderColor="transparent" Visible="False">
                                                                                                                </asp:Button>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                </div>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <div style="position: relative; left: 5px; width: 72%;" id="Div4" runat="server"
                                                                    align="left">
                                                                    <asp:Panel runat="server" ID="PTxnDescription" GroupingText="Description" BackColor=" #EDEDED"
                                                                        Width="0px">
                                                                        <table align="center" style="width: 70%">
                                                                            <tr>
                                                                                <td>
                                                                                    <table align="center" width="70%">
                                                                                        <tr>
                                                                                            <td align="left">
                                                                                                <table width="70%" align="center">
                                                                                                    <tr>
                                                                                                        <td style="width: 15%; background-color: #2F90AF;" height="18px">
                                                                                                            <center>
                                                                                                                <asp:RadioButtonList ID="rblReqATM" runat="server" CssClass="rbl" RepeatDirection="Horizontal"
                                                                                                                    OnSelectedIndexChanged="rblReqATM_SelectedIndexChanged" AutoPostBack="True" Font-Bold="true"
                                                                                                                    Width="700px">
                                                                                                                    <asp:ListItem>Cash Replenishment Required ATM's</asp:ListItem>
                                                                                                                    <asp:ListItem>Cash Replenishment Not Required ATM's</asp:ListItem>
                                                                                                                </asp:RadioButtonList>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                </div>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <div id="div2" style="overflow: auto; width: 810px; position: relative; height: 200px;
                                                                    text-align: left; border: 1px solid #2F90AF;" runat="server">
                                                                    <asp:GridView ID="grvATM" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                                                        CssClass="mGrid" GridLines="Vertical" Width="470px" OnSelectedIndexChanged="grvATM_SelectedIndexChanged">
                                                                        <Columns>
                                                                            <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                                                ItemStyle-VerticalAlign="Middle" HeaderText="Select"></asp:CommandField>
                                                                            <asp:BoundField DataField="ATM_ID" HeaderText="ATM_ID" SortExpression="ATM_ID">
                                                                                <ItemStyle Wrap="true" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="PLAN_DT_UPLOAD" HeaderText="PLAN_DT_UPLOAD" SortExpression="PLAN_DT_UPLOAD"
                                                                                DataFormatString="{0:dd/MM/yyyy}">
                                                                                <ItemStyle Wrap="true" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="FEEDER_BRANCH" HeaderText="FEEDER_BRANCH" SortExpression="FEEDER_BRANCH">
                                                                                <ItemStyle Wrap="true" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="TYPE" HeaderText="TYPE" SortExpression="TYPE">
                                                                                <ItemStyle Wrap="true" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="CUR_100_COUNT" HeaderText="CUR_100_COUNT" SortExpression="CUR_100_COUNT">
                                                                                <ItemStyle Wrap="true" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="CUR_500_COUNT" HeaderText="CUR_500_COUNT" SortExpression="CUR_500_COUNT">
                                                                                <ItemStyle Wrap="true" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="PP_100" HeaderText="PP_100" SortExpression="PP_100">
                                                                                <ItemStyle Wrap="true" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="PP_500" HeaderText="PP_500" SortExpression="PP_500">
                                                                                <ItemStyle Wrap="true" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="PRESENT_CASH_POSTION" HeaderText="PRESENT_CASH_POSTION"
                                                                                SortExpression="PRESENT_CASH_POSTION">
                                                                                <ItemStyle Wrap="true" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="AVERAGE_100" HeaderText="AVERAGE_100" SortExpression="AVERAGE_100">
                                                                                <ItemStyle Wrap="true" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="AVERAGE_500" HeaderText="AVERAGE_500" SortExpression="AVERAGE_500">
                                                                                <ItemStyle Wrap="true" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="AVG_DAILY_DISP" HeaderText="AVG_DAILY_DISP" SortExpression="AVG_DAILY_DISP">
                                                                                <ItemStyle Wrap="true" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="CUR_100_VALUE" HeaderText="CUR_100_VALUE" SortExpression="CUR_100_VALUE">
                                                                                <ItemStyle Wrap="true" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="CUR_500_VALUE" HeaderText="CUR_500_VALUE" SortExpression="CUR_500_VALUE">
                                                                                <ItemStyle Wrap="true" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="CASH_INDENT_AMOUNT" HeaderText="CASH_INDENT_AMOUNT" SortExpression="CASH_INDENT_AMOUNT">
                                                                                <ItemStyle Wrap="true" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="STATUS" HeaderText="CASH_LOAD_STATUS" SortExpression="STATUS">
                                                                                <ItemStyle Wrap="true" />
                                                                            </asp:BoundField>
                                                                        </Columns>
                                                                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                        <RowStyle CssClass="td" Wrap="true" />
                                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                                    </asp:GridView>
                                                                </div>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <div style="position: relative; top: 5px; left: 5px; width: 70%" id="Div5" runat="server"
                                                                    align="left">
                                                                    <asp:Panel runat="server" ID="Panel1" GroupingText="ATMForecasting"
                                                                        BackColor=" #EDEDED" Style="margin-right: 12px" Width="805px">
                                                                        <table align="center" style="width: 80%">
                                                                            <tr>
                                                                                <td>
                                                                                    <table align="center" width="50%">
                                                                                        <tr>
                                                                                            <td align="left">
                                                                                                <table id="Table1" border="0" align="center" style="width: 70%">
                                                                                                    <tr style="background-color: #2F90AF;">
                                                                                                        <td style="width: 6%">
                                                                                                            <div style="width: 195px; height: 20px;">
                                                                                                                <center>
                                                                                                                    <asp:Label ID="Label44" ForeColor="ActiveCaptionText" runat="server" Text="ATM ID"
                                                                                                                        CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                                </center>
                                                                                                            </div>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="Label444" ForeColor="ActiveCaptionText" runat="server" Text="Feeder Branch"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="Label1" ForeColor="ActiveCaptionText" runat="server" Text="100 PP"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="Label8" ForeColor="ActiveCaptionText" runat="server" Text="500 PP"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Button ID="btnSave" runat="Server" Text="Save" CssClass="bluebtn" BackColor="transparent"
                                                                                                                    OnClick="btnSave_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr style="background-color: #2F90AF;">
                                                                                                        <td style="width: 2%">
                                                                                                            <asp:TextBox ID="txtATMID" runat="server" ToolTip="ATM ID" Width="188px" AutoPostBack="true"></asp:TextBox>
                                                                                                        </td>
                                                                                                        <td style="width: 2%">
                                                                                                            <asp:TextBox ID="txtBranch" runat="server" ToolTip="Feeder Branch" Width="188px"
                                                                                                                AutoPostBack="true"></asp:TextBox>
                                                                                                        </td>
                                                                                                        <td style="width: 2%">
                                                                                                            <asp:TextBox ID="txt100PP" runat="server" ToolTip="100 PP" Width="188px" AutoPostBack="true"></asp:TextBox>
                                                                                                        </td>
                                                                                                        <td style="width: 2%">
                                                                                                            <asp:TextBox ID="txt500PP" runat="server" ToolTip="500 PP" Width="188px" AutoPostBack="true"></asp:TextBox>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr style="background-color: #2F90AF;">
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="Label9" ForeColor="ActiveCaptionText" runat="server" Text="100 Avg"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="Label10" ForeColor="ActiveCaptionText" runat="server" Text="500 Avg"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="Label4" ForeColor="ActiveCaptionText" runat="server" Text="Req 100 Cnt"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="Label5" ForeColor="ActiveCaptionText" runat="server" Text="Req 500 Cnt"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr style="background-color: #2F90AF;">
                                                                                                        <td style="width: 2%">
                                                                                                            <asp:TextBox ID="txt100Avg" runat="server" ToolTip="100 Avg" Width="188px" AutoPostBack="true"></asp:TextBox>
                                                                                                        </td>
                                                                                                        <td style="width: 2%">
                                                                                                            <asp:TextBox ID="txt500Avg" runat="server" ToolTip="500 Avg" Width="188px" AutoPostBack="true"></asp:TextBox>
                                                                                                        </td>
                                                                                                        <td style="width: 2%">
                                                                                                            <asp:TextBox ID="txt100NoteCnt" runat="server" ToolTip="Req 100 Cnt" Width="188px"
                                                                                                                AutoPostBack="true"></asp:TextBox>
                                                                                                        </td>
                                                                                                        <td style="width: 2%">
                                                                                                            <asp:TextBox ID="txt500NoteCnt" runat="server" ToolTip="Req 500 Cnt" Width="188px"
                                                                                                                AutoPostBack="true"></asp:TextBox>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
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
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
