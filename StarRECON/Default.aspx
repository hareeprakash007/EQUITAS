<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="StarRecon.Default"
    EnableViewState="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>StarRECON</title>
    <%-- <script type="text/javascript" src="Scripts/jquery-3.4.6.min.js"></script>--%>    
    <script type="text/javascript" src="Scripts/jquery-3.6.4.min.js"></script>
    <script src="Scripts/KeyPress.js" type="text/javascript"></script>
    <link href="Style/Style.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="Scripts/System.debug.js"></script>
	<script type="text/javascript" src="Scripts/System.IO.debug.js"></script>
	<script type="text/javascript" src="Scripts/System.Text.debug.js"></script>
	<script type="text/javascript" src="Scripts/System.Convert.debug.js"></script>
	<script type="text/javascript" src="Scripts/System.BitConverter.debug.js"></script>
	<script type="text/javascript" src="Scripts/System.IO.BinaryReader.debug.js"></script>
	<script type="text/javascript" src="Scripts/System.BigInt.debug.js"></script>
	<script type="text/javascript" src="Scripts/System.Security.Cryptography.SHA1.debug.js"></script>
	<script type="text/javascript" src="Scripts/System.Security.Cryptography.debug.js"></script>
	<script type="text/javascript" src="Scripts/System.Security.Cryptography.RSA.debug.js"></script>
    <style type="text/css">
        body
        {
            margin-left: 0px;
            margin-top: 0px;
            margin-right: 0px;
            margin-bottom: 0px;
        }
    </style>
    <script language="javascript" type="text/javascript">
        function pageLoad() {
            $("#ImgbtnLogin").click(function () {
                return LogValidate();
            });
            $("#ddlFinancial").change(function () {
                $("#hfFinId").val($("#ddlFinancial").val());
                $("#hfFinName").val($("#ddlFinancial option:selected").text());
                return true;
            });
            $("#txtUserName").focus();

        }



        if (navigator.userAgent.indexOf("MSIE") > 0) {
            $(function () {
                var input = document.createElement("input");
                if (('placeholder' in input) == false) {
                    $('[placeholder]').focus(function () {
                        var i = $(this); if (i.val() == i.attr('placeholder')) {
                            i.val('').removeClass('placeholder');
                            if (i.hasClass('password')) {
                                i.removeClass('password');
                                this.type = 'password';
                            }
                        }
                    }).blur(function () {
                        var i = $(this);
                        if (i.val() == '' || i.val() == i.attr('placeholder')) {
                            if (this.type == 'password') {
                                i.addClass('password'); this.type = 'password';
                            } i.addClass('placeholder').val(i.attr('placeholder'));
                        }
                    }).blur().parents('form').submit(function () {
                        $(this).find('[placeholder]').each(function () {
                            var i = $(this); if (i.val() == i.attr('placeholder')) i.val('');
                        })
                    });
                }
            });
        }

        function LogValidate() {

            if ($("#txtUserName").val() == "") {
                alert('Enter User Name...!');
                $("#txtUserName").focus();
                return false;
            }
            if ($("#txtPassword").val() == "") {
                alert('Enter Password...!');
                $("#txtPassword").focus();
                return false;
            }


            if ($('#txtUserName').val().length < $('#UsrMinLen').val()) {
                alert('User Name should not be less than' + ($('#UsrMinLen').val()) + '...!');
                $("#txtUserName").focus();
                return false;
            }

            if ($('#txtPassword').val().length < $('#PwdMinLen').val()) {
                alert('Password should not be less than' + ($('#PwdMinLen').val()) + '...!');
                $("#txtUserName").focus();
                return false;
            }
        }


        function ForgetPwdUserValidate() {

        }

        function ForgetPwdValidate() {







        }

        function UserQnOnChange() {
            if ($("#ddlUserQn").val() != "0") {
                $('#txtUserAns').removeAttr('disabled', 'disabled');
            }
            else {
                $('#txtUserAns').attr('disabled', 'disabled');
            }
            $('#UserQn').val($("#ddlUserQn option:selected").text());
            return false;
        }

        function PwdValidate() {

            //            if ($("#txtOldPwd").val() == "") {
            //                alert('Enter Old Password...!');
            //                $("#txtOldPwd").focus();
            //                return false;
            //            }

            if ($("#txtNewPwd").val() == "") {
                alert('Enter New Password...!');
                $("#txtNewPwd").focus();
                return false;
            }
            if ($("#txtConfirmPwd").val() == "") {
                alert('Enter Password...!');
                $("#txtPassword").focus();
                return false;
            }

            if ($('#txtNewPwd').val().length < $('#PwdMinLen').val()) {
                alert('New Password should not be less than' + ($('#PwdMinLen').val()) + '...!');
                $("#txtNewPwd").focus();
                return false;
            }

            if ($('#txtConfirmPwd').val().length < $('#PwdMinLen').val()) {
                alert('Confirm Password should not be less than' + ($('#PwdMinLen').val()) + '...!');
                $("#txtConfirmPwd").focus();
                return false;
            }

            if ($('#txtNewPwd').val() != $('#txtConfirmPwd').val()) {
                alert('New Password and Confirm Password should be same...!');
                return false;
            }

            if ($('#OldPwd').val() != $('#txtOldPwd').val()) {
                alert('Incorrect Old Password...!');
                return false;
            }

            if ($('#OldPwd').val() == $('#txtNewPwd').val()) {
                alert('Old Password and New Password should not be same...!');
                return false;
            }
        }

        function UserKeyPress(Value) {
            var txtUserValidate;
            if (Value == '2') {
                txtUserValidate = $('#txtFgtUserName');
            }
            else {
                txtUserValidate = $('#txtUserName');
            }

            if (($('#UsrChar').val() == "0") && ($('#UsrNumber').val() == "0") && ($('#UsrSpl').val() == "0")) {
                alert('You are not allowed to Login..First Configure User Name should contain Special character (and/or) Character (and/or) Numbers...!');
                txtUserValidate.focus();
                return false;
            }

            //commented by bala for maroon text in UserName empty value
            txtUserValidate.keypress(function (event) {
                //$("#txtUserName").css('color', 'maroon');
                if (($('#UsrChar').val() == "1") && ($('#UsrNumber').val() == "1") && ($('#UsrSpl').val() == "1")) {
                    return isSplCharNum(txtUserValidate, event);
                }

                //***************//
                if (($('#UsrChar').val() == "1") && ($('#UsrNumber').val() == "0") && ($('#UsrSpl').val() == "0")) {
                    return isOnlyAlphabet(txtUserValidate, event);
                }
                if (($('#UsrChar').val() == "0") && ($('#UsrNumber').val() == "1") && ($('#UsrSpl').val() == "0")) {
                    return isNumeric(txtUserValidate, event);
                }

                if (($('#UsrChar').val() == "0") && ($('#UsrNumber').val() == "0") && ($('#UsrSpl').val() == "1")) {
                    return isOnlySpChar(txtUserValidate, event);
                }

                if (($('#UsrChar').val() == "1") && ($('#UsrNumber').val() == "1") && ($('#UsrSpl').val() == "0")) {
                    return FileNameExtension(txtUserValidate, event);
                }

                if (($('#UsrChar').val() == "0") && ($('#UsrNumber').val() == "1") && ($('#UsrSpl').val() == "1")) {
                    return isSplNum(txtUserValidate, event);
                }

                if (($('#UsrChar').val() == "1") && ($('#UsrNumber').val() == "0") && ($('#UsrSpl').val() == "1")) {
                    return isSplChar(txtUserValidate, event);
                }
            });
        }


        function PasswordKeyPress(Value) {
            var txtPasswordValidate;
            if (Value == '2') {
                txtPasswordValidate = $('#txtNewPwd');
            }
            else if (Value == '3') {
                txtPasswordValidate = $('#txtConfirmPwd');
            }
            else {
                txtPasswordValidate = $('#txtPassword');
            }

            if (($('#PwdChar').val() == "0") && ($('#PwdNumber').val() == "0") && ($('#PwdSpl').val() == "0")) {
                alert('You are not allowed to Login..First Configure Password should contain Special character (and/or) Character (and/or) Numbers...!');
                txtPasswordValidate.focus();
                return false;
            }

            txtPasswordValidate.keypress(function (event) {
                if (($('#PwdChar').val() == "1") && ($('#PwdNumber').val() == "1") && ($('#PwdSpl').val() == "1")) {
                    return isSplCharNum(txtPasswordValidate, event);
                }
                if (($('#PwdChar').val() == "1") && ($('#PwdNumber').val() == "0") && ($('#PwdSpl').val() == "0")) {
                    return isOnlyAlphabet(txtPasswordValidate, event);
                }
                if (($('#PwdChar').val() == "0") && ($('#PwdNumber').val() == "1") && ($('#PwdSpl').val() == "0")) {
                    return isNumeric(txtPasswordValidate, event);
                }

                if (($('#PwdChar').val() == "0") && ($('#PwdNumber').val() == "0") && ($('#PwdSpl').val() == "1")) {
                    return isOnlySpChar(txtPasswordValidate, event);
                }

                if (($('#PwdChar').val() == "1") && ($('#PwdNumber').val() == "1") && ($('#PwdSpl').val() == "0")) {
                    return FileNameExtension(txtPasswordValidate, event);
                }

                if (($('#PwdChar').val() == "0") && ($('#PwdNumber').val() == "1") && ($('#PwdSpl').val() == "1")) {
                    return isSplNum(txtPasswordValidate, event);
                }

                if (($('#PwdChar').val() == "1") && ($('#PwdNumber').val() == "0") && ($('#PwdSpl').val() == "1")) {
                    return isSplChar(txtPasswordValidate, event);
                }

            });
        }

        function LogCtlVisibleTrue() {
            $('#divLogin').show();
            $('#divChgPwd').hide();
            $('#SubLogindiv').css("background-image", "url(Images/sign-in-box.png)");
            $('#SubLogindiv').css("top", "205px");
            $('#txtUserName').val('');
            $('#txtPassword').val('');
            $('#txtFinancial').val('');
            //            $('#ddlFinancial').get(0).selectedIndex = 0;
            $('#txtNewPwd').val('');
            $('#txtConfirmPwd').val('');
            $('#trlblUser').show();
            $('#trUser').show();
            $('#trlblPwd').show();
            $('#trPwd').show();
            $('#trBtnLogin').show();
            $('#trlblNewPwd').hide();
            $('#trNewPwd').hide();
            $('#trlblConfirmPwd').hide();
            $('#trConfirmPwd').hide();
            $('#trBtnChgPwd').hide();
            $('#ModalPopUpFgtPwd').hide();
            MdlPopFgtPwd();
            HideModalPopFgtPwd();
        }

        function ChgPwdCtlVisibleTrue() {
            $('#divLogin').hide();
            $('#divChgPwd').show();
            $('#SubLogindiv').css("background-image", "url(Images/sign-in-box.png)");
            $('#SubLogindiv').css("top", "205px");
            $('#txtUserName').val('');
            $('#txtPassword').val('');
            //$('#ddlFinancial').get(0).selectedIndex = 0;
            $('#txtOldPwd').val('');
            $('#txtNewPwd').val('');
            $('#txtConfirmPwd').val('');
            $('#trlblUser').hide();
            $('#trUser').hide();
            $('#trlblPwd').hide();
            $('#trPwd').hide();
            $('#trBtnLogin').hide();
            $('#trlblNewPwd').show();
            $('#txtOldPwd').show();
            $('#trNewPwd').show();
            $('#trlblConfirmPwd').show();
            $('#trConfirmPwd').show();
            $('#trBtnChgPwd').show();
            $('#txtNewPwd').val('');
            $('#txtNewPwd').focus();
        }

        function ClearFgtPwd() {
            //MdlPopFgtPwd();
            //HideModalPopFgtPwd();
            $('#UserLink').val('FgtPwd');
            $('#txtFgtUserName').val('');
            $('#txtFgtPwd').val('');


        }

        function MdlPopFgtPwd() {
            $('#txtFgtUserName').val('');
            $('#txtFgtPwd').val('');
            $('#txtFgtUserName').removeAttr('disabled', 'disabled');
            $('#trPwdSearch').show();
            if ($('#UserLink').val() == "UnlockPwd")
                $('#lblFgtPwd').text('UNLOCK USER');
            else if ($('#UserLink').val() == "FgtPwd")
                $('#lblFgtPwd').text('FORGET PASSWORD');
        }

        function HideModalPopFgtPwd() {
            $('#trUserQn').hide();
            $('#trddlUserQn').hide();
            $('#trUserAns').hide();
            $('#trtxtUserAns').hide();
            $('#trFgtSubmit').hide();
        }

        function ShowModalPopFgtPwd() {
            $('#UserLink').val('FgtPwd');
            $('#txtFgtUserName').val('');
            $('#txtFgtPwd').val('');
            //$('#ddlUserQn').get(0).selectedIndex = 0;
            //$('#trUserQn').show();
            //$('#trddlUserQn').show();
            $('#trUserAns').show();
            $('#trtxtUserAns').show();
            $('#trFgtSubmit').show();
            $('#trPwdSearch').hide();
            $('#trtrFgtPwd').hide();
            $('#trFgtPwd').hide();
            if ($('#UserLink').val() == "UnlockPwd")
                $('#lblFgtPwd').text('UNLOCK USER');
            else if ($('#UserLink').val() == "FgtPwd")
                $('#lblFgtPwd').text('FORGET PASSWORD');
        }

        function ShowModalPopUnLockUsr() {
            $('#UserLink').val('UnlockPwd');
            $('#txtFgtUserName').val('');

            $('#txtFgtPwd').val('');

            //$('#ddlUserQn').get(0).selectedIndex = 0;
            //$('#trUserQn').show();
            //$('#trddlUserQn').show();
            $('#trUserAns').show();
            $('#trtxtUserAns').show();
            $('#trFgtSubmit').show();
            $('#trtrFgtPwd').show();
            $('#trFgtPwd').show();
            $('#trPwdSearch').hide();
            if ($('#UserLink').val() == "UnlockPwd")
                $('#lblFgtPwd').text('UNLOCK USER');
            else if ($('#UserLink').val() == "FgtPwd")
                $('#lblFgtPwd').text('FORGET PASSWORD');
        }

        function ClearLogin() {
            $('#txtUserName').val('');
            $('#txtPassword').val('');

        }

        function ClearLoginPwd() {
            ClearLogin();

            $('#txtFgtUserName').val('');
            $('#UserLink').val("FgtPwd");
            $('#lblFgtPwd').text('');
            $('#lblFgtPwd').text('FORGET PASSWORD');
        }


        function UnlockLoginPwd() {

            $('#txtUserName').val('');
            $('#txtPassword').val('');
            $('#txtFgtUserName').val('');
            $('#UserLink').val("UnlockPwd");
            $('#lblFgtPwd').text('');
            $('#lblFgtPwd').text('UNLOCK USER');
        }

        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
        function getUniqueID(){
            return "<%=System.Guid.NewGuid() %>";
        }
        function setCookie(name, value) {
            var expires = "";
            var date = new Date();
            date.setTime(date.getTime() + (30 * 60 * 1000));
            expires = "; expires=" + date.toUTCString();
            document.cookie = name + "=" + (value || "") + expires + "; path=/;secure";
        }
        function getCookie(name) {
            var nameEQ = name + "=";
            var ca = document.cookie.split(';');
            for (var i = 0; i < ca.length; i++) {
                var c = ca[i];
                while (c.charAt(0) == ' ') c = c.substring(1, c.length);
                if (c.indexOf(nameEQ) == 0) return c.substring(nameEQ.length, c.length);
            }
            return null;
        }
        function eraseCookie(name) {
            document.cookie = name + '=; Path=/; Expires=Thu, 01 Jan 1970 00:00:01 GMT;';
        }
       
        $(document).ready(function () {
            var navigationType = (window.performance.getEntriesByType("navigation")[0]).type;
            
            if (navigationType == 'back_forward') {
                window.location.reload();
            }

            if (window.name.indexOf("StarRECON_") > -1) {
                setCookie("SR_BTID", window.name);
            }
            else {
                window.name = "StarRECON_" + getUniqueID();
                setCookie("SR_BTID", window.name);
            }
            document.addEventListener("visibilitychange", function () {
                if (!document.hidden && document.visibilityState == 'visible') {
                    if (window.name.indexOf("StarRECON_") > -1) {
                        setCookie("SR_BTID", window.name);
                    }
                    else {
                        //console.log('Cookie could not set: ' + window.name);
                    }
                }
            });
        });
    </script>
     <script type="text/javascript">          
      function encryptTheValue(originalTxt, pubKeyInBase64) {
              var decryptedBytes = System.Text.Encoding.UTF8.GetBytes(originalTxt);
              var doOaepPadding = false;
              var rsa = new System.Security.Cryptography.RSACryptoServiceProvider(2048);
              var KeyInBytes = System.Convert.FromBase64String(pubKeyInBase64);
              var plainKey = System.Text.Encoding.UTF8.GetString(KeyInBytes);
              rsa.FromXmlString(plainKey);
              var encryptedBytes = rsa.Encrypt(decryptedBytes, doOaepPadding);
              var encryptedString = System.Convert.ToBase64String(encryptedBytes);
              return encryptedString;
          }
          function DoEncrypt() {
              var tbUserName = document.getElementById("<%=txtUserName.ClientID %>").value;
              var tbPassword = document.getElementById("<%=txtPassword.ClientID %>").value;
              var tbFinancial = document.getElementById("<%=txtFinancial.ClientID %>").value;
              var hbPubKey = document.getElementById("<%=hdnPubKey.ClientID %>").value;

              document.getElementById("<%=txtUserName.ClientID %>").value = encryptTheValue(tbUserName, hbPubKey);
              document.getElementById("<%=txtPassword.ClientID %>").value = encryptTheValue(tbPassword, hbPubKey);
              document.getElementById("<%=txtFinancial.ClientID %>").value = encryptTheValue(tbFinancial, hbPubKey);

              return true;
          }
         </script>
</head>
<body style="background-color: #0155AB; width: 100%;">
    <center>
        <form id="form1" runat="server" scroll="no" autocomplete="off">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" EnableScriptGlobalization="true"
            runat="server" AsyncPostBackTimeout="20000" EnablePageMethods="true">
        </ajaxToolkit:ToolkitScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <div id="MainLogindiv" style="height: 630px; width: 990px; background-image: url(Images/LoginScreen.jpg);
                    background-position: center;">
                    <div id="SubLogindiv" style="position: relative; background-image: url(Images/sign-in-box.png);
                        background-repeat: no-repeat; width: 294px; height: 274px; top: 190px; left: 320px;">
                        <div id="divLogin" runat="server" style="top: 90px; padding-left: 20px; position: relative;">
                            <table style="height: 100%;">
                                <tr id="trUser" runat="server">
                                    <td>
                                        <asp:Label ID="lblUserName" CssClass="lblLogin" runat="server" Text="User Name"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtUserName" CssClass="txtLogin" TabIndex="2" AutoCompleteType="Disabled"  autocomplete="off"
                                            onfocus="disableautocompletion(this.id);"  runat="server" Style="text-transform: uppercase;
                                            color: #BABABA;" Width="130px" placeholder="Username" onkeyup="if(this.value=='' )this.style.color='#BABABA';else this.style.color='MAROON';"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <br />
                                    </td>
                                    <tr id="trPwd" runat="server">
                                        <td>
                                            <asp:Label ID="lblPassword" CssClass="lblLogin" runat="server" Text="Password"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtPassword" CssClass="txtLogin" TabIndex="3" TextMode="Password"
                                                AutoCompleteType="Disabled" autocomplete="off" onfocus="disableautocompletion(this.id);" 
                                                runat="server" Style="text-transform: uppercase; color: #BABABA;" Width="130px"
                                                placeholder="Password" onkeyup="if(this.value=='')this.style.color='#BABABA';else this.style.color='MAROON';"></asp:TextBox>
                                        </td>
                                    </tr>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <br />
                                    </td>
                                    <tr id="tr2" runat="server">
                                        <td style="width: 35%; height: 25px;" align="left">
                                            <asp:Label ID="lblFinancial" CssClass="lblLogin" runat="server" Text="Financial"></asp:Label>
                                        </td>
                                        <td>
                                            <!--value="HB" enabled='false'-->
                                            <asp:TextBox ID="txtFinancial" CssClass="txtLogin" TabIndex="4" AutoCompleteType="Disabled" autocomplete="off" Text="ESFB"
                                                onfocus="disableautocompletion(this.id);" MaxLength="30" runat="server" Style="text-transform: uppercase;
                                                color: #BABABA;" Width="130px" placeholder="FINANCIAL" onkeyup="if(this.value=='')this.style.color='#BABABA';else this.style.color='MAROON';"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlFinancial" Visible="false" runat="server" TabIndex="1" AutoPostBack="true"
                                                OnSelectedIndexChanged="ddlFinancial_SelectedIndexChanged" Width="145px" CssClass="ddlFinancial">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <br />
                                    </td>
                                </tr>
                                <tr id="trBtnLogin" runat="server">
                                    <td colspan="2" style="padding-left: 23px">
                                        <table width="100%">
                                            <tr>
                                                <td style="width: 45%; padding-left: 7px;">
                                                    <div style="width: 100%;">
                                                        <asp:LinkButton ID="linkForgetPwd" runat="server" Text="Forget-PWD" TabIndex="5"
                                                            CssClass="lnkForgetPwd" OnClientClick="return ShowModalPopFgtPwd();"></asp:LinkButton>
                                                    </div>
                                                </td>
                                                <td style="width: 15%; height: 25px;" align="right">
                                                    <asp:ImageButton ID="ImgbtnLogin" runat="server" TabIndex="4" ImageUrl="~/Images/login.png"
                                                        AlternateText="Login" OnClick="btnLogin_Click"  OnClientClick="return DoEncrypt()"  />
                                                </td>
                                                <td style="width: 45%; padding-left: 7px;">
                                                    <div style="width: 90%;">
                                                        <asp:LinkButton ID="lnkUnlockUser" runat="server" Text="Unlock-User" TabIndex="6"
                                                            CssClass="lnkForgetPwd" OnClientClick="return ShowModalPopUnLockUsr();"></asp:LinkButton>
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <div id="divChgPwd" runat="server" style="top: 90px; padding-left: 20px; position: relative;
                            display: none;">
                            <table style="height: 100%;">
                                <tr id="trlblOldPwd" runat="server" style="display: none">
                                    <td style="width: 60%; height: 25px;" align="left">
                                        <asp:Label ID="lbloldpwd" CssClass="lblLogin" Width="130px" runat="server" Text="Old Password"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trOldPwd" runat="server" style="display: none">
                                    <td style="padding-left: 20px;">
                                        <asp:TextBox ID="txtOldPwd" TextMode="Password" CssClass="txtLogin" TabIndex="1"
                                            AutoCompleteType="Disabled" autocomplete="off" onfocus="disableautocompletion(this.id);" MaxLength="30"
                                            runat="server" Style="text-transform: uppercase; color: #BABABA;" Width="180px"
                                            placeholder="Old Password" onkeyup="if(this.value=='')this.style.color='#BABABA';else this.style.color='MAROON';"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="trlblNewPwd" runat="server" style="display: none">
                                    <td style="width: 60%; height: 25px;" align="left">
                                        <asp:Label ID="lblNewPwd" CssClass="lblLogin" Width="130px" runat="server" Text="New Password"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trNewPwd" runat="server" style="display: none">
                                    <td style="padding-left: 20px;">
                                        <asp:TextBox ID="txtNewPwd" TextMode="Password" CssClass="txtLogin" TabIndex="2"
                                            AutoCompleteType="Disabled" autocomplete="off" onfocus="disableautocompletion(this.id);" MaxLength="30"
                                            runat="server" Style="text-transform: uppercase; color: #BABABA;" Width="180px"
                                            placeholder="New Password" onkeyup="if(this.value=='')this.style.color='#BABABA';else this.style.color='MAROON';"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="trlblConfirmPwd" runat="server" style="display: none">
                                    <td style="width: 60%; height: 25px;" align="left">
                                        <asp:Label ID="lblConfirmPwd" CssClass="lblLogin" runat="server" Text="Confirm Password"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trConfirmPwd" runat="server" style="display: none">
                                    <td style="padding-left: 20px;">
                                        <asp:TextBox ID="txtConfirmPwd" TextMode="Password" CssClass="txtLogin" TabIndex="2"
                                            AutoCompleteType="Disabled" autocomplete="off" onfocus="disableautocompletion(this.id);" MaxLength="30"
                                            runat="server" Style="text-transform: uppercase; color: #BABABA;" Width="180px"
                                            placeholder="Confirm Password" onkeyup="if(this.value=='')this.style.color='#BABABA';else this.style.color='MAROON';"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="hide" runat="server">
                                    <td style="width: 60%; height: 10px;" align="left">
                                    </td>
                                </tr>
                                <tr id="trBtnChgPwd" runat="server" style="display: none;">
                                    <td colspan="2">
                                        <div style="width: 100%" align="center">
                                            <asp:ImageButton ID="ImgbtnChgPwd" runat="server" TabIndex="4" ImageUrl="~/Images/change-pass.png"
                                                AlternateText="Change Password" OnClientClick="return PwdValidate();" OnClick="btnChgPwd_Click" />
                                            <asp:ImageButton ID="ImgbtnCancelChgPwd" runat="server" TabIndex="4" ImageUrl="~/Images/cancel.png"
                                                AlternateText="Cancel Password" OnClick="btnCancel_Click" />
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                    <%--  <div id="MainLoginImgdiv" style="position: relative; background-image: url(Images/HBLLogo.jpg);
                        background-repeat: no-repeat; width: 340px; height: 274px; top: 200px; left: 330px;">--%>
                    <%--    <div id="MainLoginImgdiv" style="position: relative; background-image: url(Images/CGS.jpg);
                        background-repeat: no-repeat; width: 340px; height: 274px; top: 200px; left: 430px;">
                    </div>--%>
                    <%--<div id="MainLoginImgdiv" style="position: relative; background-image: url(Images/karad_login_logo.png);
                        background-repeat: no-repeat; width: 340px; height: 274px; top: 200px; left: 380px;">
                    </div>
                    <div>
                        <%-- <asp:Label ID="LabelVersionDetail" CssClass="lblLogin" runat="server" Text="StarRECON Version 1.49 Himalayan Bank"></asp:Label>--%>
                      <%--  <asp:Label ID="LabelVersionDetail" CssClass="lblLogin" runat="server" Text="StarRECON 1.K10.43.a3.2.0"></asp:Label>
                    </div>--%>
                    <div style="position: relative; background-repeat: no-repeat; width: 340px; height: 274px;
                        top: 220px; left: 340px;">
                        <asp:Label ID="LabelVersionDetail" CssClass="lblLogin" runat="server" Text="Copyright © 2022 EQUITAS Small Finance Bank"></asp:Label>
                     <asp:Label ID="Label2" CssClass="lblLogin" runat="server" Text="StarRECON Version 14.0"></asp:Label>
                    </div>
                </div>
                <ajaxToolkit:ModalPopupExtender ID="ModalPopUpFgtPwd" runat="server" TargetControlID="linkForgetPwd"
                    PopupControlID="divMainForgetPwd" BackgroundCssClass="modalBackground" CancelControlID="imgbtnFgtCancel">
                </ajaxToolkit:ModalPopupExtender>
                <ajaxToolkit:ModalPopupExtender ID="ModalPopupUnlockUsr" runat="server" TargetControlID="lnkUnlockUser"
                    PopupControlID="divMainForgetPwd" BackgroundCssClass="modalBackground" CancelControlID="imgbtnFgtCancel">
                </ajaxToolkit:ModalPopupExtender>
                <ajaxToolkit:ModalPopupExtender ID="ModalPopupConfirmDial" runat="server" TargetControlID="hide"
                    PopupControlID="confirm_shadow_box_page" BackgroundCssClass="modalBackground">
                </ajaxToolkit:ModalPopupExtender>
                <div class="shadow_box_page" style="background-color: White; border: solid 1px WHITE;
                    position: relative;" id="divMainForgetPwd">
                    <table style="width: 100%; background-color: #0155AB; border-style: hidden;" id="tblInput"
                        runat="server">
                        <tbody>
                            <tr>
                                <td style="background-color: #E5E4E2; width: 153px;" align="center">
                                    <table>
                                        <tr>
                                            <td style="width: 97%" align="center">
                                                <asp:Label ID="lblFgtPwd" CssClass="lblLogin" Style="font-size: 15px; color: Maroon;"
                                                    runat="server" Text=""></asp:Label>
                                            </td>
                                            <td style="width: 3%" align="right">
                                                <asp:ImageButton ID="imgbtnFgtCancel" runat="server" TabIndex="5" ImageUrl="~/Images/Message_Error.png"
                                                    AlternateText="Cancel" OnClientClick="return LogCtlVisibleTrue();" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" width="100%">
                                    <table style="width: 100%; padding-top: 5px;" id="tblFgtPwd" runat="server">
                                        <tbody>
                                            <tr id="trFgtUserName" runat="server">
                                                <td style="width: 40%;" align="left">
                                                    <asp:Label ID="lblFgtUserName" CssClass="lblLogin" runat="server" Text="Enter User Name"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="trtxtFgtUserName" runat="server">
                                                <td style="padding-left: 15px;">
                                                    <asp:TextBox ID="txtFgtUserName" CssClass="txtLogin" TabIndex="1" AutoCompleteType="Disabled"  autocomplete="off"
                                                        onfocus="disableautocompletion(this.id);" MaxLength="30" runat="server" Style="text-transform: uppercase;
                                                        color: #BABABA;" Width="180px" placeholder="UserName" onkeyup="if(this.value=='')this.style.color='#BABABA';else this.style.color='MAROON';"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr id="trFgtPwd" runat="server">
                                                <td style="width: 40%;" align="left">
                                                    <asp:Label ID="Label1" CssClass="lblLogin" runat="server" Text="Enter Password"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="trtrFgtPwd" runat="server">
                                                <td style="padding-left: 15px;">
                                                    <asp:TextBox ID="txtFgtPwd" TextMode="Password" CssClass="txtLogin" TabIndex="2"
                                                        AutoCompleteType="Disabled"  autocomplete="off" onfocus="disableautocompletion(this.id);" MaxLength="30"
                                                        runat="server" Style="text-transform: uppercase; color: #BABABA;" Width="180px"
                                                        placeholder="Password" onkeyup="if(this.value=='')this.style.color='#BABABA';else this.style.color='MAROON';"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr id="trUserAns" runat="server" style="display: none;">
                                                <td style="width: 40%;" align="left">
                                                    <asp:Label ID="lblUserAns" CssClass="lblLogin" runat="server" Text="Enter Financial"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="trtxtUserAns" runat="server" style="display: none;">
                                                <td style="padding-left: 15px;">
                                                    <asp:TextBox ID="txtUserAns" CssClass="txtLogin" TabIndex="3" AutoCompleteType="Disabled"  autocomplete="off"
                                                        onfocus="disableautocompletion(this.id);" MaxLength="30" runat="server" Style="text-transform: uppercase;
                                                        color: #BABABA;" Width="180px" placeholder="FINANCIAL" onkeyup="if(this.value=='')this.style.color='#BABABA';else this.style.color='MAROON';"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr id="trUserQn" runat="server" visible="false" style="display: none;">
                                                <td style="width: 80%;" align="left">
                                                    <asp:Label ID="lblUserQn" CssClass="lblLogin" runat="server" Text="Select Question to find Password"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="trddlUserQn" runat="server" style="display: none;">
                                                <td style="padding-left: 15px;">
                                                    <asp:DropDownList ID="ddlUserQn" Visible="false" runat="server" TabIndex="2" CssClass="ddlFinancial"
                                                        onchange="return UserQnOnChange();">
                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 40%; height: 7px;" align="left">
                                                </td>
                                            </tr>
                                            <tr id="trFgtSubmit" runat="server" style="display: none;">
                                                <td colspan="2">
                                                    <div style="width: 100%; padding-left: 80px;">
                                                        <asp:ImageButton ID="imgbtnFgtSubmit" runat="server" TabIndex="3" ImageUrl="~/Images/submit.png"
                                                            AlternateText="Login" OnClick="btnFgtPwd_Click" OnClientClick="return ForgetPwdValidate();" />
                                                        <asp:ImageButton ID="imgbtnFgtClear" Visible="false" runat="server" TabIndex="4"
                                                            ImageUrl="~/Images/clear.png" AlternateText="Clear" OnClick="imgbtnFgtClear_Click" />
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr id="trPwdSearch" runat="server">
                                                <td colspan="2" style="height: 10px;" align="center">
                                                    <asp:ImageButton ID="imgbtnFgtSearch" runat="server" TabIndex="5" ImageUrl="~/Images/go-small.png"
                                                        AlternateText="Go" OnClientClick="return ForgetPwdUserValidate();" OnClick="btnUserSearch_Click" />
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
                <div class="shadow_box_page" style="background-color: White; border: solid 1px black;
                    position: relative; width: 27%;" id="confirm_shadow_box_page">
                    <table style="width: 100%; background-color: #EEEEEE; border-style: hidden;" id="Table1"
                        runat="server">
                        <tbody>
                            <tr>
                                <td align="left">
                                    <table style="padding-top: 5px; background-color: #EEEEEE; border: solid 1px black;"
                                        id="Table2" runat="server">
                                        <tbody>
                                            <tr style="padding-top: 5px;">
                                                <td>
                                                    <table style="background-color: #ee2d0b; border: solid 1px black;" id="Table3" runat="server">
                                                        <tr>
                                                            <td style="background-image: url(Images/Info.png); width: 26px; background-repeat: no-repeat;">
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblConfirmTitle" CssClass="lblLogin" Style="font-size: 12px; color: White;"
                                                                    runat="server" TabIndex="1" Text="Force Password Password Change for First Login User...!"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding-left: 10px;">
                                                    <asp:Label ID="lblConfirmMsg" CssClass="lblLogin" Style="font-size: 11px; color: black;"
                                                        runat="server" TabIndex="1" Text="Click Change Password to Change Password"></asp:Label>
                                                </td>
                                            </tr>
                                            <%--<tr>
                                                <td style="padding-left: 150px;">
                                                    <asp:Label ID="lblConfirmMsg1" CssClass="lblLogin" Style="font-size: 11px; color: black;"
                                                        runat="server" TabIndex="1" Text="or"></asp:Label>
                                                </td>
                                            </tr>
                                           <tr>
                                                <td style="padding-left: 10px;">
                                                    <asp:Label ID="lblConfirmMsg2" CssClass="lblLogin" Style="font-size: 11px; color: black;"
                                                        runat="server" TabIndex="1" Text="Click No to keep current password as permanent"></asp:Label>
                                                </td>
                                            </tr>--%>
                                            <tr>
                                                <td>
                                                    <div style="width: 100%; padding-left: 70px;">
                                                        <asp:ImageButton ID="ImgbtnConfYes" runat="server" TabIndex="2" ImageUrl="~/Images/change-pass.png"
                                                            AlternateText="Change" OnClick="imgbtnChgPwd_Click" />
                                                        <asp:ImageButton ID="ImgbtnConfNo" runat="server" TabIndex="3" ImageUrl="~/Images/cancel.png"
                                                            AlternateText="Cancel" OnClick="imgbtnPwdNo_Click" />
                                                    </div>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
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
        <asp:HiddenField ID="OldPwd" runat="server" />
        <asp:HiddenField ID="UserQn" runat="server" />
        <asp:HiddenField ID="UserLink" runat="server" />
        <asp:HiddenField ID="hfFinId" runat="server" />
        <asp:HiddenField ID="hfFinName" runat="server" />
        <asp:HiddenField ID="hPFinId" runat="server" />
        <asp:HiddenField ID="hdnPubKey" runat="server" />

        </form>
    </center>
</body>
</html>
