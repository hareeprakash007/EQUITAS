<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddProfile_bk.aspx.cs"
    Inherits="StarRecon.AddProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("div[id $= tvMainMenu1] input[type=checkbox]").click(function () {
                $(this).closest('table').next('div').find('input[type=checkbox]').attr('checked', this.checked);

                $(this).parents('div').each(function (index) {
                    if ($(this).find('input[type=checkbox]:checkbox').length > 0) {
                        $(this).prev('table').find('input[type=checkbox]').attr('checked', true);
                    }
                });
            });

            $("div[id $= tvMainMenu2] input[type=checkbox]").click(function () {
                $(this).closest('table').next('div').find('input[type=checkbox]').attr('checked', this.checked);

                $(this).parents('div').each(function (index) {
                    if ($(this).find('input[type=checkbox]:checkbox').length > 0) {
                        $(this).prev('table').find('input[type=checkbox]').attr('checked', true);
                    }
                });
            });

            $("div[id $= tvMainMenu3] input[type=checkbox]").click(function () {
                $(this).closest('table').next('div').find('input[type=checkbox]').attr('checked', this.checked);

                $(this).parents('div').each(function (index) {
                    if ($(this).find('input[type=checkbox]:checkbox').length > 0) {
                        $(this).prev('table').find('input[type=checkbox]').attr('checked', true);
                    }
                });
            });
            $("#<%= txtProfileName.ClientID %>").keypress(function (event) {
                //return isAlphaNumeric("#<%= txtProfileName.ClientID %>", event);
                return isAlphabetic("#<%= txtProfileName.ClientID %>", event);

            });


            $("#<%= chkAvailability.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinancialId.ClientID %>").val() == '--Select--') {
                    Msg = Msg + Count + '.Please Select the Financial Name.' + '\n';
                    Count++;
                }

                if ($("#<%= txtProfileName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '.Please Enter the Profile Name.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }

                //                if (Msg != '') {
                //                    $('#<%=lblMsg.ClientID%>').text(Msg).css('color', 'red');
                //                    return false;
                //                }
                //                else
                //                    return true;

            });
            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinancialId.ClientID %>").val() == '--Select--') {
                    Msg = Msg + Count + '. Please Select the Financial Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtProfileName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Profile Name.' + '\n';
                    Count++;
                }


                //                if ($("#<%= txtProfileDescription.ClientID %>").val() == "") {
                //                    Msg = Msg + Count + '.Please Enter the Profile Description.' + '\n';
                //                    Count++;
                //                }

                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else {
                    //                    var result = confirm('Do You want to Save this Profile Details!!');
                    //                    return result;
                }

            });
            $("#<%= btnUpdate.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;

                if ($("#<%= ddlFinancialId.ClientID %>").val() == '--Select--') {
                    Msg = Msg + Count + '. Please Select  Financial Name.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlProfileName.ClientID %>").val() == "--Select--") {
                    Msg = Msg + Count + '. Please select  Profile Name.' + '\n';
                    Count++;
                }


                //                if ($("#<%= txtProfileDescription.ClientID %>").val() == "") {
                //                    Msg = Msg + Count + '.Please Enter Profile description.' + '\n';
                //                    Count++;
                //                }

                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else {
                    //                   var result = confirm('If u change the profile,It will affect the users belong to this profile!!');
                    //                    return result;
                }

            });


            $("#<%= btnCancel.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinancialId.ClientID %>").val() == '--Select--') {
                    Msg = Msg + Count + '. Please Select  Financial Name.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlProfileName.ClientID %>").val() == "--Select--") {
                    Msg = Msg + Count + '. Please select  Profile Name.' + '\n';
                    Count++;
                }

                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else {
                }

            });

            $("#<%= btnDelete.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;


                if ($("#<%= ddlFinancialId.ClientID %>").val() == '--Select--') {
                    Msg = Msg + Count + '. Please Select  Financial Name.' + '\n';
                    Count++;
                }

                if ($("#<%= ddlProfileName.ClientID %>").val() == 0) {
                    Msg = Msg + Count + '. Please Enter the Profile Name.' + '\n';
                    Count++;
                }

                //                if (($("#<%= ddlFinancialId.ClientID %>").val() == "--Select--") && ($("#<%= ddlProfileName.ClientID %>").val() == "--Select--")) {
                //                   alert(Msg);
                //                  Msg = Msg + Count + '. Please Select  Financial Name & Profile Name.' + '\n';
                //                    Count++;
                //               }

                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else {
                    var result = confirm('Are you sure want to Delete this Profile...!');
                    return result;
                }

            });
        }

        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }

        var specialKeys = new Array();
        specialKeys.push(8); //Backspace
        specialKeys.push(9); //Tab
        specialKeys.push(46); //Delete
        specialKeys.push(36); //Home
        specialKeys.push(35); //End
        specialKeys.push(37); //Left
        specialKeys.push(39); //Right
        function IsAlphaNumericc(e) {
            var keyCode = e.keyCode == 0 ? e.charCode : e.keyCode;
            var ret = ((keyCode >= 65 && keyCode <= 90) || (keyCode >= 97 && keyCode <= 122) || (specialKeys.indexOf(e.keyCode) != -1 && e.charCode != e.keyCode));
            //            document.getElementById("error").style.display = ret ? "none" : "inline";
            //            return ret;

            if (ret == false) {
                return false;
            }
            //alert(ret);
        }

        //        function FinIDNullCheck() {
        //            alert("hi");
        //            var x = document.getElementById("ContentPlaceHolder1_ddlFinancialId").value;
        //            alert(x);
        //            if (x == '--Select--') {
        //                //document.getElementById("ContentPlaceHolder1_txtProfileName").disabled = true;
        //                document.getElementById('<%= txtProfileName.ClientID %>').setAttribute('disabled', true);
        //                return false;
        //            }
        //            else {
        //                document.getElementById('<%= txtProfileName.ClientID %>').disabled = false;
        //            }
        //        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <table align="center" cellpadding="0" cellspacing="0" border="0" width="100%">
                <tr>
                    <td>
                        <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lblAlert"></asp:Label>
                    </td>
                </tr>
            </table>
            <table style="height: 100%; width: 100%;">
                <tr>
                    <td style="height: 100%; width: 35%;" valign="top">
                        <table width="40%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                            
                            <tr>
                                <td>
                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                </td>
                                <td width="100%" background="Images/cureve_03.jpg" align="left">
                                    <div class="subTitle" id="divProfileCaption" runat="server">
                                        Check Profile Name Availability</div>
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
                                    <div style="position: relative; left: 10px;" id="Div2" runat="server" align="left">
                                        <table style="width: 390px; height: 90px;">
                                            <tr align="left">
                                                <td align="right">
                                                    <asp:Label ID="lblFinId" runat="server" Text="Financial Name" CssClass="lbl"></asp:Label>
                                                </td>
                                                <td colspan="2">
                                                    <asp:DropDownList ID="ddlFinancialId" TabIndex="1"  AutoPostBack="True" OnSelectedIndexChanged="ddlFinancialId_SelectedIndexChanged"
                                                        CssClass="ddl" runat="server">
                                                    </asp:DropDownList>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        *</font>
                                                </td>
                                            </tr>
                                            <tr align="left" id="trtxtProfileName" runat="server">
                                                <td align="right">
                                                    <asp:Label ID="lblProfileName" runat="server" Text="Profile Name" CssClass="lbl"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProfileName" AutoCompleteType="Disabled" onkeypress="return IsAlphaNumericc(event);" TabIndex="2" onfocus="disableautocompletion(this.id);"
                                                        runat="server" Style="text-transform: uppercase" CssClass="txt" MaxLength="30"></asp:TextBox>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        *</font>
                                                </td>
                                                <td>
                                                </td>
                                            </tr>
                                            <tr id="trddlProfileName" runat="server" visible="false">
                                                <td align="right">
                                                    <asp:Label ID="lblSelect" runat="server" CssClass="lbl" Text="Select Profile Name"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlProfileName" runat="server" AutoPostBack="True" CssClass="ddl"
                                                        OnSelectedIndexChanged="ddlProfileName_SelectedIndexChanged" TabIndex="1" Width="155px">
                                                    </asp:DropDownList>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        *</font>
                                                </td>
                                                <td>
                                                </td>
                                            </tr>
                                            <tr align="left">
                                                <td align="right">
                                                    <asp:CheckBox ID="chkIsSuperAdmin" AutoPostBack="true" Text="" OnCheckedChanged="chkIsSuperAdmin_CheckedChanged"
                                                        runat="server" CssClass="Checkbtn"></asp:CheckBox>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblIsSuperAdmin" runat="server" CssClass="lbl" Text="Is Super-Admin"></asp:Label>
                                                    <asp:HiddenField ID="HSuperAdmin" runat="server" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3" align="center">
                                                    <asp:Button ID="chkAvailability" TabIndex="2" OnClick="chkAvailability_Click" CssClass="bluebtn135"
                                                        runat="server" BackColor="transparent" BorderColor="transparent" BorderStyle="none"
                                                        Text="Check Availability" Width="150px"></asp:Button>
                                                </td>
                                            </tr>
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
                                <td background="Images/cureve_12.jpg">
                                    <img src="Images/cureve_12.jpg" width="1" height="15">
                                </td>
                                <td>
                                    <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                </td>
                            </tr>
                        </table>
                        <table width="40%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                            
                            <tr>
                                <td>
                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                </td>
                                <td width="100%" background="Images/cureve_03.jpg" align="left">
                                    <div class="subTitle">
                                        Profile Details
                                    </div>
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
                                    <div style="position: relative; left: 10px;" id="Div3" runat="server" align="left">
                                        <table style="width: 390px; height: 80px;">
                                            <tr align="left" id="tr1" runat="server">
                                                <td align="right">
                                                    <asp:Label ID="lblMode1" runat="server" Text="Maker Profile" CssClass="lbl"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlMode1" runat="server" AutoPostBack="True" CssClass="ddl"
                                                        OnSelectedIndexChanged="ddlMode1_SelectedIndexChanged" TabIndex="1" Width="155px">
                                                        <asp:ListItem Text="--Select--" Value=""></asp:ListItem>
                                                        <asp:ListItem Text="Maker Menus" Value="M"></asp:ListItem>
                                                        <%--<asp:ListItem Text="Checker User" Value="C"></asp:ListItem>
                                                        <asp:ListItem Text="Dual" Value="D"></asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                    <%--<font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        *</font>--%>
                                                </td>
                                                <td>
                                                </td>
                                            </tr>
                                            <tr align="left" id="tr2" runat="server">
                                                <td align="right">
                                                    <asp:Label ID="lblMode2" runat="server" Text="Checker Profile" CssClass="lbl"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlMode2" runat="server" AutoPostBack="True" CssClass="ddl"
                                                        OnSelectedIndexChanged="ddlMode2_SelectedIndexChanged" TabIndex="1" Width="155px">
                                                        <asp:ListItem Text="--Select--" Value=""></asp:ListItem>
                                                        <asp:ListItem Text="Checker Menus" Value="C"></asp:ListItem>
                                                        <%--<asp:ListItem Text="Dual" Value="D"></asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                    <%--<font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        *</font>--%>
                                                </td>
                                                <td>
                                                </td>
                                            </tr>
                                            <tr align="left" id="tr3" runat="server">
                                                <td align="right">
                                                    <asp:Label ID="lblMode3" Visible="true" runat="server" Text="Both Profile" CssClass="lbl"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlMode3" Visible="true" runat="server" AutoPostBack="True"
                                                        CssClass="ddl" OnSelectedIndexChanged="ddlMode3_SelectedIndexChanged" TabIndex="1"
                                                        Width="155px">
                                                        <asp:ListItem Text="--Select--" Value=""></asp:ListItem>
                                                       <%-- <asp:ListItem Text="Maker User" Value="M"></asp:ListItem>
                                                        <asp:ListItem Text="Checker User" Value="C"></asp:ListItem>--%>
                                                        <asp:ListItem Text="Both Menus" Value="D"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <%--<font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        *</font>--%>
                                                </td>
                                                <td>
                                                </td>
                                            </tr>
                                            <tr align="left">
                                                <td align="right">
                                                    <asp:Label ID="lblProfileDescription" runat="server" Text="Description" CssClass="lbl"></asp:Label>
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtProfileDescription" TabIndex="4" AutoCompleteType="Disabled"
                                                        onfocus="disableautocompletion(this.id);" Style="text-transform: uppercase" runat="server"
                                                        CssClass="txt" MaxLength="100" TextMode="MultiLine"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr align="left">
                                                <td align="right">
                                                    <asp:Label ID="lblReason" runat="server" Text="Reason" CssClass="lbl"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlReason" runat="server" CssClass="ddl" Width="155px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr align="left">
                                                <td align="right">
                                                    <asp:Label ID="lblRemarks" runat="server" Text="Remarks" CssClass="lbl"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtRemarks" TabIndex="4" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                        Style="text-transform: uppercase" runat="server" CssClass="txt" MaxLength="100"
                                                        TextMode="MultiLine"></asp:TextBox>
                                                    <%-- <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        *</font>--%>
                                                </td>
                                            </tr>

                                            <tr align="left" id="tr4" runat="server">
                                                <td align="right">
                                                    <asp:Label ID="lblMakeruser" runat="server" Text="Maker User"  CssClass="lbl"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtMakeruser" Enabled="false" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                        runat="server" Style="text-transform: uppercase" CssClass="txt" MaxLength="10"></asp:TextBox>
                                                    
                                                </td>
                                                <td>
                                                </td>
                                            </tr>
                                            <tr align="left" id="tr5" runat="server">
                                                <td align="right">
                                                    <asp:Label ID="lblMakerdate" runat="server" Text="Maker Date" CssClass="lbl"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtMakerdate" Visible="true" Enabled="false" AutoCompleteType="Disabled" TabIndex="2" onfocus="disableautocompletion(this.id);"
                                                        runat="server" Style="text-transform: uppercase" CssClass="txt" MaxLength="10"></asp:TextBox>
                                                    
                                                </td>
                                                <td>
                                                </td>
                                            </tr>
                                            <tr align="left" id="tr6" runat="server">
                                                <td align="right">
                                                    <asp:Label ID="lblCheckeruser" runat="server" Text="Checker User" CssClass="lbl"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtCheckeruser" Enabled="false" AutoCompleteType="Disabled" TabIndex="2" onfocus="disableautocompletion(this.id);"
                                                        runat="server" Style="text-transform: uppercase" CssClass="txt" MaxLength="10"></asp:TextBox>
                                                    
                                                </td>
                                                <td>
                                                </td>
                                            </tr>
                                            <tr align="left" id="tr7" runat="server">
                                                <td align="right">
                                                    <asp:Label ID="lblAuthorizedate" runat="server" Text="Authorized Date" CssClass="lbl"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtAuthorizedate" Enabled="false" AutoCompleteType="Disabled" TabIndex="2" onfocus="disableautocompletion(this.id);"
                                                        runat="server" Style="text-transform: uppercase" CssClass="txt" MaxLength="10"></asp:TextBox>
                                                    
                                                </td>
                                                <td>
                                                </td>
                                            </tr>

                                            <tr align="left" id="tr8" runat="server">
                                                <td align="right">
                                                    <asp:Label ID="lblStatus" runat="server" Text="Status" CssClass="lbl"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtStatus" Enabled="false" AutoCompleteType="Disabled" TabIndex="2" onfocus="disableautocompletion(this.id);"
                                                        runat="server" Style="text-transform: uppercase" CssClass="txt" MaxLength="100" TextMode="MultiLine"  ></asp:TextBox>
                                                </td>
                                                <td>
                                                </td>
                                            </tr> 
                                             <tr align="left" id="tr9" runat="server">
                                                <td align="right">
                                                    <asp:Label ID="lblDeleteStatus" runat="server" Text="Delete Status" CssClass="lbl"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtDeleteStatus" Enabled="false" AutoCompleteType="Disabled" TabIndex="2" onfocus="disableautocompletion(this.id);"
                                                        runat="server" Style="text-transform: uppercase" CssClass="txt" MaxLength="100" TextMode="MultiLine"  ></asp:TextBox>
                                                </td>
                                                <td>
                                                </td>
                                            </tr> 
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
                                <td background="Images/cureve_12.jpg">
                                    <img src="Images/cureve_12.jpg" width="1" height="15">
                                </td>
                                <td>
                                    <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                </td>
                            </tr>
                        </table>


                        
                    </td>
                    <td style="height: 100%; width: 65%;" valign="top">
                        <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                            <tr>
                                <td>
                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                </td>
                                <td width="100%" background="Images/cureve_03.jpg" align="left">
                                    <div id="DivMaker" runat="server" class="subTitle">
                                        Menu Configuration List for Maker Profile</div>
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
                                    <div style="position: relative; left: 10px;" id="Div1" runat="server" align="left">
                                        <asp:Panel ID="pnlTreeview1" Height="110px" Width="780px" runat="server" ScrollBars="Auto">
                                            <asp:TreeView ID="tvMainMenu1" ShowLines="true" Visible="true" runat="server" ShowCheckBoxes="All"
                                                OnSelectedNodeChanged="tvMainMenu1_SelectedNodeChanged" ImageSet="BulletedList"
                                                TabIndex="17">
                                                <ParentNodeStyle Font-Bold="False" />
                                                <HoverNodeStyle Font-Underline="True" ForeColor="Purple" />
                                                <SelectedNodeStyle Font-Underline="True" HorizontalPadding="0px" VerticalPadding="0px" />
                                                <NodeStyle Font-Names="Verdana" Font-Size="12px" ForeColor="DarkBlue" HorizontalPadding="5px"
                                                    NodeSpacing="0px" VerticalPadding="0px" />
                                            </asp:TreeView>
                                        </asp:Panel>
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
                                <td background="Images/cureve_12.jpg">
                                    <img src="Images/cureve_12.jpg" width="1" height="15">
                                </td>
                                <td>
                                    <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                </td>
                            </tr>
                            <tr>
                               <td colspan="3" align="center">
                                    <asp:Button ID="btnDone" OnClick="btnDone_Click"  Visible="false" CssClass="bluebtn" runat="server"
                                        BackColor="transparent" BorderColor="transparent" BorderStyle="none" Text="Done">
                                    </asp:Button>
                                    <asp:Button ID="btnReset" OnClick="btnReset_Click"  Visible="false" CssClass="bluebtn" runat="server"
                                        BackColor="transparent" BorderColor="transparent" BorderStyle="none" Text="Reset">
                                    </asp:Button>
                                    <asp:Button ID="btnClear" OnClick="btnClear_Click"  Visible="false" CssClass="bluebtn" runat="server"
                                        BackColor="transparent" BorderColor="transparent" BorderStyle="none" Text="Clear">
                                    </asp:Button>
                                </td>
                            </tr>
                        </table>
                        <table id="TblMakerCheckerMenuList" runat="server" width="100%" border="0" cellpadding="0"
                            cellspacing="0" bgcolor="#FFFFFF">
                            <%--<tr>
                                <td colspan="3" style="height: 23px;">
                                    &nbsp;
                                </td>
                            </tr>--%>
                            <tr>
                                <td>
                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                </td>
                                <td width="100%" background="Images/cureve_03.jpg" align="left">
                                    <div id="DivChecker" runat="server" class="subTitle">
                                        Menu Configuration List for Checker Profile</div>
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
                                    <div style="position: relative; left: 10px;" id="Div5" runat="server" align="left">
                                        <asp:Panel ID="pnlTreeview2" Height="110px" Width="780px" runat="server" ScrollBars="Auto">
                                            <asp:TreeView ID="tvMainMenu2" ShowLines="true" Visible="true" runat="server" ShowCheckBoxes="All"
                                                ImageSet="BulletedList">
                                                <ParentNodeStyle Font-Bold="False" />
                                                <HoverNodeStyle Font-Underline="True" ForeColor="Purple" />
                                                <SelectedNodeStyle Font-Underline="True" HorizontalPadding="0px" VerticalPadding="0px" />
                                                <NodeStyle Font-Names="Verdana" Font-Size="12px" ForeColor="DarkBlue" HorizontalPadding="5px"
                                                    NodeSpacing="0px" VerticalPadding="0px" />
                                            </asp:TreeView>
                                        </asp:Panel>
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
                                <td background="Images/cureve_12.jpg">
                                    <img src="Images/cureve_12.jpg" width="1" height="15">
                                </td>
                                <td>
                                    <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3" align="center">
                                    <asp:Button ID="BtnChkDone" OnClick="BtnChkDone_Click" Visible="false" CssClass="bluebtn" runat="server"
                                        BackColor="transparent" BorderColor="transparent" BorderStyle="none" Text="Done">
                                    </asp:Button>
                                    <asp:Button ID="BtnChkReset" OnClick="BtnChkReset_Click"  Visible="false" CssClass="bluebtn" runat="server"
                                        BackColor="transparent" BorderColor="transparent" BorderStyle="none" Text="Reset">
                                    </asp:Button>
                                    <asp:Button ID="BtnChkClear" OnClick="BtnChkClear_Click"  Visible="false" CssClass="bluebtn" runat="server"
                                        BackColor="transparent" BorderColor="transparent" BorderStyle="none" Text="Clear">
                                    </asp:Button>
                                </td>
                            </tr>
                        </table>
                        <table id="tblframe" runat="server" width="100%" border="0" cellpadding="0"
                            cellspacing="0" bgcolor="#FFFFFF">
                            <tr>
                                <td>
                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                </td>
                                <td width="100%" background="Images/cureve_03.jpg" align="left">
                                    <div class="subTitle">
                                        Menu Configuration List for Direct Profile</div>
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
                                    <div style="position: relative; left: 10px;" id="Div4" runat="server" align="left">
                                        <asp:Panel ID="pnlTreeview3" Height="110px" Width="780px" runat="server" ScrollBars="Auto">
                                            <asp:TreeView ID="tvMainMenu3" ShowLines="true" Visible="true" runat="server" ShowCheckBoxes="All"
                                                ImageSet="BulletedList">
                                                <ParentNodeStyle Font-Bold="False" />
                                                <HoverNodeStyle Font-Underline="True" ForeColor="Purple" />
                                                <SelectedNodeStyle Font-Underline="True" HorizontalPadding="0px" VerticalPadding="0px" />
                                                <NodeStyle Font-Names="Verdana" Font-Size="12px" ForeColor="DarkBlue" HorizontalPadding="5px"
                                                    NodeSpacing="0px" VerticalPadding="0px" />
                                            </asp:TreeView>
                                        </asp:Panel>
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
                                <td background="Images/cureve_12.jpg">
                                    <img src="Images/cureve_12.jpg" width="1" height="15">
                                </td>
                                <td>
                                    <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td style="height: 100%; width: 10%;">
                        <tr>
                            <td colspan="3" align="center">
                                <table>
                                    <tr>
                                        <td>
                                            <asp:Button ID="btnSave" TabIndex="8" OnClick="btnSave_Click" CssClass="bluebtn"
                                                runat="server" BackColor="transparent" BorderColor="transparent" BorderStyle="none"
                                                Text="Save"></asp:Button>
                                            <asp:Button ID="btnUpdate" TabIndex="8" OnClick="btnUpdate_Click" CssClass="bluebtn"
                                                runat="server" BackColor="transparent" BorderColor="transparent" BorderStyle="none"
                                                Text="Update" Visible="false"></asp:Button>
                                            <asp:Button ID="btnDelete" TabIndex="8" OnClick="btnDelete_Click" CssClass="bluebtn"
                                                runat="server" BackColor="transparent" BorderColor="transparent" BorderStyle="none"
                                                Text="Delete" Visible="false"></asp:Button>
                                            <asp:Button ID="btnCancel" TabIndex="9" OnClick="btnCancel_Click" CssClass="redbtnbig"
                                                runat="server" BackColor="transparent" BorderColor="transparent" BorderStyle="none"
                                                Text="De-Authorize"></asp:Button>
                                            <asp:Button ID="btnCancel1" TabIndex="9" OnClick="btnCancel1_Click" CssClass="redbtn"
                                                runat="server" BackColor="transparent" Visible="true" BorderColor="transparent" BorderStyle="none"
                                                Text="Cancel"></asp:Button>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </td>
                </tr>
            </table>
            <div id="Div6" runat="server" style="position: absolute; top: 130px; left: 140px;
                width: 800px; height: 40px;" align="center">
                <table>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblProfileVal" runat="server" Text="" CssClass="lbl" Height="30px"
                                Width="800px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
