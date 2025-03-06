<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Error.aspx.cs"
    Inherits="StarRecon.Error" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>StarRECON</title>
    <script type="text/javascript" src="Scripts/jquery-3.4.6.min.js"></script>
    <link href="Style/Style.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        body
        {
            margin-left: 0px;
            margin-top: 0px;
            margin-right: 0px;
            margin-bottom: 0px;
        }
        .box_right_side
        {
            border: 1px solid white;
            border-radius: 4px;
            background-color: rgba(27,104,180,0.8);
            color: white;
            position: absolute;
            right: 45px;
            width: 400px;
            height: 300px;
            top: 150px;
            font-size: 14px;
            display: flex;
            align-items: center;
            justify-content: center;
        }
        .box_right_side h3
        {
            font-weight: bold;
            font-size: 18px;
        }
        
        .box_right_side p
        {
            font-weight: normal;
            font-size: 15px;
            width: 70%;
            line-height: 1.5;
        }
    </style>
    <script language="javascript" type="text/javascript">
        var isOdd = true;
        setInterval(function () {
            document.title = isOdd ? "StarRECON" : "Error Occurred!!!";
            isOdd = !isOdd;
        }, 1000);

        function getUniqueID() {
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
            if (window.name.indexOf("StarRECON_") > -1) {
                console.log('Prev Window name: ' + window.name);
                console.log('After Window name: ' + window.name);
                setCookie("SR_BTID", window.name);
            }
            else {
                console.log('Prev Window name: ' + window.name);
                window.name = "StarRECON_" + getUniqueID();
                console.log('After Window name: ' + window.name);
                setCookie("SR_BTID", window.name);
            }
            document.addEventListener("visibilitychange", function () {
                if (!document.hidden && document.visibilityState == 'visible') {
                    if (window.name.indexOf("StarRECON_") > -1) {
                        setCookie("SR_BTID", window.name);
                        console.log('Cookie set: ' + window.name);
                    }
                    else {
                        console.log('Cookie could not set: ' + window.name);
                    }
                }
            });
        });
    </script>
</head>
<body style="background-color: #0155AB; width: 100%; position: relative">
    <center>
        <form id="form1" runat="server">
        <div id="MainLogindiv" style="height: 630px; width: 990px; background-image: url(Images/LoginScreen.jpg);
            background-position: center;">
            <div class="box_right_side">
                <div class="">
                    <h3>
                        Error Occurred !!!</h3>
                    <p>
                        The unknown error occurred while processing your request. Please try again later.</p>
                </div>
            </div>
            <div style="position: absolute; background-repeat: no-repeat; width: 100%; left: 0;
                right: 0; bottom: 70px;">
                <asp:Label ID="LabelVersionDetail" CssClass="lblLogin" runat="server" Text="Copyright © 2022 EQUITAS Small Finance Bank"></asp:Label>
            </div>
        </div>
        </form>
    </center>
</body>
</html>
