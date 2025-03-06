<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_BackDate.aspx.cs" Inherits="StarRECON.Config_BackDate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript" src="Scripts/jquery.searchabledropdown.js"></script>
<script type="text/javascript" language="javascript">

    function filterFunction() {
        $('#ContentPlaceHolder1_ddlDevicename').searchable();
    }
    </script>
    <script type="text/javascript">


                function pageLoad() {
                  $(document).ready(function () {
                    $("#<%= btnSave.ClientID %>").click(function () {
                        var Msg = '';
                        var Count = 1;
                        if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
                            // Msg = Msg + Count + '. Please select the Recontype' + '\n';
                            Msg = Msg + ' Please select the FinName' + '\n';
                            alert(Msg);
                            return false;
                        }
                        if ($("#<%= ddlDevicename.ClientID %>").val() == "0") {
                            // Msg = Msg + Count + '. Please select the Recontype' + '\n';
                            Msg = Msg + ' Please select the Devicename' + '\n';
                            alert(Msg);
                            return false;
                        }
                        if ($("#<%= txtRecbackdate.ClientID %>").val() == "") {
                           // Msg = Msg + Count + '. Please select the Recontype' + '\n';
                            Msg = Msg + ' Enter the Recon backdate' + '\n';
                            alert(Msg);
                            return false;
                            }

                            else
                            return true;

                    });
                });
            }  

            </script>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">

        <ContentTemplate>
            <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr align="center">
                    <td align="center">
                        <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        RECON BACK DATE
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" style="width: 100%; height: 100%;"
                            border="0">
                            <tr>
                                <td align="center">
                                    <table style="width: 40%; height: 100%;" border="0" cellpadding="0" cellspacing="0"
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
                                                <table>
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblFinName" runat="server" Text="Financial Name" Width="105px" CssClass="lbl"
                                                                    ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlFinName" runat="server"  CssClass="ddl" ToolTip="Financial Name" OnSelectedIndexChanged = "ddlOnSelect_FinName"
                                                                    AutoPostBack="true">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblDevicename" runat="server" ToolTip="Device Name" Text="Device Name"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                           <%-- <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                            <ContentTemplate>
                                                                <asp:DropDownList ID="ddlDevicename" runat="server" CssClass="ddl" ToolTip="Device Name"
                                                                    OnSelectedIndexChanged="ddlOnSelect_DeviceName" AutoPostBack="true" onclick="filterFunction()">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                                    </ContentTemplate>
                                                                    <Triggers>
                                                                      <asp:AsyncPostBackTrigger ControlID="ddlDevicename" EventName="SelectedIndexChanged" />
                                                                      </Triggers>
                                                                   </asp:UpdatePanel>--%>

                                                                   <asp:DropDownList ID="ddlDevicename" runat="server" CssClass="ddl" ToolTip="Device Name"
                                                                    OnSelectedIndexChanged="ddlOnSelect_DeviceName" AutoPostBack="true" onclick="filterFunction()">
                                                                </asp:DropDownList>
                                                                
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblDeviceid" runat="server" ToolTip="Device Id" Text="Device Id" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtDeviceid" runat="server" CssClass="txt" ToolTip="Device Id"></asp:TextBox>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblRecbackdate" runat="server" Text="Recon Back Date" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtRecbackdate" runat="server" CssClass="txt" ToolTip="REC_BACK_DATE"
                                                                    MaxLength="10"></asp:TextBox>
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
                                            <td colspan="3" align="center">
                                                <asp:Button ID="btnNew" OnClick="btnNew_Click" runat="Server" Text="New" CssClass="bluebtn"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                            
                                                <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                <asp:Button ID="btnDelete" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                    CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"
                                                    Height="27px" Width="106px"></asp:Button>
                                                <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                    CssClass="redbtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"
                                                    Height="27px" Width="67px"></asp:Button>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <div id="RecBkdtGrid" style="overflow: auto; position: relative; width: 800px; height: 220px;
                                        text-align: left;">
                                        <asp:GridView ID="grvRecBkdt" runat="server" Width="700px" AutoGenerateColumns="False"
                                            GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grvRecBkdt_SelectedIndexChanged"
                                            EmptyDataText="No Records Found">
                                            <Columns>
                                                <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="FINANCIAL NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="DEVICE_ID" SortExpression="DEVICE_ID" HeaderText="DEVICE ID">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="DEVICE_NAME" SortExpression="DEVICE_NAME" HeaderText="DEVICE NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="RECONCILIATION_BACK_DATE" SortExpression="RECONCILIATION_BACK_DATE"
                                                    HeaderText="RECONCILIATION BACK DATE"></asp:BoundField>
                                                <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" HeaderText="SELECT FOR EDIT/DELETE"></asp:CommandField>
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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
