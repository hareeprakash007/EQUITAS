<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="KeyFieldConfiguration.aspx.cs" Inherits="StarRecon.KeyFieldConfiguration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= imgFrmFwd.ClientID %>").click(function () {
                if (hasBoxesChecked("cblFromTableFields") == false) {
                    alert('Select From Table Fields');
                    return false;
                }
            });
            $("#<%= imgToFwd.ClientID %>").click(function () {
                if (hasBoxesChecked("cblToTableFields") == false) {
                    alert('Select To Table Fields');
                    return false;
                }
            });
            $("#<%= imgFrmBwd.ClientID %>").click(function () {
                if ($("#<%= rbtnFromTblFields.ClientID %>").length <= 0) {
                    alert('Select From Table Fields');
                    return false;
                }
            });
            $("#<%= imgToBwd.ClientID %>").click(function () {
                if ($("#<%= rbtnToTableFields.ClientID %>").length <= 0) {
                    alert('Select To Table Fields');
                    return false;
                }
            });
            $("#<%= imgToAddMore.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= rbtnToTableFields.ClientID %>").length <= 0) {
                    Msg = Msg + Count + '. Select From Table Fields.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlToFuncName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Function Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtToOrder.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Function Order No.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;

            });
            $("#<%= imgAddMore.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= rbtnFromTblFields.ClientID %>").length <= 0) {
                    Msg = Msg + Count + '. Select From Table Fields.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlFooterFuncName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Function Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtFooterOrder.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Function Order No.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });
            $("#<%= ddlFooterFuncName.ClientID %>").change(function () {
                DisableFrmControls();
            });
            $("#<%= ddlToFuncName.ClientID %>").change(function () {
                DisableToControls();
            });
            function DisableFrmControls() {
                var i = $('#<%= ddlFooterFuncName.ClientID %>').val();
                if (i.substring(0, 1) == "1") {
                    $("#<%= txtFooterParam1.ClientID %>").removeAttr("disabled", "disabled");
                    $("#<%= txtFooterParam2.ClientID %>").attr("disabled", "disabled");
                    $("#<%= txtFooterParam3.ClientID %>").attr("disabled", "disabled");
                }
                else if (i.substring(0, 1) == "2") {
                    $("#<%= txtFooterParam1.ClientID %>").removeAttr("disabled", "disabled");
                    $("#<%= txtFooterParam2.ClientID %>").removeAttr("disabled", "disabled");
                    $("#<%= txtFooterParam3.ClientID %>").attr("disabled", "disabled");

                }
                else if (i.substring(0, 1) == "0" || i != "") {
                    $("#<%= txtFooterParam1.ClientID %>").attr("disabled", "disabled");
                    $("#<%= txtFooterParam2.ClientID %>").attr("disabled", "disabled");
                    $("#<%= txtFooterParam3.ClientID %>").attr("disabled", "disabled");
                }

            }
            function DisableToControls() {
                var i = $('#<%= ddlToFuncName.ClientID %>').val();
                if (i.substring(0, 1) == "1") {
                    $("#<%= txtToParam1.ClientID %>").removeAttr("disabled", "disabled");
                    $("#<%= txtToParam2.ClientID %>").attr("disabled", "disabled");
                    $("#<%= txtToParam3.ClientID %>").attr("disabled", "disabled");
                }
                else if (i.substring(0, 1) == "2") {
                    $("#<%= txtToParam1.ClientID %>").removeAttr("disabled", "disabled");
                    $("#<%= txtToParam2.ClientID %>").removeAttr("disabled", "disabled");
                    $("#<%= txtToParam3.ClientID %>").attr("disabled", "disabled");

                }
                else if (i.substring(0, 1) == "0" || i != "") {
                    $("#<%= txtToParam1.ClientID %>").attr("disabled", "disabled");
                    $("#<%= txtToParam2.ClientID %>").attr("disabled", "disabled");
                    $("#<%= txtToParam3.ClientID %>").attr("disabled", "disabled");
                }
            }
            function hasBoxesChecked(id) {
                return $(":checkbox:checked", document.getElementById(id)).length > 0;
            }
            $("#<%= checkThreeWay.ClientID %>").click(function () {

                if (this.checked) {
                    $("#<%= checkTwoWay.ClientID %>").prop("checked", true);
                }
                else {
                    $("#<%= checkTwoWay.ClientID %>").prop("checked", false);
                }

            });
            $("#<%= checkFourWay.ClientID %>").click(function () {

                if (this.checked) {
                    $("#<%= checkTwoWay.ClientID %>").prop("checked", true);
                    $("#<%= checkThreeWay.ClientID %>").prop("checked", true);
                }
                else {
                    $("#<%= checkTwoWay.ClientID %>").prop("checked", false);
                    $("#<%= checkThreeWay.ClientID %>").prop("checked", false);
                }


            });
            $("#<%= btnSave.ClientID %>").click(function () {

                var V_checkTwoWay = $("#ContentPlaceHolder1_checkTwoWay").prop("checked");
                var V_checkThreeWay = $("#ContentPlaceHolder1_checkThreeWay").prop("checked");
                var V_checkFourWay = $("#ContentPlaceHolder1_checkFourWay").prop("checked");

                if ($("#<%= rbtnFromTblFields.ClientID %>").length <= 0 || $("#<%= rbtnToTableFields.ClientID %>").length <= 0) {
                    alert('Select Table Fields');
                    return false;

                }
                else if (V_checkTwoWay) {


                }
                else if (V_checkThreeWay) {
                }
                else if (V_checkFourWay) {
                }
                else {
                    alert('Select Recon Type');
                    return false;
                }




            });


    }
    function checktype() {


    }
       
    </script>
    <br />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div>
                <center>
                    <asp:MultiView ID="MultiViewKeyConfig" runat="server" ActiveViewIndex="0">
                        <asp:View ID="viewAutoKeyConfig" runat="server">
                            <table style="position: relative; top: 2px; left: 5px" cellpadding="1px" cellspacing="1px">
                                <tbody>
                                    <tr>
                                        <td valign="top">
                                            <div id="divKeyDetails" runat="server" style="position: relative; text-align: left;">
                                                <table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                    <tr>
                                                        <td>
                                                            <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                        </td>
                                                        <td background="Images/cureve_03.jpg" align="left" style="width: 348px">
                                                            <div class="subTitle">
                                                                KeyField Details</div>
                                                        </td>
                                                        <td>
                                                            <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                            <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                        </td>
                                                        <%--<td align="center" valign="middle" style="width: 348px">--%>
                                                        <td align="center" valign="middle" style="width: 360px">
                                                            <div id="Div4" style="position: relative;" runat="server" align="left">
                                                                <table>
                                                                    <tbody>
                                                                        <tr>
                                                                            <td>
                                                                                <asp:Label ID="lblFinName" runat="server" Text="Financial Name" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlFinNames" runat="server" Width="155px" CssClass="ddl" ToolTip="Financial Name"
                                                                                    OnSelectedIndexChanged="ddlFinNames_SelectedIndexChanged" AutoPostBack="True">
                                                                                </asp:DropDownList>
                                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                    * </font>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <asp:Label ID="lblMappingEntityName" runat="server" Text="Mapping Name" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlMappingEntityName" runat="server" Width="155px" CssClass="ddl"
                                                                                    AutoPostBack="True" OnSelectedIndexChanged="ddlMappingEntityName_SelectedIndexChanged">
                                                                                </asp:DropDownList>
                                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                    * </font>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <asp:Label ID="lblTxnType" runat="server" Text="Transaction Type" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlTxnType" runat="server" Width="155px" CssClass="ddl">
                                                                                </asp:DropDownList>
                                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                    * </font>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <asp:Label ID="lblKeyFieldDesc" runat="server" Text="Description" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtKeyFieldDesc" runat="server" CssClass="txt" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td valign="middle">
                                                                                <asp:Label ID="lblKeyFieldStatus" runat="server" Text="Status" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td>
                                                                                <asp:RadioButtonList ID="rblKeyFieldStatus" runat="server" Width="170px" CssClass="rbl"
                                                                                    ToolTip="Keyfield Status" RepeatDirection="Horizontal">
                                                                                    <asp:ListItem Selected="True">Enable</asp:ListItem>
                                                                                    <asp:ListItem>Disable</asp:ListItem>
                                                                                </asp:RadioButtonList>
                                                                            </td>
                                                                        </tr>
                                                                      
                                                                        <tr> 
                                                                        <td>
                                                                          <asp:Label ID="lblreconType" runat="server" Text="Recon Type" CssClass="lbl"></asp:Label>
                                                                          </td>
                                                                      <td>
                                                                          <asp:CheckBox ID="checkTwoWay" Text="Two-Way" runat="server" />


                                                                          <asp:CheckBox ID="checkThreeWay" Text="Three-Way" runat="server" />
                                                                     
                                                                          <asp:CheckBox ID="checkFourWay" Text="Four-Way" runat="server" />
          </td>
                                                                       
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </div>
                                                        </td>
                                                        <td background="Images/cureve_08.jpg">
                                                            &nbsp;
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <img src="Images/cureve_11.jpg" width="10" height="15" alt="">
                                                        </td>
                                                        <td background="Images/cureve_12.jpg" style="width: 348px">
                                                            <img src="Images/cureve_12.jpg" width="1" height="15">
                                                        </td>
                                                        <td>
                                                            <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </td>
                                        <td valign="middle" align="left">
                                            <table>
                                                <tr>
                                                    <td align="left">
                                                        <fieldset style="width: 230px">
                                                            <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>From
                                                                Table(s)</b></span></legend>
                                                            <table cellpadding="0px" cellspacing="0px">
                                                                <tr>
                                                                    <td align="left">
                                                                        <div style="overflow: auto; width: 230px; min-height: 100px; height: 70px" id="divTableName"
                                                                            runat="Server">
                                                                            <asp:RadioButtonList ID="rblFromTable" runat="server" CssClass="rbl" AutoPostBack="True"
                                                                                RepeatDirection="Vertical" OnSelectedIndexChanged="rblFromTable_SelectedIndexChanged">
                                                                            </asp:RadioButtonList>
                                                                        </div>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td valign="middle" align="left">
                                            <table>
                                                <tr>
                                                    <td align="left">
                                                        <fieldset style="width: 230px">
                                                            <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>To Table(s)</b></span></legend>
                                                            <table cellpadding="0px" cellspacing="0px">
                                                                <tr>
                                                                    <td align="left">
                                                                        <div style="overflow: auto; width: 230px; min-height: 100px; height: 70px" id="div6"
                                                                            runat="Server">
                                                                            <asp:RadioButtonList ID="rblToTable" runat="server" CssClass="rbl" AutoPostBack="True"
                                                                                RepeatDirection="Vertical" OnSelectedIndexChanged="rblToTable_SelectedIndexChanged">
                                                                            </asp:RadioButtonList>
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
                                        <td align="left">
                                            <fieldset style="width: 350px">
                                                <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>From
                                                    Table Field(s)</b></span></legend>
                                                <table cellpadding="0px" cellspacing="0px">
                                                    <tr>
                                                        <td align="left">
                                                            <div style="overflow: auto; width: 180px; min-height: 70px; border: solid 1px #2F90AF;
                                                                height: 100px">
                                                                <asp:CheckBoxList ID="cblFromTableFields" runat="server" CssClass="cbl" RepeatDirection="Vertical"
                                                                    ToolTip="From Table Fields" RepeatColumns="1">
                                                                </asp:CheckBoxList>
                                                            </div>
                                                        </td>
                                                        <td style="width: 17px;">
                                                            <table>
                                                                <tr>
                                                                    <td>
                                                                        <asp:ImageButton ID="imgFrmFwd" runat="server" AlternateText="Forward" ImageUrl="~/Images/forward.png"
                                                                            OnClick="imgFrmFwd_Click" />
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <asp:ImageButton ID="imgFrmBwd" runat="server" AlternateText="BackWard" ImageUrl="~/Images/back.png"
                                                                            OnClick="imgFrmBwd_Click" />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                        <td align="left">
                                                            <div style="overflow: auto; width: 143px; min-height: 70px; border: solid 1px #2F90AF;
                                                                height: 100px">
                                                                <asp:RadioButtonList ID="rbtnFromTblFields" AutoPostBack="true" runat="server" RepeatColumns="1"
                                                                    CssClass="rbl" RepeatDirection="Vertical" OnSelectedIndexChanged="rbtnFromTblFields_SelectedIndexChanged" />
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </fieldset>
                                        </td>
                                        <td colspan="2" style="width: 500px; height: 100px;">
                                            <fieldset style="width: 500px">
                                                <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Advanced
                                                    From Table Edit</b></span><span id="spanFieldName" runat="server" style="font-size: 11px;
                                                        color: #2F90AF; font-family: Verdana"></span></legend>
                                                <table cellpadding="0px" cellspacing="0px">
                                                    <tr>
                                                        <td align="left" style="overflow: auto; width: 500px;">
                                                            <table>
                                                                <tr>
                                                                    <td>
                                                                        <asp:DropDownList ID="ddlFooterFuncName" Enabled="false" ToolTip="Function Name"
                                                                            runat="server" CssClass="ddl" Width="100px">
                                                                        </asp:DropDownList>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtFooterParam1" Enabled="false" ToolTip="Parameter1" CssClass="txt"
                                                                            runat="server" Width="50px"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtFooterParam2" Enabled="false" ToolTip="Parameter2" CssClass="txt"
                                                                            runat="server" Width="50px"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtFooterParam3" Enabled="false" ToolTip="Parameter3" CssClass="txt"
                                                                            runat="server" Width="50px"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtFooterOrder" Enabled="false" ToolTip="Funtion Order No" CssClass="txt"
                                                                            runat="server" Width="50px"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:DropDownList ID="ddlFooterStatus" Enabled="false" ToolTip="Funtion Status" runat="server"
                                                                            CssClass="ddl" Width="50px">
                                                                            <asp:ListItem Text="E" Value="E"></asp:ListItem>
                                                                            <asp:ListItem Text="D" Value="D"></asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </td>
                                                                    <td>
                                                                        <asp:ImageButton ID="imgAddMore" runat="server" ImageUrl="~/Images/AddMore.png" ToolTip="Add More"
                                                                            AlternateText="Add More" OnClick="imgAddMore_Click" />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left">
                                                            <div style="overflow: auto; width: 500px; min-height: 70px; height: 70px">
                                                                <asp:GridView ID="gvFromTblFields" EmptyDataRowStyle-BackColor="AliceBlue" EmptyDataRowStyle-BorderColor="Black"
                                                                    EmptyDataRowStyle-BorderWidth="1px" EmptyDataText="No Records Found" runat="server"
                                                                    DataKeyNames="ID" Width="100%" CssClass="gridStyle" GridLines="Vertical" CellPadding="4"
                                                                    AutoGenerateColumns="False" OnRowDataBound="gvFromTblFields_RowDataBound" OnRowDeleting="gvFromTblFields_RowDeleting"
                                                                    OnRowEditing="gvFromTblFields_RowEditing" OnRowUpdating="gvFromTblFields_RowUpdating"
                                                                    OnRowCancelingEdit="gvFromTblFields_RowCancelingEdit">
                                                                    <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="True" />
                                                                    <RowStyle CssClass="gridRowStyle" Wrap="True" />
                                                                    <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                    <AlternatingRowStyle CssClass="girdAlternatingRowStyle" Wrap="True" />
                                                                    <FooterStyle BackColor="#CAEFFF" CssClass="gridFooterRowStyle" Wrap="True" />
                                                                    <Columns>
                                                                        <asp:TemplateField HeaderText="Function Type">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblFunType" CssClass="lbl" runat="server" Text='<%# Eval("FunctionType") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                            <EditItemTemplate>
                                                                                <asp:DropDownList ID="ddlFuncName" runat="server" CssClass="ddl" Width="100px">
                                                                                </asp:DropDownList>
                                                                            </EditItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Param1">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblParam1" CssClass="lbl" runat="server" Text='<%# Eval("Param1") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                            <EditItemTemplate>
                                                                                <asp:TextBox ID="txtParam1" CssClass="txt" Text='<%# Eval("Param1") %>' runat="server"
                                                                                    Width="50px"></asp:TextBox>
                                                                            </EditItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Param2">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblParam2" CssClass="lbl" runat="server" Text='<%# Eval("Param2") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                            <EditItemTemplate>
                                                                                <asp:TextBox ID="txtParam2" CssClass="txt" Text='<%# Eval("Param2") %>' runat="server"
                                                                                    Width="50px"></asp:TextBox>
                                                                            </EditItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Param3">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblParam3" CssClass="lbl" runat="server" Text='<%# Eval("Param3") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                            <EditItemTemplate>
                                                                                <asp:TextBox ID="txtParam3" CssClass="txt" Text='<%# Eval("Param3") %>' runat="server"
                                                                                    Width="50px"></asp:TextBox>
                                                                            </EditItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Order">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblorder" CssClass="lbl" runat="server" Text='<%# Eval("Order") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                            <EditItemTemplate>
                                                                                <asp:TextBox ID="txtOrder" CssClass="txt" Text='<%# Eval("Order") %>' runat="server"
                                                                                    Width="50px"></asp:TextBox>
                                                                            </EditItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Status">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblStatus" CssClass="lbl" runat="server" Text='<%# Eval("Status") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                            <EditItemTemplate>
                                                                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="ddl" Width="50px">
                                                                                    <asp:ListItem Text="E" Value="E"></asp:ListItem>
                                                                                    <asp:ListItem Text="D" Value="D"></asp:ListItem>
                                                                                </asp:DropDownList>
                                                                            </EditItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField>
                                                                            <EditItemTemplate>
                                                                                <asp:ImageButton ID="imgbtnUpdate" CommandName="Update" runat="server" ImageUrl="~/Images/Update.png"
                                                                                    ToolTip="Update" Height="20px" Width="20px" />
                                                                                <asp:ImageButton ID="imgbtnCancel" runat="server" CommandName="Cancel" ImageUrl="~/Images/close.png"
                                                                                    ToolTip="Cancel" Height="20px" Width="20px" />
                                                                            </EditItemTemplate>
                                                                            <ItemTemplate>
                                                                                <asp:ImageButton ID="imgbtnEdit" CommandName="Edit" runat="server" ImageUrl="~/Images/Edit.gif"
                                                                                    ToolTip="Edit" Height="20px" Width="20px" />
                                                                                <asp:ImageButton ID="imgDelete" CommandName="Delete" runat="server" ImageUrl="~/Images/Delete.gif"
                                                                                    ToolTip="Delete" AlternateText="Delete" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left">
                                            <fieldset style="width: 350px">
                                                <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>To Table
                                                    Field(s)</b></span></legend>
                                                <table cellpadding="0px" cellspacing="0px">
                                                    <tr>
                                                        <td align="left">
                                                            <div style="overflow: auto; width: 180px; border: solid 1px  #2F90AF; min-height: 70px;
                                                                height: 100px">
                                                                <asp:CheckBoxList ID="cblToTableFields" runat="server" CssClass="cbl" RepeatDirection="Vertical"
                                                                    ToolTip="To Table Fields" RepeatColumns="1">
                                                                </asp:CheckBoxList>
                                                            </div>
                                                        </td>
                                                        <td style="width: 17px;">
                                                            <table>
                                                                <tr>
                                                                    <td>
                                                                        <asp:ImageButton ID="imgToFwd" runat="server" AlternateText="Forward" ImageUrl="~/Images/forward.png"
                                                                            OnClick="imgToFwd_Click" />
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <asp:ImageButton ID="imgToBwd" runat="server" AlternateText="BackWard" ImageUrl="~/Images/back.png"
                                                                            OnClick="imgToBwd_Click" />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                        <td align="left">
                                                            <div style="overflow: auto; width: 143px; border: solid 1px #2F90AF; min-height: 70px;
                                                                height: 100px">
                                                                <asp:RadioButtonList ID="rbtnToTableFields" AutoPostBack="true" runat="server" RepeatColumns="1"
                                                                    CssClass="rbl" RepeatDirection="Vertical" OnSelectedIndexChanged="rbtnToTableFields_SelectedIndexChanged" />
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                        </td>
                                        <td colspan="2" style="width: 500px; height: 100px;">
                                            <fieldset style="width: 500px">
                                                <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Advanced
                                                    To Table Edit</b></span><span id="spanToFieldName" runat="server" style="font-size: 11px;
                                                        color: #2F90AF; font-family: Verdana"></span></legend>
                                                <table cellpadding="0px" cellspacing="0px">
                                                    <tr>
                                                        <td align="left" style="overflow: auto; width: 500px;">
                                                            <table>
                                                                <tr>
                                                                    <td>
                                                                        <asp:DropDownList ID="ddlToFuncName" Enabled="false" ToolTip="Funtion Name" runat="server"
                                                                            CssClass="ddl" Width="100px">
                                                                        </asp:DropDownList>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtToParam1" CssClass="txt" Enabled="false" ToolTip="Parameter1"
                                                                            runat="server" Width="50px"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtToParam2" CssClass="txt" Enabled="false" ToolTip="Parameter2"
                                                                            runat="server" Width="50px"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtToParam3" CssClass="txt" Enabled="false" ToolTip="Parameter3"
                                                                            runat="server" Width="50px"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtToOrder" CssClass="txt" Enabled="false" ToolTip="Funtion Order No"
                                                                            runat="server" Width="50px"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:DropDownList ID="ddlToStatus" runat="server" Enabled="false" ToolTip="Funtion Status"
                                                                            CssClass="ddl" Width="50px">
                                                                            <asp:ListItem Text="E" Value="E"></asp:ListItem>
                                                                            <asp:ListItem Text="D" Value="D"></asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </td>
                                                                    <td>
                                                                        <asp:ImageButton ID="imgToAddMore" runat="server" ImageUrl="~/Images/AddMore.png"
                                                                            ToolTip="Add More" AlternateText="Add More" OnClick="imgToAddMore_Click" />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left">
                                                            <div style="overflow: auto; width: 500px; min-height: 70px; height: 70px">
                                                                <asp:GridView ID="gvToTblFields" runat="server" EmptyDataRowStyle-BackColor="AliceBlue"
                                                                    EmptyDataRowStyle-BorderColor="Black" EmptyDataRowStyle-BorderWidth="1px" EmptyDataText="No Records Found"
                                                                    DataKeyNames="ID" Width="100%" CssClass="gridStyle" GridLines="Vertical" CellPadding="4"
                                                                    AutoGenerateColumns="False" OnRowCancelingEdit="gvToTblFields_RowCancelingEdit"
                                                                    OnRowDataBound="gvToTblFields_RowDataBound" OnRowDeleting="gvToTblFields_RowDeleting"
                                                                    OnRowEditing="gvToTblFields_RowEditing" OnRowUpdating="gvToTblFields_RowUpdating">
                                                                    <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="True" />
                                                                    <RowStyle CssClass="gridRowStyle" Wrap="True" />
                                                                    <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                    <AlternatingRowStyle CssClass="girdAlternatingRowStyle" Wrap="True" />
                                                                    <FooterStyle BackColor="#CAEFFF" CssClass="gridFooterRowStyle" Wrap="True" />
                                                                    <Columns>
                                                                        <asp:TemplateField HeaderText="Function Type">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblFunType" CssClass="lbl" runat="server" Text='<%# Eval("FunctionType") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                            <EditItemTemplate>
                                                                                <asp:DropDownList ID="ddlFuncName" runat="server" CssClass="ddl" Width="100px">
                                                                                </asp:DropDownList>
                                                                            </EditItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Param1">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblParam1" CssClass="lbl" runat="server" Text='<%# Eval("Param1") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                            <EditItemTemplate>
                                                                                <asp:TextBox ID="txtParam1" CssClass="txt" Text='<%# Eval("Param1") %>' runat="server"
                                                                                    Width="50px"></asp:TextBox>
                                                                            </EditItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Param2">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblParam2" CssClass="lbl" runat="server" Text='<%# Eval("Param2") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                            <EditItemTemplate>
                                                                                <asp:TextBox ID="txtParam2" CssClass="txt" Text='<%# Eval("Param2") %>' runat="server"
                                                                                    Width="50px"></asp:TextBox>
                                                                            </EditItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Param3">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblParam3" CssClass="lbl" runat="server" Text='<%# Eval("Param3") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                            <EditItemTemplate>
                                                                                <asp:TextBox ID="txtParam3" CssClass="txt" Text='<%# Eval("Param3") %>' runat="server"
                                                                                    Width="50px"></asp:TextBox>
                                                                            </EditItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Order">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblorder" CssClass="lbl" runat="server" Text='<%# Eval("Order") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                            <EditItemTemplate>
                                                                                <asp:TextBox ID="txtOrder" CssClass="txt" Text='<%# Eval("Order") %>' runat="server"
                                                                                    Width="50px"></asp:TextBox>
                                                                            </EditItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Status">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblStatus" CssClass="lbl" runat="server" Text='<%# Eval("Status") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                            <EditItemTemplate>
                                                                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="ddl" Width="50px">
                                                                                    <asp:ListItem Text="E" Value="E"></asp:ListItem>
                                                                                    <asp:ListItem Text="D" Value="D"></asp:ListItem>
                                                                                </asp:DropDownList>
                                                                            </EditItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField>
                                                                            <EditItemTemplate>
                                                                                <asp:ImageButton ID="imgbtnUpdate" CommandName="Update" runat="server" ImageUrl="~/Images/Update.png"
                                                                                    ToolTip="Update" Height="20px" Width="20px" />
                                                                                <asp:ImageButton ID="imgbtnCancel" runat="server" CommandName="Cancel" ImageUrl="~/Images/close.png"
                                                                                    ToolTip="Cancel" Height="20px" Width="20px" />
                                                                            </EditItemTemplate>
                                                                            <ItemTemplate>
                                                                                <asp:ImageButton ID="imgbtnEdit" CommandName="Edit" runat="server" ImageUrl="~/Images/Edit.gif"
                                                                                    ToolTip="Edit" Height="20px" Width="20px" />
                                                                                <asp:ImageButton ID="imgDelete" CommandName="Delete" runat="server" ImageUrl="~/Images/Delete.gif"
                                                                                    ToolTip="Delete" AlternateText="Delete" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <fieldset style="width: 350px;">
                                                <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>From
                                                    Where Clause</b></span></legend>
                                                <asp:TextBox ID="txtFrmWhereClause" TextMode="MultiLine" runat="server" Wrap="true"
                                                    Width="350px" Height="40px" CssClass="txt"></asp:TextBox>
                                            </fieldset>
                                        </td>
                                        <td colspan="2">
                                            <fieldset style="width: 500px;">
                                                <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>To Where
                                                    Clause</b></span></legend>
                                                <asp:TextBox ID="txtToWhereClause" TextMode="MultiLine" runat="server" Wrap="true"
                                                    Width="490px" Height="40px" CssClass="txt"></asp:TextBox>
                                            </fieldset>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" valign="middle" style="width: 348px">
                                            <div id="Div3" style="position: relative;" runat="server" align="left">
                                                <table>
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                            </td>
                                                            <td>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                            </td>
                                                            <td>
                                                            </td>
                                                        </tr>
                                                        <tr align="justify">
                                                            <td align="left">
                                                                <asp:Label ID="lblReason" runat="server" Text="Reason" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td align="right">
                                                                <asp:DropDownList ID="ddlReason" Enabled="false" ToolTip="Reason" runat="server"
                                                                    CssClass="ddl" Width="200px">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                            </td>
                                                            <td>
                                                            </td>
                                                        </tr>
                                                        <tr align="justify">
                                                            <td align="left">
                                                                <asp:Label ID="lblremarks" runat="server" Text="Remarks" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td align="right">
                                                                <asp:TextBox ID="txtRemarks" runat="server" Width="200px" CssClass="txt"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                            </td>
                                                            <td>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="3" style="height: 250px;">
                                            <table style="height: 100%; width: 100%;">
                                                <tr>
                                                    <td style="height: 5%;" align="center">
                                                        <asp:Button ID="btnSave" CssClass="bluebtn" runat="server" BackColor="transparent"
                                                            BorderColor="transparent" BorderStyle="none" Text="Save" OnClick="btnSave_Click">
                                                        </asp:Button>
                                                        <asp:Button ID="btnClear" CssClass="bluebtn" runat="server" BackColor="transparent"
                                                            BorderColor="transparent" BorderStyle="none" Text="Clear" OnClick="btnClear_Click">
                                                        </asp:Button>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 95%;">
                                                        <div style="height: 200px; overflow: auto; width: 910px; border: solid 1px #2F90AF;">
                                                            <asp:GridView ID="gvKeyField" DataKeyNames="KeyId" runat="server" EmptyDataRowStyle-BackColor="#2F90AF"
                                                                EmptyDataText="No Records Found" CssClass="mGrid" Width="910px" GridLines="Vertical"
                                                                CellPadding="4" AutoGenerateColumns="true" OnRowDataBound="gvKeyField_RowDataBound"
                                                                OnRowCommand="gvKeyField_RowCommand" OnSelectedIndexChanged="gvKeyField_SelectedIndexChanged">
                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                <RowStyle CssClass="td" Wrap="true" />
                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="false" />
                                                                <Columns>
                                                                    <asp:TemplateField>
                                                                        <ItemTemplate>
                                                                            <asp:ImageButton ID="imgbtnEdit" CommandArgument='<%# Container.DataItemIndex %>'
                                                                                CommandName="EditKey" runat="server" ImageUrl="~/Images/Edit.gif" ToolTip="Edit"
                                                                                Height="20px" />
                                                                            <asp:ImageButton ID="imgDelete" CommandArgument='<%# Container.DataItemIndex %>'
                                                                                CommandName="DeleteKey" runat="server" ImageUrl="~/Images/Delete.gif" ToolTip="Delete"
                                                                                AlternateText="Delete" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </asp:View>
                    </asp:MultiView>
                </center>
            </div>
            <asp:HiddenField ID="hfEditId" runat="server" />
            <asp:HiddenField ID="hfManRecEditId" runat="server" />
            <div id="Div1" runat="server" style="position: absolute; top: 117px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <center>
                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr align="center">
                            <td align="center">
                                <asp:Label ID="lblKeyfieldVal" runat="server" Text="" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </center>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
