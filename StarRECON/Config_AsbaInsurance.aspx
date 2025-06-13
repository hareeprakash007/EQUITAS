<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_AsbaInsurance.aspx.cs" Inherits="StarRECON.Config_AsbaInsurance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        function pageLoad() {
            $(document).ready(function () {
                $("#<%= btnSave.ClientID %>").click(function () {
                    var Msg = '';
                    var Count = 1;

                    var Percentage = $("#<%= txtPercent.ClientID %>").val().trim();
                    var productname = $("#<%= ddlproductname.ClientID %>").val();

                    if (productname === "0") {
                        Msg += Count + '. Select Product Name.' + '\n';
                        Count++;
                    }

                    if (Percentage === "") {
                        Msg += Count + '. Enter the Percentage.\n';
                        Count++;
                    }

                    if (Msg !== '') {
                        alert(Msg);
                        return false;
                    }

                    return true;
                });
                $("#<%= Btn_iSave.ClientID %>").click(function () {

                    var Msg = '';
                    var Count = 1;
                    var productname = $("#<%= ddlinproductname.ClientID %>").val();
                    var ChannelPartner = $("#<%= ddlchannelpartner.ClientID %>").val();
                    var productcode = $("#<%= ddlinproductcode.ClientID %>").val();
                    var productcat = $("#<%= ddlinproductcat.ClientID %>").val();

                    var productppt = $("#<%= ddlinppt.ClientID %>").val();


                    if (ChannelPartner == "0") {

                        Msg += Count + '. Select Channnel Partner.\n';
                        Count++;

                    }
                    //care
                    if (ChannelPartner == "CARE" || ChannelPartner == "Care" || ChannelPartner == "care") {

                        if ($("#<%= ddlinproductname.ClientID %>").val() == "0") {

                            Msg += Count + '. Select product name.\n';
                            Count++;


                        }
                        if ($("#<%= txtpercentage.ClientID %>").val().trim() == "") {

                            Msg += Count + '. Enter the Percentage.\n';
                            Count++;
                        }





                    }

                    if (ChannelPartner == "ICICI" || ChannelPartner == "icici" || ChannelPartner == "Icici") {

                        if ($("#<%= ddlinproductname.ClientID %>").val() == "0") {

                            Msg += Count + '. Select product name.\n';
                            Count++;


                        }
                        if (productcode == "0") {

                            Msg += Count + '. Select Product code .\n';
                            Count++;


                        }
                        if (productppt == "0") {

                            Msg += Count + '. Select Product PPT  .\n';
                            Count++;

                        }


                        if ($("#<%= txtpercentage.ClientID %>").val().trim() == "") {

                            Msg += Count + '. Enter the Percentage.\n';
                            Count++;
                        }



                    }
                    if (ChannelPartner == "HDFC ERGO" || ChannelPartner == "hdfc ergo" || ChannelPartner == "HDFC Ergo") {

                        if ($("#<%= ddlinproductname.ClientID %>").val() == "0") {

                            Msg += Count + '. Select product name.\n';
                            Count++;


                        }
                        if (productcat == "0") {

                            Msg += Count + '. Select Product cat .\n';
                            Count++;


                        }



                        if ($("#<%= txtpercentage.ClientID %>").val().trim() == "") {

                            Msg += Count + '. Enter the Percentage.\n';
                            Count++;
                        }



                    }
                    if (ChannelPartner == "NIVA BUPA" || ChannelPartner == "Niva Bupa" || ChannelPartner == "niva bupa") {

                        if ($("#<%= ddlinproductname.ClientID %>").val() == "0") {

                            Msg += Count + '. Select product name.\n';
                            Count++;


                        }
                        if (productcat == "0") {

                            Msg += Count + '. Select Product cat .\n';
                            Count++;


                        }



                        if ($("#<%= txtpercentage.ClientID %>").val().trim() == "") {

                            Msg += Count + '. Enter the Percentage.\n';
                            Count++;
                        }



                    }
                    if (ChannelPartner == "HDFC" || ChannelPartner == "hdfc" || ChannelPartner == "Hdfc") {

                        if ($("#<%= ddlinproductname.ClientID %>").val() == "0") {

                            Msg += Count + '. Select product name.\n';
                            Count++;


                        }
                      
                        
                        if (productppt == "0") {

                            Msg += Count + '. Select Product PPT  .\n';
                            Count++;

                        }


                        if ($("#<%= txtpercentage.ClientID %>").val().trim() == "") {

                            Msg += Count + '. Enter the Percentage.\n';
                            Count++;
                        }


                    }
                    if (ChannelPartner == "ICICIL" || ChannelPartner == "Icicil" || ChannelPartner == "icicil") {


                        if ($("#<%= ddlinproductname.ClientID %>").val() == "0") {

                            Msg += Count + '. Select product name.\n';
                            Count++;


                        }
                        if ($("#<%= txtpercentage.ClientID %>").val().trim() == "") {

                            Msg += Count + '. Enter the Percentage.\n';
                            Count++;
                        }


                    }
                    if (ChannelPartner == "BALIC" || ChannelPartner == "balic" || ChannelPartner == "Balic") {

                        if ($("#<%= ddlinproductname.ClientID %>").val() == "0") {

                            Msg += Count + '. Select product name.\n';
                            Count++;


                        }
                        if (productcode == "0") {

                            Msg += Count + '. Select Product code .\n';
                            Count++;


                        }
                        if (productppt == "0") {

                            Msg += Count + '. Select Product PPT  .\n';
                            Count++;

                        }


                        if ($("#<%= txtpercentage.ClientID %>").val().trim() == "") {

                            Msg += Count + '. Enter the Percentage.\n';
                            Count++;
                        }

                    }
                    if (ChannelPartner == "CHOLA" || ChannelPartner == "chola" || ChannelPartner == "Chola") {

                        if (productcat == "0") {

                            Msg += Count + '. Select Product cat .\n';
                            Count++;


                        }
                        if ($("#<%= txtpercentage.ClientID %>").val().trim() == "") {

                            Msg += Count + '. Enter the Percentage.\n';
                            Count++;
                        }


                    }
                    if (ChannelPartner == "Reliance General" || ChannelPartner == "RELIANCE GENERAL" || ChannelPartner == "reliance general") {


                        if (productcat == "0") {

                            Msg += Count + '. Select Product cat .\n';
                            Count++;


                        }
                        if ($("#<%= txtpercentage.ClientID %>").val().trim() == "") {

                            Msg += Count + '. Enter the Percentage.\n';
                            Count++;
                        }



                    }
                    if (ChannelPartner == "RS" || ChannelPartner == "rs" || ChannelPartner == "Rs") {

                        if ($("#<%= ddlinproductname.ClientID %>").val() == "0") {

                            Msg += Count + '. Select product name.\n';
                            Count++;


                        }
                        if ($("#<%= txtpercentage.ClientID %>").val().trim() == "") {

                            Msg += Count + '. Enter the Percentage.\n';
                            Count++;
                        }


                    }




                    if (Msg !== '') {
                        alert(Msg);
                        return false;
                    }
                    else {
                        return true;
                    }




                });
            });

        }

    
				
			
    
    </script>
    <script type="text/javascript">
        function Numbers(event) {
            var charCode = event.which ? event.which : event.keyCode;
            // Allow numbers (48-57), dot (46), and backspace (8)
            if (charCode > 31 && (charCode < 48 || charCode > 57) && charCode !== 46) {
                event.preventDefault();
            }

            // Prevent more than one dot
            var inputValue = event.target.value;
            if (charCode === 46 && inputValue.includes('.')) {
                event.preventDefault();
            }
        }
    </script>
    <script type="text/javascript" src="Scripts/jquery.searchabledropdown.js"></script>
    <script type="text/javascript" language="javascript">

        function filterFunction() {
            $('#<%= ddlinproductname.ClientID %>').searchable();
        }

        function filterFunctionPPT() {
            $('#<%= ddlinppt.ClientID %>').searchable();
        }
        
    </script>
    <script type="text/javascript" src="Scripts/jquery.searchabledropdown.js"></script>
    <script type="text/javascript" language="javascript">



        function filterFunctionPPT() {
            $('#<%= ddlinppt.ClientID %>').searchable();
        }
        
    </script>
    <script type="text/javascript" language="javascript">
function searchProductName() {
    const searchTerm = document.getElementById("productSearch").value.trim().toUpperCase();
    const grid = document.querySelector("table[id*='grdinsurance']");
    const allRows = grid.querySelectorAll("tr");

    // If search box is empty, show all rows
    if (searchTerm === "") {
        for (let i = 1; i < allRows.length; i++) {
            allRows[i].style.display = "";
        }
        return;
    }

    // If searching, apply strict exact matching
    for (let i = 1; i < allRows.length; i++) {
        const row = allRows[i];
        let found = false;
        const cells = row.querySelectorAll("td");

        for (let j = 0; j < cells.length; j++) {
            const cellText = (cells[j].textContent || cells[j].innerText).trim().toUpperCase();

            // Strict exact match (entire cell content must match)
            if (cellText === searchTerm) {
                found = true;
                break;
            }
        }

        row.style.display = found ? "" : "none";
    }
}
    </script>
     <script type="text/javascript" language="javascript">
         document.getElementById("productSearch").addEventListener("input", function () {
             this.value = this.value.trim();
             searchProductName(); // Trigger search
         });
</script>

<style type="text/css">

    .mGrid th 
    {
        border-collapse: collapse; 
        position: sticky;
        top: -2px;
        
        z-index: 100;
    }
    .mGrid td, .mGrid th {
        padding: 8px;
        border: 1px solid #ddd;
    }
</style>
   
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="True">
        <ContentTemplate>
            <div style="left: 5px; overflow: auto; position: relative;" id="divMain">
                <table style="height: 100%; width: 100%;">
                    <tr>
                        <td style="width: 100%;" align="center">
                            <div style="width: 100%; height: 100%;">
                                <ajaxToolkit:TabContainer ID="ajaxTabContainer" runat="server" CssClass="fancy fancy-blue">
                                    <ajaxToolkit:TabPanel ID="AjaxTabPanelTerMake" runat="server">
                                        <HeaderTemplate>
                                            ASBA Commission Config
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="pnlTerminalMakeConfig" Height="450px" Width="900px" runat="server">
                                                <table width="80%" border="0" cellpadding="3" cellspacing="0" bgcolor="#FFFFFF" align="center">
                                                    <tr>
                                                        <td align="center">
                                                            <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                <tr align="center">
                                                                    <td align="center">
                                                                        <asp:Label ID="lblMsg" runat="server" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                            <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                        <div class="subTitle">
                                                                            ASBA Commission Configuration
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
                                                                        <table cellpadding="3" cellspacing="3" border="0" align="center">
                                                                            <tbody>
                                                                                <tr>
                                                                                    <td valign="top">
                                                                                        <table cellpadding="0px" cellspacing="2px">
                                                                                            <tbody>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblProducat" runat="server" Text="Product Category" Width="168px"
                                                                                                            CssClass="lbl" ForeColor="Black"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:DropDownList ID="ddlproductname" runat="server" OnSelectedIndexChanged="ddl_productcat"
                                                                                                            AutoPostBack="True" Style="width: 166px; font-size: 12px;" TabIndex="2">
                                                                                                        </asp:DropDownList>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblPercentage" runat="server" Text="Commission Percentage" Width="168px"
                                                                                                            CssClass="lbl" ForeColor="Black"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtPercent" runat="server" Width="166px" CssClass="txt" Height="14px"
                                                                                                            onkeypress="Numbers(event)"></asp:TextBox>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </tbody>
                                                                                        </table>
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
                                                                    <td colspan="2" align="center">
                                                                        <asp:Button ID="btnNew" runat="server" Text="New" CssClass="bluebtn" BackColor="Transparent"
                                                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnNew_Click"></asp:Button>
                                                                        <asp:Button ID="btnEdit" runat="server" Text="Edit" CssClass="bluebtn" BackColor="Transparent"
                                                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnEdit_Click"></asp:Button>
                                                                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="bluebtn" BackColor="Transparent"
                                                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnSave_Click"></asp:Button>
                                                                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="redbtnbig" BackColor="Transparent"
                                                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnDelete_Click"></asp:Button>
                                                                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                                                            BorderStyle="None" BorderColor="Transparent" Height="26px" Width="66px" OnClick="btnCancel_Click">
                                                                        </asp:Button>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <div id="div4" style="overflow: auto; position: relative; width: 750px; height: 200px;
                                                                text-align: left;">
                                                                <asp:GridView ID="grdAsba" runat="server" Width="700px" AutoGenerateColumns="False"
                                                                    GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grdAsba_SelectedIndexChanged"
                                                                    EmptyDataText="No Records Found">
                                                                    <Columns>
                                                                        <asp:BoundField DataField="PRODUCT_CATEGOERY" SortExpression="PRODUCT_CATEGOERY"
                                                                            HeaderText="PRODUCT_CATEGOERY NAME"></asp:BoundField>
                                                                        <asp:BoundField DataField="PRODUCT_PERCENTAGE" SortExpression="PRODUCT_PERCENTAGE"
                                                                            HeaderText="PRODUCT_PERCENTAGE"></asp:BoundField>
                                                                        <asp:CommandField ShowSelectButton="True" HeaderText="SELECT FOR EDIT/DELETE">
                                                                            <ItemStyle ForeColor="Black" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:CommandField>
                                                                    </Columns>
                                                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                    <RowStyle CssClass="td" Wrap="True" />
                                                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="True" />
                                                                    <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                </asp:GridView>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>
                                    <%--INSURANCE--%>
                                    <ajaxToolkit:TabPanel ID="AjaxTerminalConfig" runat="server">
                                        <HeaderTemplate>
                                            Insurance Commission Config
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="Panel1" Height="450px" Width="900px" runat="server">
                                                <table width="80%" border="0" cellpadding="3" cellspacing="0" bgcolor="#FFFFFF" align="center">
                                                    <tr>
                                                        <td align="center">
                                                            <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                <tr align="center">
                                                                    <td align="center">
                                                                        <asp:Label ID="lblMessage" runat="server" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                            <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                        <div class="subTitle">
                                                                            Insurance Commission Config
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
                                                                        <table cellpadding="3" cellspacing="3" border="0" align="center">
                                                                            <tbody>
                                                                                <tr>
                                                                                    <td valign="top">
                                                                                        <table cellpadding="0px" cellspacing="2px">
                                                                                            <tbody>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblddlchannel" runat="server" Text="Channel Partner" Width="105px"
                                                                                                            CssClass="lbl" ForeColor="Black"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:DropDownList ID="ddlchannelpartner" runat="server" OnSelectedIndexChanged="ddl_channel"
                                                                                                            AutoPostBack="true" Style="width: 166px; font-size: 12px;" TabIndex="2">
                                                                                                        </asp:DropDownList>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr id="group_1" runat="server" visible="true">
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblproductname" runat="server" Text="Product Name" CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:DropDownList ID="ddlinproductname" runat="server" CssClass="ddl" OnSelectedIndexChanged="ddl_inproductname"
                                                                                                            AutoPostBack="true" Style="width: 166px; font-size: 12px;" TabIndex="2" onclick="filterFunction()">
                                                                                                        </asp:DropDownList>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr id="group_2" runat="server" visible="true">
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblproductcode" runat="server" Text="Product Code" CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:DropDownList ID="ddlinproductcode" runat="server" OnSelectedIndexChanged="ddl_inproductcode"
                                                                                                            AutoPostBack="true" Style="width: 166px; font-size: 12px;" TabIndex="2">
                                                                                                        </asp:DropDownList>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr id="group_3" runat="server" visible="true">
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblproductcat" runat="server" Text="Product Category" CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:DropDownList ID="ddlinproductcat" runat="server" OnSelectedIndexChanged="ddl_inproductcat"
                                                                                                            AutoPostBack="true" Style="width: 166px; font-size: 12px;" TabIndex="2">
                                                                                                        </asp:DropDownList>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <%--<tr id="group_6" runat="server" visible="true">
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblProductsub" runat="server" Text="Product Sub Category" CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:DropDownList ID="ddlinprodsubcat" runat="server" OnSelectedIndexChanged="ddl_inprodsubcat"
                                                                                                            AutoPostBack="true" Style="width: 166px; font-size: 12px;" TabIndex="2">
                                                                                                        </asp:DropDownList>
                                                                                                    </td>
                                                                                                </tr>--%>
                                                                                                <tr id="group_4" runat="server" visible="true">
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblproductppt" runat="server" Text="PPT" CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:DropDownList ID="ddlinppt" runat="server" CssClass="ddl" OnSelectedIndexChanged="ddl_inppt"
                                                                                                            AutoPostBack="true" Style="width: 166px; font-size: 12px;" TabIndex="2" onclick="filterFunctionPPT()">
                                                                                                        </asp:DropDownList>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr id="group_5" runat="server" visible="true">
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblpercen" runat="server" Text="Percentage" CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtpercentage" runat="server" Width="166px" CssClass="txt" Height="14px"
                                                                                                            onkeypress="Numbers(event)"></asp:TextBox>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </tbody>
                                                                                        </table>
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
                                                                    <td colspan="2" align="center">
                                                                        <asp:Button ID="Btn_iNew" runat="server" Text="New" CssClass="bluebtn" OnClick="Btn_iNew_Click"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                        <asp:Button ID="Btn_iEdit" runat="server" Text="Edit" CssClass="bluebtn" OnClick="Btn_iEdit_Click"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                        <asp:Button ID="Btn_iSave" runat="server" Text="Save" CssClass="bluebtn" OnClick="Btn_iSave_Click"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                        <asp:Button ID="Btn_iDelete" runat="server" Text="Delete" CssClass="redbtnbig" OnClick="Btn_iDelete_Click"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                        <asp:Button ID="Btn_iCancle" runat="server" Text="Cancel" CssClass="redbtn" OnClick="Btn_iCancle_Click"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" Height="26px"
                                                                            Width="66px"></asp:Button>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                        <tr >
                                                        
                                                            <td align="center">
                                                                <input type="text" id="productSearch" placeholder="Search Product Name..." autocomplete="off"
                                                                    onkeyup="searchProductName()" />
                                                            </td>
                                                            
                                                        </tr>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <div id="div1" style="overflow: auto; position: relative; width: 750px; height: 200px;
                                                                text-align: left;">
                                                                <asp:GridView ID="grdinsurance" runat="server" Width="700px" AutoGenerateColumns="False"
                                                                    GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grdinsurance_SelectedIndexChanged"
                                                                    EmptyDataText="No Records Found">
                                                                    <Columns>
                                                                        <asp:BoundField DataField="CHANNEL_PARTNER" SortExpression="CHANNEL_PARTNER" HeaderText="CHANNEL_PARTNER">
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="PRODUCT_NAME" SortExpression="PRODUCT_NAME" HeaderText="PRODUCT_NAME">
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="PRODUCT_CODE" SortExpression="PRODUCT_CODE" HeaderText="PRODUCT_CODE">
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="PRODUCT_CATEGOERY" SortExpression="PRODUCT_CATEGOERY"
                                                                            HeaderText="PRODUCT_CATEGOERY"></asp:BoundField>
                                                                        <asp:BoundField DataField="PPT" SortExpression="PPT" HeaderText="PPT"></asp:BoundField>
                                                                        <asp:BoundField DataField="PRODUCT_SUBCATEGOERY" SortExpression="PRODUCT_SUBCATEGOERY"
                                                                            HeaderText="PRODUCT_SUBCATEGOERY"></asp:BoundField>
                                                                        <asp:BoundField DataField="PERCENTAGE" SortExpression="PERCENTAGE" HeaderText="PERCENTAGE">
                                                                        </asp:BoundField>
                                                                        <asp:CommandField ShowSelectButton="True" HeaderText="SELECT FOR EDIT/DELETE">
                                                                            <ItemStyle ForeColor="Black" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:CommandField>
                                                                    </Columns>
                                                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                    <RowStyle CssClass="td" Wrap="True" />
                                                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="True" />
                                                                    <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                </asp:GridView>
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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
