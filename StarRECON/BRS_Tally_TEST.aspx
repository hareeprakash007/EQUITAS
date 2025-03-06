<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="BRS_Tally_TEST.aspx.cs" Inherits="StarRecon.BRS_Tally_TEST" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {

        }

        function btnSave() {

        }
    </script>
    <style>
        .ind-container
        {
            text-align: center;
        }
        .indicator-button
        {
            display: inline-block;
            font-weight: bold;
            width: 17px;
            height: 17px;
            text-align: center;
            line-height: 16px;
            border-radius: 50%;
        }
        
        .indicator-button-green
        {
            background-color: green;
            color: white;
        }
        .indicator-button-red
        {
            background-color: red;
            color: white;
        }
        .indicator-button-yellow
        {
            background-color: #ff9e0c;
            color: black;
        }
    </style>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div style="left: 5px; overflow: auto; position: relative;" id="divMain">
                <table style="height: 100%; width: 100%;">
                    <tr>
                        <td style="width: 100%;" align="center">
                            <ajaxToolkit:TabContainer ID="ajaxTabContainer" AutoPostBack="True" TabIndex="0"
                                CssClass="fancy fancy-blue" runat="server">
                                <ajaxToolkit:TabPanel ID="AjaxTabPanelPwdConfig" runat="server">
                                    <HeaderTemplate>
                                        File Upload Info
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlFileupload"  runat="server">
                                            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                                                <tr class="ContainerHeader">
                                                    <td align="center">
                                                        File Upload Info
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="ContainerMargin">
                                                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0"
                                                            height="100%">
                                                            <tr>
                                                                <td align="center">
                                                                    <table style="height: 100%; width: 95%;">
                                                                        <tr>
                                                                            <td style="width: 80%;" align="center">
                                                                                <div style="width: 100%; height: 50%;">
                                                                                    <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                                        <tr>
                                                                                            <td style="width: 100%;" align="center">
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td align="center">
                                                                                                <div id="divMenuGrid" runat="server" style="overflow: auto; width: 910px;height:200px; position: relative;">
                                                                                                    <asp:GridView ID="grvMenuConfig" EmptyDataText="No Records Found" runat="server"
                                                                                                        CssClass="mGrid" AutoGenerateColumns="False" Width="800px" GridLines="Vertical"
                                                                                                        OnSelectedIndexChanged="grvMenuConfig_SelectedIndexChanged" OnRowDataBound="grvMenuConfig_RowDataBound">
                                                                                                        <Columns>
                                                                                                            <asp:BoundField DataField="FILE_DATE" SortExpression="DATE" HeaderText="DATE"></asp:BoundField>
                                                                                                            <asp:BoundField DataField="BKSTMT" SortExpression="BKSTMT" HeaderText="BANK STMT">
                                                                                                            </asp:BoundField>
                                                                                                            <asp:BoundField DataField="ENCOLECT" SortExpression="ENCOLECT" HeaderText="ENCOLLECT">
                                                                                                            </asp:BoundField>
                                                                                                            <asp:BoundField DataField="GL_OPEN_CLOSE" SortExpression="GL_OPEN_CLOSE" HeaderText="GL OPEN CLOSE">
                                                                                                            </asp:BoundField>
                                                                                                            <asp:BoundField DataField="GL_RAW" SortExpression="GL_RAW" HeaderText="GL RAW FILE" />
                                                                                                            <asp:BoundField DataField="BRS_FILE_STATUS" SortExpression="BRS_FILE_STATUS" HeaderText="STATUS">
                                                                                                            </asp:BoundField>
                                                                                                        </Columns>
                                                                                                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                                        <RowStyle CssClass="td" Wrap="True" />
                                                                                                        <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="False" />
                                                                                                    </asp:GridView>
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
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                                <ajaxToolkit:TabPanel ID="AjaxTabPanelamtmissmtch" runat="server">
                                    <HeaderTemplate>
                                        Amount Missmatch
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="pnlamtmissmtch"  runat="server">
                                           <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                                                    <tr class="ContainerHeader">
                                                        <td align="center">
                                                            Bank-Statement VS Encollect Missmatch
                                                        </td>
                                                    </tr>
                                                        <tr>
                                                        <td class="ContainerMargin">
                                                            <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%"
                                                                border="0">
                                         
                                                <tr>
                                                    <td align="center">
                                                        <table style="height: 100%; width: 95%;">
                                                            <tr>
                                                                <td style="width: 80%;" align="center">
                                                                    <div style="width: 100%; height: 50%;">
                                                                        <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                            <tr>
                                                                                <td style="width: 100%;" align="center">
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="center">
                                                                                    <div id="div2" runat="server" style="overflow: auto; width: 910px;height:200px; position: relative;">
                                                                                        <asp:GridView ID="gramtmiss1" EmptyDataText="No Records Found" runat="server" CssClass="mGrid"
                                                                                            AutoGenerateColumns="False" Width="800px" GridLines="Vertical" OnSelectedIndexChanged="gramtmiss1_SelectedIndexChanged"
                                                                                            OnRowDataBound="gramtmiss1_RowDataBound">
                                                                                            <Columns>
                                                                                                <asp:BoundField DataField="TXN_SEQ_NO" SortExpression="TXN_SEQ_NO" HeaderText="TXN_SEQ_NO">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="AC_NUM1" SortExpression="ACC_NO" HeaderText="ACC_NO">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="AMOUNT_SOURCE" SortExpression="AMOUNT" HeaderText="AMOUNT">
                                                                                                </asp:BoundField>
                                                                                            </Columns>
                                                                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                            <RowStyle CssClass="td" Wrap="True" />
                                                                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="False" />
                                                                                        </asp:GridView>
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

                                            <table style="height:100%;width:100%;padding-top:30px; ">
                                            <tr style="height:30%;"></tr>
                                             <div style="width: 100%; height: 50%;">
                                             </div>
                                            </table>

                                              <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                                                    <tr class="ContainerHeader">
                                                        <td align="center">
                                                            GL VS Encollect Missmatch
                                                        </td>
                                                    </tr>
                                                        <tr>
                                                        <td class="ContainerMargin">
                                                            <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%"
                                                                border="0">
                                         
                                                <tr>
                                                    <td align="center">
                                                        <table style="height: 100%; width: 95%;">
                                                            <tr>
                                                                <td style="width: 80%;" align="center">
                                                                    <div style="width: 100%; height: 50%;">
                                                                        <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                            <tr>
                                                                                <td style="width: 100%;" align="center">
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="center">
                                                                                    <div id="div3" runat="server" style="overflow: auto; width: 910px;height:200px; position: relative;">
                                                                                        <asp:GridView ID="gramtmiss2" EmptyDataText="No Records Found" runat="server" CssClass="mGrid"
                                                                                            AutoGenerateColumns="False" Width="800px" GridLines="Vertical" OnSelectedIndexChanged="gramtmiss2_SelectedIndexChanged"
                                                                                            OnRowDataBound="gramtmiss1_RowDataBound">
                                                                                            <Columns>
                                                                                                <asp:BoundField DataField="Host_seq_no" SortExpression="HOST_SEQ_NO" HeaderText="HOST_SEQ_NO">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="Host_amount" SortExpression="HOST_AMOUNT" HeaderText="HOST_AMOUNT">
                                                                                                </asp:BoundField>
                                                                                                 <asp:BoundField DataField="Encolect_seq_no" SortExpression="ENCOLECT_SEQ_NO" HeaderText="ENCOLECT_SEQ_NO">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="Encolect_amount" SortExpression="ENCOLECT_AMOUNT" HeaderText="ENCOLECT_AMOUNT">
                                                                                                </asp:BoundField>
                                                                                            </Columns>
                                                                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                            <RowStyle CssClass="td" Wrap="True" />
                                                                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="False" />
                                                                                        </asp:GridView>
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

                                            
                                            <table style="height:100%;width:100%;padding-top:30px; ">
                                            <tr style="height:30%;"></tr>
                                             <div style="width: 100%; height: 50%;">
                                             </div>
                                            </table>

                                              <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                                                    <tr class="ContainerHeader">
                                                        <td align="center">
                                                            GL VS Statement Missmatch
                                                        </td>
                                                    </tr>
                                                        <tr>
                                                        <td class="ContainerMargin">
                                                            <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%"
                                                                border="0">
                                         
                                                <tr>
                                                    <td align="center">
                                                        <table style="height: 100%; width: 95%;">
                                                            <tr>
                                                                <td style="width: 80%;" align="center">
                                                                    <div style="width: 100%; height: 50%;">
                                                                        <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                            <tr>
                                                                                <td style="width: 100%;" align="center">
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="center">
                                                                                    <div id="div4" runat="server" style="overflow: auto; width: 910px;height:200px; position: relative;">
                                                                                        <asp:GridView ID="gramtmiss3" EmptyDataText="No Records Found" runat="server" CssClass="mGrid"
                                                                                            AutoGenerateColumns="False" Width="800px" GridLines="Vertical" OnSelectedIndexChanged="gramtmiss3_SelectedIndexChanged"
                                                                                            OnRowDataBound="gramtmiss1_RowDataBound">
                                                                                            <Columns>
                                                                                                <asp:BoundField DataField="TXN_SEQ_NO" SortExpression="TXN_SEQ_NO" HeaderText="TXN_SEQ_NO">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="AC_NUM1" SortExpression="ACC_NO" HeaderText="ACC_NO">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="AMOUNT_SOURCE" SortExpression="AMOUNT" HeaderText="AMOUNT">
                                                                                                </asp:BoundField>
                                                                                            </Columns>
                                                                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                            <RowStyle CssClass="td" Wrap="True" />
                                                                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="False" />
                                                                                        </asp:GridView>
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
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>

                                <ajaxToolkit:TabPanel ID="TabPanel1" runat="server">
                                    <HeaderTemplate>
                                        Transaction Present-Absent
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="Panel1"  runat="server">
                                           <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                                                    <tr class="ContainerHeader">
                                                        <td align="center">
                                                            Bank-Statement VS Encollect Present-Absent
                                                        </td>
                                                    </tr>
                                                        <tr>
                                                        <td class="ContainerMargin">
                                                            <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%"
                                                                border="0">
                                         
                                                <tr>
                                                    <td align="center">
                                                        <table style="height: 100%; width: 95%;">
                                                            <tr>
                                                                <td style="width: 80%;" align="center">
                                                                    <div style="width: 100%; height: 50%;">
                                                                        <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                            <tr>
                                                                                <td style="width: 100%;" align="center">
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="center">
                                                                                    <div id="div5" runat="server" style="overflow: auto; width: 910px;height:200px; position: relative;">
                                                                                        <asp:GridView ID="gvpresent1" EmptyDataText="No Records Found" runat="server" CssClass="mGrid"
                                                                                            AutoGenerateColumns="False" Width="800px" GridLines="Vertical" OnSelectedIndexChanged="gvpresent1_SelectedIndexChanged"
                                                                                            OnRowDataBound="gramtmiss1_RowDataBound">
                                                                                            <Columns>
                                                                                                <asp:BoundField DataField="TXN_SEQ_NO" SortExpression="TXN_SEQ_NO" HeaderText="TXN_SEQ_NO">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="AC_NUM1" SortExpression="ACC_NO" HeaderText="ACC_NO">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="AMOUNT_SOURCE" SortExpression="AMOUNT" HeaderText="AMOUNT">
                                                                                                </asp:BoundField>
                                                                                            </Columns>
                                                                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                            <RowStyle CssClass="td" Wrap="True" />
                                                                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="False" />
                                                                                        </asp:GridView>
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

                                            <table style="height:100%;width:100%;padding-top:30px; ">
                                            <tr style="height:30%;"></tr>
                                             <div style="width: 100%; height: 50%;">
                                             </div>
                                            </table>

                                              <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                                                    <tr class="ContainerHeader">
                                                        <td align="center">
                                                            GL VS Encollect Present-Absent
                                                        </td>
                                                    </tr>
                                                        <tr>
                                                        <td class="ContainerMargin">
                                                            <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%"
                                                                border="0">
                                         
                                                <tr>
                                                    <td align="center">
                                                        <table style="height: 100%; width: 95%;">
                                                            <tr>
                                                                <td style="width: 80%;" align="center">
                                                                    <div style="width: 100%; height: 50%;">
                                                                        <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                            <tr>
                                                                                <td style="width: 100%;" align="center">
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="center">
                                                                                    <div id="div6" runat="server" style="overflow: auto; width: 910px;height:200px; position: relative;">
                                                                                        <asp:GridView ID="gvpresent2" EmptyDataText="No Records Found" runat="server" CssClass="mGrid"
                                                                                            AutoGenerateColumns="False" Width="800px" GridLines="Vertical" OnSelectedIndexChanged="gvpresent2_SelectedIndexChanged"
                                                                                            OnRowDataBound="gramtmiss1_RowDataBound">
                                                                                            <Columns>
                                                                                                <asp:BoundField DataField="TXN_SEQ_NO" SortExpression="TXN_SEQ_NO" HeaderText="TXN_SEQ_NO">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="AC_NUM1" SortExpression="ACC_NO" HeaderText="ACC_NO">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="AMOUNT_SOURCE" SortExpression="AMOUNT" HeaderText="AMOUNT">
                                                                                                </asp:BoundField>
                                                                                            </Columns>
                                                                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                            <RowStyle CssClass="td" Wrap="True" />
                                                                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="False" />
                                                                                        </asp:GridView>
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

                                            
                                            <table style="height:100%;width:100%;padding-top:30px; ">
                                            <tr style="height:30%;"></tr>
                                             <div style="width: 100%; height: 50%;">
                                             </div>
                                            </table>

                                              <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                                                    <tr class="ContainerHeader">
                                                        <td align="center">
                                                            GL VS Statement Present-Absent
                                                        </td>
                                                    </tr>
                                                        <tr>
                                                        <td class="ContainerMargin">
                                                            <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%"
                                                                border="0">
                                         
                                                <tr>
                                                    <td align="center">
                                                        <table style="height: 100%; width: 95%;">
                                                            <tr>
                                                                <td style="width: 80%;" align="center">
                                                                    <div style="width: 100%; height: 50%;">
                                                                        <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                            <tr>
                                                                                <td style="width: 100%;" align="center">
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="center">
                                                                                    <div id="div7" runat="server" style="overflow: auto; width: 910px;height:200px; position: relative;">
                                                                                        <asp:GridView ID="gvpresent3" EmptyDataText="No Records Found" runat="server" CssClass="mGrid"
                                                                                            AutoGenerateColumns="False" Width="800px" GridLines="Vertical" OnSelectedIndexChanged="gvpresent3_SelectedIndexChanged"
                                                                                            OnRowDataBound="gramtmiss1_RowDataBound">
                                                                                            <Columns>
                                                                                                <asp:BoundField DataField="TXN_SEQ_NO" SortExpression="TXN_SEQ_NO" HeaderText="TXN_SEQ_NO">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="AC_NUM1" SortExpression="ACC_NO" HeaderText="ACC_NO">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="AMOUNT_SOURCE" SortExpression="AMOUNT" HeaderText="AMOUNT">
                                                                                                </asp:BoundField>
                                                                                            </Columns>
                                                                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                            <RowStyle CssClass="td" Wrap="True" />
                                                                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="False" />
                                                                                        </asp:GridView>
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
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>



                                  <ajaxToolkit:TabPanel ID="TabPanel2" runat="server">
                                    <HeaderTemplate>
                                         Terminal-Missmatch
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="Panel2"  runat="server">
                                           <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                                                    <tr class="ContainerHeader">
                                                        <td align="center">
                                                            Bank-Statement VS Encollect Terminal-missmatch
                                                        </td>
                                                    </tr>
                                                        <tr>
                                                        <td class="ContainerMargin">
                                                            <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%"
                                                                border="0">
                                         
                                                <tr>
                                                    <td align="center">
                                                        <table style="height: 100%; width: 95%;">
                                                            <tr>
                                                                <td style="width: 80%;" align="center">
                                                                    <div style="width: 100%; height: 50%;">
                                                                        <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                            <tr>
                                                                                <td style="width: 100%;" align="center">
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="center">
                                                                                    <div id="div8" runat="server" style="overflow: auto; width: 910px;height:200px; position: relative;">
                                                                                        <asp:GridView ID="grterminalmiss1" EmptyDataText="No Records Found" runat="server" CssClass="mGrid"
                                                                                            AutoGenerateColumns="False" Width="800px" GridLines="Vertical" OnSelectedIndexChanged="grterminalmiss1_SelectedIndexChanged"
                                                                                            OnRowDataBound="gramtmiss1_RowDataBound">
                                                                                            <Columns>
                                                                                                <asp:BoundField DataField="TXN_SEQ_NO" SortExpression="TXN_SEQ_NO" HeaderText="TXN_SEQ_NO">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="AC_NUM1" SortExpression="ACC_NO" HeaderText="ACC_NO">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="AMOUNT_SOURCE" SortExpression="AMOUNT" HeaderText="AMOUNT">
                                                                                                </asp:BoundField>
                                                                                            </Columns>
                                                                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                            <RowStyle CssClass="td" Wrap="True" />
                                                                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="False" />
                                                                                        </asp:GridView>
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

                                            <table style="height:100%;width:100%;padding-top:30px; ">
                                            <tr style="height:30%;"></tr>
                                             <div style="width: 100%; height: 50%;">
                                             </div>
                                            </table>

                                              <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                                                    <tr class="ContainerHeader">
                                                        <td align="center">
                                                            GL VS Encollect Terminal Missmatch
                                                        </td>
                                                    </tr>
                                                        <tr>
                                                        <td class="ContainerMargin">
                                                            <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%"
                                                                border="0">
                                         
                                                <tr>
                                                    <td align="center">
                                                        <table style="height: 100%; width: 95%;">
                                                            <tr>
                                                                <td style="width: 80%;" align="center">
                                                                    <div style="width: 100%; height: 50%;">
                                                                        <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                            <tr>
                                                                                <td style="width: 100%;" align="center">
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="center">
                                                                                    <div id="div9" runat="server" style="overflow: auto; width: 910px;height:200px; position: relative;">
                                                                                        <asp:GridView ID="grterminalmiss2" EmptyDataText="No Records Found" runat="server" CssClass="mGrid"
                                                                                            AutoGenerateColumns="False" Width="800px" GridLines="Vertical" OnSelectedIndexChanged="grterminalmiss2_SelectedIndexChanged"
                                                                                            OnRowDataBound="gramtmiss1_RowDataBound">
                                                                                            <Columns>
                                                                                                <asp:BoundField DataField="TXN_SEQ_NO" SortExpression="TXN_SEQ_NO" HeaderText="TXN_SEQ_NO">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="AC_NUM1" SortExpression="ACC_NO" HeaderText="ACC_NO">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="AMOUNT_SOURCE" SortExpression="AMOUNT" HeaderText="AMOUNT">
                                                                                                </asp:BoundField>
                                                                                            </Columns>
                                                                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                            <RowStyle CssClass="td" Wrap="True" />
                                                                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="False" />
                                                                                        </asp:GridView>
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

                                            
                                            <table style="height:100%;width:100%;padding-top:30px; ">
                                            <tr style="height:30%;"></tr>
                                             <div style="width: 100%; height: 50%;">
                                             </div>
                                            </table>

                                            <%--  <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                                                    <tr class="ContainerHeader">
                                                        <td align="center">
                                                            GL VS Statement Present-Absent
                                                        </td>
                                                    </tr>
                                                        <tr>
                                                        <td class="ContainerMargin">
                                                            <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%"
                                                                border="0">
                                         
                                                <tr>
                                                    <td align="center">
                                                        <table style="height: 100%; width: 95%;">
                                                            <tr>
                                                                <td style="width: 80%;" align="center">
                                                                    <div style="width: 100%; height: 50%;">
                                                                        <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                            <tr>
                                                                                <td style="width: 100%;" align="center">
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="center">
                                                                                    <div id="div10" runat="server" style="overflow: auto; width: 910px;height:200px; position: relative;">
                                                                                        <asp:GridView ID="GridView3" EmptyDataText="No Records Found" runat="server" CssClass="mGrid"
                                                                                            AutoGenerateColumns="False" Width="800px" GridLines="Vertical" OnSelectedIndexChanged="gvpresent3_SelectedIndexChanged"
                                                                                            OnRowDataBound="gramtmiss1_RowDataBound">
                                                                                            <Columns>
                                                                                                <asp:BoundField DataField="TXN_SEQ_NO" SortExpression="TXN_SEQ_NO" HeaderText="TXN_SEQ_NO">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="AC_NUM1" SortExpression="ACC_NO" HeaderText="ACC_NO">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="AMOUNT_SOURCE" SortExpression="AMOUNT" HeaderText="AMOUNT">
                                                                                                </asp:BoundField>
                                                                                            </Columns>
                                                                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                            <RowStyle CssClass="td" Wrap="True" />
                                                                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="False" />
                                                                                        </asp:GridView>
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
                                            </table>--%>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                            </ajaxToolkit:TabContainer>
                </table>
            </div>
            <div id="Div1" runat="server" style="position: absolute; top: 112px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <center>
                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr align="center">
                            <td align="center">
                                <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </center>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
