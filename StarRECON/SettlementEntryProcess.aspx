<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" 
    CodeBehind="SettlementEntryProcess.aspx.cs" Inherits="StarRecon.SettlementEntryProcess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">
    function OpenPopup() {
        window.open("GridPopulate.aspx", "List", "scrollbars=yes,resizable=no,width=700,height=500");
        return false;
    }
</script>

    <div style="left: 5px; overflow: auto; position: relative;" id="divMain">
        <table style="height: 100%; width: 100%;">
            <tr>
                <td style="width: 100%;" align="left">
                    <div style="width: 100%; height: 100%;">
                        <ajaxToolkit:TabContainer ID="ajaxTabContainer" runat="server" CssClass="fancy fancy-blue">
                            <ajaxToolkit:TabPanel ID="AjaxDBConnection" runat="server">
                                <HeaderTemplate>
                                    Settlement Manual Process
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <asp:Panel ID="PnlDBConnection" Height="450px" Width="900px" runat="server">
                                        <table align="center" style="width: 100%; height: 100%;" border="0">
                                            <tr>
                                                <td align="left" valign="top">
                                                    <fieldset id="fldHead" runat="server">
                                                        <legend><span style="font-size: 11px; font-weight: bolder; color: #993333; font-family: Verdana">
                                                            <asp:Label ID="lblHead" runat="server" Text="Daily Settlement Statement For " CssClass="lbl"></asp:Label></span></legend>
                                                        <asp:Label ID="lblTotalFinalAmount" runat="server" Text="Final Amount" ForeColor="DarkBlue"
                                                            CssClass="lbl" Font-Size="12px" Font-Bold="True"></asp:Label>
                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTotalFinalAmount" runat="server"
                                                            CssClass="txtr" Font-Size="XX-Small" Text="0.00" OnTextChanged="txtTotalFinalAmount_TextChanged"></asp:TextBox>
                                                        <asp:Button ID="btnOK" OnClick="btnOK_Click" runat="Server" Text="OK" CssClass="bluebtn"
                                                            BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                    </fieldset>
                                                </td>
                                            </tr>
                                            <tr valign="top" style="">
                                                <td align="left" width="55%" valign="top" id="tdTxnDetails" runat="server">
                                                    <%--------------Transactions Details------------%>
                                                    <fieldset id="fldTransactionDetails" runat="server">
                                                        <legend><span style="font-size: 11px; font-weight: bolder; color: #993333; font-family: Verdana">
                                                            <asp:Label ID="lblTile" runat="server" Text="Daily Settlement Statement For " CssClass="lbl"></asp:Label></span></legend>
                                                        <fieldset>
                                                            <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana; font-weight: bolder">
                                                                <asp:Label ID="lblDescription" runat="server" Text="Description----------------------------Count----Debit------Credit"
                                                                    CssClass="lbl"></asp:Label></span></legend>
                                                            <table cellpadding="0px" cellspacing="0px" style="border-style: solid; border-width: 1px;
                                                                border-color: Silver">
                                                                <%--Acquirer BI Approved Fee--%>
                                                                <tr align="left">
                                                                    <td>
                                                                        <asp:Label ID="lblABAF" runat="server" Text="Acquirer BI Approved Fee" CssClass="lbl"
                                                                            Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTAcqBIAF" runat="server" CssClass="txtCnt"
                                                                            Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            OnTextChanged="txtTAcqBIAF_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDAcqBIAF" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDAcqBIAF_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCAcqBIAF" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtCAcqBIAF_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Acquirer BI Approved Fee - Service Tax--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblABAFST" runat="server" Text="Acquirer BI Approved Fee - Service Tax"
                                                                            CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTAcqBIAFS" runat="server" CssClass="txtCnt"
                                                                            Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            OnTextChanged="txtTAcqBIAFS_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDAcqBIAFS" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDAcqBIAFS_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCAcqBIAFS" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtCAcqBIAFS_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Acquirer BI Declined--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblABD" runat="server" Text="Acquirer BI Declined" CssClass="lbl"
                                                                            Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTAcqBIDeclined" runat="server" CssClass="txtCnt"
                                                                            Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            OnTextChanged="txtTAcqBIDeclined_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDAcqBIDeclined" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDAcqBIDeclined_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCAcqBIDeclined" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtCAcqBIDeclined_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Acquirer WDL Approved Fee--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblAWAF" runat="server" Text="Acquirer WDL Approved Fee" CssClass="lbl"
                                                                            Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTAcqWDLAF" runat="server" CssClass="txtCnt"
                                                                            Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            OnTextChanged="txtTAcqWDLAF_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDAcqWDLAF" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDAcqWDLAF_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCAcqWDLAF" runat="server" OnTextChanged="txtCAcqWDLAF_TextChanged"
                                                                            CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Acquirer WDL Approved Fee - Service Tax--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblAWAFST" runat="server" Text="Acquirer WDL Approved Fee - Service Tax"
                                                                            CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTAcqWDLAFS" runat="server" CssClass="txtCnt"
                                                                            Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            OnTextChanged="txtTAcqWDLAFS_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDAcqWDLAFS" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDAcqWDLAFS_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCAcqWDLAFS" runat="server" OnTextChanged="txtCAcqWDLAFS_TextChanged"
                                                                            CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Acquirer WDL Declined--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblAWD" runat="server" Text="Acquirer WDL Declined" CssClass="lbl"
                                                                            Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTAcqWDLDeclined" runat="server" CssClass="txtCnt"
                                                                            Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            OnTextChanged="txtTAcqWDLDeclined_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDAcqWDLDeclined" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDAcqWDLDeclined_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCAcqWDLDeclined" runat="server" OnTextChanged="txtCAcqWDLDeclined_TextChanged"
                                                                            CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Acquirer WDL Transaction Amount--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblAWTA" runat="server" Text="Acquirer WDL Transaction Amount" CssClass="lbl"
                                                                            Font-Size="XX-Small" Font-Bold="true"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTAcqWDLAmt" runat="server" CssClass="txtCnt"
                                                                            Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            Font-Bold="true" OnTextChanged="txtTAcqWDLAmt_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDAcqWDLAmt" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            Font-Bold="true" OnTextChanged="txtDAcqWDLAmt_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCAcqWDLAmt" runat="server" OnTextChanged="txtCAcqWDLAmt_TextChanged"
                                                                            CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true" Font-Bold="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Issuer BI Approved Fee--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblIBAF" runat="server" Text="Issuer BI Approved Fee" CssClass="lbl"
                                                                            Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTIssBIAF" runat="server" CssClass="txtCnt"
                                                                            Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            OnTextChanged="txtTIssBIAF_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDIssBIAF" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDIssBIAF_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCIssBIAF" runat="server" OnTextChanged="txtCIssBIAF_TextChanged"
                                                                            CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Issuer BI Approved Fee - Service Tax--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblIBAFST" runat="server" Text="Issuer BI Approved Fee - Service Tax"
                                                                            CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTIssBIAFS" runat="server" CssClass="txtCnt"
                                                                            Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            OnTextChanged="txtTIssBIAFS_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDIssBIAFS" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDIssBIAFS_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCIssBIAFS" runat="server" OnTextChanged="txtCIssBIAFS_TextChanged"
                                                                            CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Issuer BI Approved Switching Fee--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblIBASF" runat="server" Text="Issuer BI Approved Switching Fee" CssClass="lbl"
                                                                            Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTIssBIASF" runat="server" CssClass="txtCnt"
                                                                            Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            OnTextChanged="txtTIssBIASF_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDIssBIASF" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDIssBIASF_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCIssBIASF" runat="server" OnTextChanged="txtCIssBIASF_TextChanged"
                                                                            CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Issuer BI Approved Switching Fee - Service Tax--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblIBASFST" runat="server" Text="Issuer BI Approved Switching Fee - Service Tax"
                                                                            CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTIssBIASFS" runat="server" CssClass="txtCnt"
                                                                            Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            OnTextChanged="txtTIssBIASFS_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDIssBIASFS" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDIssBIASFS_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCIssBIASFS" runat="server" OnTextChanged="txtCIssBIASFS_TextChanged"
                                                                            CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Issuer BI Declined--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblIBD" runat="server" Text="Issuer BI Declined" CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTIssBIDeclined" runat="server" CssClass="txtCnt"
                                                                            Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            OnTextChanged="txtTIssBIDeclined_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDIssBIDeclined" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDIssBIDeclined_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCIssBIDeclined" runat="server" OnTextChanged="txtCIssBIDeclined_TextChanged"
                                                                            CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Issuer BI Declined Switching Fee--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblIBDSF" runat="server" Text="Issuer BI Declined Switching Fee" CssClass="lbl"
                                                                            Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTIssBIDeclinedSF" runat="server"
                                                                            CssClass="txtCnt" Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            OnTextChanged="txtTIssBIDeclinedSF_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDIssBIDeclinedSF" runat="server"
                                                                            CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true" OnTextChanged="txtDIssBIDeclinedSF_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCIssBIDeclinedSF" runat="server"
                                                                            OnTextChanged="txtCIssBIDeclinedSF_TextChanged" CssClass="txtDC" Font-Size="XX-Small"
                                                                            Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Issuer WDL Approved Fee--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblIWAF" runat="server" Text="Issuer WDL Approved Fee" CssClass="lbl"
                                                                            Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTIssWDLAF" runat="server" CssClass="txtCnt"
                                                                            Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            OnTextChanged="txtTIssWDLAF_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDIssWDLAF" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDIssWDLAF_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCIssWDLAF" runat="server" OnTextChanged="txtCIssWDLAF_TextChanged"
                                                                            CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Issuer WDL Approved Fee - Service Tax--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblIWAFST" runat="server" Text="Issuer WDL Approved Fee - Service Tax"
                                                                            CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTIssWDLAFS" runat="server" CssClass="txtCnt"
                                                                            Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            OnTextChanged="txtTIssWDLAFS_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDIssWDLAFS" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDIssWDLAFS_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCIssWDLAFS" runat="server" OnTextChanged="txtCIssWDLAFS_TextChanged"
                                                                            CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Issuer WDL Approved Switching Fee--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblIWASF" runat="server" Text="Issuer WDL Approved Switching Fee"
                                                                            CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTIssWDLAFSF" runat="server" CssClass="txtCnt"
                                                                            Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            OnTextChanged="txtTIssWDLAFSF_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDIssWDLAFSF" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDIssWDLAFSF_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCIssWDLAFSF" runat="server" OnTextChanged="txtCIssWDLAFSF_TextChanged"
                                                                            CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Issuer WDL Approved Switching Fee - Service Tax--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblIWASFST" runat="server" Text="Issuer WDL Approved Switching Fee - Service Tax"
                                                                            CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTIssWDLAFSFT" runat="server" CssClass="txtCnt"
                                                                            Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            OnTextChanged="txtTIssWDLAFSFT_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDIssWDLAFSFT" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDIssWDLAFSFT_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCIssWDLAFSFT" runat="server" OnTextChanged="txtCIssWDLAFSFT_TextChanged"
                                                                            CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Issuer WDL Declined--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblIWD" runat="server" Text="Issuer WDL Declined" CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTIssWDLDeclined" runat="server" CssClass="txtCnt"
                                                                            Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            OnTextChanged="txtTIssWDLDeclined_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDIssWDLDeclined" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDIssWDLDeclined_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCIssWDLDeclined" runat="server" OnTextChanged="txtCIssWDLDeclined_TextChanged"
                                                                            CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Issuer WDL Declined Switching Fee--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblIWDSF" runat="server" Text="Issuer WDL Declined Switching Fee"
                                                                            CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTIssWDLDeclinedSF" runat="server"
                                                                            CssClass="txtCnt" Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            OnTextChanged="txtTIssWDLDeclinedSF_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDIssWDLDeclinedSF" runat="server"
                                                                            CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true" OnTextChanged="txtDIssWDLDeclinedSF_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCIssWDLDeclinedSF" runat="server"
                                                                            OnTextChanged="txtCIssWDLDeclinedSF_TextChanged" CssClass="txtDC" Font-Size="XX-Small"
                                                                            Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Issuer WDL Transaction Amount--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblIWTA" runat="server" Text="Issuer WDL Transaction Amount" CssClass="lbl"
                                                                            Font-Size="XX-Small" Font-Bold="true"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtTIssWDLAmt" runat="server" CssClass="txtCnt"
                                                                            Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                            Font-Bold="true" OnTextChanged="txtTIssWDLAmt_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDIssWDLAmt" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            Font-Bold="true" OnTextChanged="txtDIssWDLAmt_TextChanged" Height="18px"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCIssWDLAmt" runat="server" OnTextChanged="txtCIssWDLAmt_TextChanged"
                                                                            CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true" Font-Bold="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Settlement Charges--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblSC" runat="server" Text="Settlement Charges" CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDSettlechrg" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDSettlechrg_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCSettlechrg" runat="server" OnTextChanged="txtCSettlechrg_TextChanged"
                                                                            CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Issuer/Acquirer Sub Totals--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblIAST" runat="server" Text="Issuer/Acquirer Sub Totals" CssClass="lbl"
                                                                            Font-Size="XX-Small" Font-Bold="true"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtSumDAmt" Visible="false" runat="server"
                                                                            CssClass="txtr" Font-Size="XX-Small" Width="45px" Text="0.00" MaxLength="16"
                                                                            Font-Bold="true" ReadOnly="True" OnTextChanged="txtSumDAmt_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDSubTotal" runat="server" CssClass="txtr"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            Font-Bold="true" ReadOnly="True" OnTextChanged="txtDSubTotal_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCSubTotal" runat="server" CssClass="txtr"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            Font-Bold="true" ReadOnly="True" OnTextChanged="txtCSubTotal_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Settlement Amount--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblSA" runat="server" Text="Settlement Amount" CssClass="lbl" Font-Size="XX-Small"
                                                                            Font-Bold="true"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtSumCAmt" Visible="false" runat="server"
                                                                            CssClass="txtr" Font-Size="XX-Small" Width="45px" Text="0.00" MaxLength="16"
                                                                            Font-Bold="true" ReadOnly="True" OnTextChanged="txtSumCAmt_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDSettleAmount" runat="server" CssClass="txtr"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            Font-Bold="true" ReadOnly="True" OnTextChanged="txtDSettleAmount_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCSettleAmount" runat="server" CssClass="txtr"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            Font-Bold="true" ReadOnly="True" OnTextChanged="txtCSettleAmount_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Net Adjusted Amount--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblNAA" runat="server" Text="Net Adjusted Amount" CssClass="lbl" Font-Size="XX-Small"
                                                                            Font-Bold="true"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDAdjAmount" runat="server" CssClass="txtr"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            Font-Bold="true" ReadOnly="True" OnTextChanged="txtDAdjAmount_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCAdjAmount" runat="server" CssClass="txtr"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            Font-Bold="true" ReadOnly="True" OnTextChanged="txtCAdjAmount_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Net Adjusted Fee with Tax--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblNAFWT" runat="server" Text="Net Adjusted Fee with Tax" CssClass="lbl"
                                                                            Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDNAFWT" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDNAFWT_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCNAFWT" runat="server" OnTextChanged="txtCNAFWT_TextChanged"
                                                                            CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Net Debit Adjustment Switching Fee with Tax--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblNDASFWT" runat="server" Text="Net Debit Adjustment Switching Fee with Tax"
                                                                            CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDNetAdjFeeTax" runat="server" CssClass="txtDC"
                                                                            Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                            OnTextChanged="txtDNetAdjFeeTax_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCNetAdjFeeTax" runat="server" OnTextChanged="txtCNetAdjFeeTax_TextChanged"
                                                                            CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <%--Final Settlement Amount--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblFSA" runat="server" Text="Final Settlement Amount" CssClass="lbl"
                                                                            Font-Size="XX-Small" Font-Bold="true" ForeColor="Green"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtDfinalSettleAmount" runat="server"
                                                                            CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true" Font-Bold="true" ForeColor="Green" ReadOnly="True" OnTextChanged="txtDfinalSettleAmount_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCfinalSettleAmount" runat="server"
                                                                            CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                            AutoPostBack="true" Font-Bold="true" ForeColor="Green" ReadOnly="True" OnTextChanged="txtCfinalSettleAmount_TextChanged"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </fieldset>
                                                    </fieldset>
                                                    <%---------------Reconcilation Status-----------%>
                                                    <fieldset style="background-position: #DFDFDF; background: #DFDFDF;" visible="false">
                                                        <legend><span style="font-size: 11px; font-weight: bolder; color: #993333; font-family: Verdana">
                                                            <asp:Label ID="Label21" runat="server" CssClass="lbl" Text="Recon Statement" ForeColor="#0000CC"></asp:Label>
                                                        </span></legend>
                                                        <table cellpadding="0px" cellspacing="0px" style="background-color: #DFDFDF">
                                                            <%--Reconciliation Acquirer WDL Transaction Amount--%>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblAcqTotalAmount" runat="server" Text="Acquirer WDL Transaction Amount"
                                                                        CssClass="lbl" Font-Size="XX-Small" Font-Bold="true"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRAcqCount" runat="server" CssClass="txtr"
                                                                        Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                        Font-Bold="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRAcqDAmt" runat="server" CssClass="txtr"
                                                                        Font-Size="XX-Small" Width="100px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                        Font-Bold="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRAcqCAmt" runat="server" CssClass="txtr"
                                                                        Font-Size="XX-Small" Width="100px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                        Font-Bold="true"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <%--Reconciliation Issuer WDL Transaction Amount--%>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblIssuerTotalAmount" runat="server" Text="Issuer WDL Transaction Amount"
                                                                        CssClass="lbl" Font-Size="XX-Small" Font-Bold="true"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRIssCount" runat="server" CssClass="txtr"
                                                                        Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                        Font-Bold="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRIssDAmt" runat="server" CssClass="txtr"
                                                                        Font-Size="XX-Small" Width="100px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                        Font-Bold="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRIssCAmt" runat="server" CssClass="txtr"
                                                                        Font-Size="XX-Small" Width="100px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                        Font-Bold="true"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <%--Final Settlement Amount--%>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblRTFSA" runat="server" Text="Final Settlement Amount" CssClass="lbl"
                                                                        Font-Size="XX-Small" Font-Bold="True" ForeColor="#E27854"></asp:Label>
                                                                </td>
                                                                <td>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRFinalDAmt" runat="server" CssClass="txtr"
                                                                        Font-Size="XX-Small" Width="100px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                        Font-Bold="true" ForeColor="#E27854" ReadOnly="True"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <%--#0099FF--%>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRFinalCAmt" runat="server" CssClass="txtr"
                                                                        Font-Size="XX-Small" Width="100px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                        Font-Bold="true" ForeColor="#E27854" ReadOnly="True"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <%--Final Settlement Status--%>
                                                            <tr align="right">
                                                                <td colspan="4">
                                                                    <asp:Label ID="lblFSettleDispAmount" runat="server" Text="Final Settlement Amount"
                                                                        CssClass="lbl" Font-Size="11px" Font-Bold="True" ForeColor="Teal"></asp:Label>
                                                                </td>
                                                                <%--#990099--%>
                                                            </tr>
                                                        </table>
                                                        <%--Reconcilation Status Details--%>
                                                        <fieldset style="background-color: #DFDFDF">
                                                            <legend><span style="font-size: 11px; font-weight: bolder; color: #993333; font-family: Verdana">
                                                                <asp:Label ID="Label22" runat="server" CssClass="lbl" Text="Status" ForeColor="#0000CC"></asp:Label>
                                                            </span></legend>
                                                            <table cellpadding="0px" cellspacing="0px" style="background-color: #DFDFDF">
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="Label26" runat="server" Text="Comparision Result :" CssClass="lbl"
                                                                            Font-Size="11px" Font-Bold="True" ForeColor="Black"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:Label ID="lblstatus" runat="server" Text="Status" CssClass="lbl" Font-Size="11px"
                                                                            Font-Bold="True" ForeColor="#D70000"></asp:Label>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </fieldset>
                                                    </fieldset>
                                                    <%------------Reconciliation DISPUTE DETAILS------------%>
                                                    <fieldset style="background-color: #DFDFDF">
                                                        <legend><span style="font-size: 11px; font-weight: bolder; color: #993333; font-family: Verdana">
                                                            <asp:Label ID="Label23" runat="server" Text="Dispute Adjustments" CssClass="lbl"
                                                                ForeColor="#0000CC"></asp:Label></span></legend>
                                                        <table cellpadding="0px" cellspacing="0px">
                                                            <%--Chargeback On-Us--%>
                                                            <tr align="left">
                                                                <td>
                                                                    <asp:LinkButton ID="lnkCHBKONUS" OnClick="lnkCHBKONUS_Click" runat="server" Text="Chargeback On-Us"
                                                                        CssClass="lnk" Font-Bold="true" ForeColor="Black" Font-Size="XX-Small"></asp:LinkButton>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtChrgBckOnUs" ReadOnly="true" runat="server"
                                                                        CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="45px" Text="0" MaxLength="10"
                                                                        AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRDChrgbckOnUsAmount" ReadOnly="true"
                                                                        runat="server" CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="75px"
                                                                        Text="0.00" MaxLength="16" AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRCChrgbckOnUsAmount" ReadOnly="true"
                                                                        runat="server" CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="75px"
                                                                        Text="0.00" MaxLength="16" AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <%--Chargeback Off-Us--%>
                                                            <tr align="left">
                                                                <td>
                                                                    <asp:LinkButton ID="lnkCHBKOFFUS" OnClick="lnkCHBKOFFUS_Click" runat="server" ReadOnly="true"
                                                                        Text="Chargeback Off-Us" CssClass="lnk" Font-Bold="true" ForeColor="Black" Font-Size="XX-Small"></asp:LinkButton>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtChrgBckOffUs" runat="server" ReadOnly="true"
                                                                        CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="45px" Text="0" MaxLength="10"
                                                                        AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRDChrgbckOffUsAmount" runat="server"
                                                                        ReadOnly="true" CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="75px"
                                                                        Text="0.00" MaxLength="16" AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRCChrgbckOffUsAmount" runat="server"
                                                                        ReadOnly="true" CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="75px"
                                                                        Text="0.00" MaxLength="16" AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <%--Debit Adjustment On-Us--%>
                                                            <tr align="left">
                                                                <td>
                                                                    <asp:LinkButton ID="lnkDONUS" OnClick="lnkDONUS_Click" runat="server" Text="Debit Adjustment On-Us"
                                                                        CssClass="lnk" Font-Bold="true" ForeColor="Black" Font-Size="XX-Small"></asp:LinkButton>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtDebitAdjOnUs" runat="server" ReadOnly="true"
                                                                        CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="45px" Text="0" MaxLength="10"
                                                                        AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRDDebitAdjOnUsAmount" runat="server"
                                                                        ReadOnly="true" CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="75px"
                                                                        Text="0.00" MaxLength="16" AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRCDebitAdjOnUsAmount" runat="server"
                                                                        ReadOnly="true" CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="75px"
                                                                        Text="0.00" MaxLength="16" AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <%--Debit Adjustment Off-Us--%>
                                                            <tr align="left">
                                                                <td>
                                                                    <asp:LinkButton ID="lnkDOFFUS" OnClick="lnkDOFFUS_Click" runat="server" Text="Debit Adjustment Off-Us"
                                                                        CssClass="lnk" Font-Bold="true" ForeColor="Black" Font-Size="XX-Small"></asp:LinkButton>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtDebitAdjOffUs" runat="server" ReadOnly="true"
                                                                        CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="45px" Text="0" MaxLength="10"
                                                                        AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRDDebitAdjOffUsAmount" runat="server"
                                                                        ReadOnly="true" CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="75px"
                                                                        Text="0.00" MaxLength="16" AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRCDebitAdjOffUsAmount" runat="server"
                                                                        ReadOnly="true" CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="75px"
                                                                        Text="0.00" MaxLength="16" AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <%--Credit Adjustment On-Us--%>
                                                            <tr align="left">
                                                                <td>
                                                                    <asp:LinkButton ID="lnkCONUS" OnClick="lnkCONUS_Click" runat="server" Text="Credit Adjustment On-Us"
                                                                        CssClass="lnk" Font-Bold="true" ForeColor="Black" Font-Size="XX-Small"></asp:LinkButton>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtCreditAdjOnUs" runat="server" ReadOnly="true"
                                                                        CssClass="txtr" Font-Size="XX-Small" Width="45px" Font-Bold="true" Text="0" MaxLength="10"
                                                                        AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRDCreditAdjOnUsAmount" runat="server"
                                                                        ReadOnly="true" CssClass="txtr" Font-Size="XX-Small" Width="75px" Font-Bold="true"
                                                                        Text="0.00" MaxLength="16" AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRCCreditAdjOnUsAmount" runat="server"
                                                                        ReadOnly="true" CssClass="txtr" Font-Size="XX-Small" Width="75px" Font-Bold="true"
                                                                        Text="0.00" MaxLength="16" AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <%--Credit Adjustment Off-Us--%>
                                                            <tr align="left">
                                                                <td>
                                                                    <asp:LinkButton ID="lnkCOFFUS" OnClick="lnkCOFFUS_Click" runat="server" Text="Credit Adjustment Off-Us"
                                                                        CssClass="lnk" Font-Bold="true" ForeColor="Black" Font-Size="XX-Small"></asp:LinkButton>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtCreditAdjOffUs" runat="server" ReadOnly="true"
                                                                        CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="45px" Text="0" MaxLength="10"
                                                                        AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRDCreditAdjOffUsAmount" ReadOnly="true"
                                                                        runat="server" CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="75px"
                                                                        Text="0.00" MaxLength="16" AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRCCreditAdjOffUsAmount" ReadOnly="true"
                                                                        runat="server" CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="75px"
                                                                        Text="0.00" MaxLength="16" AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <%--Representment On-Us--%>
                                                            <tr align="left">
                                                                <td>
                                                                    <asp:LinkButton ID="lnkRONUS" OnClick="lnkRONUS_Click" runat="server" Text="Representment On-Us"
                                                                        CssClass="lnk" Font-Bold="true" ForeColor="Black" Font-Size="XX-Small"></asp:LinkButton>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtReprstAdjOnUs" runat="server" ReadOnly="true"
                                                                        CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="45px" Text="0" MaxLength="10"
                                                                        AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRDReprstOnUsAmount" runat="server"
                                                                        ReadOnly="true" CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="75px"
                                                                        Text="0.00" MaxLength="16" AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRCReprstOnUsAmount" runat="server"
                                                                        ReadOnly="true" CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="75px"
                                                                        Text="0.00" MaxLength="16" AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <%--Representment Off-Us--%>
                                                            <tr align="left">
                                                                <td>
                                                                    <asp:LinkButton ID="lnkROFFUS" OnClick="lnkROFFUS_Click" runat="server" Text="Representment Off-Us"
                                                                        CssClass="lnk" Font-Bold="true" ForeColor="Black" Font-Size="XX-Small"></asp:LinkButton>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtReprstAdjOffUs" runat="server" ReadOnly="true"
                                                                        CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="45px" Text="0" MaxLength="10"
                                                                        AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRDReprstOffUsAmount" runat="server"
                                                                        ReadOnly="true" CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="75px"
                                                                        Text="0.00" MaxLength="16" AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtRCReprstOffUsAmount" runat="server"
                                                                        ReadOnly="true" CssClass="txtr" Font-Size="XX-Small" Font-Bold="true" Width="75px"
                                                                        Text="0.00" MaxLength="16" AutoPostBack="true"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </fieldset>
                                                </td>
                                                <td style="top: 0px; left: 0px" align="left" valign="top" id="tdVISA" runat="server">
                                                    <%------------FOR VISA------------%>
                                                    <fieldset id="fldVISA" runat="server">
                                                        <legend><span style="font-size: 11px; font-weight: bolder; color: #993333; font-family: Verdana">
                                                            <asp:Label ID="lblVisa" runat="server" Text="VISA" CssClass="lbl"></asp:Label></span></legend>
                                                        <asp:RadioButtonList ID="rblTransactionType" runat="server" RepeatDirection="Horizontal"
                                                            Font-Bold="True" ForeColor="Black" OnSelectedIndexChanged="rblTransactionType_SelectedIndexChanged">
                                                            <asp:ListItem Text="India Area Net Service"></asp:ListItem>
                                                            <asp:ListItem Text="International Settlement Service"></asp:ListItem>
                                                        </asp:RadioButtonList>
                                                        <fieldset id="fldVISASettle" runat="server">
                                                            <legend><span style="font-size: 11px; font-weight: bolder; color: #993333; font-family: Verdana">
                                                                <asp:Label ID="Label1" runat="server" Text="VISA - Settlement Type" CssClass="lbl"></asp:Label></span></legend>
                                                            <%--VISA - Interchange Value--%>
                                                            <fieldset>
                                                                <legend><span style="font-size: 11px; font-weight: bolder; color: Black; font-family: Verdana">
                                                                    <asp:Label ID="Label2" runat="server" Text="Interchange Value" CssClass="lbl"></asp:Label></span></legend>
                                                                <table style="top: 0px; left: 0px; width: 274px;" cellpadding="0px" cellspacing="0px">
                                                                    <%--Description--%>
                                                                    <tr align="center">
                                                                        <td>
                                                                            <asp:Label ID="Label6" runat="server" Text="Description" CssClass="lbl" Font-Size="XX-Small"
                                                                                Font-Bold="true" ForeColor="#2F90AF" FONT-FAMILY="Verdana"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label7" runat="server" Text="Count" CssClass="lbl" Font-Size="XX-Small"
                                                                                Font-Bold="true" ForeColor="#2F90AF" FONT-FAMILY="Verdana"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label8" runat="server" Text="Debit" CssClass="lbl" Font-Size="XX-Small"
                                                                                Font-Bold="true" ForeColor="#2F90AF" FONT-FAMILY="Verdana"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label9" runat="server" Text="Credit" CssClass="lbl" Font-Size="XX-Small"
                                                                                Font-Bold="true" ForeColor="#2F90AF" FONT-FAMILY="Verdana"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <%--Total Acquirer--%>
                                                                    <tr align="left">
                                                                        <td>
                                                                            <asp:Label ID="lblInterAcq" runat="server" Text="Total Acquirer" CssClass="lbl" Width="78px"
                                                                                Font-Size="XX-Small"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaCntInterAcquirer" runat="server"
                                                                                CssClass="txtCnt" Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                                OnTextChanged="txtVisaCntInterAcquirer_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaDInterAcquirer" runat="server"
                                                                                CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                                AutoPostBack="true" OnTextChanged="txtVisaDInterAcquirer_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaCInterAcquirer" runat="server"
                                                                                CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                                AutoPostBack="true" OnTextChanged="txtVisaCInterAcquirer_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <%--Total Issuer--%>
                                                                    <tr align="left">
                                                                        <td>
                                                                            <asp:Label ID="lblInterIss" runat="server" Text="Total Issuer" CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaCntInterIssuer" runat="server"
                                                                                CssClass="txtCnt" Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                                OnTextChanged="txtVisaCntInterIssuer_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaDInterIssuer" runat="server"
                                                                                CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                                AutoPostBack="true" OnTextChanged="txtVisaDInterIssuer_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaCInterIssuer" runat="server"
                                                                                CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                                AutoPostBack="true" OnTextChanged="txtVisaCInterIssuer_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <%--Total Other--%>
                                                                    <tr align="left">
                                                                        <td>
                                                                            <asp:Label ID="lblInterOther" runat="server" Text="Total Other" CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaCntInterOther" runat="server"
                                                                                CssClass="txtCnt" Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                                OnTextChanged="txtVisaCntInterOther_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaDInterOther" runat="server" CssClass="txtDC"
                                                                                Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                                OnTextChanged="txtVisaDInterOther_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaCInterOther" runat="server" CssClass="txtDC"
                                                                                Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                                OnTextChanged="txtVisaCInterOther_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <%--Total--%>
                                                                    <tr align="left">
                                                                        <td>
                                                                            <asp:Label ID="lblInterTotal" runat="server" Text="Total" CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaCntInterTotal" runat="server"
                                                                                CssClass="txtCnt" Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                                OnTextChanged="txtVisaCntInterTotal_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtTotDInterAmt" runat="server" CssClass="txtDC"
                                                                                Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                                OnTextChanged="txtTotDInterAmt_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtTotCInterAmt" runat="server" CssClass="txtDC"
                                                                                Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                                OnTextChanged="txtTotCInterAmt_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </fieldset>
                                                            <%--VISA - Reimbursment Fees--%>
                                                            <fieldset>
                                                                <legend><span style="font-size: 11px; font-weight: bolder; color: Black; font-family: Verdana">
                                                                    <asp:Label ID="Label3" runat="server" Text="Reimbursment Fees" CssClass="lbl"></asp:Label></span></legend>
                                                                <table style="top: 0px; left: 0px; width: 251px;" cellpadding="0px" cellspacing="0px">
                                                                    <%--Description--%>
                                                                    <tr align="center">
                                                                        <td>
                                                                            <asp:Label ID="Label5" runat="server" Text="Description" CssClass="lbl" Font-Size="XX-Small"
                                                                                Font-Bold="true" ForeColor="#2F90AF" FONT-FAMILY="Verdana"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label11" runat="server" Text="Debit" CssClass="lbl" Font-Size="XX-Small"
                                                                                Font-Bold="true" ForeColor="#2F90AF" FONT-FAMILY="Verdana"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label12" runat="server" Text="Credit" CssClass="lbl" Font-Size="XX-Small"
                                                                                Font-Bold="true" ForeColor="#2F90AF" FONT-FAMILY="Verdana"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <%--Total Acquirer--%>
                                                                    <tr align="left">
                                                                        <td>
                                                                            <asp:Label ID="lblRAcq" runat="server" Text="Total Acquirer" CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaDReimburAcquirer" runat="server"
                                                                                CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                                AutoPostBack="true" OnTextChanged="txtVisaDReimburAcquirer_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaCReimburAcquirer" runat="server"
                                                                                CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                                AutoPostBack="true" OnTextChanged="txtVisaCReimburAcquirer_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <%--Total Issuer--%>
                                                                    <tr align="left">
                                                                        <td>
                                                                            <asp:Label ID="lblRIss" runat="server" Text="Total Issuer" CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaDReimburIssuer" runat="server"
                                                                                CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                                AutoPostBack="true" OnTextChanged="txtVisaDReimburIssuer_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaCReimburIssuer" runat="server"
                                                                                CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                                AutoPostBack="true" OnTextChanged="txtVisaCReimburIssuer_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <%--Total Other--%>
                                                                    <tr align="left">
                                                                        <td>
                                                                            <asp:Label ID="lblROther" runat="server" Text="Total Other" CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaDReimburOther" runat="server"
                                                                                CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                                AutoPostBack="true" OnTextChanged="txtVisaDReimburOther_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaCReimburOther" runat="server"
                                                                                CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                                AutoPostBack="true" OnTextChanged="txtVisaCReimburOther_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <%--Total--%>
                                                                    <tr align="left">
                                                                        <td>
                                                                            <asp:Label ID="lblRTotal" runat="server" Text="Total" CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtTotDReimbAmt" runat="server" CssClass="txtr"
                                                                                Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                                OnTextChanged="txtTotDReimbAmt_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtTotCReimbAmt" runat="server" CssClass="txtr"
                                                                                Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                                OnTextChanged="txtTotCReimbAmt_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </fieldset>
                                                            <%--VISA - Visa Charges--%>
                                                            <fieldset>
                                                                <legend><span style="font-size: 11px; font-weight: bolder; color: Black; font-family: Verdana">
                                                                    <asp:Label ID="Label4" runat="server" Text="Visa Charges" CssClass="lbl"></asp:Label></span></legend>
                                                                <table style="top: 0px; left: 0px; width: 283px;" cellpadding="0px" cellspacing="0px">
                                                                    <%--Description--%>
                                                                    <tr align="center">
                                                                        <td>
                                                                            <asp:Label ID="Label10" runat="server" Text="Description" CssClass="lbl" Font-Size="XX-Small"
                                                                                Font-Bold="true" ForeColor="#2F90AF" FONT-FAMILY="Verdana"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label13" runat="server" Text="Debit" CssClass="lbl" Font-Size="XX-Small"
                                                                                Font-Bold="true" ForeColor="#2F90AF" FONT-FAMILY="Verdana"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label14" runat="server" Text="Credit" CssClass="lbl" Font-Size="XX-Small"
                                                                                Font-Bold="true" ForeColor="#2F90AF" FONT-FAMILY="Verdana"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <%--Total Acquirer--%>
                                                                    <tr align="left">
                                                                        <td>
                                                                            <asp:Label ID="lblVAcq" runat="server" Text="Total Acquirer" CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaDVChrgAcquirer" runat="server"
                                                                                CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                                AutoPostBack="true" OnTextChanged="txtVisaDVChrgAcquirer_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaCVChrgAcquirer" runat="server"
                                                                                CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                                AutoPostBack="true" OnTextChanged="txtVisaCVChrgAcquirer_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <%--Total Issuer--%>
                                                                    <tr align="left">
                                                                        <td>
                                                                            <asp:Label ID="lblVIss" runat="server" Text="Total Issuer" CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaDVChrgIssuer" runat="server"
                                                                                CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                                AutoPostBack="true" OnTextChanged="txtVisaDVChrgIssuer_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaCVChrgIssuer" runat="server"
                                                                                CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                                AutoPostBack="true" OnTextChanged="txtVisaCVChrgIssuer_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <%--Total Markup value--%>
                                                                    <tr align="left">
                                                                        <td>
                                                                            <asp:Label ID="lblVMarkup" runat="server" Text="Total Markup Value" CssClass="lbl"
                                                                                Font-Size="XX-Small"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaDMMarkup" runat="server" CssClass="txtr"
                                                                                Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                                OnTextChanged="txtVisaDMMarkup_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaCMMarkup" runat="server" CssClass="txtr"
                                                                                Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                                OnTextChanged="txtVisaCMMarkup_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <%--Total Other--%>
                                                                    <tr align="left">
                                                                        <td>
                                                                            <asp:Label ID="lblVOther" runat="server" Text="Total Other" CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaDVChrgOther" runat="server" CssClass="txtr"
                                                                                Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                                OnTextChanged="txtVisaDVChrgOther_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtVisaCVChrgOther" runat="server" CssClass="txtr"
                                                                                Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                                OnTextChanged="txtVisaCVChrgOther_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <%--Total--%>
                                                                    <tr align="left">
                                                                        <td>
                                                                            <asp:Label ID="lblVTotal" runat="server" Text="Total" CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtTotDVisaCharge" runat="server" CssClass="txtr"
                                                                                Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                                OnTextChanged="txtTotDVisaCharge_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox AutoCompleteType="Disabled" ID="txtTotCVisaCharge" runat="server" CssClass="txtr"
                                                                                Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                                OnTextChanged="txtTotCVisaCharge_TextChanged"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </fieldset>
                                                        </fieldset>
                                                    </fieldset>
                                                    <%------------DISPUTE DETAILS------------%>
                                                    <fieldset id="fldDispute" runat="server" visible="false">
                                                        <legend><span style="font-size: 11px; font-weight: bolder; color: #993333; font-family: Verdana"
                                                            visible="false">
                                                            <asp:Label ID="Label15" runat="server" Text="Dispute Adjustments" CssClass="lbl"></asp:Label></span></legend>
                                                        <table>
                                                            <tr>
                                                                <td align="right">
                                                                    <asp:Label ID="Label24" runat="server" Text="Batch No" CssClass="lbl" Font-Size="XX-Small"
                                                                        Font-Bold="True" ForeColor="#333333" FONT-FAMILY="Verdana" Visible="false"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtCTCBBatchNo" runat="server" CssClass="txtr"
                                                                        Font-Size="XX-Small" Width="45px" Text="0" MaxLength="5" AutoPostBack="true"
                                                                        OnTextChanged="txtCTCBBatchNo_TextChanged" ReadOnly="True" Visible="false"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:Button ID="btnAddCTCBBatch" CssClass="btn" Height="20px" Width="25px" Text="+"
                                                                        runat="server" Font-Size="12px" ForeColor="Black" Font-Bold="True" Font-Italic="True"
                                                                        OnClick="btnAddCTCBBatch_Click" Visible="false" />
                                                                </td>
                                                                <td>
                                                                    <asp:Button ID="btnPrevious" CssClass="btn" Height="20px" Width="25px" Text="<<"
                                                                        runat="server" Font-Bold="True" Font-Size="12px" Font-Italic="True" OnClick="btnPrevious_Click"
                                                                        Visible="false" />
                                                                </td>
                                                                <td>
                                                                    <asp:Button ID="btnNext" CssClass="btn" Height="20px" Width="25px" Text=">>" runat="server"
                                                                        Font-Bold="True" Font-Size="12px" Font-Italic="True" OnClick="btnNext_Click"
                                                                        Visible="false" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        <table cellpadding="0px" cellspacing="0px">
                                                            <%--Description--%>
                                                            <tr align="center">
                                                                <td>
                                                                    <asp:Label ID="Label16" runat="server" Text="Description" CssClass="lbl" Font-Size="XX-Small"
                                                                        Font-Bold="true" ForeColor="#2F90AF" FONT-FAMILY="Verdana" Visible="false"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="Label17" runat="server" Text="Count" CssClass="lbl" Font-Size="XX-Small"
                                                                        Font-Bold="True" ForeColor="#2F90AF" FONT-FAMILY="Verdana" Visible="false"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="Label18" runat="server" Text="Debit" CssClass="lbl" Font-Size="XX-Small"
                                                                        Font-Bold="true" ForeColor="#2F90AF" FONT-FAMILY="Verdana" Visible="false"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="Label19" runat="server" Text="Credit" CssClass="lbl" Font-Size="XX-Small"
                                                                        Font-Bold="true" ForeColor="#2F90AF" FONT-FAMILY="Verdana" Visible="false"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <%--Chargeback On-Us--%>
                                                            <tr align="left">
                                                                <td>
                                                                    <asp:Label ID="lblCHBKONUS" runat="server" Text="Chargeback On-Us" CssClass="lbl"
                                                                        Font-Size="XX-Small" Visible="false"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtTChrgbckOnUsAmount" runat="server"
                                                                        CssClass="txtCnt" Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                        OnTextChanged="txtTChrgbckOnUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtDChrgbckOnUsAmount" runat="server"
                                                                        CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                        AutoPostBack="true" OnTextChanged="txtDChrgbckOnUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtCChrgbckOnUsAmount" runat="server"
                                                                        CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                        AutoPostBack="true" OnTextChanged="txtCChrgbckOnUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <%--Chargeback Off-Us--%>
                                                            <tr align="left">
                                                                <td>
                                                                    <asp:Label ID="lblCHBKOFFUS" runat="server" Text="Chargeback Off-Us" CssClass="lbl"
                                                                        Font-Size="XX-Small" Visible="false"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtTChrgbckOffUsAmount" runat="server"
                                                                        CssClass="txtCnt" Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                        OnTextChanged="txtTChrgbckOffUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtDChrgbckOffUsAmount" runat="server"
                                                                        CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                        AutoPostBack="true" OnTextChanged="txtDChrgbckOffUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtCChrgbckOffUsAmount" runat="server"
                                                                        CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                        AutoPostBack="true" OnTextChanged="txtCChrgbckOffUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <%--Debit Adjustment On-Us--%>
                                                            <tr align="left">
                                                                <td>
                                                                    <asp:Label ID="lblDONUS" runat="server" Text="Debit Adjustment On-Us" CssClass="lbl"
                                                                        Font-Size="XX-Small" Visible="false"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtTDebitAdjOnUsAmount" runat="server"
                                                                        CssClass="txtCnt" Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                        OnTextChanged="txtTDebitAdjOnUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtDDebitAdjOnUsAmount" runat="server"
                                                                        CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                        AutoPostBack="true" OnTextChanged="txtDDebitAdjOnUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtCDebitAdjOnUsAmount" runat="server"
                                                                        CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                        AutoPostBack="true" OnTextChanged="txtCDebitAdjOnUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <%--Debit Adjustment Off-Us--%>
                                                            <tr align="left">
                                                                <td>
                                                                    <asp:Label ID="lblDOFFUS" runat="server" Text="Debit Adjustment Off-Us" CssClass="lbl"
                                                                        Visible="false" Font-Size="XX-Small"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtTDebitAdjOffUsAmount" runat="server"
                                                                        CssClass="txtCnt" Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                        OnTextChanged="txtTDebitAdjOffUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtDDebitAdjOffUsAmount" runat="server"
                                                                        CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                        AutoPostBack="true" OnTextChanged="txtDDebitAdjOffUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtCDebitAdjOffUsAmount" runat="server"
                                                                        CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                        AutoPostBack="true" OnTextChanged="txtCDebitAdjOffUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <%--Credit Adjustment On-Us--%>
                                                            <tr align="left">
                                                                <td>
                                                                    <asp:Label ID="lblCONUS" runat="server" Text="Credit Adjustment On-Us" Visible="false"
                                                                        CssClass="lbl" Font-Size="XX-Small"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtTCreditAdjOnUsAmount" runat="server"
                                                                        CssClass="txtCnt" Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                        OnTextChanged="txtTCreditAdjOnUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtDCreditAdjOnUsAmount" runat="server"
                                                                        CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                        AutoPostBack="true" OnTextChanged="txtDCreditAdjOnUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtCCreditAdjOnUsAmount" runat="server"
                                                                        CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                        AutoPostBack="true" OnTextChanged="txtCCreditAdjOnUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <%--Credit Adjustment Off-Us--%>
                                                            <tr align="left">
                                                                <td>
                                                                    <asp:Label ID="lblCOFFUS" runat="server" Text="Credit Adjustment Off-Us" CssClass="lbl"
                                                                        Font-Size="XX-Small" Visible="false"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtTCreditAdjOffUsAmount" runat="server"
                                                                        CssClass="txtCnt" Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                        OnTextChanged="txtTCreditAdjOffUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtDCreditAdjOffUsAmount" runat="server"
                                                                        CssClass="txtDC" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                        AutoPostBack="true" OnTextChanged="txtDCreditAdjOffUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtCCreditAdjOffUsAmount" runat="server"
                                                                        CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                        AutoPostBack="true" OnTextChanged="txtCCreditAdjOffUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <%--Representment On-Us--%>
                                                            <tr align="left">
                                                                <td>
                                                                    <asp:Label ID="lblRONUS" runat="server" Text="Representment On-Us" CssClass="lbl"
                                                                        Font-Size="XX-Small" Visible="false"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtTReprstOnUsAmount" runat="server"
                                                                        CssClass="txtCnt" Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                        OnTextChanged="txtTReprstOnUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtDReprstOnUsAmount" runat="server"
                                                                        CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                        AutoPostBack="true" OnTextChanged="txtDReprstOnUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtCReprstOnUsAmount" runat="server"
                                                                        CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                        AutoPostBack="true" OnTextChanged="txtCReprstOnUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <%--Representment Off-Us--%>
                                                            <tr align="left">
                                                                <td>
                                                                    <asp:Label ID="lblROFFUS" runat="server" Text="Representment Off-Us" CssClass="lbl"
                                                                        Font-Size="XX-Small" Visible="false" Enabled="false"></asp:Label>
                                                                </td>
                                                                <td visible="false">
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtTReprstOffUsAmount" runat="server"
                                                                        CssClass="txtCnt" Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                        OnTextChanged="txtTReprstOffUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtDReprstOffUsAmount" runat="server"
                                                                        CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                        AutoPostBack="true" OnTextChanged="txtDReprstOffUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtCReprstOffUsAmount" runat="server"
                                                                        CssClass="txtr" Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16"
                                                                        AutoPostBack="true" OnTextChanged="txtCReprstOffUsAmount_TextChanged" Visible="false"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <%--Total Dispute Values--%>
                                                            <tr align="left">
                                                                <td>
                                                                    <asp:Label ID="Label20" runat="server" Text="Total-Amount" CssClass="lbl" Font-Size="XX-Small"
                                                                        ForeColor="#CC0066" Font-Bold="True"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtdispCount" runat="server" CssClass="txtCnt"
                                                                        Font-Size="XX-Small" Width="45px" Text="0" MaxLength="10" AutoPostBack="true"
                                                                        ForeColor="#CC0066" Font-Bold="True" ReadOnly="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtdispDebit" runat="server" CssClass="txtr"
                                                                        Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                        OnTextChanged="txtdispDebit_TextChanged" ForeColor="#CC0066" Font-Bold="True"
                                                                        ReadOnly="true"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox AutoCompleteType="Disabled" ID="txtdispCredit" runat="server" CssClass="txtr"
                                                                        Font-Size="XX-Small" Width="75px" Text="0.00" MaxLength="16" AutoPostBack="true"
                                                                        OnTextChanged="txtdispCredit_TextChanged" ForeColor="#CC0066" Font-Bold="True"
                                                                        ReadOnly="true"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </fieldset>
                                                    <%--Buttons--%>
                                                    <div id="divButton" runat="server">
                                                        <table>
                                                            <tr>
                                                                <td align="center">
                                                                    <asp:Button ID="btnEntityOption" OnClick="btnEntityOption_Click" runat="Server" Text="Network Option"
                                                                        CssClass="bluebtn90" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                                    </asp:Button>
                                                                </td>
                                                                <td align="center">
                                                                    <asp:Button ID="btnClearAll" OnClick="btnClearAll_Click" runat="Server" Text="Clear All"
                                                                        CssClass="bluebtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                                    </asp:Button>
                                                                </td>
                                                                <td align="center">
                                                                    <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                                        BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                </td>
                                                                <td align="left">
                                                                    <asp:Button ID="btnReconStatus" OnClick="btnReconStatus_Click" runat="Server" Text="Recon Status"
                                                                        CssClass="bluebtn90" BackColor="transparent" BorderStyle="None" BorderColor="transparent"
                                                                        Visible="false"></asp:Button>
                                                                </td>
                                                                <td align="right">
                                                                    <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                                        CssClass="redbtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                                    </asp:Button>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </ContentTemplate>
                            </ajaxToolkit:TabPanel>
                        </ajaxToolkit:TabContainer>
                    </div>
                </td>
            </tr>
        </table>
    </div>

</asp:Content>
