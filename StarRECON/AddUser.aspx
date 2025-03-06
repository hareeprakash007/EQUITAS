<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddUser.aspx.cs" Inherits="StarRecon.AddUser" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function myFunc(cblBranch , enable) {

            var values = cblBranch;
            $.each(values.split(','), function (i, e) {
                $('#ContentPlaceHolder1_ddlRecon option[value="' + e + '"]').prop("selected", true);
                
            });


            $("#<%= ddlRecon.ClientID %>").multiselect({

                placeholder: 'Select Product Type',
                search: true,
                texts: {
                    placeholder: 'Select Product Type',
                    search: 'Search Product',
                    searchNoResult: 'No results',     // search results not found text
                    selectedOptions: ' selected',      // selected suffix text
                    selectAll: 'Select all',     // select all text
                    unselectAll: 'Unselect all',   // unselect all text
                    noneSelected: 'None Selected'   // None selected text
                },

                selectAll: true
            });


            if (enable == "E") {
                $("#<%= ddlRecon.ClientID %>").multiselect('disable', false);
            }
            else {
                $("#<%= ddlRecon.ClientID %>").multiselect('disable', true);
            }
        }

        function pageLoad() {
         $("#ContentPlaceHolder1_ddlRecon").change(function () {
            var text = $('#ContentPlaceHolder1_ddlRecon option:selected').toArray().map(item => item.value).join();
             $("#ContentPlaceHolder1_HiddenFieldGetValue").val(text);

});


            $("#<%= ddlRecon.ClientID %>").multiselect({
               
                placeholder : 'Select Product Type',
                  search   : true,
                  texts    : {
                      placeholder: 'Select Product Type',
                        search     : 'Search Product',
                         searchNoResult : 'No results',     // search results not found text
            selectedOptions: ' selected',      // selected suffix text
            selectAll      : 'Select all',     // select all text
            unselectAll    : 'Unselect all',   // unselect all text
            noneSelected   : 'None Selected'   // None selected text
                        },
                         
                selectAll: true
            });


              $('.ms-options-wrap').on('mouseenter', function() {
             var selectedValues = $(this).find('option:selected').map(function() {
return $(this).text();
}).get().join(', ');

// Set the title attribute with the selected values
$(this).attr('title', selectedValues).tooltip({container:"#ContentPlaceHolder1_ddlRecon"});
             });

//            $("#ContentPlaceHolder1_rbluserauthendication_1").closest('td').hide();
            $("div[id $= tvMainMenu] input[type=checkbox]").click(function () {
                $(this).closest('table').next('div').find('input[type=checkbox]').attr('checked', this.checked);

                $(this).parents('div').each(function (index) {
                    if ($(this).find('input[type=checkbox]:checkbox').length > 0) {
                        $(this).prev('table').find('input[type=checkbox]').attr('checked', true);
                    }
                });
            });

            $("#<%= chkAvailability.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;

                if (($("#<%= ddlFinancialId.ClientID %>").val() == '--Select--') || ($("#<%= ddlFinancialId.ClientID %>").val() == 0)) {
                    Msg = Msg + Count + '.Please Select the Financial Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtUserName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '.Please Enter the User Name.' + '\n';
                    Count++;
                }
                if ($("input[name='<%=rbluserauthendication.UniqueID%>']:radio:checked").val() == 'L') {
                    $('#<%=txtPassword.ClientID %>').prop('disabled', false);
                    $('#<%=txtConfirmPassword.ClientID %>').prop('disabled', false);
                }
                if (Msg != '') {
                    $('#<%=lblMsg.ClientID%>').text(Msg).css('color', 'red');
                    return false;
                }
                else
                    return true;

            });

            $("#<%=chkAllBranch.ClientID%>").click(function () {
                if ($(this).is(":checked")) {
                    $("#<%=ChkBranch.ClientID%> input[type=checkbox]").attr("checked", "checked");
                }
                else {
                    $("#<%=ChkBranch.ClientID%> input[type=checkbox]").removeAttr("checked");
                }
            });

            $("#<%= btnReject.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;

                if (($("#<%= ddlFinancialId.ClientID %>").val() == '--Select--') || ($("#<%= ddlFinancialId.ClientID %>").val() == 0)) {
                    Msg = Msg + Count + '. Please Select  Financial Name.' + '\n';
                    Count++;
                }
                if (($("#<%= ddlUserName.ClientID %>").val() == 0) || ($("#<%= ddlUserName.ClientID %>").val() == '--Select--')) {
                    Msg = Msg + Count + '.Please select the User Name.' + '\n';
                    Count++;
                }
                //                if ($("#<%= ddlReason.ClientID %>").val() == "0" && $("#<%= txtRemarks.ClientID %>").val() == "") {
                //                    Msg = Msg + Count + '.Please select the Reject Reason or Enter the Remarks.' + '\n';
                //                    Count++;
                //                }
                if (Msg != '') {
                    $('#<%=lblMsg.ClientID%>').text(Msg).css('color', 'red');
                    return false;
                }
                else
                    return true;

            });

            $("#<%= btnApprove.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;

                if (($("#<%= ddlFinancialId.ClientID %>").val() == '--Select--') || ($("#<%= ddlFinancialId.ClientID %>").val() == 0)) {
                    Msg = Msg + Count + '. Please Select  Financial Name.' + '\n';
                    Count++;
                }
                if (($("#<%= ddlUserName.ClientID %>").val() == 0) || ($("#<%= ddlUserName.ClientID %>").val() == '--Select--')) {
                    Msg = Msg + Count + '.Please select the User Name.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    $('#<%=lblMsg.ClientID%>').text(Msg).css('color', 'red');
                    return false;
                }
                else
                    return true;

            });

            $("#<%= btnAdd.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtFirstName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the First Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtLastName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Last Name.' + '\n';
                    Count++;
                }

                if ($("#<%= txtUserName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the User Name.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlProfile.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '.Please Select the Profile Name.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlsecqus.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '.Please Select the Security Question.' + '\n';
                    Count++;
                }
                if ($("#<%= txtsecans.ClientID %>").val() == "") {
                    Msg = Msg + Count + '.Please Enter the Security Answer.' + '\n';
                    Count++;
                }
                if ($("input[name='<%=rbluserauthendication.UniqueID%>']:radio:checked").val() == 'A') {
                    if ($("#<%= txtPassword.ClientID %>").val() == "") {
                        Msg = Msg + Count + '.Please Enter the password.' + '\n';
                        Count++;
                    }
                    if ($("#<%= txtConfirmPassword.ClientID %>").val() == "") {
                        Msg = Msg + Count + '.Please Enter the Confirm Password.' + '\n';
                        Count++;
                    }

                    if ($("#<%= txtPassword.ClientID %>").val() != $("#<%= txtConfirmPassword.ClientID %>").val()) {
                        Msg = Msg + Count + '.Entered Password and confirm password is different.' + '\n';
                        Count++;
                    }
                }

                if ($("#<%= txtMailId.ClientID %>").val() == "") {
                    Msg = Msg + Count + '.Please Enter the Mail Id.' + '\n';
                    Count++;
                }
                var options = $('#ContentPlaceHolder1_ddlRecon option:selected');
                    if(options.length == 0){
              Msg = Msg + Count + '.Please Select the Recon Type.' + '\n';
                    Count++;
                }
                
                //else {
                //                    alert("hi");
                // var mailformat = /^\w+([\.-]?\w+)*@\w+([\.-]?\w+)*(\.\w{2,3})+$/;
                // if (document.getElementById("#<%= txtMailId.ClientID %>").value.match(mailformat)) {
                //    alert("hi");
                //document.form1.text1.focus();
                //return true;
                //                    }
                //                    else {
                //                        alert("You have entered an invalid email address!");
                //                        //document.form1.text1.focus();
                //                        return false;
                //                    }
                //                }



                function ValidateEmail(inputText) {
                    var mailformat = /^\w+([\.-]?\w+)*@\w+([\.-]?\w+)*(\.\w{2,3})+$/;
                    if (inputText.value.match(mailformat)) {
                        document.form1.text1.focus();
                        return true;
                    }
                    else {
                        alert("You have entered an invalid email address!");
                        document.form1.text1.focus();
                        return false;
                    }
                }


                //              else
                //              {
                //              var email = document.getElementById('txtMailId');
                //    var filter = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;

                //    if (!filter.test(email.value)) {
                //    alert('Please provide a valid email address...!'+ '\n');
                //    email.focus;
                //    return false;
                //              }

                if ($("#<%= txtUserDescription.ClientID %>").val() == "") {
                    Msg = Msg + Count + '.Please Enter the User Description.' + '\n';
                    Count++;
                }

                if (Msg != '') {
                    $('#<%=lblMsg.ClientID%>').text(Msg).css('color', 'red');
                    return false;
                }
                else {
                    var result = confirm('Do You want to Save this User Details!!');
                    return result;
                }
            });

            $("#<%= btnUpdate.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;

                if ($("#<%= ddlFinancialId.ClientID %>").val() == 0) {
                    Msg = Msg + Count + '. Please Select  Financial Name.' + '\n';
                    Count++;
                }


                if ($("#<%= ddlUserName.ClientID %>").val() == 0) {
                    Msg = Msg + Count + '. Please select the User Name.' + '\n';
                    Count++;
                }
                //                if ($("#<%= txtPassword.ClientID %>").val() == "") {
                //                    Msg = Msg + Count + '.Please Enter the Password.' + '\n';
                //                    Count++;
                //                }
                //                if ($("#<%= txtConfirmPassword.ClientID %>").val() == "") {
                //                    Msg = Msg + Count + '.Please Enter the Confirm Password.' + '\n';
                //                    Count++;
                //                }
                //                if ($("#<%= txtPassword.ClientID %>").val() != $("#<%= txtConfirmPassword.ClientID %>").val()) {
                //                    Msg = Msg + Count + '.Entered Password and confirm password is different.' + '\n';
                //                    Count++;
                //                }
                if ($("#<%= ddlsecqus.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '.Please select the Security Question.' + '\n';
                    Count++;
                }
                if ($("#<%= txtsecans.ClientID %>").val() == "") {
                    Msg = Msg + Count + '.Please Enter the security answer.' + '\n';
                    Count++;
                }
                //                if ($("#<%= txtMailId.ClientID %>").val() == "") {
                //                    Msg = Msg + Count + '.Please Enter the Mail Id.' + '\n';
                //                    Count++;
                //                }
                //                if ($("#<%= txtUserDescription.ClientID %>").val() == "") {
                //                    Msg = Msg + Count + '.Please Enter the User Description.' + '\n';
                //                    Count++;
                //                }

                if (Msg != '') {
                    $('#<%=lblMsg.ClientID%>').text(Msg).css('color', 'red');
                    return false;
                }
                else {
                    //var result = confirm('Do You want to Update this User Details!!');
                    return result;
                }

            });

            $("#<%= BtnDelete.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;

                if ($("#<%= ddlFinancialId.ClientID %>").val() == 0) {
                    Msg = Msg + Count + '. Please Select  Financial Name.' + '\n';
                    Count++;
                }
                //if ($("#<%= ddlUserName.ClientID %>").val() == 0) {
                if ($("#<%= ddlUserName.ClientID %>").val() == '--Select--') {

                    Msg = Msg + Count + '. Please Select the User Name.' + '\n';
                    Count++;
                }


                if (Msg != '') {
                    $('#<%=lblMsg.ClientID%>').text(Msg).css('color', 'red');
                    return false;
                }
                else {
                    var result = confirm('Do You want to Delete this User Details!!');
                    return result;
                }

            });
            $("#<%= txtUserName.ClientID %>").keypress(function (event) {
                var Bool;
                if (($("#<%=UsrChar.ClientID%>").val() == "0") && ($("#<%=UsrNumber.ClientID%>").val() == "1") && ($("#<%=UsrSpl.ClientID%>").val() == "0")) {
                    Bool = isNumeric("#<%= txtUserName.ClientID %>", event);
                }
                if (($("#<%=UsrChar.ClientID%>").val() == "0") && ($("#<%=UsrNumber.ClientID%>").val() == "1") && ($('#UsrSpl').val() == "1")) {
                    Bool = isSplNum("#<%= txtUserName.ClientID %>", event);
                }

                if (($("#<%=UsrChar.ClientID%>").val() == "1") && ($("#<%=UsrNumber.ClientID%>").val() == "0") && ($('#UsrSpl').val() == "1")) {
                    Bool = isSplChar("#<%= txtUserName.ClientID %>", event);
                }

                if (($("#<%=UsrChar.ClientID%>").val() == "1") && ($("#<%=UsrNumber.ClientID%>").val() == "0") && ($("#<%=UsrSpl.ClientID%>").val() == "1")) {
                    Bool = isOnlySpChar("#<%= txtUserName.ClientID %>", event);
                }

            });



            $("#<%= txtPassword.ClientID %>").keypress(function (event) {

                if (($("#<%=PwdChar.ClientID%>").val() == "1") && ($("#<%=PwdNumber.ClientID%>").val() == "1") && ($("#<%=PwdSpl.ClientID%>").val() == "1")) {
                    return isSplCharNum("#<%= txtPassword.ClientID %>", event);
                }
                if (($("#<%=PwdChar.ClientID%>").val() == "1") && ($("#<%=PwdNumber.ClientID%>").val() == "0") && ($("#<%=PwdSpl.ClientID%>").val() == "0")) {
                    return isOnlyAlphabet("#<%= txtPassword.ClientID %>", event);
                }
                if (($("#<%=PwdChar.ClientID%>").val() == "0") && ($("#<%=PwdNumber.ClientID%>").val() == "1") && ($("#<%=PwdSpl.ClientID%>").val() == "0")) {
                    return isNumeric("#<%= txtPassword.ClientID %>", event);
                }
                if (($("#<%=PwdChar.ClientID%>").val() == "0") && ($("#<%=PwdNumber.ClientID%>").val() == "1") && ($("#<%=PwdSpl.ClientID%>").val() == "1")) {
                    return isSplNum("#<%= txtPassword.ClientID %>", event);
                }

                if (($("#<%=PwdChar.ClientID%>").val() == "1") && ($("#<%=PwdNumber.ClientID%>").val() == "0") && ($("#<%=PwdSpl.ClientID%>").val() == "1")) {
                    return isSplChar("#<%= txtPassword.ClientID %>", event);
                }

                if (($("#<%=PwdChar.ClientID%>").val() == "1") && ($("#<%=PwdNumber.ClientID%>").val() == "0") && ($("#<%=PwdSpl.ClientID%>").val() == "1")) {
                    return isOnlySpChar("#<%= txtPassword.ClientID %>", event);
                }
            });

            $("#<%= txtConfirmPassword.ClientID %>").keypress(function (event) {

                if (($("#<%=PwdChar.ClientID%>").val() == "1") && ($("#<%=PwdNumber.ClientID%>").val() == "1") && ($("#<%=PwdSpl.ClientID%>").val() == "1")) {
                    return isSplCharNum("#<%= txtConfirmPassword.ClientID %>", event);
                }
                if (($("#<%=PwdChar.ClientID%>").val() == "1") && ($("#<%=PwdNumber.ClientID%>").val() == "0") && ($("#<%=PwdSpl.ClientID%>").val() == "0")) {
                    return isOnlyAlphabet("#<%= txtConfirmPassword.ClientID %>", event);
                }
                if (($("#<%=PwdChar.ClientID%>").val() == "0") && ($("#<%=PwdNumber.ClientID%>").val() == "1") && ($("#<%=PwdSpl.ClientID%>").val() == "0")) {
                    return isNumeric("#<%= txtConfirmPassword.ClientID %>", event);
                }
                if (($("#<%=PwdChar.ClientID%>").val() == "0") && ($("#<%=PwdNumber.ClientID%>").val() == "1") && ($("#<%=PwdSpl.ClientID%>").val() == "1")) {
                    return isSplNum("#<%= txtConfirmPassword.ClientID %>", event);
                }

                if (($("#<%=PwdChar.ClientID%>").val() == "1") && ($("#<%=PwdNumber.ClientID%>").val() == "0") && ($("#<%=PwdSpl.ClientID%>").val() == "1")) {
                    return isSplChar("#<%= txtConfirmPassword.ClientID %>", event);
                }

                if (($("#<%=PwdChar.ClientID%>").val() == "1") && ($("#<%=PwdNumber.ClientID%>").val() == "0") && ($("#<%=PwdSpl.ClientID%>").val() == "1")) {
                    return isOnlySpChar("#<%= txtConfirmPassword.ClientID %>", event);
                }
            });

            $("#<%= txtFirstName.ClientID %>").keypress(function (event) {
                //return isAlphabetic("#<%= txtFirstName.ClientID %>", event);
                return isOnlyAlphabet("#<%= txtFirstName.ClientID %>", event);

            });
            $("#<%= txtLastName.ClientID %>").keypress(function (event) {
                //return isAlphabetic("#<%= txtLastName.ClientID %>", event);
                return isOnlyAlphabet("#<%= txtLastName.ClientID %>", event);
            });



        }

        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }

       
       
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
            <table class="ContainerWrapper" style="height: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        User Management
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" style="height: 100%; width: 100%;" border="0">
                            <tr>
                                <td style="height: 100%; width: 25%;" valign="top">
                                    <table style="height: 100%; width: 100%;" align="center">
                                        <tr>
                                            <td style="height: 100%; width: 40%;" valign="top">
                                                <table width="98%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" align="center">
                                                    <tr>
                                                        <td>
                                                            <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                        </td>
                                                        <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                            <div class="subTitle" id="DivSubtitle" runat="server">
                                                                User Details</div>
                                                        </td>
                                                        <td>
                                                            <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td background="Images/cureve_06.jpg" height="100%" valign="top">
                                                            <img alt="" height="1" src="Images/cureve_06.jpg" width="10"> </img>
                                                        </td>
                                                        <td align="center" valign="middle">
                                                            <table bgcolor="#FFFFFF" border="0" cellpadding="3" cellspacing="3" width="100%">
                                                                       <tr id="tr2" runat="server" >
                                                                    <td style="width: 125px;" align="centre">
                                                                      <asp:TextBox ID="txtUser" runat="server" visible="false" AutoCompleteType="Disabled" CssClass="txt"
                                                                            MaxLength="50"  Style="text-transform: uppercase;"
                                                                            TabIndex="3" Width="150px"></asp:TextBox>
                                                                    </td>
                                                                    <td colspan="2">

                                                                    <asp:LinkButton ID="LinkButton1" runat="server" visible="false" onclick="LinkButton1_Click" align="right" >Search</asp:LinkButton>
                                                                      
                                                                    </td>
                                                                    <td>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="Label1" runat="server" CssClass="lbl" Text="User Authendication"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:RadioButtonList ID="rbluserauthendication" runat="server" Width="100%" ToolTip="User Authendication"
                                                                            RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rbluserauthendication_SelectedIndexChanged">
                                                                            <asp:ListItem Text="LDAP" Value="L" Selected="True"></asp:ListItem>
                                                                            <asp:ListItem Text="Application" Value="A"></asp:ListItem>
                                                                        </asp:RadioButtonList>
                                                                    </td>
                                                                </tr>
                                                                <tr id="trFinancial" runat="server" align="left">
                                                                    <td style="width: 125px;">
                                                                        <asp:Label ID="lblFinancial" runat="server" CssClass="lbl" Text="Financial Name"></asp:Label>
                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                            *</font>
                                                                    </td>
                                                                    <td colspan="2">
                                                                        <asp:DropDownList ID="ddlFinancialId" runat="server" AutoPostBack="True" CssClass="ddl"
                                                                            OnSelectedIndexChanged="ddlFinancialId_SelectedIndexChanged" TabIndex="1">
                                                                        </asp:DropDownList>
                                                                    </td>
                                                                    <td>
                                                                    </td>
                                                                </tr>
                                                                <tr id="trEditUser" runat="server" align="left" visible="false">
                                                                    <td style="width: 125px;">
                                                                        <asp:Label ID="lblUserNameddl" runat="server" CssClass="lbl" Text="User Name"></asp:Label>
                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                            *</font>
                                                                    </td>
                                                                    <td style="width: 171px;">
                                                                        <asp:DropDownList ID="ddlUserName" runat="server" AutoPostBack="True" CssClass="ddl"
                                                                            OnSelectedIndexChanged="ddlUserName_SelectedIndexChanged" TabIndex="2" Width="156px">
                                                                        </asp:DropDownList>
                                                                    </td>
                                                                    <td>
                                                                    </td>
                                                                </tr>
                                                                <tr id="trNewUser" runat="server" align="left">
                                                                    <td style="width: 125px;">
                                                                        <asp:Label ID="lblUserName" runat="server" CssClass="lbl" Text="User Name"></asp:Label>
                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                            *</font>
                                                                    </td>
                                                                    <td style="width: 171px;">
                                                                        <asp:TextBox ID="txtUserName" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                            MaxLength="50" onfocus="disableautocompletion(this.id);" Style="text-transform: uppercase"
                                                                            TabIndex="3" Width="150px"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="center" colspan="3">
                                                                        <asp:Button ID="chkAvailability" runat="server" BackColor="transparent" BorderColor="transparent"
                                                                            BorderStyle="none" CssClass="bluebtn135" left="10px" OnClick="chkAvailability_Click"
                                                                            TabIndex="4" Text="Check Availability" />
                                                                    </td>
                                                                </tr>
                                                                <tr id="Tr1" runat="server" align="center">
                                                                    <td style="width: 125px;">
                                                                    </td>
                                                                    <td style="width: 171px;">
                                                                        <span id="User" runat="server" style="font-size: xx-small; color: Green"></span>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                              <asp:Panel ID="pnlUser" runat="server">
                                                            <asp:Panel ID="pnlUserRegister" runat="server">
                                                                <table bgcolor="#FFFFFF" border="0" cellpadding="2" cellspacing="2" style="height: 130px;"
                                                                    width="100%">
                                                                    <tr align="left">
                                                                        <td style="width: 125px;">
                                                                            <asp:Label ID="lblFirstName" runat="server" CssClass="lbl" Text="First Name"></asp:Label>
                                                                            <span class="Mandatory">* </span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtFirstName" runat="server" AutoCompleteType="Disabled" TabIndex="5"
                                                                                CssClass="txt" onkeypress="return isAlphabetic(this,event);" Style="text-transform: uppercase"
                                                                                MaxLength="60"></asp:TextBox>
                                                                            <%--onfocus="disableautocompletion(this.id);"--%>
                                                                        </td>
                                                                    </tr>
                                                                    <tr align="left">
                                                                        <td style="width: 125px;">
                                                                            <asp:Label ID="lblLastName" runat="server" CssClass="lbl" Text="Last Name"></asp:Label>
                                                                            <span class="Mandatory">* </span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtLastName" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                                onkeypress="return isAlphabetic(this,event);" MaxLength="60" onfocus="disableautocompletion(this.id);"
                                                                                Style="text-transform: uppercase" TabIndex="6"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr align="left">
                                                                        <td style="width: 125px;">
                                                                            <asp:Label ID="lblProfile" runat="server" CssClass="lbl" Text="Profile"></asp:Label>
                                                                            <span class="Mandatory">* </span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlProfile" runat="server" AutoPostBack="True" CssClass="ddl"
                                                                                OnSelectedIndexChanged="ddlProfile_SelectedIndexChanged" TabIndex="7" Width="156px">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr align="left">
                                                                        <td style="width: 125px;">
                                                                            <asp:Label ID="lblsecqus" runat="server" CssClass="lbl" Text="Security Question"
                                                                                Visible="false"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlsecqus" runat="server" CssClass="ddl" TabIndex="8" Visible="false"
                                                                                Width="156px">
                                                                            </asp:DropDownList>
                                                                            <%-- <span class="Mandatory">* </span>--%>
                                                                        </td>
                                                                    </tr>
                                                                    <tr align="left">
                                                                        <td style="width: 125px;">
                                                                            <asp:Label ID="lblsecans" runat="server" CssClass="lbl" Text="Security Answer" Visible="false"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtsecans" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                                MaxLength="60" onfocus="disableautocompletion(this.id);" Style="text-transform: uppercase"
                                                                                TabIndex="9" Visible="false"></asp:TextBox>
                                                                            <%--<span class="Mandatory">* </span>--%>
                                                                        </td>
                                                                    </tr>
                                                                    <tr align="left">
                                                                        <td style="width: 70px;">
                                                                            <asp:Label ID="lblOptions" runat="server" CssClass="lbl" Text="User Type"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlOptions" runat="server" AutoPostBack="true" CssClass="ddl"
                                                                                OnSelectedIndexChanged="ddlOptions_SelectIndexChanged" TabIndex="10">
                                                                                <asp:ListItem Text="None" Value="0"></asp:ListItem>
                                                                                <asp:ListItem Text="Branch" Value="1"></asp:ListItem>
                                                                                <asp:ListItem Text="Merchant" Value="2"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr align="left">
                                                                        <td style="width: 100px;">
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlOption" runat="server" CssClass="ddl" TabIndex="7" Visible="false">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr id="trPassword" runat="server" align="left">
                                                                        <td style="width: 125px;">
                                                                            <asp:Label ID="lblPassword" runat="server" CssClass="lbl" Text="Password"></asp:Label>
                                                                            <span class="Mandatory">* </span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtPassword" runat="server" CssClass="txt" TabIndex="11" MaxLength="50"
                                                                                TextMode="Password"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr id="trPwdStyle" runat="server" align="left">
                                                                        <td style="width: 125px;">
                                                                        </td>
                                                                        <td>
                                                                            <span id="UsePass" runat="server" style="font-size: xx-small; color: Green"></span>
                                                                        </td>
                                                                    </tr>
                                                                    <tr id="trConfirmPassword" runat="server" align="left">
                                                                        <td style="width: 125px;">
                                                                            <asp:Label ID="lblConfirmPassword" runat="server" CssClass="lbl" Text="Confirm Password"></asp:Label>
                                                                            <span class="Mandatory">* </span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="txt" MaxLength="50"
                                                                                TabIndex="12" TextMode="Password"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 125px;">
                                                                        </td>
                                                                        <td>
                                                                            <span id="ConPass" runat="server" style="font-size: xx-small; color: Green"></span>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 125px;">
                                                                            <asp:Label ID="lblMailId" runat="server" CssClass="lbl" Text="Mail Id"></asp:Label>
                                                                            <span class="Mandatory">* </span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtMailId" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                                MaxLength="60" onfocus="disableautocompletion(this.id);" Style="text-transform: uppercase"
                                                                                TabIndex="13"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 125px;">
                                                                            <asp:Label ID="lblUserDescription" runat="server" CssClass="lbl" Text="User Description"></asp:Label>
                                                                            <span class="Mandatory">* </span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtUserDescription" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                                MaxLength="60" onfocus="disableautocompletion(this.id);" Style="text-transform: uppercase"
                                                                                TabIndex="14"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="lblStatus" runat="server" CssClass="lbl" Text="Active Status"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:RadioButtonList ID="RdpStatus" runat="server" Width="100%" ToolTip="Status"
                                                                                RepeatDirection="Horizontal" AutoPostBack="true">
                                                                                <asp:ListItem Text="Active" Value="A" Selected="True"></asp:ListItem>
                                                                                <asp:ListItem Text="InActive" Value="I"></asp:ListItem>
                                                                            </asp:RadioButtonList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="lblreason" runat="server" CssClass="lbl" Text="Reason For Reject"
                                                                                Width="70px"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlReason" runat="server" CssClass="ddl" Width="156px">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="lblRemarks" runat="server" CssClass="lbl" Text="Remarks" Width="70px"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtRemarks" runat="server" autocomplete="off" CssClass="txt" Height="20px"
                                                                                MaxLength="300" onkeypress="return isAlphabetic(this,event);" Style="text-transform: uppercase;"
                                                                                TabIndex="15" TextMode="MultiLine" ToolTip="Remarks"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr align="left">
                                                                        <td style="width: 125px;">
                                                                            <asp:Label ID="lblMaker" runat="server" CssClass="lbl" Text="Maker"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtMaker" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                                MaxLength="60" onfocus="disableautocompletion(this.id);" Style="text-transform: uppercase"
                                                                                TabIndex="5"></asp:TextBox>
                                                                            </span>
                                                                        </td>
                                                                    </tr>
                                                                    <tr align="left">
                                                                        <td style="width: 125px;">
                                                                            <asp:Label ID="lblMakerDt" runat="server" CssClass="lbl" Text="Maker Date"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtMakerDt" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                                MaxLength="60" onfocus="disableautocompletion(this.id);" Style="text-transform: uppercase"
                                                                                TabIndex="5"></asp:TextBox>
                                                                            </span>
                                                                        </td>
                                                                    </tr>
                                                                    <tr align="left">
                                                                        <td style="width: 125px;">
                                                                            <asp:Label ID="lblChecker" runat="server" CssClass="lbl" Text="Checker"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtChecker" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                                MaxLength="60" onfocus="disableautocompletion(this.id);" Style="text-transform: uppercase"
                                                                                TabIndex="5"></asp:TextBox>
                                                                            </span>
                                                                        </td>
                                                                    </tr>
                                                                    <tr align="left">
                                                                        <td style="width: 125px;">
                                                                            <asp:Label ID="lblCheckerDt" runat="server" CssClass="lbl" Text="Autorized Date"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtCheckerDt" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                                MaxLength="60" onfocus="disableautocompletion(this.id);" Style="text-transform: uppercase"
                                                                                TabIndex="5"></asp:TextBox>
                                                                            </span>
                                                                        </td>
                                                                    </tr>
                                                                    <tr align="left">
                                                                        <td style="width: 125px;">
                                                                            <asp:Label ID="lblAuthStatus" runat="server" CssClass="lbl" Text="Status"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtlblAuthStatus" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                                MaxLength="100" onfocus="disableautocompletion(this.id);" Style="text-transform: uppercase"
                                                                                TabIndex="5" Wrap="True" Height="50" TextMode="MultiLine"></asp:TextBox>
                                                                            </span>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </asp:Panel>
                                                              <table  bgcolor="#FFFFFF" border="0" cellpadding="2" cellspacing="2" style="height: 30px;"
                                                                    width="100%">
                                                                    
                                                                    <tr align="left">
                                                                        <td style="width: 125px;">
                                                               <asp:Label ID="lblReconType" runat="server" CssClass="lbl"  Text="Recon Type"></asp:Label>    <span class="Mandatory">* </span></td>
                                                              <td>
                                                                <asp:TextBox ID="txtRecon" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                                MaxLength="100" onfocus="disableautocompletion(this.id);" Style="text-transform: uppercase"
                                                                                TabIndex="5" Wrap="True" Height="50" TextMode="MultiLine"></asp:TextBox>
                                                               <%-- <asp:Label ID="lblRecon" runat="server" CssClass="lbl" ></asp:Label>--%>
                                                                <asp:DropDownList ID="ddlRecon" runat="server"  multiple="multiple"  style="height:30px;" TabIndex="7" > </asp:DropDownList>   </td> </tr><tr>
                                                     <td style="width: 125px;"></td><td>
                                                                          
                                                                        </td>
                                                     </table></asp:Panel>
                                                        </td>
                                                        <td background="Images/cureve_08.jpg">
                                                            &nbsp;
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <img alt="" height="15" src="Images/cureve_11.jpg" width="10"> </img>
                                                        </td>
                                                        <td background="Images/cureve_12.jpg">
                                                            <img height="15" src="Images/cureve_12.jpg" width="1"> </img>
                                                        </td>
                                                        <td>
                                                            <img alt="" height="15" src="Images/cureve_14.jpg" width="14"> </img>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="3">
                                                            <asp:Button ID="btnUpdate" runat="server" BackColor="transparent" BorderColor="transparent"
                                                                BorderStyle="none" CssClass="bluebtn" OnClick="btnUpdate_Click" TabIndex="16"
                                                                Text="Update" Visible="false" />
                                                            <asp:Button ID="btnAdd" runat="server" BackColor="transparent" BorderColor="transparent"
                                                                BorderStyle="none" CssClass="bluebtn" OnClick="btnAdd_Click" TabIndex="17" Text="Save" />
                                                            <asp:Button ID="BtnDelete" runat="server" BackColor="transparent" BorderColor="transparent"
                                                                BorderStyle="none" CssClass="bluebtn" OnClick="BtnDelete_Click" TabIndex="18"
                                                                Text="Delete" />
                                                            <asp:Button ID="btnApprove" runat="server" BackColor="transparent" BorderColor="transparent"
                                                                BorderStyle="none" CssClass="bluebtn" OnClick="btnApprove_Click" TabIndex="19"
                                                                Text="Authorize" Visible="false" />
                                                            <asp:Button ID="btnReject" runat="server" BackColor="transparent" BorderColor="transparent"
                                                                BorderStyle="none" CssClass="redbtnbig" OnClick="btnReject_Click" TabIndex="20"
                                                                Text="De-Authorize" Visible="false" />
                                                            <asp:Button ID="btnCancel" runat="server" BackColor="transparent" BorderColor="transparent"
                                                                BorderStyle="none" CssClass="redbtn" OnClick="btnCancel_Click" TabIndex="21"
                                                                Text="Cancel" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td style="height: 100%; width: 25%;" valign="top">
                                    <table bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" style="height: 100%;
                                        width: 100%;">
                                        <tr>
                                            <td>
                                                <img alt="" height="25" src="Images/cureve_01.jpg" width="10"> </img>
                                            </td>
                                            <td align="left" background="Images/cureve_03.jpg" width="100%">
                                                <div class="subTitle">
                                                    Zone List</div>
                                            </td>
                                            <td>
                                                <img alt="" height="25" src="Images/cureve_05.jpg" width="14"> </img>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td background="Images/cureve_06.jpg" height="100%" valign="top">
                                                <img alt="" height="1" src="Images/cureve_06.jpg" width="10"> </img>
                                            </td>
                                            <td align="left" style="position: relative; height: 350px;" valign="top">
                                                <div id="Div1" runat="server" align="left" style="position: relative; left: 0px;">
                                                    <asp:Panel ID="pnlTreeview" runat="server" Height="350px" ScrollBars="Auto" Width="300px">
                                                        <asp:CheckBoxList ID="chkZone" AutoPostBack="true" RepeatColumns="1" Enabled="true"
                                                            Style="height: 100px" runat="server" OnSelectedIndexChanged="chkZone_SelectedIndexChanged">
                                                        </asp:CheckBoxList>
                                                        <asp:TreeView ID="tvMainMenu" runat="server" Enabled="false" ImageSet="BulletedList"
                                                            ShowCheckBoxes="All" ShowLines="false" TabIndex="17">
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
                                                <img alt="" height="15" src="Images/cureve_11.jpg" width="10"> </img>
                                            </td>
                                            <td background="Images/cureve_12.jpg">
                                                <img height="15" src="Images/cureve_12.jpg" width="1"> </img>
                                            </td>
                                            <td>
                                                <img alt="" height="15" src="Images/cureve_14.jpg" width="14"> </img>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td style="height: 100%; width: 25%;" valign="top">
                                    <table bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" style="height: 100%;
                                        width: 100%;">
                                        <tr>
                                            <td>
                                                <img alt="" height="25" src="Images/cureve_01.jpg" width="10"> </img>
                                            </td>
                                            <td align="left" background="Images/cureve_03.jpg" width="100%">
                                                <div class="subTitle">
                                                    Districts
                                                </div>
                                            </td>
                                            <td>
                                                <img alt="" height="25" src="Images/cureve_05.jpg" width="14"> </img>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td background="Images/cureve_06.jpg" height="100%" valign="top">
                                                <img alt="" height="1" src="Images/cureve_06.jpg" width="10"> </img>
                                            </td>
                                            <td align="left" style="position: relative; height: 350px;" valign="top">
                                                <div id="Div2" runat="server" align="left" style="position: relative; left: 0px;">
                                                    <asp:Panel ID="Panel1" runat="server" Height="350px" ScrollBars="Auto" Width="300px">
                                                        <asp:CheckBoxList ID="chkDistrict" AutoPostBack="true" RepeatColumns="1" Enabled="true"
                                                            Style="height: 100px" runat="server" OnSelectedIndexChanged="chkDistrict_SelectedIndexChanged">
                                                        </asp:CheckBoxList>
                                                        <asp:TreeView ID="tvSubMenu" runat="server" Enabled="false" Height="350px" ImageSet="BulletedList"
                                                            ShowCheckBoxes="All" ShowLines="false" Visible="true">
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
                                                <img alt="" height="15" src="Images/cureve_11.jpg" width="10"> </img>
                                            </td>
                                            <td background="Images/cureve_12.jpg">
                                                <img height="15" src="Images/cureve_12.jpg" width="1"> </img>
                                            </td>
                                            <td>
                                                <img alt="" height="15" src="Images/cureve_14.jpg" width="14"> </img>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td style="height: 100%; width: 35%;" valign="top">
                                    <table bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" style="height: 100%;
                                        width: 100%;">
                                        <tr>
                                            <td>
                                                <img alt="" height="25" src="Images/cureve_01.jpg" width="10"> </img>
                                            </td>
                                            <td align="left" background="Images/cureve_03.jpg" width="100%">
                                                <div class="subTitle">
                                                    <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"></span>
                                                        <asp:CheckBox ID="chkAllBranch" Enabled="true" AutoPostBack="true" Text="" runat="server" OnSelectedIndexChanged="chkAllBranch_SelectedIndexChanged"
                                                            Style="font-size: 11px; color: #2F90AF; font-family: Verdana; font-weight: bold;
                                                            position: absolute;" />
                                                    </legend>
                                                    <div style="padding-left: 20px;">
                                                        Branch List</div>
                                                </div>
                                            </td>
                                            <td>
                                                <img alt="" height="25" src="Images/cureve_05.jpg" width="14"> </img>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td background="Images/cureve_06.jpg" height="100%" valign="top">
                                                <img alt="" height="1" src="Images/cureve_06.jpg" width="10"> </img>
                                            </td>
                                            <td align="left" style="position: relative; height: 350px;" valign="top">
                                                <div id="Div3" runat="server" align="left" style="position: relative; left: 0px;">
                                                    <asp:Panel ID="Panel2" runat="server" Height="350px" ScrollBars="Auto" Width="300px">
                                                        <asp:CheckBoxList ID="ChkBranch" AutoPostBack="true" RepeatColumns="1" Enabled="true"
                                                            Style="height: 100px" runat="server" OnSelectedIndexChanged="ChkBranch_SelectedIndexChanged">
                                                        </asp:CheckBoxList>
                                                        <asp:TreeView ID="tvDirectMenu" runat="server" Enabled="false" Height="350px" ImageSet="BulletedList"
                                                            ShowCheckBoxes="All" ShowLines="false" Visible="false">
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
                                                <img alt="" height="15" src="Images/cureve_11.jpg" width="10"> </img>
                                            </td>
                                            <td background="Images/cureve_12.jpg">
                                                <img height="15" src="Images/cureve_12.jpg" width="1"> </img>
                                            </td>
                                            <td>
                                                <img alt="" height="15" src="Images/cureve_14.jpg" width="14"> </img>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <asp:HiddenField ID="UsrChar" runat="server" />
                <asp:HiddenField ID="UsrNumber" runat="server" />
                <asp:HiddenField ID="UsrSpl" runat="server" />
                <asp:HiddenField ID="PwdChar" runat="server" />
                <asp:HiddenField ID="PwdNumber" runat="server" />
                <asp:HiddenField ID="PwdSpl" runat="server" />
                <asp:HiddenField ID="PwdMaxLen" runat="server" />
                <asp:HiddenField ID="PwdMinLen" runat="server" />
                <asp:HiddenField ID="UsrMaxLen" runat="server" />
                <asp:HiddenField ID="UsrMinLen" runat="server" />
                                 <asp:HiddenField ID="HiddenFieldGetValue" runat="server" />
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
