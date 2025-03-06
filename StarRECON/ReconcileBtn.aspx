<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReconcileBtn.aspx.cs" Inherits="StarRecon.ReconcileBtn" EnableSessionState="ReadOnly" Async="true" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="Style/Style.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" language="javascript">

        function pageLoad(sender, args) {
            //Register the form and upload elements
            window.parent.register(
                $get('<%= this.Reconform.ClientID %>'));
        }
    </script>
</head>
<body>
    <form id="Reconform" runat="server">
    <asp:ScriptManager ID="scriptManager" runat="server" />
    </form>
</body>
</html>
