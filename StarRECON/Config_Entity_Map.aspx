<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_Entity_Map.aspx.cs" Inherits="StarRecon.Config_Entity_Map" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinNames.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Finantial' + '\n';
                    Count++;
                }


                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else

            });
        }

        $('#ddlSameDiffFinancial').change(function () {
            var SelectedDD = $(this).val();
            if (SelectedDD == "1") {
                  var x = document.getElementById("ddlOtherFinNames");
                 var y = document.getElementById("lblOtherFinName");
                x.disabled = true;
                y.disabled=true;
            }
        });
        
//        function FillFields(FromEntity, ToEntity, MapID) {
//            $("#<%=lbrFromEntity.ClientID %>").val(FromEntity);
//            $("#<%=lbrToEntity.ClientID %>").val(ToEntity);
//            $("#<%=lbrMapDesc.ClientID %>").val(MapID);
//            return false;
//        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="ContainerWrapper" style="height: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Entity Mapping Configuration Details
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
                                            <td align="center" valign="middle">
                                                <table cellpadding="5" cellspacing="5" border="0" width="100%">
                                                    <tbody>
                                                        <tr id="ID1" runat="server" align="center">
                                                            <td>
                                                                <asp:Label ID="lblSameDiffFinancial" runat="server" Text="Same /Different Financial"
                                                                    CssClass="lbl"></asp:Label>
                                                                <asp:DropDownList ID="ddlSameDiffFinancial" runat="server" CssClass="ddl" AutoPostBack="true"
                                                                    OnSelectedIndexChanged="ddlSameDiffFinancial_OnSelectedIndexChanged" ToolTip="Same-Different Financial">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblFinName" runat="server" Text="Financial Name" CssClass="lbl"></asp:Label>
                                                                <asp:DropDownList ID="ddlFinNames" runat="server" CssClass="ddl" AutoPostBack="true"
                                                                    OnSelectedIndexChanged="ddlFinNames_OnSelectedIndexChanged" ToolTip="Financial Name">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblOtherFinName" runat="server" Text="Financial Name" CssClass="lbl"></asp:Label>
                                                                <asp:DropDownList ID="ddlOtherFinNames" runat="server" AutoPostBack="true" CssClass="ddl"
                                                                    OnSelectedIndexChanged="ddlOtherFinNames_OnSelectedIndexChanged" ToolTip="Other Financial Name">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr id="ID2" runat="server">
                                                            <td valign="middle" align="left">
                                                                <fieldset style="width: 120px; height: 130px;">
                                                                    <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana;">
                                                                        <b>From Entity</b></span></legend>
                                                                    <div style="border: 0px red solid; height: 115px; overflow: auto; position: relative;">
                                                                        <asp:RadioButtonList ID="rblfromEntity" CssClass="rbl" runat="server" AutoPostBack="true"
                                                                            OnSelectedIndexChanged="rblfromEntity_OnSelectedIndexChanged">
                                                                        </asp:RadioButtonList>
                                                                    </div>
                                                                </fieldset>
                                                            </td>
                                                            <%--   <td valign="middle" align="left">
                                                                <fieldset style="width: 260px; height: 130px;">
                                                                    <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>From
                                                                        Default Fields</b></span></legend>
                                                                    <div id="FromDefaultFields" style="overflow: auto; position: relative; width: 265px;
                                                                        height: 120px; text-align: left;">
                                                                        <asp:GridView ID="grvfromdefault" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                                                            CssClass="mGrid" GridLines="Vertical" Width="100%" OnSelectedIndexChanged="grvEntityMap_SelectedIndexChanged">
                                                                            <Columns>
                                                                                <asp:BoundField DataField="NAME" HeaderText="FIELDS" />
                                                                                <asp:TemplateField HeaderText="Order">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox runat="server" ID="txtfromorder" Width="40px"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                            <RowStyle CssClass="td" Wrap="true" />
                                                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                                        </asp:GridView>
                                                                    </div>
                                                                </fieldset>
                                                            </td>--%>
                                                            <td valign="middle" align="left">
                                                                <fieldset style="width: 120px; height: 130px;">
                                                                    <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>To Entity</b></span></legend>
                                                                    <div style="border: 0px red solid; height: 120px; overflow: auto; position: relative;">
                                                                        <asp:RadioButtonList ID="rblToEntity" CssClass="rbl" runat="server" AutoPostBack="true">
                                                                        </asp:RadioButtonList>
                                                                    </div>
                                                                </fieldset>
                                                            </td>
                                                            <%-- <td valign="middle" align="left">
                                                                <fieldset style="width: 260px; height: 130px;">
                                                                    <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>To Default
                                                                        Fields</b></span></legend>
                                                                    <div id="Div1" style="overflow: auto; position: relative; width: 265px; height: 120px;
                                                                        text-align: left;">
                                                                        <asp:GridView ID="grvtodefault" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                                                            CssClass="mGrid" GridLines="Vertical" Width="100%" OnSelectedIndexChanged="grvEntityMap_SelectedIndexChanged">
                                                                            <Columns>
                                                                                <asp:BoundField DataField="NAME" HeaderText="FIELDS" />
                                                                                <asp:TemplateField HeaderText="Order">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox runat="server" ID="txttoorder" Width="30px"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                            <RowStyle CssClass="td" Wrap="true" />
                                                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                                        </asp:GridView>
                                                                    </div>
                                                                </fieldset>
                                                            </td>--%>
                                                        </tr>
                                                        <tr id="ID3" runat="server" align="left">
                                                            <td align="right">
                                                                <asp:Label ID="lblFromEntity" runat="server" Text="From Entity" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td align="left">
                                                                <asp:TextBox ID="lbrFromEntity" Enabled="false" runat="server" CssClass="txt"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr id="ID4" runat="server" align="left">
                                                            <td align="right">
                                                                <asp:Label ID="lblToEntity" runat="server" Text="To Entity" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td align="left">
                                                                <asp:TextBox ID="lbrToEntity" Enabled="false" runat="server" CssClass="txt"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr id="ID5" runat="server" align="left">
                                                            <td align="right">
                                                                <asp:Label ID="lblMapDesc" runat="server" Text="Map Desc" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td align="left">
                                                                <asp:TextBox ID="lbrMapDesc" Enabled="false" runat="server" CssClass="txt"></asp:TextBox>
                                                                <asp:HiddenField ID="HMapId" runat="Server" />
                                                            </td>
                                                        </tr>
                                                        <tr align="left">
                                                            <td align="right">
                                                                <asp:Label ID="lblReason" runat="server" Text="Reason" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td align="left">
                                                                <asp:DropDownList ID="ddlReason" runat="server" CssClass="ddl" Width="156px">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr align="left">
                                                            <td align="right">
                                                                <asp:Label ID="lblRemarks" runat="server" Text="Remarks" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td align="left">
                                                                <asp:TextBox ID="txtRemarks" runat="server" Style="text-transform: uppercase;" autocomplete="off"
                                                                    CssClass="txt" ToolTip="Remarks" onkeypress="return isAlphabetic(this,event);"
                                                                    MaxLength="300" TextMode="MultiLine" Height="20px"></asp:TextBox>
                                                                <asp:HiddenField ID="HDeleteFlag" runat="server" />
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
                                                <asp:Button ID="btnDelete" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                    CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                </asp:Button>
                                                <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                    CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                </asp:Button>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <div id="BinGrid" style="overflow: auto; position: relative; width: 800px; height: 180px;
                                        text-align: left;">
                                        <asp:GridView ID="grvEntityMap" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                            OnSelectedIndexChanged="grvEntityMap_SelectedIndexChanged" OnRowDataBound="grvEntityMap_RowDataBound"
                                            DataKeyNames="MAP_ID" OnRowDeleting="grvEntityMap_RowDeleting" CssClass="mGrid"
                                            GridLines="Vertical" Width="100%" Height="40%">
                                            <Columns>
                                                <asp:BoundField DataField="FROM_ENTITY" HeaderText="FROM ENTITY NAME" />
                                                <asp:BoundField DataField="TO_ENTITY" HeaderText="TO ENTITY NAME" />
                                                <asp:BoundField DataField="MAP_ID" HeaderText="MAP ID" />
                                                <asp:BoundField DataField="MAP_NAME" HeaderText="MAP NAME" />
                                                <asp:BoundField DataField="MAP_DESC" HeaderText="MAP DESCRIPTION" />
                                                <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status"></asp:BoundField>
                                                <asp:BoundField DataField="MAKER_ID" SortExpression="MAKER_ID" HeaderText="Maker User">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CHECKER_ID" SortExpression="CHECKER_ID" HeaderText="Checker User">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="Created Date">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="Authorized/Rejected Date">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REASON_CODE" SortExpression="REASON_CODE" HeaderText="Reject Reason">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REMARKS" SortExpression="REMARKS" HeaderText="Remarks">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="DELETE_FLAG" SortExpression="DELETE_FLAG" HeaderText="Delete Flag">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="DELETE_STATUS" SortExpression="DELETE_STATUS" HeaderText="Delete Status">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="DELETE_MAKER_ID" SortExpression="DELETE_MAKER_ID" HeaderText="Delete MakerId">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="DELETE_DATE" SortExpression="DELETE_DATE" HeaderText="Delete Date">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="DELETE_CHECKER_ID" SortExpression="DELETE_CHECKER_ID"
                                                    HeaderText="Delete CheckerId"></asp:BoundField>
                                                <asp:BoundField DataField="DELETE_AUTH_DATE" SortExpression="DELETE_AUTH_DATE" HeaderText="Delete AuthDate">
                                                </asp:BoundField>
                                                <asp:CommandField ShowDeleteButton="true" HeaderText="Select To Delete">
                                                    <ItemStyle Wrap="true" ForeColor="black" HorizontalAlign="Center" VerticalAlign="Middle">
                                                    </ItemStyle>
                                                </asp:CommandField>
                                                <asp:CommandField ShowSelectButton="true" HeaderText="Select">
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
                    </td>
                </tr>
            </table>
            <div id="Div2" runat="server" style="position: absolute; top: 112px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <table>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblEntitymapVal" runat="server" Text="" CssClass="lbl" Height="30px"
                                Width="695px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
